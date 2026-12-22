// The messages between the page's StmRenderer and the Worker that serveRenders runs in. Each is a plain object, so it
// crosses postMessage's structured clone.

/** A problem of a source, as MermaidDiagnostic gives it. Line and column are 1-based, and 0 when unknown. */
export interface StmDiagnostic {
	severity: 'error' | 'warning' | 'info';
	message: string;
	line: number;
	column: number;
	/** The UTF-16 code units of the source the problem is about, from line and column on, and 0 when unknown. */
	length: number;
	code: string | null;
}

/** What a render draws besides the source. Each member left out is the renderer's default. */
export interface StmRenderOptions {
	/** The state of a mockup to draw. Left out, a mockup with states draws its first, or all of them with allStates. */
	state?: string;
	/** Draws every state of a mockup side by side, each with its name under it. */
	allStates?: boolean;
	/** The ending of an animation with endings to play. Left out, its first. */
	ending?: string;
	/** The look to draw in, by its name, such as midnight. Left out, the renderer's default look. */
	look?: string;
	/**
	 * Draws a flowchart for collapse and expand: with the layout dread.levels unless its source names a layout, and with
	 * the reply's groups filled.
	 */
	collapsible?: boolean;
	/** The ids of the subgraphs a flowchart draws collapsed, in place of what its source says. */
	collapsedGroups?: string[];
}

/** What the page asks the Worker to draw. */
export interface RenderRequest {
	kind?: 'render';
	id: number;
	source: string;
	options?: StmRenderOptions;
}

/** An Iconify JSON icon set as its text, under its own prefix or under the one given. */
export interface StmIconSetText {
	json: string;
	prefix: string | null;
}

/** Iconify JSON icon sets for the Worker's icons. */
export interface IconsRequest {
	kind: 'icons';
	id: number;
	/** Whether a loader gave the sets. A set the host added is looked up before one a loader gave. */
	loaded: boolean;
	sets: StmIconSetText[];
}

export type WorkerRequest = RenderRequest | IconsRequest;

/** A subgraph of a flowchart, as DiagramGroup gives it. */
export interface StmGroup {
	id: string;
	title: string;
	/** The id of the subgraph that holds it, or null at the top. */
	parent: string | null;
	/** 1 at the top. */
	depth: number;
	/** The nodes it holds, those of the subgraphs inside it included. */
	nodes: number;
	/** Whether this drawing shows it collapsed. */
	collapsed: boolean;
}

/** An icon a drawing named that the Worker's icons lack, split as IconRegistry splits a name. */
export interface StmMissingIcon {
	prefix: string;
	name: string;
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
	/** The state the SVG draws, or null when it draws every state or the diagram has none. */
	state: string | null;
	/** A flowchart's subgraphs when the request was collapsible, and empty otherwise. */
	groups: StmGroup[];
	/** The icons the drawing named that the Worker's icons lack. */
	missingIcons: StmMissingIcon[];
}

/** A source the Worker could not draw, with the problems the parser or the renderer gave. */
export interface RenderFailed {
	id: number;
	ok: false;
	message: string;
	diagnostics: StmDiagnostic[];
}

export type RenderReply = RenderDone | RenderFailed;

/** The Worker's answer to an IconsRequest, with the problem of a set it could not read. */
export interface IconsReply {
	kind: 'icons';
	id: number;
	ok: boolean;
	message: string;
}

export type WorkerReply = RenderReply | IconsReply;
