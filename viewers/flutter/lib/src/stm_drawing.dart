import 'dart:convert';

import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical/splash_the_musical.dart' as stm show render;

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
    this.groups = const [],
    this.collapsed,
    this.transition,
  });

  /// The Mermaid or mockup source.
  final String source;

  /// The SVG in the attribute output, SvgOutput.attributes, which flutter_svg draws.
  final String svg;

  /// The SVG's viewBox, the box of the diagram the camera fits.
  final ViewerRect viewBox;

  /// The ids and bounds of the drawing's elements, by their `data-id` or else their `id`.
  final HitIndex hits;

  /// What the render reported besides the drawing, such as a warning.
  final List<MermaidDiagnostic> diagnostics;

  /// Whether the source has an `animation:` block that plays.
  final bool isAnimated;

  /// The animation StmDiagram plays, or null for a still drawing.
  final StmAnimation? animation;

  /// The diagram's groups that open and close, a flowchart's subgraphs, as Mermaid.groups gives them for this render.
  final List<DiagramGroup> groups;

  /// The closed groups the render was asked for, or null for those the source and its config close.
  final List<String>? collapsed;

  /// The motion from the drawing before a group opened or closed to this one, or null.
  final StmTransition? transition;
}

/// The motion of a group that opens or closes, as GroupTransition gives it: an animation that ends with the drawing
/// after, played over the drawing before as it fades out.
final class StmTransition {
  const StmTransition({required this.motion, required this.shiftX, required this.shiftY, required this.fadeOut});

  /// The animation from where each node was to where it is, which ends with the drawing.
  final StmAnimation motion;

  /// How far the clicked group's title moved in the diagram's units, which the camera follows.
  final double shiftX;
  final double shiftY;

  /// The seconds over which the drawing before fades out.
  final double fadeOut;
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

  /// The problems MermaidParseException gave, empty when the render failed another way.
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

  RenderOptions _options(String? look, List<String>? collapsed, List<MermaidDiagnostic>? diagnostics) => RenderOptions()
    ..output = output
    ..look = look
    ..collapsedGroups = collapsed
    ..diagnostics = diagnostics;

  /// Renders the source in the attribute output with the groups closed, or those the source closes, and measures it.
  /// It throws [StmRenderException].
  StmDrawing render(String source, {String? look, List<String>? collapsed}) {
    final diagnostics = <MermaidDiagnostic>[];
    final options = _options(look, collapsed, diagnostics);
    final RenderedSvg rendered;
    try {
      rendered = stm.render(source, options: options, mermaid: mermaid);
    } on MermaidParseException catch (e) {
      throw StmRenderException(e.message, List.of(e.diagnostics));
    } on Object catch (e) {
      throw StmRenderException(e.toString(), const []);
    }
    return _drawing(source, rendered, options, diagnostics, collapsed, null);
  }

  /// Renders the source with the groups [to] closes, with the motion from the drawing with the groups [from] closes.
  /// [anchor] is the group that was clicked, whose title stays in place. It throws [StmRenderException].
  StmDrawing transition(
    String source, {
    String? look,
    required List<String> from,
    required List<String> to,
    String? anchor,
  }) {
    final diagnostics = <MermaidDiagnostic>[];
    final options = _options(look, to, diagnostics);
    final GroupTransition result;
    try {
      result = GroupTransitions.render(mermaid, source, options, from, to, anchor, GroupTransitions.DefaultDuration);
    } on MermaidParseException catch (e) {
      throw StmRenderException(e.message, List.of(e.diagnostics));
    } on Object catch (e) {
      throw StmRenderException(e.toString(), const []);
    }
    final motion = result.motion;
    return _drawing(
      source,
      result.still,
      options,
      diagnostics,
      to,
      motion == null
          ? null
          : StmTransition(
              motion: StmAnimation.of(motion),
              shiftX: result.shiftX,
              shiftY: result.shiftY,
              fadeOut: result.fadeOut,
            ),
    );
  }

  StmDrawing _drawing(
    String source,
    RenderedSvg rendered,
    RenderOptions options,
    List<MermaidDiagnostic> diagnostics,
    List<String>? collapsed,
    StmTransition? transition,
  ) {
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
      groups: List.of(mermaid.groups(source, options)),
      collapsed: collapsed,
      transition: transition,
    );
  }
}
