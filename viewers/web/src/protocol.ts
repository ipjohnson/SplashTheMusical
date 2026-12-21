// The messages between the page's StmRenderer and the Worker that serveRenders runs in. Each is a plain object, so it
// crosses postMessage's structured clone.

/** A problem of a source, as MermaidDiagnostic gives it. Line and column are 1-based, and 0 when unknown. */
export interface StmDiagnostic {
	severity: 'error' | 'warning' | 'info';
	message: string;
	line: number;
	column: number;
	code: string | null;
}

/** What the page asks the Worker to draw. */
export interface RenderRequest {
	id: number;
	source: string;
}

/** A drawing the Worker made: the stylesheet output's SVG, and the warnings of its source. */
export interface RenderDone {
	id: number;
	ok: true;
	svg: string;
	diagnostics: StmDiagnostic[];
	/** Whether the diagram has an animation, which the SVG shows paused at its final state. */
	animated: boolean;
	/** The names of a mockup's states, and empty for every other diagram. */
	states: string[];
}

/** A source the Worker could not draw, with the problems the parser or the renderer gave. */
export interface RenderFailed {
	id: number;
	ok: false;
	message: string;
	diagnostics: StmDiagnostic[];
}

export type RenderReply = RenderDone | RenderFailed;
