// The goldens are flutter_svg's drawing of STM's attribute output on Linux x64, where CI runs them, so a golden test
// runs on Linux only: macOS and Windows draw glyphs with their own rasterizers. tool/goldens.sh rewrites them in a
// Linux container from any host.
import 'dart:io';

import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

import 'support.dart';

/// A corpus case of each common type, by its path under corpus, and its golden's name.
const _cases = {
  'flowchart': 'flowchart/docs-flowchart-105.mmd',
  'sequence': 'sequence/docs-sequenceDiagram-013.mmd',
  'class': 'class/docs-classDiagram-011.mmd',
  'state': 'state/docs-stateDiagram-013.mmd',
  'er': 'er/docs-entityRelationshipDiagram-003.mmd',
  'gantt': 'gantt/docs-gantt-001.mmd',
  'pie': 'pie/docs-pie-001.mmd',
  'mindmap': 'mindmap/docs-mindmap-001.mmd',
  'architecture': 'architecture/docs-architecture-001.mmd',
  'c4': 'c4/docs-c4-001.mmd',
  'timeline': 'timeline/docs-timeline-001.mmd',
  'xychart': 'xychart/docs-xyChart-001.mmd',
  'mockup': 'mockup/dialog.mockup',
};

const _size = Size(640, 420);

void main() {
  final skip = !Platform.isLinux;

  Future<void> golden(
    WidgetTester tester,
    String name,
    String source, {
    StmRenderer? renderer,
    void Function(StmDiagramController controller)? before,
  }) async {
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.resetDevicePixelRatio);
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    final key = UniqueKey();
    await pumpDiagram(
      tester,
      StmDiagram(source: source, controller: controller, renderer: renderer, background: const Color(0xFFFFFFFF)),
      size: _size,
      boxKey: key,
    );
    final status = await settleRender(tester, controller);
    expect(status, isA<StmRenderDone>(), reason: status is StmRenderError ? status.message : null);
    if (before != null) {
      before(controller);
      await tester.pump();
    }
    await expectLater(find.byKey(key), matchesGoldenFile('goldens/$name.png'));
  }

  for (final MapEntry(key: name, value: path) in _cases.entries) {
    testWidgets('draws $path', (tester) => golden(tester, name, corpusCase(path)), skip: skip);
  }

  testWidgets('draws the last step of an animated flowchart, paused', (tester) async {
    final source = File('../../tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd').readAsStringSync();
    await golden(tester, 'animated-last-step', source, before: (c) => c.goToStep(c.steps.length - 1));
  }, skip: skip);

  testWidgets("draws icons of the example's asset set", (tester) async {
    final icons = IconRegistry.default_.with_([
      IconPack.fromIconifyJsonStringString(File('example/assets/icons/demo.json').readAsStringSync(), null),
    ]);
    final renderer = StmRenderer(icons: icons);
    addTearDown(renderer.dispose);
    await golden(tester, 'icons', File('example/assets/samples/icons.mmd').readAsStringSync(), renderer: renderer);
  }, skip: skip);
}
