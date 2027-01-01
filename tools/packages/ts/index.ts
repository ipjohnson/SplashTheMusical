// The root of the npm package splash-the-musical, written by hand. tools/packages/transpiled.sh copies it to src/index.ts
// beside the units InauguralSwim writes, and writes src/public.ts, which exports the public types of
// docs/api/SplashTheMusical.txt from the unit core. It exports the public types of the unit viewer, the viewer kernel
// of src/SplashTheMusical.Viewer, itself.
//
// The generated Mermaid takes a source as a Uint16Array with an offset and a length, names each overload by its
// parameters and takes no default argument. These functions take a string and leave out what has a default.
import {
	AnimatedSvg,
	AnimationFrame,
	LookPaint,
	Mermaid,
	MermaidDocument,
	MermaidDiagnostic,
	MermaidIcon,
	MermaidOptions,
	MermaidStyles,
	MermaidValue,
	ParseOptions,
	RenderOptions,
	RenderedSvg,
	TextMetrics,
	WriteOptions,
	type IDiagramLook,
	type IDiagramModule,
	type IIconProvider,
	type ILayoutEngine,
	type IMermaidStyleCache,
	type ITextMeasurer,
	type IThemeProvider,
	type MermaidBufferPool,
} from './core.ts';
import { type IElkLayoutEngine } from './layout.ts';
import { CancellationToken } from './runtime/cancellation_token.ts';
import { chars } from './runtime/string_chars.ts';
import { TimeSpan } from './runtime/time_span.ts';

export * from './public.ts';
export { CancellationToken, TimeSpan };
export {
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
	ViewerSize,
} from './viewer.ts';

/** What createMermaid takes. Each part left out is the one Mermaid.default_ has. */
export interface MermaidParts {
	options?: MermaidOptions;
	/** Diagram types beside the core's, such as Mockup.module. */
	modules?: IDiagramModule[];
	textMeasurer?: ITextMeasurer;
	icons?: IIconProvider;
	layoutEngines?: ILayoutEngine[];
	themes?: IThemeProvider;
	styleCache?: IMermaidStyleCache;
	bufferPool?: MermaidBufferPool;
	looks?: IDiagramLook[];
	elkEngine?: IElkLayoutEngine;
}

/** A Mermaid of the parts given, for the functions below that take one. */
export function createMermaid(parts: MermaidParts = {}): Mermaid {
	return new Mermaid(
		parts.options ?? null,
		parts.modules ?? null,
		parts.textMeasurer ?? null,
		parts.icons ?? null,
		parts.layoutEngines ?? null,
		parts.themes ?? null,
		parts.styleCache ?? null,
		parts.bufferPool ?? null,
		parts.looks ?? null,
		parts.elkEngine ?? null,
	);
}

/**
 * The MermaidValue of a value JSON.parse gives, such as a site config for MermaidOptions.siteConfig. It throws a
 * TypeError on a value JSON has no form of, such as a function or undefined.
 */
export function mermaidValue(value: unknown): MermaidValue {
	if (value === null) {
		return MermaidValue.null_;
	}
	switch (typeof value) {
		case 'boolean':
			return MermaidValue.fromBoolean(value);
		case 'number':
			return MermaidValue.fromNumber(value);
		case 'string':
			return MermaidValue.fromString(value);
		case 'object': {
			if (Array.isArray(value)) {
				return MermaidValue.fromItems(value.map(mermaidValue));
			}
			const entries = new Map<string, MermaidValue>();
			for (const [key, item] of Object.entries(value)) {
				entries.set(key, mermaidValue(item));
			}
			return MermaidValue.fromEntries(entries);
		}
		default:
			throw new TypeError(`JSON has no ${typeof value}.`);
	}
}

/** The SVG of a diagram. A source that does not parse throws MermaidParseException. */
export function renderSvg(source: string, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): string {
	const text = chars(source);
	return mermaid.renderSvgCharSpanRenderOptionsCancellationToken(text, 0, text.length, options ?? null, CancellationToken.none);
}

/** The SVG of a parsed document. */
export function renderDocumentSvg(document: MermaidDocument, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): string {
	return mermaid.renderSvgMermaidDocumentRenderOptionsCancellationToken(document, options ?? null, CancellationToken.none);
}

/** The SVG of a diagram with what it rendered besides, such as its states and its animation. */
export function render(source: string, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): RenderedSvg {
	const text = chars(source);
	return mermaid.renderCharSpanRenderOptionsCancellationToken(text, 0, text.length, options ?? null, CancellationToken.none);
}

/** The SVG of a parsed document with what it rendered besides. */
export function renderDocument(document: MermaidDocument, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): RenderedSvg {
	return mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document, options ?? null, CancellationToken.none);
}

/** The document of a diagram. A source that does not parse throws MermaidParseException. */
export function parse(source: string, options?: ParseOptions, mermaid: Mermaid = Mermaid.default_): MermaidDocument {
	const text = chars(source);
	return mermaid.parseCharSpanParseOptionsCancellationToken(text, 0, text.length, options ?? null, CancellationToken.none);
}

/** The document of a diagram, or null, with the problems of its source. */
export function tryParse(
	source: string,
	options?: ParseOptions,
	mermaid: Mermaid = Mermaid.default_,
): { document: MermaidDocument | null; diagnostics: MermaidDiagnostic[] } {
	const text = chars(source);
	const document: (MermaidDocument | null)[] = [null];
	const diagnostics: (MermaidDiagnostic[] | null)[] = [null];
	mermaid.tryParse(text, 0, text.length, document, diagnostics, options ?? null, CancellationToken.none);
	return { document: document[0] ?? null, diagnostics: diagnostics[0] ?? [] };
}

/** The Mermaid source of a document. */
export function write(document: MermaidDocument, options?: WriteOptions, mermaid: Mermaid = Mermaid.default_): string {
	return mermaid.write(document, options ?? null);
}

/** The source with the preset, steps and highlights of its animation block replaced by the tracks and marks they expand to. */
export function expandAnimation(source: string, options?: ParseOptions, mermaid: Mermaid = Mermaid.default_): string {
	const text = chars(source);
	return mermaid.expandAnimation(text, 0, text.length, options ?? null, CancellationToken.none);
}

/** The styles a render of the document resolves, for RenderOptions.styles. */
export function resolveStyles(document: MermaidDocument, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): MermaidStyles {
	return mermaid.resolveStylesMermaidDocumentRenderOptions(document, options ?? null);
}

/** The styles a render of a diagram type resolves, for RenderOptions.styles, such as those of "flowchart-v2". */
export function resolveTypeStyles(diagramType: string, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): MermaidStyles {
	return mermaid.resolveStylesStringRenderOptions(diagramType, options ?? null);
}

/** A span of time of a number of seconds, such as ResourceLimits.renderDeadline, as TimeSpan.FromSeconds makes it. */
export function timeSpanFromSeconds(seconds: number): TimeSpan {
	return TimeSpan.fromSecondsDouble(seconds);
}

/** The state of each layer of an animation at a time of its cycle, in seconds, as AnimatedSvg.stateAt gives it. */
export function animationStateAt(animated: AnimatedSvg, seconds: number): AnimationFrame {
	return animated.stateAt(TimeSpan.fromTicks(BigInt(Math.round(seconds * 10000000))));
}

/** The still attribute SVG of an animation at a time of its cycle, in seconds, as AnimatedSvg.frameAt gives it. */
export function animationFrameAt(animated: AnimatedSvg, seconds: number): string {
	return animated.frameAt(TimeSpan.fromTicks(BigInt(Math.round(seconds * 10000000))));
}

/** A fill and an outline colour. */
export function lookPaint(fill: string, stroke: string): LookPaint {
	return new LookPaint().ofStringString(fill, stroke);
}

/** The size of a line of text, in pixels: the sum of its advances, and its ascent and descent from the baseline. */
export function textMetrics(width: number, ascent: number, descent: number): TextMetrics {
	return new TextMetrics().ofDoubleDoubleDouble(width, ascent, descent);
}

/** What mermaidIcon takes beside the body. Each part left out is the one a C# MermaidIcon has. */
export interface MermaidIconOptions {
	/** Default 16. */
	width?: number;
	/** Default 16. */
	height?: number;
	/** Default 0. */
	left?: number;
	/** Default 0. */
	top?: number;
	/** Quarter turns clockwise, 0 to 3. Default 0. */
	rotate?: number;
	/** Default false. */
	horizontalFlip?: boolean;
	/** Default false. */
	verticalFlip?: boolean;
}

/** An icon of an Iconify icon's fields. The body is the SVG content of the icon without the svg element, and is sanitized. */
export function mermaidIcon(body: string, options: MermaidIconOptions = {}): MermaidIcon {
	return new MermaidIcon().ofStringDoubleDoubleDoubleDoubleIntBoolBool(
		body,
		options.width ?? 16,
		options.height ?? 16,
		options.left ?? 0,
		options.top ?? 0,
		options.rotate ?? 0,
		options.horizontalFlip ?? false,
		options.verticalFlip ?? false,
	);
}
