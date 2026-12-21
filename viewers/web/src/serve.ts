// The Worker's side of <stm-diagram>, the subpath splash-the-musical-viewer/worker. The package's own worker.ts calls
// serveRenders with the mockup type. A host that wants its own IIconProvider, layout engines or diagram types writes a
// worker module that calls serveRenders with those parts, and gives the element a StmRenderer of that Worker.
import {
	AnimationOptions,
	IconPack,
	IconRegistry,
	Mermaid,
	MermaidParseException,
	RenderOptions,
	createMermaid,
	mermaidValue,
	renderDocument,
	tryParse,
	type IIconProvider,
	type MermaidDiagnostic,
	type MermaidIcon,
	type MermaidParts,
} from 'splash-the-musical';
import type {
	IconsReply,
	IconsRequest,
	RenderReply,
	RenderRequest,
	StmDiagnostic,
	StmGroup,
	StmIconSetText,
	StmMissingIcon,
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
	StmDiagnostic,
	StmGroup,
	StmIconSetText,
	StmMissingIcon,
	StmRenderOptions,
	WorkerReply,
	WorkerRequest,
} from './protocol.ts';

/** The layout a collapsible flowchart is drawn with unless its source names one. */
const CollapsibleLayout = 'dread.levels';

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
		const packs = sets.map((set) => IconPack.fromIconifyJsonStringString(set.json, set.prefix));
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
 * The options <stm-diagram> draws with: the stylesheet output, with an animation paused at its final state, which the
 * element's player plays.
 */
export function viewerRenderOptions(options: StmRenderOptions = {}, collapsible = false): RenderOptions {
	const animation = new AnimationOptions();
	animation.autoplay = false;
	if (options.ending !== undefined) {
		animation.ending = options.ending;
	}

	const result = new RenderOptions();
	result.animation = animation;
	if (options.state !== undefined) {
		result.state = options.state;
	}

	if (collapsible) {
		result.siteConfig = mermaidValue({ layout: CollapsibleLayout });
		if (options.collapsedGroups !== undefined) {
			result.collapsedGroups = [...options.collapsedGroups];
		}
	}

	return result;
}

/** Parses and renders one source with the renderer given, as the Worker does for each request. */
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

		// Only a flowchart with subgraphs has groups, so no other diagram changes its layout for collapsible.
		const collapsible = options.collapsible === true && groupsOf(mermaid, source, null).length > 0;
		let renderOptions = viewerRenderOptions(options, collapsible);
		let rendered = renderDocument(parsed.document, renderOptions, mermaid);
		const states = [...rendered.states];
		let state = options.state ?? null;
		// A viewer flips between a mockup's states, so it opens on the first unless the host asks for all of them. An
		// animation moves through the states itself.
		if (state === null && options.allStates !== true && states.length > 0 && !rendered.isAnimated) {
			state = states[0]!;
			renderOptions = viewerRenderOptions({ ...options, state }, collapsible);
			rendered = renderDocument(parsed.document, renderOptions, mermaid);
		}

		return {
			id,
			ok: true,
			svg: rendered.svg,
			diagnostics,
			animated: rendered.isAnimated,
			states,
			state,
			groups: collapsible ? groupsOf(mermaid, source, renderOptions) : [],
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

function groupsOf(mermaid: Mermaid, source: string, options: RenderOptions | null): StmGroup[] {
	try {
		return mermaid.groups(source, options).map((g) => ({ id: g.id, title: g.title, parent: g.parent, depth: g.depth, nodes: g.nodes, collapsed: g.collapsed }));
	} catch {
		return [];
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
