import 'dart:math' as math;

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

/// Waits, in real time, for the controller's drawing to change from [before] and for its motion to end.
Future<void> settleGroups(WidgetTester tester, StmDiagramController controller, StmDrawing? before) async {
  for (var i = 0; i < 500 && identical(controller.drawing, before); i++) {
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 10)));
    await tester.pump();
  }
  for (var i = 0; i < 100 && controller.motion != null; i++) {
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 20)));
    await tester.pump(const Duration(milliseconds: 20));
  }
  await tester.pump();
}

/// The pixel of the group's title: the middle of a closed group, and near the top of an open group's frame.
Offset _title(StmDiagramController controller, String id) {
  final bounds = controller.drawing!.hits.bounds(id)!;
  final closed = controller.isGroupClosed(id);
  final y = closed
      ? bounds.y + bounds.height / 2
      : bounds.y + math.min(bounds.height / 2, GroupTransitions.TitleOffset);
  final point = controller.camera.value.toScreen(bounds.x + bounds.width / 2, y);
  return Offset(point.x, point.y);
}

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  testWidgets('a drawing lists its groups and none is closed', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await pumpDiagram(tester, StmDiagram(source: _grouped, controller: controller, renderer: renderer));
    await settleRender(tester, controller);

    expect(controller.groups.map((g) => g.id), ['S']);
    expect(controller.collapsedGroups.value, isEmpty);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a tap on a group closes it with motion and keeps its title under the pointer', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    String? tapped;
    await pumpDiagram(
      tester,
      StmDiagram(source: _grouped, controller: controller, renderer: renderer, onTap: (id) => tapped = id),
      size: const Size(800, 300),
    );
    await settleRender(tester, controller);
    final before = controller.drawing;
    final title = _title(controller, 'S');

    await tester.tapAt(title);
    await tester.pump(const Duration(milliseconds: 400));
    expect(tapped, 'S');
    for (var i = 0; i < 500 && identical(controller.drawing, before); i++) {
      await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 10)));
      await tester.pump();
    }
    expect(controller.motion, isNotNull);
    expect(controller.motionFrame.value, isNotNull);
    await settleGroups(tester, controller, controller.drawing);

    expect(controller.collapsedGroups.value, ['S']);
    expect(controller.isGroupClosed('S'), isTrue);
    expect(controller.motion, isNull);
    expect(controller.drawing!.hits.bounds('B'), isNull);
    final after = _title(controller, 'S');
    expect((after - title).distance, lessThan(1), reason: 'the title moved from $title to $after');
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a second tap opens the group again, and the order of toggles does not change the drawing', (
    tester,
  ) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await pumpDiagram(tester, StmDiagram(source: _grouped, controller: controller, renderer: renderer));
    await settleRender(tester, controller);
    final open = controller.drawing!.svg;

    var before = controller.drawing;
    expect(controller.toggleGroup('S'), isTrue);
    await settleGroups(tester, controller, before);
    before = controller.drawing;
    expect(controller.toggleGroup('S'), isTrue);
    await settleGroups(tester, controller, before);

    expect(controller.collapsedGroups.value, isEmpty);
    expect(controller.drawing!.hits.bounds('B'), isNotNull);
    expect(controller.drawing!.svg, open);
    expect(controller.toggleGroup('B'), isFalse);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a group with view: collapsed starts closed', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await pumpDiagram(
      tester,
      StmDiagram(source: '$_grouped\n  S@{ view: collapsed }\n', controller: controller, renderer: renderer),
    );
    await settleRender(tester, controller);

    expect(controller.collapsedGroups.value, ['S']);
    expect(controller.drawing!.hits.bounds('B'), isNull);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('with no animations, a group closes with no motion', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await tester.pumpWidget(
      MediaQuery(
        data: const MediaQueryData(disableAnimations: true),
        child: Directionality(
          textDirection: TextDirection.ltr,
          child: SizedBox(
            width: 800,
            height: 300,
            child: StmDiagram(source: _grouped, controller: controller, renderer: renderer),
          ),
        ),
      ),
    );
    await settleRender(tester, controller);
    final before = controller.drawing;

    controller.toggleGroup('S');
    for (var i = 0; i < 500 && identical(controller.drawing, before); i++) {
      await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 10)));
      await tester.pump();
    }

    expect(controller.motion, isNull);
    expect(controller.collapsedGroups.value, ['S']);
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('a diagram that is not collapsible gives the tap and keeps its groups', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    String? tapped;
    await pumpDiagram(
      tester,
      StmDiagram(
        source: _grouped,
        controller: controller,
        renderer: renderer,
        collapsible: false,
        onTap: (id) => tapped = id,
      ),
      size: const Size(800, 300),
    );
    await settleRender(tester, controller);

    await tester.tapAt(_title(controller, 'S'));
    await tester.pump(const Duration(milliseconds: 400));

    expect(tapped, 'S');
    expect(controller.collapsedGroups.value, isEmpty);
    await tester.pumpWidget(const SizedBox());
  });
}
