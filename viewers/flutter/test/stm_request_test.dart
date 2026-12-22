import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

import 'stm_player_test.dart' show fixture;
import 'support.dart';

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  test('a mockup with states draws its first state, the state asked for, or every state', () async {
    final source = corpusCase('mockup/states.mockup');

    final first = await renderer.render(source);
    final list = await renderer.render(source, request: const StmRenderRequest(state: 'List'));
    final all = await renderer.render(source, request: const StmRenderRequest(allStates: true));

    expect(first.states, ['Empty', 'List', 'In Review']);
    expect(first.state, 'Empty');
    expect(list.state, 'List');
    expect(list.svg, isNot(first.svg));
    expect(all.state, isNull);
    expect(all.viewBox.width, greaterThan(first.viewBox.width));
  });

  testWidgets('the controller gives the states, and a new state renders again', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    final source = corpusCase('mockup/states.mockup');
    await pumpDiagram(tester, StmDiagram(source: source, controller: controller, renderer: renderer));
    await settleRender(tester, controller);
    expect(controller.states, ['Empty', 'List', 'In Review']);
    expect(controller.state, 'Empty');

    await pumpDiagram(
      tester,
      StmDiagram(source: source, state: 'In Review', controller: controller, renderer: renderer),
    );
    for (var i = 0; i < 500 && controller.state != 'In Review'; i++) {
      await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 10)));
      await tester.pump();
    }
    expect(controller.state, 'In Review');
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('with autoplay false an animation starts paused at its final state', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await pumpDiagram(
      tester,
      StmDiagram(source: fixture('request-flow.mmd'), autoplay: false, controller: controller, renderer: renderer),
    );
    await settleRender(tester, controller);

    expect(controller.isAnimated, isTrue);
    expect(controller.isPlaying.value, isFalse);
    expect(controller.time.value, controller.duration);
    await tester.pumpWidget(const SizedBox());
  });
}
