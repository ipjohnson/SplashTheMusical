import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';
import 'package:splash_the_musical_viewer/src/stm_diagram_controller.dart' show StmDiagramControllerBinding;

import 'support.dart';

const _grouped = '''
flowchart LR
  A --> B
  subgraph S [Group]
    B --> C
  end
  C --> D
''';

/// The grouped flowchart playing in the title, the note and the source of its comments.
const _framed = '''
---
animation: build
---
%% @title What the garden gave
%% @note Weights: Each basket was weighed.
%% @source The garden book
$_grouped''';

/// A flowchart of 100 nodes in 8 groups of 12 and 4 outside, for the budget of docs/viewers.md.
String _large() {
  final lines = ['flowchart LR', '  start --> g0n0'];
  for (var g = 0; g < 8; g++) {
    lines.add('  subgraph g$g [Group $g]');
    for (var n = 0; n < 11; n++) {
      lines.add('    g${g}n$n --> g${g}n${n + 1}');
    }
    lines.add('  end');
    if (g > 0) {
      lines.add('  g${g - 1}n11 --> g${g}n0');
    }
  }
  lines.addAll(['  g7n11 --> finish', '  start --> side', '  side --> other', '  other --> finish']);
  return lines.join('\n');
}

/// Waits, in real time, for the controller's drawing to change from [before].
Future<void> waitForDrawing(WidgetTester tester, StmDiagramController controller, StmDrawing? before) async {
  for (var i = 0; i < 1000 && identical(controller.drawing, before); i++) {
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 5)));
    await tester.pump();
  }
}

/// Waits, in real time, for a group's motion to end.
Future<void> waitForMotion(WidgetTester tester, StmDiagramController controller) async {
  for (var i = 0; i < 100 && controller.collapsing != null; i++) {
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 20)));
    await tester.pump(const Duration(milliseconds: 20));
  }
  await tester.pump();
}

/// The pixel of a group's title: the middle of its title when it is open, and of its node when it is closed.
Offset _title(StmDiagramController controller, String id) {
  final parts = controller.drawing!.parts!;
  final box = controller.isGroupClosed(id) ? parts.parts[id]!.bounds : parts.titles[id]!;
  final point = controller.camera.value.toScreen(box.x + box.width / 2, box.y + box.height / 2);
  return Offset(point.x, point.y);
}

Future<StmDiagramController> _pump(
  WidgetTester tester,
  StmRenderer renderer,
  String source, {
  bool collapsible = true,
  bool reduced = false,
  ValueChanged<String?>? onTap,
}) async {
  final controller = StmDiagramController();
  addTearDown(controller.dispose);
  await tester.pumpWidget(
    MediaQuery(
      data: MediaQueryData(disableAnimations: reduced),
      child: Directionality(
        textDirection: TextDirection.ltr,
        child: Align(
          alignment: Alignment.topLeft,
          child: SizedBox(
            width: 800,
            height: 400,
            child: StmDiagram(
              source: source,
              controller: controller,
              renderer: renderer,
              collapsible: collapsible,
              onTap: onTap,
            ),
          ),
        ),
      ),
    ),
  );
  await settleRender(tester, controller);
  return controller;
}

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  testWidgets('a collapsible flowchart lists its groups, and one that is not lists none', (tester) async {
    final controller = await _pump(tester, renderer, _grouped);
    expect(controller.groups.map((g) => g.id), ['S']);
    expect(controller.closedGroups.value, isEmpty);
    expect(controller.drawing!.parts, isNotNull);

    final plain = await _pump(tester, renderer, _grouped, collapsible: false);
    expect(plain.groups, isEmpty);
    expect(plain.toggleGroup('S'), isFalse);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a diagram that plays in its frame finds its nodes under a tap, and its group closes and opens', (
    tester,
  ) async {
    String? tapped;
    final controller = await _pump(tester, renderer, _framed, onTap: (id) => tapped = id);
    controller.pause();
    final viewBox = controller.drawing!.viewBox;
    for (final id in ['A', 'B', 'C', 'D']) {
      final bounds = controller.drawing!.parts!.parts[id]!.bounds;
      final point = controller.camera.value.toScreen(bounds.x + bounds.width / 2, bounds.y + bounds.height / 2);
      // The frame's title stands over the picture, so every node is under it.
      expect(bounds.y, greaterThan(viewBox.y + 40));
      await tester.tapAt(Offset(point.x, point.y));
      await tester.pump(const Duration(milliseconds: 400));
      expect(tapped, contains('flowchart-$id-'));
    }

    for (final closed in [
      ['S'],
      <String>[],
    ]) {
      final before = controller.drawing;
      await tester.tapAt(_title(controller, 'S'));
      await tester.pump(const Duration(milliseconds: 400));
      await waitForDrawing(tester, controller, before);
      await waitForMotion(tester, controller);
      expect(controller.closedGroups.value, closed);
      expect(controller.drawing!.svg, contains('What the garden gave'));
    }
    controller.pause();
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a tap on a title closes the group with motion and keeps the title under the pointer', (tester) async {
    String? tapped;
    final controller = await _pump(tester, renderer, _grouped, onTap: (id) => tapped = id);
    final before = controller.drawing;
    final title = _title(controller, 'S');

    await tester.tapAt(title);
    await tester.pump(const Duration(milliseconds: 400));
    expect(tapped, isNotNull);
    await waitForDrawing(tester, controller, before);
    expect(controller.collapsing, isNotNull);
    expect(controller.collapseTime.value, isNotNull);
    await waitForMotion(tester, controller);

    expect(controller.closedGroups.value, ['S']);
    expect(controller.collapsing, isNull);
    expect(controller.drawing!.hits.bounds('B'), isNull);
    final after = _title(controller, 'S');
    expect((after - title).distance, lessThan(1.5), reason: 'the title moved from $title to $after');
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a tap in an open frame away from its nodes closes the group, and a tap on a node inside it does not', (
    tester,
  ) async {
    final controller = await _pump(tester, renderer, _grouped);
    final parts = controller.drawing!.parts!.parts;
    final frame = parts['S']!.bounds;
    final nodes = [parts['B']!.bounds, parts['C']!.bounds];
    Offset screen(double x, double y) {
      final point = controller.camera.value.toScreen(x, y);
      return Offset(point.x, point.y);
    }

    final node = nodes.first;
    await tester.tapAt(screen(node.x + node.width / 2, node.y + node.height / 2));
    await tester.pump(const Duration(milliseconds: 400));
    expect(controller.closedGroups.value, isEmpty);

    Offset? empty;
    for (var y = frame.y + frame.height - 3; empty == null && y > frame.y; y -= 4) {
      for (var x = frame.x + 3; x < frame.x + frame.width; x += 4) {
        if (!nodes.any((box) => box.contains(x, y))) {
          empty = screen(x, y);
          break;
        }
      }
    }
    expect(empty, isNotNull, reason: 'the frame has room away from its nodes');

    final before = controller.drawing;
    await tester.tapAt(empty!);
    await tester.pump(const Duration(milliseconds: 400));
    await waitForDrawing(tester, controller, before);
    await waitForMotion(tester, controller);
    expect(controller.closedGroups.value, ['S']);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('closing and opening again gives the first drawing, and a node does not toggle', (tester) async {
    final controller = await _pump(tester, renderer, _grouped);
    final open = controller.drawing!.svg;

    var before = controller.drawing;
    expect(controller.closeGroup('S'), isTrue);
    await waitForDrawing(tester, controller, before);
    await waitForMotion(tester, controller);
    before = controller.drawing;
    expect(controller.openGroup('S'), isTrue);
    await waitForDrawing(tester, controller, before);
    await waitForMotion(tester, controller);

    expect(controller.closedGroups.value, isEmpty);
    expect(controller.drawing!.svg, open);
    expect(controller.toggleGroup('B'), isFalse);
    expect(controller.openGroup('S'), isFalse);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a group with view: collapsed starts closed, and open all and close all change every group', (
    tester,
  ) async {
    final controller = await _pump(tester, renderer, '$_grouped\n  S@{ view: collapsed }\n');
    expect(controller.closedGroups.value, ['S']);
    expect(controller.drawing!.hits.bounds('B'), isNull);

    var before = controller.drawing;
    expect(controller.openAllGroups(), isTrue);
    await waitForDrawing(tester, controller, before);
    await waitForMotion(tester, controller);
    expect(controller.closedGroups.value, isEmpty);
    before = controller.drawing;
    expect(controller.closeAllGroups(), isTrue);
    await waitForDrawing(tester, controller, before);
    await waitForMotion(tester, controller);
    expect(controller.closedGroups.value, ['S']);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('with no animations, a group closes with no motion and the title is still held', (tester) async {
    final controller = await _pump(tester, renderer, _grouped, reduced: true);
    final before = controller.drawing;
    final title = _title(controller, 'S');

    controller.toggleGroup('S');
    await waitForDrawing(tester, controller, before);

    expect(controller.collapsing, isNull);
    expect(controller.closedGroups.value, ['S']);
    expect((_title(controller, 'S') - title).distance, lessThan(1.5));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets(
    'on 100 nodes in 8 groups, motion starts within 1000 ms of the toggle in debug mode and ends within 300 ms',
    (tester) async {
      final controller = await _pump(tester, renderer, _large());
      expect(controller.groups, hasLength(8));
      expect(controller.drawing!.parts!.parts.length, greaterThanOrEqualTo(100));
      final before = controller.drawing;

      final clock = Stopwatch()..start();
      controller.toggleGroup('g3');
      await waitForDrawing(tester, controller, before);
      final firstMotion = clock.elapsedMilliseconds;
      expect(controller.collapsing, isNotNull);
      var end = 0.0;
      for (final motion in controller.collapsing!.plan.motions) {
        end = end > motion.end ? end : motion.end;
      }
      await waitForMotion(tester, controller);

      // docs/viewers.md sets 100 ms. This debug-mode test took 144 ms on a Mac and 447 ms on CI's runner, so the owner
      // chose on 2026-12-22 to guard 1000 ms against large regressions. ipjohnson/SplashTheMusical#1012 tracks the budget.
      expect(
        firstMotion,
        lessThanOrEqualTo(1000),
        reason: 'the first frame of motion came $firstMotion ms after the toggle',
      );
      expect(end, lessThanOrEqualTo(0.3));
      await tester.pumpWidget(const SizedBox());
    },
  );
}
