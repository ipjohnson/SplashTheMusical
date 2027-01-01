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
	/**
	 * The look to draw in, by its name, such as midnight, stm or mermaid, which draws as mermaid.js does. Left out, the
	 * renderer's default look, which is stm unless its options name another.
	 */
	look?: string;
	/**
	 * Draws a flowchart for collapse and expand: with the layout dread.levels unless its source names a layout, and with
	 * the reply's groups filled.
	 */
	collapsible?: boolean;
	/** The ids of the subgraphs a flowchart draws collapsed, in place of what its source says. */
	collapsedGroups?: string[];
	/**
	 * The level to draw of a diagram drawn one level at a time, such as an openapi spec, by its trail with > between
	 * crumbs. Left out, the focus the source's config names, else the top level.
	 */
	focus?: string;
	/** The page of the level's rows to draw, from 0. */
	levelPage?: number;
	/** The filter of the level's switch to draw, by its name. Left out, the filter the level shows first. */
	levelFilter?: string;
	/**
	 * The ordered list of the rows open in place in a data document's outline, each by its trail. Left out, the list the
	 * source's config gives, else the rows that fit. An empty list opens none.
	 */
	openRows?: string[];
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

/** One breadcrumb of a level, as DiagramCrumb gives it. */
export interface StmLevelCrumb {
	text: string;
	/** The trail of the crumb's level. */
	focus: string;
	/** The page of the crumb's level that holds the row the trail went down through. */
	page: number;
}

/** One row of a level, as DiagramLevelRow gives it. */
export interface StmLevelRow {
	name: string;
	/** The trail of the level the row opens, or null for a row that opens none. */
	focus: string | null;
}

/**
 * What a click on a row of an outline does, as DiagramOutlineMark gives it: nothing, opens the row in place, closes it,
 * makes its level the top, goes up to the level it refers to, or makes the branch that a … row cuts the top.
 */
export type StmOutlineMark = 'none' | 'open' | 'close' | 'top' | 'up' | 'more';

/** A box in the units of the drawing's viewBox, as DiagramBox gives it. */
export interface StmBox {
	x: number;
	y: number;
	width: number;
	height: number;
}

/** One row of an outline, as DiagramOutlineRow gives it. */
export interface StmOutlineRow {
	name: string;
	/** The row's trail from the root. A … row has the trail of the branch it cuts. */
	trail: string;
	/** The number of rows open in place above it. */
	indent: number;
	mark: StmOutlineMark;
	/** The id of its part in the SVG. */
	id: string;
	box: StmBox;
	/** The trail of the level a click makes the top, or null for a mark that leaves the top as it is. */
	focus: string | null;
}

/** What a level drawn as an outline shows, as DiagramOutline gives it. */
export interface StmOutline {
	/** The rows shown, at the indexes of the level's rows. */
	rows: StmOutlineRow[];
	/** The list of open rows the drawing was made with, which the openRows option takes. */
	openRows: string[];
	head: StmBox;
	/** The height of the drawing, at most the level's. */
	height: number;
}

/** One filter of a level's switch, as DiagramLevelFilter gives it. */
export interface StmLevelFilter {
	name: string;
	/** The indexes in the level's rows of the rows the filter shows. */
	rows: number[];
}

/**
 * The level drawn of a diagram drawn one level at a time, as DiagramLevel gives it. A crumb, a row, a segment of the
 * switch and a pager arrow have the ids svgId-crumb-{depth}, svgId-row-{index}, svgId-filter-{index},
 * svgId-page-previous and svgId-page-next.
 */
export interface StmLevel {
	svgId: string;
	/** The trail of the level, which the focus option takes. Empty at the top level. */
	focus: string;
	crumbs: StmLevelCrumb[];
	/** Every row of the level, whichever filter and page show it. For an outline, the rows it shows. */
	rows: StmLevelRow[];
	filters: StmLevelFilter[];
	/** The index in filters of the filter drawn, or -1 for a level with no switch. */
	filter: number;
	/** The page drawn, from 0. */
	page: number;
	pages: number;
	rowsPerPage: number;
	/** The frame's size and the height of its bar of breadcrumbs, the same for every level. An outline's drawing may be lower. */
	width: number;
	height: number;
	barHeight: number;
	/** The rows, marks and boxes of a data document's outline, and null for a level drawn alone. */
	outline: StmOutline | null;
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
	/** The level drawn of a diagram drawn one level at a time, and null for every other diagram. */
	level: StmLevel | null;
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
