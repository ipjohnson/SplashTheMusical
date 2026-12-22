import 'dart:io';

import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

/// A corpus case's source, by its path under corpus such as flowchart/docs-flowchart-105.mmd.
String corpusCase(String path) => File('../../corpus/$path').readAsStringSync();

const flowchart = '''
flowchart LR
  A[Start] --> B{Ok?}
  B -->|yes| C[Done]
  subgraph S [Group]
    C
  end
''';

/// Pumps a diagram in a box of the size at the top left of the screen.
Future<void> pumpDiagram(
  WidgetTester tester,
  StmDiagram diagram, {
  Size size = const Size(400, 300),
  Key? boxKey,
}) async {
  await tester.pumpWidget(
    Directionality(
      textDirection: TextDirection.ltr,
      child: Align(
        alignment: Alignment.topLeft,
        child: RepaintBoundary(
          key: boxKey,
          child: SizedBox(width: size.width, height: size.height, child: diagram),
        ),
      ),
    ),
  );
}

/// Lets the render isolate and flutter_svg finish, until the status is done or an error, and pumps the frames.
Future<StmRenderStatus?> settleRender(WidgetTester tester, StmDiagramController controller) async {
  for (var i = 0; i < 500; i++) {
    final status = controller.status.value;
    if (status is StmRenderDone && controller.drawing == status.drawing || status is StmRenderError) {
      break;
    }
    await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 10)));
    await tester.pump();
  }
  await tester.pump();
  return controller.status.value;
}

/// The camera's numbers, to compare cameras with closeTo.
List<double> numbers(Camera camera) => [camera.scale, camera.offsetX, camera.offsetY];

Matcher isCamera(Camera expected) => _CameraMatcher(expected);

final class _CameraMatcher extends Matcher {
  _CameraMatcher(this.expected);

  final Camera expected;

  @override
  bool matches(Object? item, Map<dynamic, dynamic> matchState) {
    if (item is! Camera) {
      return false;
    }
    return (item.scale - expected.scale).abs() < 1e-9 &&
        (item.offsetX - expected.offsetX).abs() < 1e-6 &&
        (item.offsetY - expected.offsetY).abs() < 1e-6;
  }

  @override
  Description describe(Description description) => description.add('a camera of ${numbers(expected)}');

  @override
  Description describeMismatch(
    Object? item,
    Description mismatchDescription,
    Map<dynamic, dynamic> matchState,
    bool verbose,
  ) => mismatchDescription.add(item is Camera ? 'is a camera of ${numbers(item)}' : 'is not a camera');
}

/// Pumps a widget in a WidgetsApp, which gives an editor its MediaQuery, Overlay and text editing shortcuts, in a box
/// of the size at the top left of the screen.
Future<void> pumpApp(WidgetTester tester, Widget child, {Size size = const Size(400, 300), Key? boxKey}) async {
  await tester.pumpWidget(
    WidgetsApp(
      color: const Color(0xFFFFFFFF),
      debugShowCheckedModeBanner: false,
      pageRouteBuilder: <T>(RouteSettings settings, WidgetBuilder builder) =>
          PageRouteBuilder<T>(settings: settings, pageBuilder: (context, _, _) => builder(context)),
      home: Align(
        alignment: Alignment.topLeft,
        child: RepaintBoundary(
          key: boxKey,
          child: SizedBox(width: size.width, height: size.height, child: child),
        ),
      ),
    ),
  );
}
