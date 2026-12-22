import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_icons/splash_the_musical_icons.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

const _flowchart = 'flowchart LR\n  A[Start] --> B[Done]\n';
const _architecture = 'architecture-beta\n  service fn(logos:aws-lambda)[Function]\n';

/// Pumps the diagram, lets its render isolate and flutter_svg finish, and gives the drawing.
Future<StmDrawing> _draw(WidgetTester tester, String source, {IIconProvider? icons}) async {
  final controller = StmDiagramController();
  await tester.pumpWidget(
    Directionality(
      textDirection: TextDirection.ltr,
      child: SizedBox(
        width: 400,
        height: 300,
        child: StmDiagram(source: source, controller: controller, icons: icons),
      ),
    ),
  );
  for (var i = 0; i < 1000; i++) {
    final status = controller.status.value;
    if (status is StmRenderDone && controller.drawing == status.drawing || status is StmRenderError) {
      break;
    }
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 10)));
    await tester.pump();
  }
  await tester.pump();
  final status = controller.status.value;
  if (status is StmRenderError) {
    fail('The render failed: ${status.message}');
  }
  expect(status, isA<StmRenderDone>());
  return controller.drawing!;
}

void main() {
  testWidgets('StmDiagram draws a flowchart from the packages of the tag', (tester) async {
    final drawing = await _draw(tester, _flowchart);
    expect(drawing.svg, contains('Start'));
    expect(drawing.hits.bounds('A'), isNotNull);
    expect(drawing.hits.bounds('B'), isNotNull);
    expect(find.byType(StmDiagram), findsOneWidget);
  });

  testWidgets('StmDiagram draws an icon of splash_the_musical_icons', (tester) async {
    final without = await _draw(tester, _architecture);
    final withIcons = await _draw(tester, _architecture, icons: BundledIcons.default_);
    expect(withIcons.svg, isNot(without.svg));
  });
}
