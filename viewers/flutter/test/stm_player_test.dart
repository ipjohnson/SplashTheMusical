import 'dart:convert';
import 'dart:io';
import 'dart:ui' as ui;

import 'package:flutter/widgets.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';
import 'package:splash_the_musical_viewer/src/stm_animation_painter.dart';

import 'support.dart';

/// A fixture of the animation contract, by its name under tests/SplashTheMusical.Tests/Fixtures/Animation.
String fixture(String name) => File('../../tests/SplashTheMusical.Tests/Fixtures/Animation/$name').readAsStringSync();

const _flow = '''
flowchart LR
  A[Start] e1@--> B[Done]
  e1@{ animate: true }
''';

/// A close focus inside the title, the note and the source of the comments, which do not move with the picture.
const _framed = '''
---
animation:
  steps:
    - travel: A -> B
    - focus: { at: C, close: true }
      callout: { at: C, text: The shelf is full }
    - focus: all
---
%% @title What the garden gave
%% @note Weights: Each basket was weighed.
%% @source The garden book
flowchart LR
  A[Beds] e1@--> B[Gate]
  B e2@--> C[Kitchen]
''';

/// The share of pixels that may differ between the player's frame and flutter_svg's drawing of AnimatedSvg.frameAt at
/// the same time. They differ only by antialiasing where the player strokes a dash or a highlight itself.
const _frameTolerance = 0.004;

void main() {
  late StmRenderer renderer;

  setUp(() => renderer = StmRenderer());
  tearDown(() => renderer.dispose());

  test('an animated source renders with its animation, its steps and their labels', () async {
    final drawing = await renderer.render(fixture('request-flow.mmd'));
    final animation = drawing.animation!;
    final steps = (jsonDecode(fixture('request-flow.steps.json')) as List<dynamic>).cast<Map<String, dynamic>>();
    expect(animation.steps.map((s) => s.label), steps.map((s) => s['label']));
    expect(animation.duration, animation.steps.last.end);
    expect(animation.animated.layers.length, animation.stateAt(0).layers.length);
  });

  test('a still source has no animation', () async {
    final drawing = await renderer.render(flowchart);
    expect(drawing.animation, isNull);
  });

  testWidgets('flutter_svg draws nothing of a group of opacity 0 as the attribute output writes it', (tester) async {
    // The SVG of finding 6 of ipjohnson/SplashTheMusical#939. flutter_svg draws the strokes of the group without its
    // display="none".
    const shapes =
        '<rect x="10" y="10" width="40" height="30" fill="blue"/>'
        '<path d="M60,25L120,25" stroke="green" stroke-width="6"/>'
        '<rect x="130" y="10" width="40" height="30" fill="yellow" stroke="black" stroke-width="3"/>';
    String svg(String group) =>
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 180 50"><g $group>$shapes</g></svg>';
    final (hidden, shown) = (await tester.runAsync(
      () async => (
        await _inked(await _flutterSvg(svg('opacity="0" display="none"'))),
        await _inked(await _flutterSvg(svg('opacity="1"'))),
      ),
    ))!;
    expect(hidden, 0);
    expect(shown, greaterThan(0));
  });

  for (final (name, source) in [
    ('request-flow', fixture('request-flow.mmd')),
    ('request-sequence', fixture('request-sequence.mmd')),
    ('a flowing edge', _flow),
    ('a close focus in a frame', _framed),
  ]) {
    testWidgets('the player draws frameAt of $name at each step end and between', (tester) async {
      final drawing = (await tester.runAsync(() => renderer.render(source)))!;
      final animation = drawing.animation!;
      final pictures = (await tester.runAsync(() => StmAnimationPictures.load(animation)))!;
      addTearDown(pictures.dispose);
      final times = <double>{
        for (final step in animation.steps) ...[
          step.end,
          (step.begin + step.end) / 2,
          step.begin + 0.25 * (step.end - step.begin),
        ],
      };
      for (final time in times) {
        final differ = (await tester.runAsync(
          () async => _differing(
            await _played(animation, pictures, drawing.viewBox, time),
            await _flutterSvg(animation.frameAt(time)),
          ),
        ))!;
        expect(
          differ,
          lessThanOrEqualTo(_frameTolerance),
          reason: '$name at ${time}s differs in ${differ * 100}% of its pixels',
        );
      }
    });
  }

  testWidgets('the controller plays on load, pauses, seeks and steps', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await pumpDiagram(
      tester,
      StmDiagram(source: fixture('request-flow.mmd'), controller: controller, renderer: renderer),
    );
    await settleRender(tester, controller);

    expect(controller.isAnimated, isTrue);
    expect(controller.isPlaying.value, isTrue);
    final steps = controller.steps;
    expect(steps, isNotEmpty);

    controller.pause();
    expect(controller.isPlaying.value, isFalse);

    controller.seek(steps[1].begin + 0.01);
    expect(controller.time.value, closeTo(steps[1].begin + 0.01, 1e-9));
    expect(controller.currentStep.value, 1);
    expect(controller.isPlaying.value, isFalse);

    controller.nextStep();
    expect(controller.time.value, steps[1].end);
    controller.nextStep();
    expect(controller.time.value, steps[2].end);
    expect(controller.currentStep.value, 2);
    controller.previousStep();
    expect(controller.time.value, steps[1].end);

    controller.goToStep(steps.length - 1);
    expect(controller.time.value, steps.last.end);
    expect(controller.canGoNext, isFalse);
    expect(controller.canGoPrevious, isTrue);

    controller.play();
    expect(controller.isPlaying.value, isTrue);
    await tester.pump(const Duration(milliseconds: 100));
    controller.pause();
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('with no animations, play steps from step end to step end', (tester) async {
    final controller = StmDiagramController();
    addTearDown(controller.dispose);
    await tester.pumpWidget(
      MediaQuery(
        data: const MediaQueryData(disableAnimations: true),
        child: Directionality(
          textDirection: TextDirection.ltr,
          child: SizedBox(
            width: 400,
            height: 300,
            child: StmDiagram(source: fixture('request-flow.mmd'), controller: controller, renderer: renderer),
          ),
        ),
      ),
    );
    await settleRender(tester, controller);
    final ends = controller.steps.map((s) => s.end).toSet();
    controller.pause();
    controller.seek(0);
    controller.play();
    for (var i = 0; i < 20; i++) {
      await tester.pump(const Duration(milliseconds: 50));
      expect(
        ends.contains(controller.time.value) || controller.time.value == 0,
        isTrue,
        reason: '${controller.time.value}s',
      );
    }
    controller.pause();
    await tester.pumpWidget(const SizedBox());
  });
}

const _scale = 2.0;

Future<ui.Image> _played(StmAnimation animation, StmAnimationPictures pictures, ViewerRect viewBox, double time) async {
  final frame = ValueNotifier<AnimationFrame?>(animation.stateAt(time));
  final painter = StmAnimationPainter(pictures, pictures.base, frame, viewBox);
  final size = pictures.base.size;
  final recorder = ui.PictureRecorder();
  final canvas = Canvas(recorder);
  canvas.scale(_scale);
  painter.paint(canvas, size);
  frame.dispose();
  return recorder.endRecording().toImage((size.width * _scale).ceil(), (size.height * _scale).ceil());
}

Future<ui.Image> _flutterSvg(String svg) async {
  final info = await vg.loadPicture(SvgStringLoader(svg), null);
  final recorder = ui.PictureRecorder();
  final canvas = Canvas(recorder);
  canvas.scale(_scale);
  canvas.drawPicture(info.picture);
  info.picture.dispose();
  return recorder.endRecording().toImage((info.size.width * _scale).ceil(), (info.size.height * _scale).ceil());
}

/// The number of pixels of the image that are not transparent.
Future<int> _inked(ui.Image image) async {
  final bytes = (await image.toByteData(format: ui.ImageByteFormat.rawStraightRgba))!.buffer.asUint8List();
  image.dispose();
  var inked = 0;
  for (var i = 3; i < bytes.length; i += 4) {
    if (bytes[i] != 0) {
      inked++;
    }
  }
  return inked;
}

/// The share of pixels whose channels differ by more than a quarter between the two images.
Future<double> _differing(ui.Image a, ui.Image b) async {
  expect([a.width, a.height], [b.width, b.height]);
  final first = (await a.toByteData(format: ui.ImageByteFormat.rawStraightRgba))!.buffer.asUint8List();
  final second = (await b.toByteData(format: ui.ImageByteFormat.rawStraightRgba))!.buffer.asUint8List();
  a.dispose();
  b.dispose();
  var differ = 0;
  for (var i = 0; i < first.length; i += 4) {
    for (var c = 0; c < 4; c++) {
      if ((first[i + c] - second[i + c]).abs() > 64) {
        differ++;
        break;
      }
    }
  }
  return differ / (first.length / 4);
}
