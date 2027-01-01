import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';
import 'package:splash_the_musical_viewer/src/stm_diagram_controller.dart' show StmDiagramControllerBinding;
import 'package:splash_the_musical_viewer/src/stm_drill_painter.dart';

import 'stm_collapse_test.dart' show waitForDrawing;
import 'support.dart';

/// Waits, in real time, for a slide between levels to end.
Future<void> _waitForSlide(WidgetTester tester, StmDiagramController controller) async {
  for (var i = 0; i < 100 && controller.drilling != null; i++) {
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 20)));
    await tester.pump(const Duration(milliseconds: 20));
  }
  await tester.pump();
}

Future<StmDiagramController> _pump(
  WidgetTester tester,
  StmRenderer renderer,
  String source, {
  bool reduced = false,
  String? focus,
}) async {
  final controller = StmDiagramController();
  addTearDown(controller.dispose);
  await _pumpWith(tester, renderer, source, controller, reduced: reduced, focus: focus);
  await settleRender(tester, controller);
  return controller;
}

Future<void> _pumpWith(
  WidgetTester tester,
  StmRenderer renderer,
  String source,
  StmDiagramController controller, {
  bool reduced = false,
  String? focus,
}) async {
  await tester.pumpWidget(
    MediaQuery(
      data: MediaQueryData(disableAnimations: reduced),
      child: Directionality(
        textDirection: TextDirection.ltr,
        child: Align(
          alignment: Alignment.topLeft,
          child: SizedBox(
            width: 800,
            height: 450,
            child: StmDiagram(
              source: source,
              controller: controller,
              renderer: renderer,
              focus: focus,
              autofocus: true,
            ),
          ),
        ),
      ),
    ),
  );
}

/// The pixel of the middle of the level's part with the id after the SVG's id, such as `row-2` or `crumb-0`.
Offset _part(StmDiagramController controller, String part) {
  final level = controller.level!;
  final box = controller.drawing!.hits.bounds('${level.svgId}-$part');
  expect(box, isNotNull, reason: 'the drawing of [${level.focus}] has no part $part');
  final point = controller.camera.value.toScreen(box!.x + box.width / 2, box.y + box.height / 2);
  return Offset(point.x, point.y);
}

/// The index of the first row drawn on the level's page that opens a level.
int _opening(StmDiagramController controller) {
  final level = controller.level!;
  final rows = level.filter >= 0 ? level.filters[level.filter].rows : [for (var i = 0; i < level.rows.length; i++) i];
  final first = level.page * level.rowsPerPage;
  for (var i = first; i < rows.length && i < first + level.rowsPerPage; i++) {
    if (level.rows[rows[i]].focus != null) {
      return rows[i];
    }
  }
  fail('the page of [${level.focus}] has no row that opens a level');
}

/// Taps the pixel and waits for the drawing it moves to.
Future<void> _tapAndDraw(WidgetTester tester, StmDiagramController controller, Offset at) async {
  final before = controller.drawing;
  await tester.tapAt(at);
  await tester.pump();
  await waitForDrawing(tester, controller, before);
}

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  testWidgets('a tap on a row drills down two levels, Escape goes up one, and a crumb goes to the top', (tester) async {
    final controller = await _pump(tester, renderer, corpusCase('openapi/plans.yaml'));
    expect(controller.trail.value, '');
    expect(controller.canGoUp, isFalse);
    final top = controller.drawing!;
    final camera = controller.camera.value;

    final first = _opening(controller);
    final firstFocus = controller.level!.rows[first].focus!;
    await _tapAndDraw(tester, controller, _part(controller, 'row-$first'));
    expect(controller.trail.value, firstFocus);
    expect(controller.level!.crumbs, hasLength(2));
    expect(controller.drilling, isNotNull);
    expect(controller.drillTime.value, isNotNull);
    await tester.pump();
    final slide = find.byWidgetPredicate((w) => w is CustomPaint && w.painter is StmDrillPainter);
    expect(slide, findsOneWidget);
    await _waitForSlide(tester, controller);
    expect(controller.drilling, isNull);
    expect(controller.drillTime.value, isNull);

    final second = _opening(controller);
    final secondFocus = controller.level!.rows[second].focus!;
    await _tapAndDraw(tester, controller, _part(controller, 'row-$second'));
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, secondFocus);
    expect(controller.level!.crumbs, hasLength(3));
    expect(controller.drillStops.map((s) => s.focus), ['', firstFocus]);
    expect(controller.drawing!.viewBox, top.viewBox);
    expect(controller.camera.value, isCamera(camera));

    var before = controller.drawing;
    await tester.sendKeyEvent(LogicalKeyboardKey.escape);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, firstFocus);

    await _tapAndDraw(tester, controller, _part(controller, 'crumb-0'));
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, '');
    expect(controller.drawing!.svg, top.svg);
    expect(controller.camera.value, isCamera(camera));

    before = controller.drawing;
    await tester.sendKeyEvent(LogicalKeyboardKey.escape);
    await tester.pump();
    expect(controller.goUp(), isFalse);
    expect(controller.drawing, same(before));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('with the module of avro, a tap on a field opens its type, and without it the error names the module', (
    tester,
  ) async {
    final schemas = StmRenderer(modules: [SchemaModules.avro]);
    addTearDown(schemas.dispose);
    final source = 'avro\n${corpusCase('avro/order.avsc')}';
    final controller = await _pump(tester, schemas, source);
    final row = controller.level!.rows.indexWhere((r) => r.focus == 'customer');
    await _tapAndDraw(tester, controller, _part(controller, 'row-$row'));
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, 'customer');
    expect(controller.level!.crumbs.map((c) => c.text), ['Order', 'Customer']);
    await tester.pumpWidget(const SizedBox());

    await tester.runAsync(
      () => expectLater(
        renderer.render(source),
        throwsA(isA<StmRenderException>().having((e) => e.message, 'message', contains('SchemaModules.avro'))),
      ),
    );
  });

  testWidgets('the pager turns the page, and going back up shows the page the trail went down from', (tester) async {
    final controller = await _pump(tester, renderer, corpusCase('openapi/long-lists.yaml'));
    expect(controller.level!.pages, greaterThan(1));
    expect(controller.hasPreviousPage, isFalse);
    expect(controller.previousPage(), isFalse);

    await _tapAndDraw(tester, controller, _part(controller, 'page-next'));
    expect(controller.level!.page, 1);
    expect(controller.trail.value, '');
    expect(controller.drilling, isNotNull);
    await _waitForSlide(tester, controller);

    final row = _opening(controller);
    await _tapAndDraw(tester, controller, _part(controller, 'row-$row'));
    await _waitForSlide(tester, controller);
    expect(controller.level!.page, 0);
    expect(controller.drillStops.single.page, 1);
    final down = controller.trail.value!;

    var before = controller.drawing;
    expect(controller.setTrail(''), isTrue);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, '');
    expect(controller.level!.page, 1);

    before = controller.drawing;
    expect(controller.setTrail(down), isTrue);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, down);
    expect(controller.drillStops.single.page, 1);

    before = controller.drawing;
    await tester.sendKeyEvent(LogicalKeyboardKey.backspace);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, '');
    expect(controller.level!.page, 1);

    before = controller.drawing;
    await tester.sendKeyEvent(LogicalKeyboardKey.pageUp);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.level!.page, 0);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('setTrail draws the level a trail names, and an unknown trail draws the top level with a warning', (
    tester,
  ) async {
    final controller = await _pump(tester, renderer, corpusCase('openapi/plans.yaml'));
    final first = controller.level!.rows[_opening(controller)].focus!;
    expect(controller.setTrail(''), isFalse);

    var before = controller.drawing;
    expect(controller.setTrail(first), isTrue);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, first);
    expect(controller.canGoUp, isTrue);
    expect(controller.drillStops.single.focus, '');

    before = controller.drawing;
    expect(controller.setTrail('/no/such/path > PATCH'), isTrue);
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, '');
    expect(controller.drillStops, isEmpty);
    expect(controller.drawing!.diagnostics, isNotEmpty);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('the widget\'s focus draws that level first, and a new focus moves to it', (tester) async {
    final source = corpusCase('openapi/plans.yaml');
    final top = await _pump(tester, renderer, source);
    final first = top.level!.rows[_opening(top)].focus!;
    await tester.pumpWidget(const SizedBox());

    final controller = await _pump(tester, renderer, source, focus: first);
    expect(controller.trail.value, first);
    expect(controller.drillStops.single.focus, '');

    final before = controller.drawing;
    await _pumpWith(tester, renderer, source, controller, focus: '');
    await waitForDrawing(tester, controller, before);
    await _waitForSlide(tester, controller);
    expect(controller.trail.value, '');
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a leaf row moves nothing, and with no animations a drill has no slide', (tester) async {
    final controller = await _pump(tester, renderer, corpusCase('openapi/cells.yaml'), reduced: true);
    var leaf = -1;
    // Down until a level drawn has a leaf on its page.
    for (var depth = 0; depth < 6 && leaf < 0; depth++) {
      final level = controller.level!;
      final first = level.page * level.rowsPerPage;
      final rows = level.filter >= 0
          ? level.filters[level.filter].rows
          : [for (var i = 0; i < level.rows.length; i++) i];
      for (var i = first; i < rows.length && i < first + level.rowsPerPage && leaf < 0; i++) {
        if (level.rows[rows[i]].focus == null) {
          leaf = rows[i];
        }
      }
      if (leaf < 0) {
        await _tapAndDraw(tester, controller, _part(controller, 'row-${_opening(controller)}'));
        expect(controller.drilling, isNull);
        expect(controller.drillTime.value, isNull);
      }
    }
    expect(leaf, greaterThanOrEqualTo(0), reason: 'no level of cells.yaml has a leaf');

    final before = controller.drawing;
    expect(controller.openRow(leaf), isFalse);
    await tester.tapAt(_part(controller, 'row-$leaf'));
    await tester.pump();
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 100)));
    await tester.pump();
    expect(controller.drawing, same(before));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a diagram not drawn one level at a time has no level, and the moves do nothing', (tester) async {
    final controller = await _pump(tester, renderer, flowchart);
    expect(controller.level, isNull);
    expect(controller.trail.value, isNull);
    expect(controller.openRow(0), isFalse);
    expect(controller.goUp(), isFalse);
    expect(controller.setTrail('A'), isFalse);
    expect(controller.nextPage(), isFalse);
    expect(controller.showFilter(0), isFalse);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a drill\'s slide starts within 1000 ms of the tap in debug mode and ends within 300 ms', (tester) async {
    final controller = await _pump(tester, renderer, corpusCase('openapi/plans.yaml'));
    final clock = Stopwatch()..start();
    await _tapAndDraw(tester, controller, _part(controller, 'row-${_opening(controller)}'));
    final firstMotion = clock.elapsedMilliseconds;
    expect(controller.drilling, isNotNull);
    var end = 0.0;
    for (final slide in controller.drilling!.plan.slides) {
      end = end > slide.end ? end : slide.end;
    }
    await _waitForSlide(tester, controller);

    // docs/viewers.md sets 100 ms to the first frame of motion. Debug mode is slower, so this guards against large
    // regressions as the collapse test does.
    expect(
      firstMotion,
      lessThanOrEqualTo(1000),
      reason: 'the first frame of motion came $firstMotion ms after the tap',
    );
    expect(end, lessThanOrEqualTo(0.3));
    await tester.pumpWidget(const SizedBox());
  });

  test('a request\'s focus, page and filter reach the render, and the drawing gives the level', () async {
    final source = corpusCase('openapi/long-lists.yaml');
    final top = await renderer.render(source);
    expect(top.level, isNotNull);
    expect(top.level!.focus, '');

    final paged = await renderer.render(source, request: const StmRenderRequest(levelPage: 1));
    expect(paged.level!.page, 1);
    expect(paged.svg, isNot(top.svg));

    final focus = top.level!.rows.firstWhere((row) => row.focus != null).focus!;
    final down = await renderer.render(source, request: StmRenderRequest(focus: focus));
    expect(down.level!.focus, focus);
    expect(down.viewBox, top.viewBox);

    final plain = await renderer.render(flowchart);
    expect(plain.level, isNull);
  });
}
