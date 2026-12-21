// The root of the npm package splash-the-musical, written by hand. tools/packages/transpiled.sh copies it to src/index.ts
// beside the units InauguralSwim writes, and writes src/public.ts, which exports the public types of
// docs/api/SplashTheMusical.txt from the unit core.
//
// The generated Mermaid takes a source as a Uint16Array with an offset and a length, names each overload by its
// parameters and takes no default argument. These functions take a string and leave out what has a default.
import { Mermaid, MermaidDocument, MermaidDiagnostic, ParseOptions, RenderOptions, RenderedSvg, WriteOptions } from './core.ts';
import { CancellationToken } from './runtime/cancellation_token.ts';
import { chars } from './runtime/string_chars.ts';

export * from './public.ts';

/** The SVG of a diagram. A source that does not parse throws MermaidParseException. */
export function renderSvg(source: string, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): string {
	const text = chars(source);
	return mermaid.renderSvgCharSpanRenderOptionsCancellationToken(text, 0, text.length, options ?? null, CancellationToken.none);
}

/** The SVG of a diagram with what it rendered besides, such as its states and its animation. */
export function render(source: string, options?: RenderOptions, mermaid: Mermaid = Mermaid.default_): RenderedSvg {
	const text = chars(source);
	return mermaid.renderCharSpanRenderOptionsCancellationToken(text, 0, text.length, options ?? null, CancellationToken.none);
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
