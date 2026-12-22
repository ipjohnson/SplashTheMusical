import 'dart:convert';

import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical/splash_the_musical.dart' as stm show renderDocument, tryParse;

import 'svg_targets.dart';

/// A rendered source: the attribute output StmDiagram draws, its viewBox and its hit index.
final class StmDrawing {
  const StmDrawing({
    required this.source,
    required this.svg,
    required this.viewBox,
    required this.hits,
    required this.diagnostics,
    required this.isAnimated,
    this.animation,
  });

  /// The Mermaid or mockup source.
  final String source;

  /// The SVG in the attribute output, SvgOutput.attributes, which flutter_svg draws.
  final String svg;

  /// The SVG's viewBox, the box of the diagram the camera fits.
  final ViewerRect viewBox;

  /// The ids and bounds of the drawing's elements, by their `data-id` or else their `id`.
  final HitIndex hits;

  /// The warnings of the parse and then of the render, such as a directive the parse ignored.
  final List<MermaidDiagnostic> diagnostics;

  /// Whether the source has an `animation:` block that plays.
  final bool isAnimated;

  /// The animation StmDiagram plays, or null for a still drawing.
  final StmAnimation? animation;
}

/// One step of an animation, as the manifest gives it.
final class StmStep {
  const StmStep({required this.begin, required this.end, required this.label, this.from, this.to});

  /// The seconds of the cycle the step starts and ends at.
  final double begin;
  final double end;

  /// The step's label, which may be empty.
  final String label;

  /// The ids the step goes from and to, which [StmAnimation.names] gives a label, or null.
  final String? from;
  final String? to;
}

/// The animation of a drawing: the base and the layers of the attribute output, the state of each layer at a time, and
/// the steps and the timing the player plays.
final class StmAnimation {
  StmAnimation._(this.animated, this.timeline, this.steps, this.names);

  /// The animation of the render's attribute output, as AnimatedSvg.
  final AnimatedSvg animated;

  /// The steps, autoplay, loop, hold and intro the player's PlayerTiming plays.
  final PlayerTimeline timeline;

  /// The manifest's steps.
  final List<StmStep> steps;

  /// The manifest's label of each id a step or a layer names, for a caption.
  final Map<String, String> names;

  /// The length of the cycle in seconds, the end of the last step.
  double get duration => timeline.duration;

  /// The state of each layer at the time of the cycle in seconds.
  AnimationFrame stateAt(double seconds) => animationStateAt(animated, seconds);

  /// The still attribute SVG at the time of the cycle in seconds, which the player draws the same as.
  String frameAt(double seconds) => animationFrameAt(animated, seconds);

  static StmAnimation of(AnimatedSvg animated) {
    final manifest = jsonDecode(animated.manifest) as Map<String, dynamic>;
    final autoplay = manifest['autoplay'] as bool? ?? true;
    final steps = <StmStep>[
      for (final step in (manifest['steps'] as List<dynamic>? ?? const []).cast<Map<String, dynamic>>())
        StmStep(
          begin: (step['begin'] as num).toDouble(),
          end: (step['end'] as num).toDouble(),
          label: step['label'] as String? ?? '',
          from: step['from'] as String?,
          to: step['to'] as String?,
        ),
    ];
    final names = <String, String>{
      for (final entry in (manifest['names'] as Map<String, dynamic>? ?? const {}).entries)
        entry.key: entry.value as String,
    };
    return StmAnimation._(animated, PlayerTimeline.fromAnimation(animated, autoplay), steps, names);
  }
}

/// A source that did not render, with the problems of its source when it did not parse.
final class StmRenderException implements Exception {
  const StmRenderException(this.message, this.diagnostics);

  final String message;

  /// The problems of the source, those of the parse first. A render that failed without a MermaidParseException
  /// gives the parse's warnings alone.
  final List<MermaidDiagnostic> diagnostics;

  @override
  String toString() => 'StmRenderException: $message';
}

/// What a renderer builds its Mermaid from, sent once to the isolate that renders.
final class StmRendererParts {
  const StmRendererParts({
    this.icons,
    this.textMeasurer,
    this.options,
    this.modules,
    this.looks,
    this.layoutEngines,
    this.fontFamily,
  });

  final IIconProvider? icons;
  final ITextMeasurer? textMeasurer;
  final MermaidOptions? options;
  final List<IDiagramModule>? modules;
  final List<IDiagramLook>? looks;
  final List<ILayoutEngine>? layoutEngines;
  final String? fontFamily;
}

/// A Mermaid of the parts with the mockup type, and the render of one source with it.
final class StmRendering {
  StmRendering(StmRendererParts parts)
    : measurer = parts.textMeasurer ?? TextMeasurer.default_,
      output = _output(parts.fontFamily),
      mermaid = createMermaid(
        options: parts.options,
        modules: [Mockup.module, ...?parts.modules],
        textMeasurer: parts.textMeasurer,
        icons: parts.icons,
        layoutEngines: parts.layoutEngines,
        looks: parts.looks,
      );

  final Mermaid mermaid;
  final ITextMeasurer measurer;
  final SvgOutput output;

  static SvgOutput _output(String? family) {
    if (family == null) {
      return SvgOutput.attributes;
    }
    return SvgOutput.attributes.copy()..fontFamily = family;
  }

  /// Renders the source in the attribute output and measures it. It throws [StmRenderException].
  StmDrawing render(String source, {String? look}) {
    final ({MermaidDocument? document, List<MermaidDiagnostic> diagnostics}) parsed;
    try {
      parsed = stm.tryParse(source, mermaid: mermaid);
    } on Object catch (e) {
      throw StmRenderException(e.toString(), const []);
    }
    final document = parsed.document;
    if (document == null) {
      final problems = List.of(parsed.diagnostics);
      throw StmRenderException(MermaidParseException.ofIReadOnlyList(problems).message, problems);
    }
    final diagnostics = List.of(parsed.diagnostics);
    final options = RenderOptions()
      ..output = output
      ..look = look
      ..diagnostics = diagnostics;
    final RenderedSvg rendered;
    try {
      rendered = stm.renderDocument(document, options: options, mermaid: mermaid);
    } on MermaidParseException catch (e) {
      throw StmRenderException(e.message, [...parsed.diagnostics, ...e.diagnostics]);
    } on Object catch (e) {
      throw StmRenderException(e.toString(), List.of(parsed.diagnostics));
    }
    final SvgMeasure measure;
    try {
      measure = measureSvg(rendered.svg, measurer);
    } on Object catch (e) {
      throw StmRenderException('The SVG could not be measured: $e', const []);
    }
    return StmDrawing(
      source: source,
      svg: rendered.svg,
      viewBox: measure.viewBox,
      hits: HitIndex(measure.targets),
      diagnostics: diagnostics,
      isAnimated: rendered.isAnimated,
      animation: switch (rendered.animation) {
        final animated? => StmAnimation.of(animated),
        null => null,
      },
    );
  }
}
