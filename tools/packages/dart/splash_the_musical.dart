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
		HitIndex,
		HitTarget,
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

/// The SVG of a diagram. A source that does not parse throws MermaidParseException.
String renderSvg(String source, {RenderOptions? options, Mermaid? mermaid}) {
	final text = chars(source);
	return (mermaid ?? Mermaid.default_).renderSvgCharSpanRenderOptionsCancellationToken(text, 0, text.length, options, CancellationToken.none);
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
