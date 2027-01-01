import 'dart:ui' as ui;

import 'package:flutter/foundation.dart';
import 'package:flutter/gestures.dart';
import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';
import 'package:splash_the_musical_viewer/src/stm_diagram_controller.dart' show StmDiagramControllerBinding;
import 'package:splash_the_musical_viewer/src/stm_drill_painter.dart';
import 'package:splash_the_musical_viewer/src/stm_outline_painter.dart';

import 'stm_collapse_test.dart' show waitForDrawing;
import 'support.dart';

/// A shop whose branches start closed.
const _shop = '''
---
config:
  data:
    open: []
---
json
{
  "name": "Harbour Books",
  "address": { "street": "12 Harbour Rd", "city": "Lund", "floor": { "number": 2, "lift": true } },
  "till": { "open": true, "clerk": "Ada" },
  "tags": ["books", "coffee"]
}
''';

const _library = '''
yaml
name: City library
branches:
  north: { floors: 2, staff: 9 }
''';

Widget _diagram(
  StmRenderer renderer,
  String source,
  StmDiagramController controller, {
  bool reduced = false,
  String? look,
}) => MediaQuery(
  data: MediaQueryData(disableAnimations: reduced),
  child: Directionality(
    textDirection: TextDirection.ltr,
    child: Align(
      alignment: Alignment.topLeft,
      child: SizedBox(
        width: 800,
        height: 450,
        child: StmDiagram(source: source, controller: controller, renderer: renderer, look: look, autofocus: true),
      ),
    ),
  ),
);

Future<StmDiagramController> _pump(
  WidgetTester tester,
  StmRenderer renderer,
  String source, {
  bool reduced = false,
}) async {
  final controller = StmDiagramController();
  addTearDown(controller.dispose);
  await tester.pumpWidget(_diagram(renderer, source, controller, reduced: reduced));
  await settleRender(tester, controller);
  return controller;
}

bool _moves(StmDiagramController controller) => controller.rowMotion != null || controller.drilling != null;

/// Waits, in real time, for a motion of the rows or a slide between levels to end.
Future<void> _waitForMotion(WidgetTester tester, StmDiagramController controller) async {
  for (var i = 0; i < 100 && _moves(controller); i++) {
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 20)));
    await tester.pump(const Duration(milliseconds: 20));
  }
  await tester.pump();
  expect(controller.rowMotion, isNull);
  expect(controller.drilling, isNull);
  expect(controller.drillTime.value, isNull);
}

DiagramOutline _outline(StmDiagramController controller) => controller.level!.outline!;

/// The trails of the rows shown, a `…` row's with `…` after it.
List<String> _rows(StmDiagramController controller) => [
  for (final row in _outline(controller).rows) row.mark == DiagramOutlineMark.More ? '${row.trail} …' : row.trail,
];

DiagramOutlineRow _row(StmDiagramController controller, String name) =>
    _outline(controller).rows[_rows(controller).indexOf(name)];

/// The pixel of the middle of the outline's row.
Offset _at(StmDiagramController controller, String name) {
  final box = _row(controller, name).box;
  final point = controller.camera.value.toScreen(box.x + box.width / 2, box.y + box.height / 2);
  return Offset(point.x, point.y);
}

Future<void> _tap(WidgetTester tester, StmDiagramController controller, String row) async {
  final before = controller.drawing;
  await tester.tapAt(_at(controller, row));
  await tester.pump();
  await waitForDrawing(tester, controller, before);
}

Future<void> _press(WidgetTester tester, StmDiagramController controller, LogicalKeyboardKey key) async {
  final before = controller.drawing;
  await tester.sendKeyEvent(key);
  await waitForDrawing(tester, controller, before);
}

/// Waits until the controller shows the open rows, and no render is on its way.
Future<void> _waitForRows(WidgetTester tester, StmDiagramController controller, List<String> open) async {
  for (var i = 0; i < 1000; i++) {
    if (listEquals(controller.openRows.value, open) && controller.status.value is StmRenderDone) {
      break;
    }
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 5)));
    await tester.pump();
  }
  expect(controller.openRows.value, open);
}

Finder _painted<T>() => find.byWidgetPredicate((w) => w is CustomPaint && w.painter is T);

Finder get _ring => find.byWidgetPredicate((w) => w is CustomPaint && w.foregroundPainter is StmPartFocusPainter);

Future<Uint8List> _pixels(void Function(Canvas canvas) paint) async {
  final recorder = ui.PictureRecorder();
  paint(Canvas(recorder));
  final image = await recorder.endRecording().toImage(640, 436);
  final bytes = await image.toByteData();
  image.dispose();
  return bytes!.buffer.asUint8List();
}

/// The share of the pixels of which a channel differs by more than an eighth, which the edge of a round corner may.
double _difference(Uint8List a, Uint8List b) {
  var different = 0;
  for (var i = 0; i < a.length; i += 4) {
    for (var c = 0; c < 4; c++) {
      if ((a[i + c] - b[i + c]).abs() > 32) {
        different++;
        break;
      }
    }
  }
  return different / (a.length / 4);
}

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  testWidgets('a tap on + opens the row in place, a tap on – closes it, and the camera stays', (tester) async {
    final controller = await _pump(tester, renderer, _shop);
    final closed = controller.drawing!;
    final camera = controller.camera.value;
    expect(_rows(controller), ['name', 'address', 'till', 'tags']);
    expect(controller.openRows.value, isEmpty);
    expect(closed.viewBox.height, lessThan(controller.level!.height));
    expect(camera, isCamera(Camera.fit(ViewerRect(0, 0, 640, 436), ViewerSize(800, 450), 16, controller.limits)));

    await _tap(tester, controller, 'address');
    expect(controller.rowMotion, isNotNull);
    await tester.pump();
    expect(_painted<StmOutlinePainter>(), findsOneWidget);
    expect(controller.openRows.value, ['address']);
    expect(_rows(controller), [
      'name',
      'address',
      'address > street',
      'address > city',
      'address > floor',
      'till',
      'tags',
    ]);
    expect(controller.trail.value, '');
    expect(controller.camera.value, isCamera(camera));
    final moved = controller.rowMotion!.plan.bands.singleWhere((band) => band.kind == OutlineBandKind.Move);
    expect(moved.to.y - moved.from.y, closeTo(3 * _row(controller, 'till').box.height, 0.01));
    await _waitForMotion(tester, controller);

    await _tap(tester, controller, 'address > floor');
    await _waitForMotion(tester, controller);
    expect(controller.openRows.value, ['address', 'address > floor']);
    final open = controller.drawing!;

    await _tap(tester, controller, 'address');
    expect(controller.rowMotion, isNotNull);
    await _waitForMotion(tester, controller);
    expect(controller.openRows.value, ['address > floor']);
    expect(controller.drawing!.svg, closed.svg);

    await _tap(tester, controller, 'address');
    await _waitForMotion(tester, controller);
    expect(controller.drawing!.svg, open.svg);
    expect(controller.camera.value, isCamera(camera));
    expect(controller.hasMoved, isFalse);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a tap on a … row makes its branch the top, and Back shows the rows that were open', (tester) async {
    final controller = await _pump(tester, renderer, corpusCase('data/json-orders.data'));
    final camera = controller.camera.value;
    await _tap(tester, controller, 'address');
    await _waitForMotion(tester, controller);
    final open = controller.openRows.value;
    expect(open, contains('orders'));
    expect(open, isNot(contains('address')));
    final top = controller.drawing!;

    await _tap(tester, controller, 'orders …');
    expect(controller.drilling, isNotNull);
    await tester.pump();
    expect(_painted<StmDrillPainter>(), findsOneWidget);
    await _waitForMotion(tester, controller);
    expect(controller.trail.value, 'orders');
    expect(controller.level!.crumbs, hasLength(2));
    expect(controller.camera.value, isCamera(camera));
    expect(controller.drawing!.viewBox.height, isNot(top.viewBox.height));
    expect(controller.openRows.value, open);

    await _press(tester, controller, LogicalKeyboardKey.pageDown);
    await _waitForMotion(tester, controller);
    expect(controller.level!.page, 1);

    final paged = controller.drawing;
    final back = await tester.startGesture(
      const Offset(400, 200),
      kind: PointerDeviceKind.mouse,
      buttons: kBackMouseButton,
    );
    await back.up();
    await waitForDrawing(tester, controller, paged);
    await _waitForMotion(tester, controller);
    expect(controller.trail.value, '');
    expect(controller.openRows.value, open);
    expect(controller.drawing!.svg, top.svg);
    expect(controller.camera.value, isCamera(camera));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('Tab goes to a row, Enter opens and closes it, and the row keeps the focus', (tester) async {
    final controller = await _pump(tester, renderer, _shop);
    expect(_ring, findsNothing);
    await tester.sendKeyEvent(LogicalKeyboardKey.enter);
    await tester.pump();
    expect(controller.status.value, isA<StmRenderDone>());

    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    await tester.pump();
    expect(controller.focusedPart.value, _row(controller, 'till').id);
    expect(_ring, findsOneWidget);
    await tester.sendKeyDownEvent(LogicalKeyboardKey.shiftLeft);
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    await tester.sendKeyUpEvent(LogicalKeyboardKey.shiftLeft);
    expect(controller.focusedPart.value, _row(controller, 'address').id);

    await _press(tester, controller, LogicalKeyboardKey.enter);
    await _waitForMotion(tester, controller);
    expect(controller.openRows.value, ['address']);
    expect(controller.focusedPart.value, _row(controller, 'address').id);

    // The row with the focus keeps it when a row above it opens or closes.
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    expect(controller.focusedPart.value, _row(controller, 'till').id);
    var before = controller.drawing;
    expect(controller.closeInPlace('address'), isTrue);
    await waitForDrawing(tester, controller, before);
    await _waitForMotion(tester, controller);
    expect(controller.openRows.value, isEmpty);
    expect(controller.focusedPart.value, _row(controller, 'till').id);

    await _press(tester, controller, LogicalKeyboardKey.enter);
    await _waitForMotion(tester, controller);
    await _press(tester, controller, LogicalKeyboardKey.enter);
    await _waitForMotion(tester, controller);
    expect(controller.openRows.value, isEmpty);

    // Past the last row the key is the app's, and a tap takes the focus off the rows.
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    expect(controller.focusedPart.value, _row(controller, 'tags').id);
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    expect(controller.focusedPart.value, isNull);
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    expect(controller.focusedPart.value, isNotNull);
    before = controller.drawing;
    await tester.tapAt(_at(controller, 'name'));
    await tester.pump();
    expect(controller.focusedPart.value, isNull);
    expect(controller.drawing, same(before));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('Enter drills into an openapi row and a data … row, and going up gives the row the focus', (
    tester,
  ) async {
    for (final (path, trail) in [('openapi/plans.yaml', null), ('data/json-orders.data', 'orders')]) {
      final controller = await _pump(tester, renderer, corpusCase(path));
      final more = trail == null ? null : _row(controller, '$trail …').id;
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      for (var i = 0; i < 20 && more != null && controller.focusedPart.value != more; i++) {
        await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      }
      final pressed = controller.focusedPart.value!;
      await _press(tester, controller, LogicalKeyboardKey.enter);
      expect(controller.drilling, isNotNull);
      await _waitForMotion(tester, controller);
      expect(controller.trail.value, isNotEmpty);
      expect(controller.focusedPart.value, contains('-row-'));

      await _press(tester, controller, LogicalKeyboardKey.escape);
      await _waitForMotion(tester, controller);
      expect(controller.trail.value, '');
      expect(controller.focusedPart.value, trail == null ? pressed : _row(controller, trail).id);
      await tester.pumpWidget(const SizedBox());
    }
  });

  testWidgets('with no animations the new drawing replaces the old one with no motion', (tester) async {
    final controller = await _pump(tester, renderer, _shop, reduced: true);
    await _tap(tester, controller, 'address');
    expect(controller.openRows.value, ['address']);
    expect(controller.rowMotion, isNull);
    expect(controller.drillTime.value, isNull);
    await tester.pump();
    expect(_painted<StmOutlinePainter>(), findsNothing);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a second tap while a motion plays ends on its own drawing', (tester) async {
    final controller = await _pump(tester, renderer, _shop);
    await _tap(tester, controller, 'address');
    final first = controller.rowMotion;
    expect(first, isNotNull);
    await _tap(tester, controller, 'till');
    expect(controller.rowMotion, isNot(same(first)));
    await _waitForMotion(tester, controller);
    expect(controller.openRows.value, ['address', 'till']);
    final both = await tester.runAsync(
      () => renderer.render(_shop, request: const StmRenderRequest(openRows: ['address', 'till'])),
    );
    expect(controller.drawing!.svg, both!.svg);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('taps made before the first one is drawn are made from its drawing', (tester) async {
    final controller = await _pump(tester, renderer, _shop);
    await tester.tapAt(_at(controller, 'address'));
    await tester.tapAt(_at(controller, 'address'));
    await tester.tapAt(_at(controller, 'till'));
    await tester.tapAt(_at(controller, 'tags'));
    await _waitForRows(tester, controller, ['address', 'till', 'tags']);
    await _waitForMotion(tester, controller);

    // A new source drops the moves that wait.
    await tester.tapAt(_at(controller, 'address'));
    await tester.tapAt(_at(controller, 'till'));
    await tester.pumpWidget(_diagram(renderer, _library, controller));
    await _waitForRows(tester, controller, ['branches', 'branches > north']);
    for (var i = 0; i < 10; i++) {
      await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 20)));
      await tester.pump();
    }
    expect(controller.status.value, isA<StmRenderDone>());
    expect(controller.openRows.value, ['branches', 'branches > north']);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a new source while a motion plays shows its own rows, and another look keeps those open', (
    tester,
  ) async {
    final controller = await _pump(tester, renderer, _shop);
    await _tap(tester, controller, 'address');
    await _waitForMotion(tester, controller);
    final camera = controller.camera.value;
    var before = controller.drawing;
    await tester.pumpWidget(_diagram(renderer, _shop, controller, look: 'calm'));
    await waitForDrawing(tester, controller, before);
    expect(controller.openRows.value, ['address']);
    expect(controller.camera.value, isCamera(camera));

    await _tap(tester, controller, 'till');
    expect(controller.rowMotion, isNotNull);
    await tester.pump();
    before = controller.drawing;
    await tester.pumpWidget(_diagram(renderer, _library, controller));
    await waitForDrawing(tester, controller, before);
    expect(controller.rowMotion, isNull);
    expect(controller.drillTime.value, isNull);
    await tester.pump();
    expect(_painted<StmOutlinePainter>(), findsNothing);
    expect(controller.drawing!.source, _library);
    expect(_rows(controller), contains('branches > north > floors'));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('the controller opens and closes a row by its trail, and gives the open rows', (tester) async {
    final controller = await _pump(tester, renderer, _shop);
    final seen = <List<String>>[];
    controller.openRows.addListener(() => seen.add(controller.openRows.value));
    expect(controller.openInPlace('name'), isFalse);
    expect(controller.openInPlace('no such row'), isFalse);
    expect(controller.closeInPlace('address'), isFalse);

    var before = controller.drawing;
    expect(controller.openInPlace('address'), isTrue);
    await waitForDrawing(tester, controller, before);
    expect(controller.openInPlace('address'), isFalse);
    before = controller.drawing;
    expect(controller.closeInPlace('address'), isTrue);
    await waitForDrawing(tester, controller, before);
    expect(seen, [
      ['address'],
      isEmpty,
    ]);

    before = controller.drawing;
    expect(controller.openInPlace('till'), isTrue);
    await waitForDrawing(tester, controller, before);
    before = controller.drawing;
    expect(controller.setTrail('address'), isTrue);
    await waitForDrawing(tester, controller, before);
    expect(controller.trail.value, 'address');
    expect(controller.openRows.value, ['till']);
    await tester.pumpWidget(const SizedBox());

    final spec = await _pump(tester, renderer, corpusCase('openapi/plans.yaml'));
    expect(spec.openRows.value, isEmpty);
    expect(spec.openInPlace(spec.level!.rows.first.focus!), isFalse);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a box with no given height keeps its size when a row opens', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await tester.pumpWidget(
      Directionality(
        textDirection: TextDirection.ltr,
        child: Align(
          alignment: Alignment.topLeft,
          child: UnconstrainedBox(
            alignment: Alignment.topLeft,
            child: StmDiagram(source: _shop, controller: controller, renderer: renderer),
          ),
        ),
      ),
    );
    await settleRender(tester, controller);
    expect(tester.getSize(find.byType(StmDiagram)), const Size(640, 436));
    final camera = controller.camera.value;
    await _tap(tester, controller, 'address');
    await _waitForMotion(tester, controller);
    expect(tester.getSize(find.byType(StmDiagram)), const Size(640, 436));
    expect(controller.camera.value, isCamera(camera));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a row\'s motion starts within 1000 ms of the tap in debug mode and ends within 300 ms', (tester) async {
    final controller = await _pump(tester, renderer, corpusCase('data/json-orders.data'));
    final clock = Stopwatch()..start();
    await _tap(tester, controller, 'address');
    final firstMotion = clock.elapsedMilliseconds;
    expect(controller.rowMotion, isNotNull);
    var end = OutlineTransition.Duration;
    for (final band in controller.rowMotion!.plan.bands) {
      end = end > band.end ? end : band.end;
    }
    await _waitForMotion(tester, controller);
    debugPrint('the first frame of a row\'s motion came $firstMotion ms after the tap');

    // The limit of the drill's test, whose comment says why it is not the 100 ms of docs/viewers.md.
    expect(
      firstMotion,
      lessThanOrEqualTo(1000),
      reason: 'the first frame of motion came $firstMotion ms after the tap',
    );
    expect(end, lessThanOrEqualTo(0.3));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('each motion starts as the old drawing and ends as the new one', (tester) async {
    await tester.runAsync(() async {
      final source = corpusCase('data/json-orders.data');
      Future<(StmDrawing, PictureInfo)> draw(StmRenderRequest request) async {
        final drawing = await renderer.render(source, request: request);
        final picture = await vg.loadPicture(SvgStringLoader(drawing.svg), null);
        addTearDown(picture.picture.dispose);
        return (drawing, picture);
      }

      final some = await draw(const StmRenderRequest(openRows: ['staff']));
      final more = await draw(const StmRenderRequest(openRows: ['staff', 'address']));
      final down = await draw(const StmRenderRequest(openRows: ['staff'], focus: 'orders'));
      final deep = await draw(const StmRenderRequest(openRows: [], focus: 'orders > 0'));

      Future<void> check(
        String name,
        (StmDrawing, PictureInfo) from,
        (StmDrawing, PictureInfo) to,
        CustomPainter Function(ValueNotifier<double?> time) make, {
        double atStart = 0.0005,
      }) async {
        const end = OutlineTransition.Duration;
        final time = ValueNotifier<double?>(0);
        final painter = make(time);
        final box = Size(to.$1.viewBox.width, to.$1.viewBox.height);
        final before = await _pixels((canvas) => canvas.drawPicture(from.$2.picture));
        final after = await _pixels((canvas) => canvas.drawPicture(to.$2.picture));
        final first = await _pixels((canvas) => painter.paint(canvas, box));
        time.value = end;
        final last = await _pixels((canvas) => painter.paint(canvas, box));
        time.value = end / 2;
        final middle = await _pixels((canvas) => painter.paint(canvas, box));
        expect(_difference(before, after), greaterThan(0.01), reason: name);
        expect(_difference(first, before), lessThan(atStart), reason: '$name at its start');
        expect(_difference(last, after), lessThan(0.0005), reason: '$name at its end');
        expect(_difference(middle, before), greaterThan(0.01), reason: '$name halfway');
        expect(_difference(middle, after), greaterThan(0.01), reason: '$name halfway');
        time.dispose();
      }

      CustomPainter rows((StmDrawing, PictureInfo) from, (StmDrawing, PictureInfo) to, ValueNotifier<double?> time) =>
          StmOutlinePainter(
            before: from.$2,
            after: to.$2,
            frame: to.$1.levelFrame!,
            plan: OutlineTransition.plan(from.$1.level!, to.$1.level!),
            time: time,
          );
      CustomPainter drill(
        int kind,
        (StmDrawing, PictureInfo) from,
        (StmDrawing, PictureInfo) to,
        ValueNotifier<double?> time,
      ) => StmDrillPainter(
        before: from.$2,
        beforeBox: from.$1.viewBox,
        after: to.$2,
        afterBox: to.$1.viewBox,
        plan: DrillTransition.plan(kind, from.$1.level!, to.$1.level!),
        time: time,
        outline: StmOutlineSlide.of(from.$1.level, to.$1.level, to.$1.levelFrame),
      );

      // The clicked row's mark and the count of a … row are the new drawing's from the start.
      await check('opening a row', some, more, (time) => rows(some, more, time), atStart: 0.005);
      await check('closing a row', more, some, (time) => rows(more, some, time), atStart: 0.005);
      await check('a drill from the root', some, down, (time) => drill(DrillMoveKind.Down, some, down, time));
      await check('a drill to the root', down, some, (time) => drill(DrillMoveKind.Up, down, some, time));
      await check('a drill under crumbs', down, deep, (time) => drill(DrillMoveKind.Down, down, deep, time));
    });
  });
}
