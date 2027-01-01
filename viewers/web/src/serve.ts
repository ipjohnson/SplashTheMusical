// The Worker's side of <stm-diagram>, the subpath splash-the-musical-viewer/worker. The package's own worker.ts calls
// serveRenders with the mockup type. A host that wants its own IIconProvider, layout engines or diagram types writes a
// worker module that calls serveRenders with those parts, and gives the element a StmRenderer of that Worker.
import {
	AnimationOptions,
	DiagramLevel,
	DiagramOutlineMark,
	IconPack,
	IconRegistry,
	Mermaid,
	MermaidParseException,
	RenderOptions,
	createMermaid,
	tryParse,
	type DiagramBox,
	type DiagramOutline,
	type IIconProvider,
	type MermaidDiagnostic,
	type MermaidIcon,
	type MermaidParts,
} from 'splash-the-musical';
import { ViewerRender, ViewerRequest } from 'splash-the-musical/viewer';
import type {
	IconsReply,
	IconsRequest,
	RenderReply,
	RenderRequest,
	StmBox,
	StmDiagnostic,
	StmIconSetText,
	StmLevel,
	StmMissingIcon,
	StmOutline,
	StmOutlineMark,
	StmRenderOptions,
	WorkerReply,
	WorkerRequest,
} from './protocol.ts';

export type {
	IconsReply,
	IconsRequest,
	RenderDone,
	RenderFailed,
	RenderReply,
	RenderRequest,
	StmBox,
	StmDiagnostic,
	StmGroup,
	StmIconSetText,
	StmLevel,
	StmLevelCrumb,
	StmLevelFilter,
	StmLevelRow,
	StmMissingIcon,
	StmOutline,
	StmOutlineMark,
	StmOutlineRow,
	StmRenderOptions,
	WorkerReply,
	WorkerRequest,
} from './protocol.ts';

/**
 * The icons of a Worker: the sets the page added, then the provider the Worker was given, then the sets the page's
 * loaders gave. It notes each name none of them has, which the render's reply lists, so the page can load it.
 */
export class ViewerIcons implements IIconProvider {
	readonly #base: IIconProvider;
	readonly #added = new Map<string, IconPack[]>();
	readonly #loaded = new Map<string, IconPack[]>();
	#missing = new Map<string, StmMissingIcon>();

	/** The icons over the provider given, IconRegistry.default_ when it is left out. */
	constructor(base: IIconProvider | null = null) {
		this.#base = base ?? IconRegistry.default_;
	}

	getIcon(name: string): MermaidIcon | null {
		const parts = IconRegistry.split(name);
		const icon = find(this.#added, parts) ?? this.#base.getIcon(name) ?? find(this.#loaded, parts);
		if (icon === null && parts !== null) {
			this.#missing.set(`${parts[0]}:${parts[1]}`, { prefix: parts[0], name: parts[1] });
		}

		return icon;
	}

	/** Adds Iconify JSON icon sets. A later set of a prefix is looked up before an earlier one. */
	add(sets: StmIconSetText[], loaded: boolean): void {
		const packs = sets.map((set) => IconPack.fromIconifyJson(set.json, set.prefix));
		const map = loaded ? this.#loaded : this.#added;
		for (const pack of packs) {
			map.set(pack.prefix, [pack, ...(map.get(pack.prefix) ?? [])]);
		}
	}

	/** The names asked for since the last call that no set has. */
	takeMissing(): StmMissingIcon[] {
		const missing = [...this.#missing.values()];
		this.#missing = new Map();
		return missing;
	}
}

function find(packs: Map<string, IconPack[]>, parts: [string, string] | null): MermaidIcon | null {
	if (parts === null) {
		return null;
	}

	for (const pack of packs.get(parts[0]) ?? []) {
		const icon = pack.getIcon(parts[1]);
		if (icon !== null) {
			return icon;
		}
	}

	return null;
}

/** What draws for <stm-diagram>: a Mermaid, and its icons when the Mermaid was built over a ViewerIcons. */
export interface ViewerRenderer {
	mermaid: Mermaid;
	icons: ViewerIcons | null;
}

/**
 * The renderer of the parts given: a Mermaid whose icons are a ViewerIcons over the parts' icons, so the page's
 * StmIcons can add sets to it. A Mermaid given whole draws with the icons it has, and takes no sets from the page.
 */
export function viewerRenderer(parts: MermaidParts | Mermaid = {}): ViewerRenderer {
	if (parts instanceof Mermaid) {
		return { mermaid: parts, icons: null };
	}

	const icons = new ViewerIcons(parts.icons ?? null);
	return { mermaid: createMermaid({ ...parts, icons }), icons };
}

/**
 * The options of <stm-diagram>'s own that every drawing has: the stylesheet output, with an animation paused at its
 * final state, which the element's player plays.
 */
export function viewerRenderOptions(): RenderOptions {
	const animation = new AnimationOptions();
	animation.autoplay = false;
	const options = new RenderOptions();
	options.animation = animation;
	return options;
}

/** The kernel's request of the options a page asked for. */
export function viewerRequest(options: StmRenderOptions = {}): ViewerRequest {
	const request = new ViewerRequest();
	request.state = options.state ?? null;
	request.allStates = options.allStates === true;
	request.ending = options.ending ?? null;
	request.look = options.look ?? null;
	request.collapsible = options.collapsible === true;
	request.collapsedGroups = options.collapsedGroups === undefined ? null : [...options.collapsedGroups];
	request.focus = options.focus ?? null;
	request.levelPage = options.levelPage ?? null;
	request.levelFilter = options.levelFilter ?? null;
	request.openRows = options.openRows === undefined ? null : [...options.openRows];
	return request;
}

/**
 * Parses and renders one source with the renderer given, as the Worker does for each request. The kernel's
 * ViewerRender.Draw decides what is drawn, so the Flutter viewer draws the same for the same request.
 */
export function renderForViewer(request: RenderRequest, renderer: ViewerRenderer | Mermaid): RenderReply {
	const { mermaid, icons } = renderer instanceof Mermaid ? { mermaid: renderer, icons: null } : renderer;
	const { id, source, options = {} } = request;
	let diagnostics: StmDiagnostic[] = [];
	icons?.takeMissing();
	try {
		const parsed = tryParse(source, undefined, mermaid);
		diagnostics = parsed.diagnostics.map(diagnostic);
		if (parsed.document === null) {
			return { id, ok: false, message: firstError(diagnostics) ?? 'The source could not be parsed.', diagnostics };
		}

		const drawing = ViewerRender.draw(mermaid, source, parsed.document, viewerRequest(options), viewerRenderOptions());
		return {
			id,
			ok: true,
			svg: drawing.rendered.svg,
			diagnostics,
			animated: drawing.rendered.isAnimated,
			states: [...drawing.states],
			state: drawing.state,
			groups: drawing.groups.map((g) => ({ id: g.id, title: g.title, parent: g.parent, depth: g.depth, nodes: g.nodes, collapsed: g.collapsed })),
			level: drawing.level === null ? null : levelOf(drawing.level),
			missingIcons: icons?.takeMissing() ?? [],
		};
	} catch (error) {
		if (error instanceof MermaidParseException) {
			const problems = [...diagnostics, ...error.diagnostics.map(diagnostic)];
			return { id, ok: false, message: error.message, diagnostics: problems };
		}

		return { id, ok: false, message: error instanceof Error ? error.message : String(error), diagnostics };
	}
}

/** Adds the sets of a request to the renderer's icons, as the Worker does for each IconsRequest. */
export function addIconsForViewer(request: IconsRequest, renderer: ViewerRenderer): IconsReply {
	const { id } = request;
	if (renderer.icons === null) {
		return { kind: 'icons', id, ok: false, message: "This Worker's Mermaid was built with icons of its own, so it takes no icon sets from the page." };
	}

	try {
		renderer.icons.add(request.sets, request.loaded);
		return { kind: 'icons', id, ok: true, message: '' };
	} catch (error) {
		return { kind: 'icons', id, ok: false, message: error instanceof Error ? error.message : String(error) };
	}
}

/** The scope of a dedicated Worker, which the DOM's types do not name. */
interface WorkerScope {
	onmessage: ((event: MessageEvent<WorkerRequest>) => void) | null;
	postMessage(message: WorkerReply): void;
}

/**
 * Answers each request the Worker receives, drawn with a Mermaid of the parts given. Call it once, at the top of a
 * worker module. With parts, or with nothing, the page's StmIcons can add icon sets to the Worker. With a Mermaid
 * built elsewhere, the Worker draws that Mermaid's icons alone.
 */
export function serveRenders(parts: MermaidParts | Mermaid = {}): void {
	const renderer = viewerRenderer(parts);
	const scope = globalThis as unknown as WorkerScope;
	scope.onmessage = (event) => {
		const request = event.data;
		scope.postMessage(request.kind === 'icons' ? addIconsForViewer(request, renderer) : renderForViewer(request, renderer));
	};
}

const marks: Record<number, StmOutlineMark> = {
	[DiagramOutlineMark.None]: 'none',
	[DiagramOutlineMark.Open]: 'open',
	[DiagramOutlineMark.Close]: 'close',
	[DiagramOutlineMark.Top]: 'top',
	[DiagramOutlineMark.Up]: 'up',
	[DiagramOutlineMark.More]: 'more',
};

function levelOf(level: DiagramLevel): StmLevel {
	return {
		svgId: level.svgId,
		focus: level.focus,
		crumbs: level.crumbs.map((c) => ({ text: c.text, focus: c.focus, page: c.page })),
		rows: level.rows.map((r) => ({ name: r.name, focus: r.focus })),
		filters: level.filters.map((f) => ({ name: f.name, rows: [...f.rows] })),
		filter: level.filter,
		page: level.page,
		pages: level.pages,
		rowsPerPage: level.rowsPerPage,
		width: level.width,
		height: level.height,
		barHeight: level.barHeight,
		outline: level.outline === null ? null : outlineOf(level.outline),
	};
}

function outlineOf(outline: DiagramOutline): StmOutline {
	return {
		rows: outline.rows.map((r) => ({
			name: r.name,
			trail: r.trail,
			indent: r.indent,
			mark: marks[r.mark] ?? 'none',
			id: r.id,
			box: boxOf(r.box),
			focus: r.focus,
		})),
		openRows: [...outline.openRows],
		head: boxOf(outline.head),
		height: outline.height,
	};
}

function boxOf(box: DiagramBox): StmBox {
	return { x: box.x, y: box.y, width: box.width, height: box.height };
}

function diagnostic(d: MermaidDiagnostic): StmDiagnostic {
	const severity = d.severity === 0 ? 'error' : d.severity === 1 ? 'warning' : 'info';
	return { severity, message: d.message, line: d.line, column: d.column, length: d.length, code: d.code };
}

function firstError(diagnostics: StmDiagnostic[]): string | null {
	for (const d of diagnostics) {
		if (d.severity === 'error') {
			return d.message;
		}
	}

	return null;
}
