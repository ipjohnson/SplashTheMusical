// The library package:splash_the_musical/splash_the_musical.dart, written by hand. tools/packages/transpiled.sh copies it
// to lib/ beside the units InauguralSwim writes, and writes lib/src/public.dart, which exports the public types of
// docs/api/SplashTheMusical.txt from the unit core. It exports the public types of the unit viewer, the viewer kernel
// of src/SplashTheMusical.Viewer, itself.
//
// The generated Mermaid takes a source as a Uint16List with an offset and a length, names each overload by its
// parameters and takes no default argument. These functions take a String and leave out what has a default.
library;

import 'core.dart';
import 'layout.dart' show IElkLayoutEngine;
import 'src/runtime/cancellation_token.dart';
import 'src/runtime/string_chars.dart';
import 'src/runtime/time_span.dart';

export 'src/public.dart';
export 'src/runtime/cancellation_token.dart' show CancellationToken;
export 'src/runtime/time_span.dart' show TimeSpan;
export 'viewer.dart'
	show
		Camera,
		CameraEasing,
		CameraLimits,
		CameraTransition,
		CollapseGroup,
		CollapseMotion,
		CollapseMotionKind,
		CollapsePart,
		CollapsePlan,
		CollapseState,
		CollapseTransition,
		DrillBand,
		DrillMove,
		DrillMoveKind,
		DrillPlan,
		DrillSlide,
		DrillState,
		DrillStop,
		DrillTransition,
		HitIndex,
		HitTarget,
		OutlineBand,
		OutlineBandKind,
		OutlinePlan,
		OutlineTransition,
		PlayerEnding,
		PlayerStep,
		PlayerTimeline,
		PlayerTiming,
		SourceClassifier,
		SourceKind,
		SourceSpan,
		ViewerDrawing,
		ViewerPoint,
		ViewerRect,
		ViewerRender,
		ViewerRequest,
		ViewerSize;

/// A Mermaid of the parts given, for the functions below that take one. Each part left out is the one
/// Mermaid.default_ has. modules are diagram types beside the core's, such as Mockup.module.
Mermaid createMermaid({
	MermaidOptions? options,
	List<IDiagramModule>? modules,
	ITextMeasurer? textMeasurer,
	IIconProvider? icons,
	List<ILayoutEngine>? layoutEngines,
	IThemeProvider? themes,
	IMermaidStyleCache? styleCache,
	MermaidBufferPool? bufferPool,
	List<IDiagramLook>? looks,
	IElkLayoutEngine? elkEngine,
}) {
	return Mermaid(options, modules, textMeasurer, icons, layoutEngines, themes, styleCache, bufferPool, looks, elkEngine);
}

/// The MermaidValue of a value jsonDecode gives, such as a site config for MermaidOptions.siteConfig: null, a bool, a
/// num, a String, or a List or a Map with String keys of those. It throws an ArgumentError on any other value.
MermaidValue mermaidValue(Object? value) {
	if (value == null) {
		return MermaidValue.null_;
	}
	if (value is bool) {
		return MermaidValue.fromBoolean(value);
	}
	if (value is num) {
		return MermaidValue.fromNumber(value.toDouble());
	}
	if (value is String) {
		return MermaidValue.fromString(value);
	}
	if (value is List) {
		return MermaidValue.fromItems([for (final item in value) mermaidValue(item)]);
	}
	if (value is Map) {
		final entries = <String, MermaidValue>{};
		value.forEach((key, item) {
			if (key is! String) {
				throw ArgumentError.value(key, 'value', 'A key of a MermaidValue is a String');
			}
			entries[key] = mermaidValue(item);
		});
		return MermaidValue.fromEntries(entries);
	}
	throw ArgumentError.value(value, 'value', 'JSON has no ${value.runtimeType}');
}

/// The SVG of a diagram. A source that does not parse throws MermaidParseException.
String renderSvg(String source, {RenderOptions? options, Mermaid? mermaid}) {
	final text = chars(source);
	return (mermaid ?? Mermaid.default_).renderSvgCharSpanRenderOptionsCancellationToken(text, 0, text.length, options, CancellationToken.none);
}

/// The SVG of a parsed document.
String renderDocumentSvg(MermaidDocument document, {RenderOptions? options, Mermaid? mermaid}) {
	return (mermaid ?? Mermaid.default_).renderSvgMermaidDocumentRenderOptionsCancellationToken(document, options, CancellationToken.none);
}

/// The SVG of a diagram with what it rendered besides, such as its states and its animation.
RenderedSvg render(String source, {RenderOptions? options, Mermaid? mermaid}) {
	final text = chars(source);
	return (mermaid ?? Mermaid.default_).renderCharSpanRenderOptionsCancellationToken(text, 0, text.length, options, CancellationToken.none);
}

/// The SVG of a parsed document with what it rendered besides.
RenderedSvg renderDocument(MermaidDocument document, {RenderOptions? options, Mermaid? mermaid}) {
	return (mermaid ?? Mermaid.default_).renderMermaidDocumentRenderOptionsCancellationToken(document, options, CancellationToken.none);
}

/// The document of a diagram. A source that does not parse throws MermaidParseException.
MermaidDocument parse(String source, {ParseOptions? options, Mermaid? mermaid}) {
	final text = chars(source);
	return (mermaid ?? Mermaid.default_).parseCharSpanParseOptionsCancellationToken(text, 0, text.length, options, CancellationToken.none);
}

/// The document of a diagram, or null, with the problems of its source.
({MermaidDocument? document, List<MermaidDiagnostic> diagnostics}) tryParse(String source, {ParseOptions? options, Mermaid? mermaid}) {
	final text = chars(source);
	final document = <MermaidDocument?>[null];
	final diagnostics = <List<MermaidDiagnostic>?>[null];
	(mermaid ?? Mermaid.default_).tryParse(text, 0, text.length, document, diagnostics, options, CancellationToken.none);
	return (document: document[0], diagnostics: diagnostics[0] ?? <MermaidDiagnostic>[]);
}

/// The Mermaid source of a document.
String write(MermaidDocument document, {WriteOptions? options, Mermaid? mermaid}) {
	return (mermaid ?? Mermaid.default_).write(document, options);
}

/// The source with the preset, steps and highlights of its animation block replaced by the tracks and marks they
/// expand to.
String expandAnimation(String source, {ParseOptions? options, Mermaid? mermaid}) {
	final text = chars(source);
	return (mermaid ?? Mermaid.default_).expandAnimation(text, 0, text.length, options, CancellationToken.none);
}

/// The state of each layer of an animation at a time of its cycle, in seconds, as AnimatedSvg.stateAt gives it.
AnimationFrame animationStateAt(AnimatedSvg animated, double seconds) {
	return animated.stateAt(TimeSpan.fromTicks((seconds * 10000000).round()));
}

/// The still attribute SVG of an animation at a time of its cycle, in seconds, as AnimatedSvg.frameAt gives it.
String animationFrameAt(AnimatedSvg animated, double seconds) {
	return animated.frameAt(TimeSpan.fromTicks((seconds * 10000000).round()));
}

/// The styles a render of the document resolves, for RenderOptions.styles.
MermaidStyles resolveStyles(MermaidDocument document, {RenderOptions? options, Mermaid? mermaid}) {
	return (mermaid ?? Mermaid.default_).resolveStylesMermaidDocumentRenderOptions(document, options);
}

/// The styles a render of a diagram type resolves, for RenderOptions.styles, such as those of 'flowchart-v2'.
MermaidStyles resolveTypeStyles(String diagramType, {RenderOptions? options, Mermaid? mermaid}) {
	return (mermaid ?? Mermaid.default_).resolveStylesStringRenderOptions(diagramType, options);
}

/// A span of time of a number of seconds, such as ResourceLimits.renderDeadline, as TimeSpan.FromSeconds makes it.
TimeSpan timeSpanFromSeconds(double seconds) {
	return TimeSpan.fromSecondsDouble(seconds);
}

/// A fill and an outline colour.
LookPaint lookPaint(String fill, String stroke) {
	return LookPaint.ofStringString(fill, stroke);
}

/// The size of a line of text, in pixels: the sum of its advances, and its ascent and descent from the baseline.
TextMetrics textMetrics(double width, double ascent, double descent) {
	return TextMetrics.ofDoubleDoubleDouble(width, ascent, descent);
}

/// An icon of an Iconify icon's fields. The body is the SVG content of the icon without the svg element, and is
/// sanitized. rotate is quarter turns clockwise, 0 to 3. Each argument left out is the one a C# MermaidIcon has.
MermaidIcon mermaidIcon(
	String body, {
	double width = 16,
	double height = 16,
	double left = 0,
	double top = 0,
	int rotate = 0,
	bool horizontalFlip = false,
	bool verticalFlip = false,
}) {
	return MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool(body, width, height, left, top, rotate, horizontalFlip, verticalFlip);
}
