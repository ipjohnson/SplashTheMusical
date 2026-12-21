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

  /// Whether the source has an `animation:` block that plays. StmDiagram draws its still.
  final bool isAnimated;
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

  /// Renders the source in the attribute output and measures it. It throws [StmRenderException].
  StmDrawing render(String source, {String? look}) {
    final diagnostics = <MermaidDiagnostic>[];
    final options = RenderOptions()
      ..output = output
      ..look = look
      ..diagnostics = diagnostics;
    final RenderedSvg rendered;
    try {
      rendered = stm.render(source, options: options, mermaid: mermaid);
    } on MermaidParseException catch (e) {
      throw StmRenderException(e.message, List.of(e.diagnostics));
    } on Object catch (e) {
      throw StmRenderException(e.toString(), const []);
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
    );
  }
}
