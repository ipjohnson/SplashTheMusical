// The Worker's side of <stm-diagram>, the subpath splash-the-musical-viewer/worker. The package's own worker.ts calls
// serveRenders with a Mermaid of the core's types and the mockup type. A host that gives the diagrams icons writes its
// own worker module that calls serveRenders with a Mermaid from createMermaid with its IIconProvider, and gives the
// element a StmRenderer of that Worker.
import {
	AnimationOptions,
	MermaidParseException,
	RenderOptions,
	renderDocument,
	tryParse,
	type Mermaid,
	type MermaidDiagnostic,
} from 'splash-the-musical';
import type { RenderReply, RenderRequest, StmDiagnostic } from './protocol.ts';

export type { RenderDone, RenderFailed, RenderReply, RenderRequest, StmDiagnostic } from './protocol.ts';

/**
 * The options <stm-diagram> draws with: the stylesheet output, with an animation paused at its final state, so an
 * animated diagram shows its still.
 */
export function viewerRenderOptions(): RenderOptions {
	const animation = new AnimationOptions();
	animation.autoplay = false;
	const options = new RenderOptions();
	options.animation = animation;
	return options;
}

/** Parses and renders one source with the Mermaid given, as the Worker does for each request. */
export function renderForViewer(request: RenderRequest, mermaid: Mermaid): RenderReply {
	const { id, source } = request;
	let diagnostics: StmDiagnostic[] = [];
	try {
		const parsed = tryParse(source, undefined, mermaid);
		diagnostics = parsed.diagnostics.map(diagnostic);
		if (parsed.document === null) {
			return { id, ok: false, message: firstError(diagnostics) ?? 'The source could not be parsed.', diagnostics };
		}

		const rendered = renderDocument(parsed.document, viewerRenderOptions(), mermaid);
		return { id, ok: true, svg: rendered.svg, diagnostics, animated: rendered.isAnimated, states: [...rendered.states] };
	} catch (error) {
		if (error instanceof MermaidParseException) {
			const problems = [...diagnostics, ...error.diagnostics.map(diagnostic)];
			return { id, ok: false, message: error.message, diagnostics: problems };
		}

		return { id, ok: false, message: error instanceof Error ? error.message : String(error), diagnostics };
	}
}

/** The scope of a dedicated Worker, which the DOM's types do not name. */
interface WorkerScope {
	onmessage: ((event: MessageEvent<RenderRequest>) => void) | null;
	postMessage(message: RenderReply): void;
}

/**
 * Answers each RenderRequest the Worker receives with a RenderReply, drawn with the Mermaid given. Call it once, at the
 * top of a worker module.
 */
export function serveRenders(mermaid: Mermaid): void {
	const scope = globalThis as unknown as WorkerScope;
	scope.onmessage = (event) => scope.postMessage(renderForViewer(event.data, mermaid));
}

function diagnostic(d: MermaidDiagnostic): StmDiagnostic {
	const severity = d.severity === 0 ? 'error' : d.severity === 1 ? 'warning' : 'info';
	return { severity, message: d.message, line: d.line, column: d.column, code: d.code };
}

function firstError(diagnostics: StmDiagnostic[]): string | null {
	for (const d of diagnostics) {
		if (d.severity === 'error') {
			return d.message;
		}
	}

	return null;
}
