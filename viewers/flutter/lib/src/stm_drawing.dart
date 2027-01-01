import 'dart:convert';

import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical/splash_the_musical.dart' as stm show tryParse;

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
    this.parts,
    this.states = const [],
    this.state,
    this.level,
    this.levelFrame,
    this.request = const StmRenderRequest(),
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

  /// The names of a mockup's states, and empty for every other diagram.
  final List<String> states;

  /// The state drawn, or null when the drawing shows every state or the diagram has none.
  final String? state;

  /// What the drawing was asked for besides its source.
  final StmRenderRequest request;

  /// The level drawn of a diagram drawn one level at a time, such as an `openapi` spec, as the kernel's
  /// ViewerDrawing.level gives it: its trail, crumbs, rows, switch and page. Null for a diagram of another type.
  final DiagramLevel? level;

  /// The paint of the frame of a diagram drawn one level at a time, which the motion between two drawings of different
  /// heights draws at each height between. Null for a diagram of another type.
  final StmLevelFrame? levelFrame;

  /// A collapsible flowchart's subgraphs, each with whether this drawing shows it closed, and empty otherwise.
  final List<DiagramGroup> groups;

  /// The nodes, group frames and edges of a collapsible flowchart, each on a layer of its own, which the motion of a
  /// group that opens or closes moves. Null for a drawing that is not collapsible.
  final StmCollapseParts? parts;
}

/// A collapsible flowchart drawn with each node, group and edge on a layer of its own, as CollapseLayers.render gives it,
/// and each node and group measured as the viewer kernel's CollapseTransition.plan takes it.
final class StmCollapseParts {
  StmCollapseParts({required this.layered, required this.parts, required this.titles})
    : animation = StmAnimation.of(layered);

  /// The drawing with a layer for each node and group, and the edges in the layers between.
  final AnimatedSvg layered;

  /// The layered drawing's manifest, which the widget decodes its pictures from.
  final StmAnimation animation;

  /// Each node and group the drawing shows, by its id: a node or a closed group as a node, an open group as its frame
  /// with its title.
  final Map<String, CollapsePart> parts;

  /// The box of each open group's title, which a tap in its frame or on its title opens or closes it on.
  final Map<String, ViewerRect> titles;

  /// Measures the layers: a node's box, and an open group's frame and the middle of its title, or the middle of the
  /// frame's top when its title has no width.
  static StmCollapseParts of(AnimatedSvg layered, List<DiagramGroup> groups, ITextMeasurer measurer) {
    final open = {
      for (final group in groups)
        if (!group.collapsed) group.id,
    };
    final parts = <String, CollapsePart>{};
    final titles = <String, ViewerRect>{};
    for (final layer in layered.layers) {
      final box = layer.box;
      if (box == null || parts.containsKey(layer.id)) {
        continue;
      }
      final bounds = ViewerRect(box.x, box.y, box.width, box.height);
      if (!open.contains(layer.id)) {
        parts[layer.id] = CollapsePart(layer.id, false, bounds, null);
        continue;
      }
      ViewerRect? title;
      final after = layer.shape?.after;
      if (after != null) {
        for (final target in measureSvg(after, measurer).targets) {
          if (target.id == layer.id) {
            title = title == null ? target.bounds : title.union(target.bounds);
          }
        }
      }
      if (title != null && title.width > 0) {
        titles[layer.id] = title;
      }
      final point = title != null && title.width > 0
          ? ViewerPoint(title.x + title.width / 2, title.y + title.height / 2)
          : ViewerPoint(bounds.x + bounds.width / 2, bounds.y);
      parts[layer.id] = CollapsePart(layer.id, true, bounds, point);
    }
    return StmCollapseParts(layered: layered, parts: parts, titles: titles);
  }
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

/// What a drawing is asked for besides its source, as the kernel's ViewerRequest takes it, so StmDiagram draws what the
/// web viewer draws for the same settings.
final class StmRenderRequest {
  const StmRenderRequest({
    this.look,
    this.state,
    this.allStates = false,
    this.ending,
    this.collapsible = false,
    this.collapsed,
    this.focus,
    this.levelPage,
    this.levelFilter,
    this.openRows,
  });

  /// The look to draw in, such as `calm`, or `mermaid`, which draws as mermaid.js
  /// does. Without one, the renderer's default, which is `stm`.
  final String? look;

  /// The state of a mockup to draw. Null draws the first state of a mockup with states, or all of them with
  /// [allStates].
  final String? state;

  /// Whether a mockup with states draws every state side by side.
  final bool allStates;

  /// The ending of an animation with endings to play, or its first.
  final String? ending;

  /// Whether a flowchart's groups open and close. A flowchart with subgraphs is then drawn with the layout
  /// dread.levels unless its source names a layout, and with its parts measured for the motion of a group.
  final bool collapsible;

  /// The ids of the groups to draw closed when [collapsible], or null for those the source closes.
  final List<String>? collapsed;

  /// The level to draw of a diagram drawn one level at a time, as a trail such as `/plans/{id}/steps > POST`, or null
  /// for the focus of the source's config, the top level by default.
  final String? focus;

  /// The page of the level's rows to draw, from 0, or null for the first.
  final int? levelPage;

  /// The filter of the level's switch to draw, or null for the one the level shows first.
  final String? levelFilter;

  /// The ordered list of the rows open in place in a data document's outline, each as its trail. Null opens the rows of
  /// the source's config, or else those that fit, and an empty list opens none.
  final List<String>? openRows;

  StmRenderRequest copyWith({List<String>? collapsed}) => StmRenderRequest(
    look: look,
    state: state,
    allStates: allStates,
    ending: ending,
    collapsible: collapsible,
    collapsed: collapsed ?? this.collapsed,
    focus: focus,
    levelPage: levelPage,
    levelFilter: levelFilter,
    openRows: openRows,
  );

  ViewerRequest _kernel() {
    final request = ViewerRequest()
      ..look = look
      ..state = state
      ..allStates = allStates
      ..ending = ending
      ..collapsible = collapsible;
    final closed = collapsed;
    if (closed != null) {
      request.collapsedGroups = closed;
    }
    if (focus case final trail?) {
      request.focus = trail;
    }
    if (levelPage case final page?) {
      request.levelPage = page;
    }
    if (levelFilter case final filter?) {
      request.levelFilter = filter;
    }
    if (openRows case final open?) {
      request.openRows = open;
    }
    return request;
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
  /// Renders the source in the attribute output and measures it. A [collapsible] flowchart with subgraphs is drawn as
  /// CollapseLayers.collapsible says, with the groups [collapsed] names closed, or those the source closes when it is
  /// null, and with its parts on layers of their own. It throws [StmRenderException].
  StmDrawing render(String source, {StmRenderRequest request = const StmRenderRequest()}) {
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
      ..diagnostics = diagnostics;
    final ViewerDrawing drawing;
    StmCollapseParts? parts;
    try {
      drawing = ViewerRender.draw(mermaid, source, document, request._kernel(), options);
      if (drawing.groups.isNotEmpty) {
        final layered = CollapseLayers.render(mermaid, source, drawing.options);
        if (layered != null) {
          parts = StmCollapseParts.of(layered, List.of(drawing.groups), measurer);
        }
      }
    } on MermaidParseException catch (e) {
      throw StmRenderException(e.message, [...parsed.diagnostics, ...e.diagnostics]);
    } on Object catch (e) {
      throw StmRenderException(e.toString(), List.of(parsed.diagnostics));
    }
    final rendered = drawing.rendered;
    final svg = rendered.svg;
    final SvgMeasure measure;
    try {
      measure = measureSvg(svg, measurer);
    } on Object catch (e) {
      throw StmRenderException('The SVG could not be measured: $e', const []);
    }
    return StmDrawing(
      source: source,
      svg: svg,
      viewBox: measure.viewBox,
      hits: HitIndex(measure.targets),
      diagnostics: diagnostics,
      isAnimated: rendered.isAnimated,
      animation: switch (rendered.animation) {
        final animated? => StmAnimation.of(animated),
        null => null,
      },
      groups: List.of(drawing.groups),
      parts: parts,
      states: List.of(drawing.states),
      state: drawing.state,
      level: drawing.level,
      levelFrame: drawing.level == null ? null : measure.levelFrame,
      request: request,
    );
  }
}
