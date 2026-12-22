import 'dart:io';

import 'package:flutter/foundation.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

import 'support.dart';

/// Gives every icon one rect of a colour no theme has, so the SVG shows the provider reached the isolate.
final class _MarkedIcons implements IIconProvider {
  @override
  MermaidIcon? getIcon(String name) => name == 'test:mark'
      ? MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool(
          '<rect width="24" height="24" fill="#123456"/>',
          24,
          24,
          0,
          0,
          0,
          false,
          false,
        )
      : null;
}

final class _Bundle extends CachingAssetBundle {
  _Bundle(this.files);

  final Map<String, String> files;

  @override
  Future<ByteData> load(String key) async {
    final text = files[key];
    if (text == null) {
      throw FlutterError('There is no asset $key.');
    }
    return ByteData.sublistView(Uint8List.fromList(text.codeUnits));
  }
}

const _architecture = '''
architecture-beta
  service a(test:mark)[Marked]
''';

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  test('renders in the attribute output, measured, in its own isolate', () async {
    final drawing = await renderer.render(flowchart);
    expect(drawing.source, flowchart);
    expect(drawing.svg, startsWith('<svg'));
    expect(drawing.svg, isNot(contains('<style')));
    expect(drawing.svg, contains('font-family="Liberation Sans"'));
    expect([drawing.viewBox.width, drawing.viewBox.height], everyElement(greaterThan(0)));
    expect(drawing.hits.bounds('A'), isNotNull);
    expect(drawing.hits.bounds('S'), isNotNull);
    expect(drawing.isAnimated, isFalse);
  });

  test('renders one request after another in the same isolate, in the order they were asked', () async {
    final drawings = await Future.wait([
      renderer.render('flowchart LR\n  A --> B'),
      renderer.render('pie\n  "a" : 1\n  "b" : 2'),
      renderer.render(flowchart, request: const StmRenderRequest(look: 'calm')),
    ]);
    expect(drawings.map((d) => d.source), ['flowchart LR\n  A --> B', 'pie\n  "a" : 1\n  "b" : 2', flowchart]);
    expect(drawings[2].svg, isNot(drawings.first.svg));
  });

  test('renders a mockup source', () async {
    final drawing = await renderer.render(corpusCase('mockup/dialog.mockup'));
    expect(drawing.svg, contains('Delete the plan?'));
  });

  test('says an animated source is animated and draws its still', () async {
    final drawing = await renderer.render(
      File('../../tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd').readAsStringSync(),
    );
    expect(drawing.isAnimated, isTrue);
    expect(drawing.hits.bounds('Client'), isNotNull);
  });

  test('fails a source that does not parse with its diagnostics', () async {
    await expectLater(
      renderer.render('flowchart LR\n  A -->'),
      throwsA(
        isA<StmRenderException>()
            .having((e) => e.diagnostics, 'diagnostics', isNotEmpty)
            .having((e) => e.diagnostics.first.line, 'line', greaterThan(0))
            .having((e) => e.message, 'message', isNotEmpty),
      ),
    );
    final after = await renderer.render('flowchart LR\n  A --> B');
    expect(after.hits.bounds('B'), isNotNull);
  });

  test('fails a source of no diagram type', () async {
    await expectLater(renderer.render('not a diagram'), throwsA(isA<StmRenderException>()));
  });

  test("gives the isolate the host's icon provider", () async {
    final marked = StmRenderer(icons: _MarkedIcons());
    addTearDown(marked.dispose);
    expect((await marked.render(_architecture)).svg, contains('#123456'));
    expect((await renderer.render(_architecture)).svg, isNot(contains('#123456')));
  });

  test('loads Iconify JSON sets from assets with the default icons beside them', () async {
    final bundle = _Bundle({
      'icons/test.json':
          '{"prefix":"test","width":24,"height":24,"icons":{"mark":{"body":"<circle cx=\\"12\\" cy=\\"12\\" r=\\"9\\" fill=\\"#654321\\"/>"}}}',
    });
    final icons = await StmAssetIcons.load(['icons/test.json'], bundle: bundle);
    expect(icons.getIcon('test:mark'), isNotNull);
    expect(icons.getIcon('mermaid-architecture:database'), isNotNull);
    final renamed = await StmAssetIcons.load(
      ['icons/test.json'],
      bundle: bundle,
      prefixes: {'icons/test.json': 'other'},
      withDefault: false,
    );
    expect(renamed.getIcon('other:mark'), isNotNull);
    expect(renamed.getIcon('mermaid-architecture:database'), isNull);
    final withIcons = StmRenderer(icons: icons);
    addTearDown(withIcons.dispose);
    expect((await withIcons.render(_architecture)).svg, contains('#654321'));
    await expectLater(StmAssetIcons.load(['icons/missing.json'], bundle: bundle), throwsA(isA<FlutterError>()));
  });

  test('fails a render after dispose, and one that was running when it came', () async {
    final running = renderer.render(flowchart);
    renderer.dispose();
    await expectLater(running, throwsA(isA<StateError>()));
    await expectLater(renderer.render(flowchart), throwsA(isA<StateError>()));
  });
}
