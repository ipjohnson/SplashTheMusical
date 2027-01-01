// The custom element <stm-diagram>. It handles input, frame ticks and drawing. Every camera, hit-test and playback
// answer comes from the viewer kernel of splash-the-musical/viewer, as docs/viewers.md says.
import {
	Camera,
	CameraEasing,
	CameraLimits,
	CameraTransition,
	CollapseGroup,
	CollapseState,
	CollapseTransition,
	DrillState,
	DrillTransition,
	HitIndex,
	HitTarget,
	OutlineTransition,
	PlayerTiming,
	ViewerRect,
	ViewerSize,
	type DrillMove,
} from 'splash-the-musical/viewer';
import { CollapseMotions, boxIn, measureDrawing, playCollapse, type DrawnParts } from './collapse.ts';
import { DrillMotions, diagramLevel, drillMoveOf, isInPlace, motionAttribute, playDrill, playOutline, sameDrawing, trailMove, type StmDrillMove } from './drill.ts';
import { StmPlayer, readAnimationMetadata, timelineOf, type StmAnimationEnding, type StmAnimationState, type StmAnimationStep } from './player.ts';
import type { RenderDone, RenderFailed, RenderReply, StmDiagnostic, StmGroup, StmLevel, StmRenderOptions } from './protocol.ts';
import { StmRenderer } from './renderer.ts';

/** The pixels free on each side of a fitted diagram or element. */
const FitPadding = 16;
/** The factor of a key's or a double-click's zoom. */
const StepZoom = 1.25;
const DoubleClickZoom = 2;
/** The pixels an arrow key pans, and with shift. */
const ArrowPan = 40;
const ShiftArrowPan = 160;
/** How fast ctrl or cmd and the wheel zoom: the factor is e to the minus this times the wheel's pixels. */
const WheelZoomRate = 0.002;
const LinePixels = 16;
/** The pixels free on each side of a group that the camera brings into view when it opens. */
const RevealPadding = 24;
/** The pixels a pointer may move between its press and its release and still click. */
const ClickSlop = 4;
/** The pixels around a group's title that take a click. */
const TitlePadding = 6;
/** The milliseconds a first drawing waits for the icons its loaders fetch before it draws without them. */
const IconWait = 300;

const svgNamespace = 'http://www.w3.org/2000/svg';
const measured = 'defs, marker, clipPath, mask, pattern, symbol, style, title, desc, metadata';

const style = `
:host { display: block; position: relative; overflow: hidden; height: 24rem; touch-action: none; contain: content; cursor: grab; }
:host([hidden]) { display: none; }
:host(:focus-visible) { outline: 2px solid Highlight; outline-offset: -2px; }
:host(.stm-dragging) { cursor: grabbing; }
:host(.stm-over-group), :host(.stm-over-level) { cursor: pointer; }
[data-stm-group]:focus-visible, [data-stm-drill]:focus-visible { outline: 2px solid Highlight; outline-offset: -2px; }
[${motionAttribute}] { overflow: visible; }
.canvas { position: absolute; inset: 0; width: 100%; height: 100%; display: block; }
.error { position: absolute; left: 0.5rem; right: 0.5rem; bottom: 0.5rem; margin: 0; padding: 0.5rem; font: 0.8rem/1.3 monospace; white-space: pre-wrap; background: #fff4f4; color: #8a1111; border: 1px solid #e0b4b4; }
.error[hidden] { display: none; }
`;

/** The detail of the event stm-render, which the element fires when it has drawn a source. */
export interface StmRenderEventDetail {
	svg: string;
	diagnostics: StmDiagnostic[];
	animated: boolean;
	/** The names of a mockup's states, and empty for every other diagram. */
	states: string[];
	/** The state drawn, or null when the drawing shows every state or the diagram has none. */
	state: string | null;
	/** A collapsible flowchart's subgraphs, and empty otherwise. */
	groups: StmGroup[];
	/** The level drawn of a diagram drawn one level at a time, such as an openapi spec, and null otherwise. */
	level: StmLevel | null;
}

/**
 * The detail of the event stm-levelchange, which the element fires when it has drawn a move through levels or a row of a
 * data document that opened or closed in place.
 */
export interface StmLevelChangeEventDetail {
	/** The level drawn. Its focus is the trail. */
	level: StmLevel;
	/** The move that was asked for. A trail that names no level draws the top level, whose focus differs from the move's. */
	move: StmDrillMove;
	/** The milliseconds from the click, the key or the call to the first frame of the motion. */
	latency: number;
	/** The milliseconds the motion lasts, 0 with reduced motion. */
	duration: number;
}

/** The detail of the event stm-groupschange, which the element fires when it has drawn a change of its closed groups. */
export interface StmGroupsChangeEventDetail {
	/** The flowchart's subgraphs, each with whether the drawing shows it collapsed. */
	groups: StmGroup[];
	/** The ids of the closed groups. */
	closed: string[];
	/** The id of the group that was opened or closed, or null when several changed at once. */
	group: string | null;
	/** The milliseconds from the click or the call to the first frame of the motion. */
	latency: number;
	/** The milliseconds the motion lasts, 0 with reduced motion. */
	duration: number;
}

/** The detail of the event stm-render-error, which the element fires when a source does not draw. */
export interface StmRenderErrorEventDetail {
	message: string;
	diagnostics: StmDiagnostic[];
}

/** A pixel of the element's box, from its top left. */
export interface StmPoint {
	x: number;
	y: number;
}

/**
 * The detail of the events stm-click and stm-dblclick, which the element fires for a press and a release within
 * ClickSlop and for a double-click. originalEvent is the pointerup of stm-click and the dblclick of stm-dblclick.
 */
export interface StmClickEventDetail<E extends MouseEvent = MouseEvent> {
	/** The pixel of the element's box. */
	point: StmPoint;
	/** The point of the drawing's viewBox under that pixel. */
	diagramPoint: StmPoint;
	/** What the controller's idAt answers at that pixel. */
	id: string | null;
	/** The move the click makes through levels or of a row in place, unless a host prevents it, or null when it makes none. */
	drill: StmDrillMove | null;
	originalEvent: E;
}

/** The calls a host makes on an <stm-diagram> with no gesture. */
export class StmDiagramController {
	readonly #element: StmDiagramElement;

	constructor(element: StmDiagramElement) {
		this.#element = element;
	}

	/** The camera drawn now: the point p of the diagram's viewBox is at the pixel scale · p + (offsetX, offsetY). */
	get camera(): Camera {
		return this.#element.cameraNow().copy();
	}

	/** The diagram's viewBox, or null before the first drawing. */
	get diagramBounds(): ViewerRect | null {
		return this.#element.diagramRect()?.copy() ?? null;
	}

	/** Fits the whole diagram, a data document's frame at its most height, in the element, and fits it again on each resize until the camera moves. */
	fit(): Promise<void> {
		return this.#element.moveCamera((d, v, l) => Camera.fit(d, v, FitPadding, l), { moved: false, animate: true });
	}

	/** Sets the scale to 1 about the middle of the element. */
	actualSize(): Promise<void> {
		return this.#element.moveCamera((_, v, l, c) => c.scaleAbout(1, v.width / 2, v.height / 2, l), { moved: true, animate: true });
	}

	/** Fits the element of the drawing with that id. It answers false, and moves nothing, when the drawing has no such id. */
	async zoomTo(id: string): Promise<boolean> {
		const bounds = this.#element.hitIndex()?.bounds(id) ?? null;
		if (bounds === null) {
			return false;
		}

		await this.#element.moveCamera((_, v, l) => Camera.fit(bounds, v, FitPadding, l), { moved: true, animate: true });
		return true;
	}

	/** Multiplies the scale about a pixel of the element's box, its middle when no point is given. */
	zoomBy(factor: number, point?: StmPoint): void {
		void this.#element.moveCamera(
			(_, v, l, c) => (point ? c.zoomAbout(factor, point.x, point.y, l) : c.zoomAbout(factor, v.width / 2, v.height / 2, l)),
			{ moved: true },
		);
	}

	/** Moves the drawing by a distance in pixels. */
	panBy(dx: number, dy: number): void {
		void this.#element.moveCamera((_, __, ___, c) => c.pan(dx, dy), { moved: true, clamp: true });
	}

	/** The id of the topmost element of the drawing under a pixel of the element's box, or null. */
	idAt(point: StmPoint): string | null {
		const p = this.#element.cameraNow().toDiagram(point.x, point.y);
		return this.#element.hitIndex()?.at(p.x, p.y) ?? null;
	}

	/** The names of a mockup's states, and empty for every other diagram and before the first drawing. */
	get states(): readonly string[] {
		return this.#element.rendered()?.states ?? [];
	}

	/** The state drawn, or null when the drawing shows every state or the diagram has none. */
	get state(): string | null {
		return this.#element.rendered()?.state ?? null;
	}

	/** What a control bar shows of the drawing's animation, or null when it has none. It changes with stm-animationchange. */
	get animation(): StmAnimationState | null {
		return this.#element.animationState();
	}

	/** The steps of the drawing's animation, and empty when it has none. */
	get steps(): readonly StmAnimationStep[] {
		return this.#element.player()?.metadata.steps ?? [];
	}

	/** The label of each id a step's from or to names. */
	get names(): Readonly<Record<string, string>> {
		return this.#element.player()?.metadata.names ?? {};
	}

	/** Every ending of the drawing's animation in source order, and empty for an animation without endings. */
	get endings(): readonly StmAnimationEnding[] {
		return this.#element.player()?.metadata.endings ?? [];
	}

	/** The length of the animation's cycle in seconds, or 0 without one. */
	get duration(): number {
		return this.#element.player()?.metadata.duration ?? 0;
	}

	/** The time of the cycle shown now, in seconds. */
	get time(): number {
		return this.#element.player()?.timing.tick(now()) ?? 0;
	}

	/** Plays from the current time, or from the start when the cycle is at its end. */
	play(): void {
		this.#element.drive((timing, t) => timing.play(t));
	}

	/** Stops where the cycle is. */
	pause(): void {
		this.#element.drive((timing, t) => timing.pause(t));
	}

	/** Plays when paused and pauses when playing. */
	toggle(): void {
		this.#element.drive((timing, t) => timing.toggle(t));
	}

	/** Shows the frame at a time of the cycle in seconds, held to the cycle, paused. */
	seek(time: number): void {
		this.#element.drive((timing) => timing.seek(time));
	}

	/** Seeks to the end of a step, by its index from 0, and pauses. */
	goToStep(index: number): void {
		this.#element.drive((timing) => timing.goToStep(index));
	}

	/** Seeks to the first step end after the current time and pauses. It answers false when no step ends after it. */
	nextStep(): boolean {
		return this.#element.drive((timing, t) => timing.nextStep(t)) ?? false;
	}

	/** Seeks to the last step end before the current time and pauses. It answers false when no step ends before it. */
	previousStep(): boolean {
		return this.#element.drive((timing, t) => timing.previousStep(t)) ?? false;
	}

	/**
	 * Steps with or without motion from now on, in place of the reader's prefers-reduced-motion setting. null follows
	 * the setting again. A diagram that plays is paused.
	 */
	setReducedMotion(value: boolean | null): void {
		this.#element.setReducedMotion(value);
	}

	/** The subgraphs of a collapsible flowchart, each with whether the drawing shows it collapsed, and empty otherwise. */
	get groups(): readonly StmGroup[] {
		return this.#element.rendered()?.groups ?? [];
	}

	/** The ids of the closed groups, in the order of groups. It changes with stm-groupschange. */
	get closedGroups(): readonly string[] {
		return this.#element.collapseState()?.closed ?? [];
	}

	/** Opens a closed group and closes an open one, as a click on its title does. It answers false when nothing changed. */
	toggleGroup(id: string): boolean {
		return this.#element.changeGroups((state) => state.toggle(id), id);
	}

	/** Opens a group and each group that holds it. The groups inside it keep their state. */
	openGroup(id: string): boolean {
		return this.#element.changeGroups((state) => state.open(id), id);
	}

	/** Closes a group. The groups inside it keep their state. */
	closeGroup(id: string): boolean {
		return this.#element.changeGroups((state) => state.close(id), id);
	}

	/** Opens every group. */
	openAllGroups(): boolean {
		return this.#element.changeGroups((state) => state.openAll(), null);
	}

	/** Closes every group, so the drawing shows the groups at the top and each opens to the groups inside it. */
	closeAllGroups(): boolean {
		return this.#element.changeGroups((state) => state.closeAll(), null);
	}

	/** The level drawn of a diagram drawn one level at a time, such as an openapi spec, and null otherwise. */
	get level(): StmLevel | null {
		return this.#element.rendered()?.level ?? null;
	}

	/** The trail of the level drawn, with > between crumbs and empty at the top level, or null for another diagram. */
	get trail(): string | null {
		return this.level?.focus ?? null;
	}

	/** Whether there is a level above the one drawn, which goUp, Escape and Back go to. */
	get canGoUp(): boolean {
		return this.#element.drillState()?.canGoUp ?? false;
	}

	get hasNextPage(): boolean {
		return this.#element.drillState()?.hasNextPage ?? false;
	}

	get hasPreviousPage(): boolean {
		return this.#element.drillState()?.hasPreviousPage ?? false;
	}

	/**
	 * Draws the level a trail names. The trail of a crumb goes up to it as toCrumb does, and any other trail slides down
	 * to its level on its first page. A trail that names no level draws the top level with a warning.
	 */
	setTrail(trail: string): boolean {
		const state = this.#element.drillState();
		return state !== null && this.#element.drill(trailMove(state, trail));
	}

	/**
	 * Opens the row at that index of level.rows, as a click on the row does: its level becomes the one drawn, or a row of a
	 * data document with the mark + opens in place.
	 */
	openRow(index: number): boolean {
		return this.#element.drill(this.#element.drillState()?.open(index) ?? null);
	}

	/**
	 * The ordered list of the rows of a data document open in place, each by its trail, and empty for a diagram that is
	 * not drawn as an outline. It changes with stm-levelchange.
	 */
	get openRows(): readonly string[] {
		return this.level?.outline?.openRows ?? [];
	}

	/**
	 * Opens the row of a data document with that trail in place, as a click on its mark + does. It answers false for a
	 * trail no row shown has, and for a row that is open or cannot open in place.
	 */
	openInPlace(trail: string): boolean {
		return this.#element.drill(this.#element.drillState()?.openInPlace(trail) ?? null);
	}

	/** Closes the row with that trail, as a click on its mark – does. The rows open inside it stay in openRows. */
	closeInPlace(trail: string): boolean {
		return this.#element.drill(this.#element.drillState()?.closeInPlace(trail) ?? null);
	}

	/** Goes up to the level of the crumb at that depth, with the page and filter it showed on the way down. */
	toCrumb(depth: number): boolean {
		return this.#element.drill(this.#element.drillState()?.toCrumb(depth) ?? null);
	}

	/** Goes up one level, as Escape and Back do. */
	goUp(): boolean {
		return this.#element.drill(this.#element.drillState()?.up() ?? null);
	}

	nextPage(): boolean {
		return this.#element.drill(this.#element.drillState()?.nextPage() ?? null);
	}

	previousPage(): boolean {
		return this.#element.drill(this.#element.drillState()?.previousPage() ?? null);
	}

	/** Shows the filter at that index of level.filters on its first page, as a click on its segment of the switch does. */
	showFilter(index: number): boolean {
		return this.#element.drill(this.#element.drillState()?.showFilter(index) ?? null);
	}
}

type CameraMove = (diagram: ViewerRect, viewport: ViewerSize, limits: CameraLimits, camera: Camera) => Camera;

/**
 * Whether a move counts as the reader's, so the element stops fitting on resize, and whether it animates and clamps.
 * A move of the element's own, such as bringing an opened group into view, does not count as a move since then.
 */
interface CameraMoveOptions {
	moved: boolean;
	animate?: boolean;
	clamp?: boolean;
	own?: boolean;
}

// A move through levels that the next drawing shows: the state it was made from, the clock of the click, whether a
// part of the drawing had the focus, which the new drawing gives to the part it goes on from, and whether the focus was
// in the element, which keeps it when the part it was on goes with the old drawing.
interface PendingDrill {
	move: DrillMove;
	from: DrillState;
	at: number;
	focus: boolean;
	within: boolean;
}

// A place of the drawing that opens or closes a group when it is clicked: an open group's frame or a closed group's node.
interface GroupToggle {
	id: string;
	box: ViewerRect;
	element: SVGGraphicsElement;
}

/**
 * Draws a Mermaid or mockup source, from its source property, its source attribute or its text content, in that
 * order. It renders in the Worker of its renderer, StmRenderer.default unless it is given another, and fires stm-render
 * or stm-render-error after each drawing. It plays the drawing's animation, and fires stm-stepchange,
 * stm-playstatechange and stm-animationchange, each with the controller's animation as its detail. With the attribute
 * collapsible, a click in an open group's frame away from its nodes, a click on a closed group's node, or Enter on a
 * group's title opens or closes the group in place, and the element fires stm-groupschange. In a diagram drawn one level at a time, a click or Enter on a row drills into its level, a crumb,
 * Escape and Back go up, and the pager's arrows, PageDown and PageUp turn the page, and the element fires
 * stm-levelchange. A click or Enter on a row of a data document opens or closes it in place, as its mark says. It fires stm-camerachange with each camera it draws, and the cancelable stm-click and stm-dblclick
 * before its own response to a click or a double-click.
 */
export class StmDiagramElement extends HTMLElement {
	static readonly observedAttributes = ['source', 'state', 'all-states', 'ending', 'look', 'autoplay', 'icons', 'collapsible'];

	readonly controller = new StmDiagramController(this);
	readonly #root: ShadowRoot;
	readonly #group: SVGGElement;
	readonly #frame: SVGSVGElement;
	readonly #error: HTMLElement;
	readonly #limits = CameraLimits.default_;
	readonly #pointers = new Map<number, StmPoint>();
	#sourceProperty: string | null = null;
	#stateProperty: string | null | undefined = undefined;
	#endingProperty: string | null | undefined = undefined;
	#lookProperty: string | null | undefined = undefined;
	#autoplayProperty: boolean | null = null;
	#renderer: StmRenderer | null = null;
	#watched: StmRenderer | null = null;
	#reply: RenderDone | null = null;
	// The source and the options besides the ending of the last drawing, which an ending's drawing shares.
	#drawnSource: string | null = null;
	#drawnBase: string | null = null;
	#player: StmPlayer | null = null;
	#animationState: StmAnimationState | null = null;
	#reducedOverride: boolean | null = null;
	#media: MediaQueryList | null = null;
	#intersection: IntersectionObserver | null = null;
	#visible = false;
	#autoplayPending = false;
	#collapse: CollapseState | null = null;
	// The closed groups the reader or the host chose, or null for the ones the source closes.
	#closed: string[] | null = null;
	#renderedSource: string | null = null;
	// The change of the closed groups that the next drawing shows, with the clock of the click.
	#pendingToggle: { group: string | null; at: number; focus: boolean } | null = null;
	#toggles: GroupToggle[] = [];
	// The boxes of the nodes that are not closed groups, where a click is the node's and not its group's.
	#nodeBoxes: ViewerRect[] = [];
	#motions: CollapseMotions | null = null;
	#drill: DrillState | null = null;
	// The level, page, filter and open rows the reader moved to, or null for what the source's config draws.
	#levelRequest: { focus: string; page: number; filter: string | null; openRows: string[] | null } | null = null;
	#pendingDrill: PendingDrill | null = null;
	#drillMotions: DrillMotions | null = null;
	#drillSerial = 0;
	// The camera before an opened group was brought into view, by the group's id, as the pixel of its title and the
	// scale, and the count of camera moves then, so closing the group puts the camera back unless it moved since.
	readonly #flown = new Map<string, { scale: number; x: number; y: number; moves: number }>();
	#moves = 0;
	#down: { id: number; x: number; y: number } | null = null;
	#toggledAt = 0;
	#camera = Camera.identity;
	// The camera group's transform as last written, so an unchanged camera is not written or announced again.
	#transform: string | null = null;
	#transition: CameraTransition | null = null;
	#transitionDone: (() => void)[] = [];
	#frameRequest = 0;
	#moved = false;
	#diagram: ViewerRect | null = null;
	// What the camera fits and is held to: the diagram's viewBox, or an outline's frame at its most height.
	#extent: ViewerRect | null = null;
	#viewport = new ViewerSize(0, 0);
	#hits: HitIndex | null = null;
	#drawn: SVGSVGElement | null = null;
	#lastSvg: string | null = null;
	#rendered: string | null = null;
	#renderSeq = 0;
	#queued = false;
	#resize: ResizeObserver | null = null;
	#text: MutationObserver | null = null;

	constructor() {
		super();
		this.#root = this.attachShadow({ mode: 'open' });
		const sheet = document.createElement('style');
		sheet.textContent = style;
		const canvas = document.createElementNS(svgNamespace, 'svg');
		canvas.setAttribute('class', 'canvas');
		canvas.setAttribute('part', 'canvas');
		this.#group = document.createElementNS(svgNamespace, 'g');
		this.#group.setAttribute('part', 'camera');
		this.#frame = document.createElementNS(svgNamespace, 'svg');
		this.#frame.setAttribute('overflow', 'visible');
		this.#group.append(this.#frame);
		canvas.append(this.#group);
		this.#error = document.createElement('pre');
		this.#error.className = 'error';
		this.#error.setAttribute('part', 'error');
		this.#error.setAttribute('role', 'alert');
		this.#error.hidden = true;
		this.#root.append(sheet, canvas, this.#error);

		this.addEventListener('pointerdown', (e) => this.#pointerDown(e));
		this.addEventListener('pointermove', (e) => this.#pointerMove(e));
		this.addEventListener('pointerup', (e) => this.#pointerUp(e));
		this.addEventListener('pointercancel', (e) => this.#pointerUp(e));
		this.addEventListener('dblclick', (e) => this.#doubleClick(e));
		this.addEventListener('wheel', (e) => this.#wheel(e), { passive: false });
		this.addEventListener('keydown', (e) => this.#key(e));
		this.addEventListener('mouseup', (e) => this.#mouseBack(e));
	}

	/**
	 * The source drawn: the property when set, else the source attribute, else the text content less the indent its
	 * lines share.
	 */
	get source(): string {
		return this.#sourceProperty ?? this.getAttribute('source') ?? dedent(this.textContent ?? '');
	}

	set source(value: string | null) {
		this.#sourceProperty = value;
		this.#queueRender();
	}

	/** The renderer the element draws with, StmRenderer.default unless one is set. */
	get renderer(): StmRenderer {
		return this.#renderer ?? StmRenderer.default;
	}

	set renderer(value: StmRenderer | null) {
		this.#renderer = value;
		this.#rendered = null;
		this.#watchIcons();
		this.#queueRender();
	}

	/**
	 * The state of a mockup to draw: the property when set, else the state attribute. Without either, a mockup with
	 * states draws its first.
	 */
	get state(): string | null {
		return this.#stateProperty !== undefined ? this.#stateProperty : this.getAttribute('state');
	}

	set state(value: string | null | undefined) {
		this.#stateProperty = value;
		this.#queueRender();
	}

	/** Whether a mockup with states draws all of them side by side, the attribute all-states. */
	get allStates(): boolean {
		return this.hasAttribute('all-states');
	}

	set allStates(value: boolean) {
		this.toggleAttribute('all-states', value);
	}

	/**
	 * The ending of an animation with endings to play: the property when set, else the ending attribute, else its
	 * first. A change keeps the playback where it is among the steps every ending shares.
	 */
	get ending(): string | null {
		return this.#endingProperty !== undefined ? this.#endingProperty : this.getAttribute('ending');
	}

	set ending(value: string | null | undefined) {
		this.#endingProperty = value;
		this.#queueRender();
	}

	/** The look to draw in, by its name, such as midnight, stm or mermaid: the property when set, else the look attribute. */
	get look(): string | null {
		return this.#lookProperty !== undefined ? this.#lookProperty : this.getAttribute('look');
	}

	set look(value: string | null | undefined) {
		this.#lookProperty = value;
		this.#queueRender();
	}

	/**
	 * Whether an animated diagram plays from its start when it first comes into view, which it does unless the property
	 * is false or the autoplay attribute is false or off. Otherwise it starts paused at its final state.
	 */
	get autoplay(): boolean {
		const attribute = this.getAttribute('autoplay')?.trim().toLowerCase();
		return this.#autoplayProperty ?? (attribute !== 'false' && attribute !== 'off');
	}

	set autoplay(value: boolean | null) {
		this.#autoplayProperty = value;
	}

	/**
	 * Whether a flowchart's groups open and close on a click, the attribute collapsible. Such a flowchart is drawn with
	 * the layout dread.levels unless its source names a layout, so a group opens in place.
	 */
	get collapsible(): boolean {
		return this.hasAttribute('collapsible');
	}

	set collapsible(value: boolean) {
		this.toggleAttribute('collapsible', value);
	}

	/** The SVG of the last drawing, as the Worker wrote it, or null before the first. */
	get svg(): string | null {
		return this.#lastSvg;
	}

	connectedCallback(): void {
		if (!this.hasAttribute('tabindex')) {
			this.tabIndex = 0;
		}

		if (!this.hasAttribute('role')) {
			this.setAttribute('role', 'img');
		}

		this.#resize = new ResizeObserver((entries) => {
			const box = entries[entries.length - 1]?.contentRect;
			if (box) {
				this.#resized(new ViewerSize(box.width, box.height));
			}
		});
		this.#resize.observe(this);
		this.#text = new MutationObserver(() => this.#queueRender());
		this.#text.observe(this, { childList: true, characterData: true, subtree: true });
		if (typeof IntersectionObserver === 'function') {
			this.#intersection = new IntersectionObserver((entries) => {
				this.#visible = entries[entries.length - 1]?.isIntersecting ?? false;
				this.#startAutoplay();
			});
			this.#intersection.observe(this);
		} else {
			this.#visible = true;
		}

		if (typeof matchMedia === 'function') {
			this.#media = matchMedia('(prefers-reduced-motion: reduce)');
			this.#media.addEventListener('change', this.#onMedia);
		}

		this.#watchIcons();
		this.#queueRender();
		if (this.#player?.timing.isPlaying) {
			this.#requestFrame();
		}
	}

	disconnectedCallback(): void {
		this.#resize?.disconnect();
		this.#text?.disconnect();
		this.#intersection?.disconnect();
		this.#media?.removeEventListener('change', this.#onMedia);
		this.#watched?.icons.removeEventListener('change', this.#onIcons);
		this.#resize = null;
		this.#text = null;
		this.#intersection = null;
		this.#media = null;
		this.#watched = null;
		this.#visible = false;
		this.#finishTransition();
		cancelAnimationFrame(this.#frameRequest);
		this.#frameRequest = 0;
	}

	attributeChangedCallback(name: string): void {
		if (name === 'icons') {
			this.#watchIcons();
		} else if (name !== 'autoplay') {
			this.#queueRender();
		}
	}

	/** The reply of the last drawing, or null before the first. */
	rendered(): RenderDone | null {
		return this.#reply;
	}

	/** The player of the drawing's animation, or null when it has none. */
	player(): StmPlayer | null {
		return this.#player;
	}

	/** What a control bar shows of the drawing's animation, or null when it has none. */
	animationState(): StmAnimationState | null {
		return this.#animationState;
	}

	/**
	 * Calls the action with the timing of the drawing's animation and the clock, shows the frame it leaves and fires the
	 * events of what changed. Without an animation it answers undefined.
	 */
	drive<T>(action: (timing: PlayerTiming, now: number) => T): T | undefined {
		const player = this.#player;
		if (player === null) {
			return undefined;
		}

		this.#autoplayPending = false;
		const t = now();
		const result = action(player.timing, t);
		this.#showPlayer(t);
		if (player.timing.isPlaying) {
			this.#requestFrame();
		}

		return result;
	}

	/** The groups of the drawing and which are closed, or null for a drawing without groups. */
	collapseState(): CollapseState | null {
		return this.#collapse;
	}

	/**
	 * Draws the groups as the change leaves them, with the motion of docs/viewers.md's "Collapse and expand". group is
	 * the id whose title stays where it is. It answers false, and draws nothing, when the change leaves the closed
	 * groups as they are or the drawing has no groups.
	 */
	changeGroups(change: (state: CollapseState) => CollapseState, group: string | null, focus = false): boolean {
		const state = this.#collapse;
		if (state === null) {
			return false;
		}

		const next = change(state);
		const closed = [...next.closed];
		if (closed.join('\n') === state.closed.join('\n')) {
			return false;
		}

		this.#collapse = next;
		this.#closed = closed;
		this.#pendingToggle = { group, at: performance.now(), focus };
		this.#queueRender();
		return true;
	}

	/** The level drawn and the moves from it, or null for a diagram not drawn one level at a time. */
	drillState(): DrillState | null {
		return this.#drill;
	}

	/**
	 * Draws the level, page, filter and open rows of a move, with the motion of docs/viewers.md's "Drill through levels"
	 * and "Open rows in place". focus gives the new drawing's part the focus. It answers false, and draws nothing, for no
	 * move, a move the drawing is already going to, and while another source than the one drawn is set.
	 */
	drill(move: DrillMove | null, focus = false): boolean {
		const state = this.#drill;
		if (move === null || state === null || this.source !== this.#drawnSource) {
			return false;
		}

		const pending = this.#pendingDrill?.move;
		if (pending !== undefined && sameDrawing(pending, move)) {
			return false;
		}

		this.#levelRequest = { focus: move.focus, page: move.page, filter: move.filter, openRows: move.openRows === null ? null : [...move.openRows] };
		this.#pendingDrill = { move, from: state, at: performance.now(), focus, within: this.matches(':focus') };
		this.#queueRender();
		return true;
	}

	/** Steps with or without motion in place of the reader's setting, or follows the setting again with null. */
	setReducedMotion(value: boolean | null): void {
		this.#reducedOverride = value;
		this.#onMedia();
	}

	/** The camera at this frame, mid-transition included. */
	cameraNow(): Camera {
		return this.#transition?.at(now()) ?? this.#camera;
	}

	/** The diagram's viewBox, or null before the first drawing. */
	diagramRect(): ViewerRect | null {
		return this.#diagram;
	}

	/** The hit index of the drawing, measured on the first call after each drawing. */
	hitIndex(): HitIndex | null {
		if (this.#drawn === null) {
			return null;
		}

		this.#hits ??= measure(this.#drawn);
		return this.#hits;
	}

	/**
	 * Moves the camera to what the move gives. With clamp, Camera.clamp holds it to the kernel's limits over the diagram,
	 * as a pan needs. A zoom is held to the scale limits by Camera.zoomAbout alone, so the point under the pointer stays.
	 * With animate, it moves over CameraTransition.DefaultDuration, or at once under reduced motion. The promise settles
	 * when the camera is there.
	 */
	moveCamera(move: CameraMove, how: CameraMoveOptions): Promise<void> {
		const { moved, animate = false, clamp = false, own = false } = how;
		if (!own) {
			this.#moves++;
		}

		const diagram = this.#extent;
		if (diagram === null || !(this.#viewport.width > 0) || !(this.#viewport.height > 0)) {
			if (!moved) {
				this.#moved = false;
			}

			return Promise.resolve();
		}

		const from = this.cameraNow();
		const next = move(diagram, this.#viewport, this.#limits, from);
		const to = clamp ? next.clamp(diagram, this.#viewport, this.#limits) : next;
		this.#moved = moved;
		this.#finishTransition();
		if (!animate || this.#reduced()) {
			this.#setCamera(to);
			return Promise.resolve();
		}

		this.#transition = new CameraTransition(from, to, now(), CameraTransition.DefaultDuration, CameraEasing.EaseOut);
		return new Promise((resolve) => {
			this.#transitionDone.push(resolve);
			this.#requestFrame();
		});
	}

	#requestFrame(): void {
		if (this.#frameRequest === 0 && this.isConnected) {
			this.#frameRequest = requestAnimationFrame(() => {
				this.#frameRequest = 0;
				this.#step();
			});
		}
	}

	// One frame of the camera's transition and of the animation, and the next while either moves.
	#step(): void {
		const t = now();
		const transition = this.#transition;
		if (transition !== null) {
			this.#apply(transition.at(t));
			// A listener of stm-camerachange may have started another move.
			if (this.#transition === transition && transition.isDone(t)) {
				this.#finishTransition();
			}
		}

		this.#showPlayer(t);
		if (this.#transition !== null || this.#player?.timing.isPlaying) {
			this.#requestFrame();
		}
	}

	// Shows the frame the kernel gives for the clock, and fires the events of what changed since the last.
	#showPlayer(t: number): void {
		const player = this.#player;
		const next = player === null ? null : (player.show(player.timing.tick(t)), player.state());
		const last = this.#animationState;
		if (next === last || (next !== null && last !== null && sameState(next, last))) {
			return;
		}

		this.#animationState = next;
		const fire = (type: string) => this.dispatchEvent(new CustomEvent<StmAnimationState | null>(type, { detail: next, bubbles: true, composed: true }));
		if (next?.step !== last?.step) {
			fire('stm-stepchange');
		}

		if ((next?.playing ?? false) !== (last?.playing ?? false)) {
			fire('stm-playstatechange');
		}

		fire('stm-animationchange');
	}

	// Plays a fresh drawing's animation once the element is in view.
	#startAutoplay(): void {
		if (this.#autoplayPending && this.#visible && this.#player !== null) {
			this.drive((timing, t) => timing.play(t));
		}
	}

	#reduced(): boolean {
		return this.#reducedOverride ?? this.#media?.matches ?? false;
	}

	readonly #onMedia = (): void => {
		const pending = this.#autoplayPending;
		this.drive((timing, t) => timing.setReducedMotion(this.#reduced(), t));
		this.#autoplayPending = pending;
	};

	readonly #onIcons = (): void => {
		if ((this.#reply?.missingIcons.length ?? 0) > 0) {
			this.#rendered = null;
			this.#queueRender();
		}
	};

	// Follows the icons of the renderer in use, and gives them the URL of the icons attribute.
	#watchIcons(): void {
		if (!this.isConnected) {
			return;
		}

		const renderer = this.renderer;
		if (this.#watched !== renderer) {
			this.#watched?.icons.removeEventListener('change', this.#onIcons);
			this.#watched = renderer;
			renderer.icons.addEventListener('change', this.#onIcons);
		}

		const url = this.getAttribute('icons');
		if (url) {
			renderer.icons.useUrl(url);
		}
	}

	// What the element asks of its renderer besides the source.
	#options(): StmRenderOptions {
		const options: StmRenderOptions = {};
		const state = this.state;
		if (state !== null && state !== '') {
			options.state = state;
		}

		if (this.allStates) {
			options.allStates = true;
		}

		const ending = this.ending;
		if (ending !== null && ending !== '') {
			options.ending = ending;
		}

		const look = this.look;
		if (look !== null && look !== '') {
			options.look = look;
		}

		if (this.collapsible) {
			options.collapsible = true;
			if (this.#closed !== null) {
				options.collapsedGroups = this.#closed;
			}
		}

		const level = this.#levelRequest;
		if (level !== null) {
			options.focus = level.focus;
			options.levelPage = level.page;
			if (level.filter !== null) {
				options.levelFilter = level.filter;
			}

			if (level.openRows !== null) {
				options.openRows = level.openRows;
			}
		}

		return options;
	}

	#finishTransition(): void {
		const done = this.#transitionDone;
		this.#transitionDone = [];
		if (this.#transition !== null) {
			this.#camera = this.#transition.to;
			this.#transition = null;
			this.#apply(this.#camera);
		}

		for (const resolve of done) {
			resolve();
		}
	}

	#setCamera(camera: Camera): void {
		this.#camera = camera;
		this.#apply(camera);
	}

	// Writes the camera group's transform, and fires stm-camerachange with the camera it shows.
	#apply(camera: Camera): void {
		const transform = `matrix(${camera.scale} 0 0 ${camera.scale} ${camera.offsetX} ${camera.offsetY})`;
		if (transform === this.#transform) {
			return;
		}

		this.#transform = transform;
		this.#group.setAttribute('transform', transform);
		this.dispatchEvent(new CustomEvent<Camera>('stm-camerachange', { detail: camera.copy(), bubbles: true, composed: true }));
	}

	#resized(viewport: ViewerSize): void {
		this.#viewport = viewport;
		if (this.#moved) {
			void this.moveCamera((_, __, ___, c) => c, { moved: true, clamp: true, own: true });
		} else {
			void this.moveCamera((d, v, l) => Camera.fit(d, v, FitPadding, l), { moved: false, animate: true, own: true });
		}
	}

	#queueRender(): void {
		if (this.#queued || !this.isConnected) {
			return;
		}

		this.#queued = true;
		queueMicrotask(() => {
			this.#queued = false;
			void this.#render();
		});
	}

	async #render(): Promise<void> {
		const source = this.source;
		if (source !== this.#renderedSource) {
			// Another source starts with the groups its own text closes.
			this.#renderedSource = source;
			this.#closed = null;
			this.#pendingToggle = null;
			this.#flown.clear();
			this.#levelRequest = null;
			this.#pendingDrill = null;
		}

		const options = this.#options();
		const key = JSON.stringify([source, options]);
		if (key === this.#rendered || !this.isConnected) {
			return;
		}

		this.#rendered = key;
		const seq = ++this.#renderSeq;
		this.setAttribute('aria-busy', 'true');
		const renderer = this.renderer;
		const base = JSON.stringify([source, { ...options, ending: undefined }]);
		let reply = await renderer.render(source, options);
		if (seq !== this.#renderSeq) {
			return;
		}

		// A drawing that names icons the Worker lacks waits a moment for the renderer's loaders, and is drawn again when
		// they bring one.
		const loading = reply.ok && reply.missingIcons.length > 0 ? renderer.icons.resolve(reply.missingIcons) : null;
		if (loading !== null) {
			const arrived = await Promise.race([loading, new Promise<null>((resolve) => setTimeout(() => resolve(null), IconWait))]);
			if (seq !== this.#renderSeq) {
				return;
			}

			if (arrived === null) {
				this.#show(reply, source, base);
				this.setAttribute('aria-busy', 'true');
			}

			const more = await loading;
			if (seq !== this.#renderSeq) {
				return;
			}

			if (more) {
				reply = await renderer.render(source, options);
				if (seq !== this.#renderSeq) {
					return;
				}
			} else if (arrived === null) {
				this.removeAttribute('aria-busy');
				return;
			}
		}

		this.#show(reply, source, base);
	}

	#show(reply: RenderReply, source: string, base: string): void {
		this.removeAttribute('aria-busy');
		if (reply.ok) {
			this.#draw(reply, source, base);
		} else {
			this.#failed(reply);
		}
	}

	#draw(reply: RenderDone, source: string, base: string): void {
		const parsed = new DOMParser().parseFromString(reply.svg, 'image/svg+xml');
		const svg = parsed.documentElement;
		if (!(svg instanceof SVGSVGElement) || parsed.getElementsByTagName('parsererror').length > 0) {
			this.#failed({ id: reply.id, ok: false, message: 'The renderer wrote an SVG the browser cannot read.', diagnostics: reply.diagnostics });
			return;
		}

		const toggle = this.#pendingToggle;
		this.#pendingToggle = null;
		this.#motions?.cancel();
		this.#motions = null;
		const pendingDrill = this.#pendingDrill;
		this.#pendingDrill = null;
		this.#drillMotions?.cancel();
		this.#drillMotions = null;
		const sameSource = source === this.#drawnSource;
		const last = this.#drawn;
		const lastLevel = last?.querySelector<SVGGElement>('g.stm-level') ?? null;
		const before = toggle !== null && last !== null && source === this.#drawnSource && reply.groups.length > 0 ? measureDrawing(last) : null;
		const drawn = document.importNode(svg, true);
		this.#frame.replaceChildren(drawn);
		const box = drawn.viewBox.baseVal;
		const diagram = box !== null && box.width > 0 && box.height > 0 ? new ViewerRect(box.x, box.y, box.width, box.height) : boundsOf(drawn);
		for (const [name, value] of [
			['x', diagram.x],
			['y', diagram.y],
			['width', diagram.width],
			['height', diagram.height],
		] as const) {
			this.#frame.setAttribute(name, String(value));
		}

		this.#drawn = drawn;
		this.#lastSvg = reply.svg;
		this.#reply = reply;
		this.#diagram = diagram;
		this.#extent = reply.level?.outline ? diagram.union(new ViewerRect(0, 0, reply.level.width, reply.level.height)) : diagram;
		this.#hits = null;
		this.#attachPlayer(drawn, source, base);
		this.#error.hidden = true;
		this.#error.textContent = '';
		const label = drawn.querySelector(':scope > title')?.textContent;
		if (label) {
			this.setAttribute('aria-label', label);
		}

		const groups = reply.groups;
		this.#collapse =
			groups.length === 0
				? null
				: new CollapseState(
						groups.map((g) => new CollapseGroup(g.id, g.parent)),
						groups.filter((g) => g.collapsed).map((g) => g.id),
					);
		const parts = groups.length === 0 ? null : measureDrawing(drawn);
		this.#setToggles(parts, reply);
		const levelChange = this.#setLevel(reply, drawn, sameSource, sameSource ? pendingDrill : null, lastLevel);
		if (toggle !== null && before !== null && parts !== null) {
			this.#playCollapse(before, parts, drawn, toggle, reply);
		} else if (sameSource && pendingDrill !== null && isInPlace(pendingDrill.move)) {
			// The camera stays where the reader has it, zoomed past the limits of a pan included.
		} else if (this.#moved) {
			void this.moveCamera((_, __, ___, c) => c, { moved: true, clamp: true, own: true });
		} else {
			void this.moveCamera((d, v, l) => Camera.fit(d, v, FitPadding, l), { moved: false, own: true });
		}

		const detail: StmRenderEventDetail = {
			svg: reply.svg,
			diagnostics: reply.diagnostics,
			animated: reply.animated,
			states: reply.states,
			state: reply.state,
			groups: reply.groups,
			level: reply.level,
		};
		// The animation's state is set before stm-render, so a host builds its controls from the controller in that event.
		this.#showPlayer(now());
		if (levelChange !== null) {
			this.dispatchEvent(new CustomEvent('stm-levelchange', { detail: levelChange, bubbles: true, composed: true }));
		}

		this.dispatchEvent(new CustomEvent('stm-render', { detail, bubbles: true, composed: true }));
		this.#startAutoplay();
	}

	// Takes the drawing's level as the drill state, makes each part that moves a button, and plays the motion of the move
	// the drawing shows, if any. The camera does not move, because every level has the same frame. It answers the
	// detail of stm-levelchange for a drawing of a move.
	#setLevel(reply: RenderDone, drawn: SVGSVGElement, sameSource: boolean, pending: PendingDrill | null, lastLevel: SVGGElement | null): StmLevelChangeEventDetail | null {
		this.classList.remove('stm-over-level');
		if (reply.level === null) {
			this.#drill = null;
			return null;
		}

		const level = diagramLevel(reply.level);
		const previous = this.#drill;
		const state =
			pending !== null ? pending.from.arrive(pending.move, level) : previous !== null && sameSource ? new DrillState(level, previous.stops) : DrillState.from(level);
		this.#drill = state;
		const marks = new Map(reply.level.outline?.rows.map((row) => [row.id, row.mark]));
		for (const element of drawn.querySelectorAll<SVGGraphicsElement>('g[id]')) {
			if (element.closest(measured) === null && state.click(element.id) !== null) {
				element.setAttribute('data-stm-drill', '');
				element.setAttribute('role', 'button');
				element.setAttribute('tabindex', '0');
				const mark = marks.get(element.id);
				if (mark === 'open' || mark === 'close') {
					element.setAttribute('aria-expanded', String(mark === 'close'));
				}
			}
		}

		if (pending === null) {
			return null;
		}

		const from = pending.from.level;
		const levelGroup = drawn.querySelector<SVGGElement>('g.stm-level');
		if (!this.#reduced() && lastLevel !== null && levelGroup !== null) {
			const slide = DrillTransition.plan(pending.move.kind, from, level);
			const rows = OutlineTransition.plan(from, level);
			if (slide.slides.length > 0 || rows.bands.length > 0) {
				// The hit index is measured before the motion starts, as for a collapse.
				this.#hits = measure(drawn);
				const serial = ++this.#drillSerial;
				this.#drillMotions = slide.slides.length > 0 ? playDrill(lastLevel, levelGroup, slide, from, level, serial) : playOutline(lastLevel, levelGroup, rows, level, serial);
			}
		}

		// A part hidden under the motion takes no focus, so the element holds it until the motion ends.
		if ((pending.focus || pending.within) && !this.matches(':focus')) {
			this.focus({ preventScroll: true });
		}

		if (pending.focus) {
			const give = () => {
				if (this.#drawn === drawn) {
					this.#focusPart(pending, state);
				}
			};
			const motions = this.#drillMotions;
			if (motions === null) {
				give();
			} else if (isInPlace(pending.move)) {
				// The row takes the focus at once unless it moves, so a second Enter reaches it during the motion.
				give();
				void motions.ended.then(() => {
					if (this.matches(':focus') && this.#root.activeElement === null) {
						give();
					}
				});
			} else {
				void motions.ended.then(give);
			}
		}

		return { level: reply.level, move: drillMoveOf(pending.move), latency: performance.now() - pending.at, duration: this.#drillMotions?.duration ?? 0 };
	}

	// Gives the focus to the part a keyboard goes on from in the new level: the row that opened or closed in place, the row
	// the trail came up through, the arrow that turned the page, or else the first part that moves.
	#focusPart(pending: PendingDrill, state: DrillState): void {
		const level = state.level;
		const kind = drillMoveOf(pending.move).kind;
		let id: string | null = null;
		if (pending.move.row !== null) {
			id = `${level.svgId}-row-${state.rowAt(pending.move.row)}`;
		} else if (kind === 'up') {
			const row = level.rows.findIndex((r) => r.focus === pending.from.level.focus);
			id = row >= 0 ? `${level.svgId}-row-${row}` : null;
		} else if (kind === 'next-page' || kind === 'previous-page') {
			id = `${level.svgId}-${kind === 'next-page' ? 'page-next' : 'page-previous'}`;
		}

		const named = id === null ? null : this.#root.getElementById(id);
		const part = named?.hasAttribute('data-stm-drill') ? named : (this.#drawn?.querySelector(`[data-stm-drill][id^="${level.svgId}-row-"]`) ?? this.#drawn?.querySelector('[data-stm-drill]'));
		if (part instanceof SVGElement) {
			part.focus({ preventScroll: true });
		} else {
			this.focus({ preventScroll: true });
		}
	}

	// The places that open and close a group: each open group's frame and each closed group's node. A keyboard reaches
	// an open group's title and a closed group's node as buttons.
	#setToggles(parts: DrawnParts | null, reply: RenderDone): void {
		this.#toggles = [];
		this.#nodeBoxes = [];
		this.classList.remove('stm-over-group');
		const root = this.#drawn?.getScreenCTM()?.inverse();
		if (parts === null || root === undefined) {
			return;
		}

		for (const group of reply.groups) {
			const part = parts.parts.get(group.id);
			if (part === undefined) {
				continue;
			}

			const element = part.label ?? part.element;
			const bounds = part.part.bounds;
			const label = part.label === null ? null : boxIn(part.label, root);
			const box = part.part.isGroup && label !== null && label.width > 0
				? bounds.union(new ViewerRect(label.x - TitlePadding, label.y - TitlePadding, label.width + 2 * TitlePadding, label.height + 2 * TitlePadding))
				: bounds;
			element.setAttribute('data-stm-group', group.id);
			element.setAttribute('role', 'button');
			element.setAttribute('tabindex', '0');
			element.setAttribute('aria-expanded', String(part.part.isGroup));
			element.setAttribute('aria-label', group.title || group.id);
			this.#toggles.push({ id: group.id, box, element });
		}

		const groups = new Set(reply.groups.map((group) => group.id));
		for (const [id, part] of parts.parts) {
			if (!part.part.isGroup && !groups.has(id)) {
				this.#nodeBoxes.push(part.part.bounds);
			}
		}
	}

	// The group whose frame or closed node is the smallest box under a pixel of the element, or null when that box is
	// another node's.
	#groupAt(point: StmPoint): string | null {
		if (this.#toggles.length === 0) {
			return null;
		}

		const p = this.cameraNow().toDiagram(point.x, point.y);
		const area = (box: ViewerRect) => box.width * box.height;
		let found: GroupToggle | null = null;
		for (const toggle of this.#toggles) {
			if (toggle.box.contains(p.x, p.y) && (found === null || area(toggle.box) < area(found.box))) {
				found = toggle;
			}
		}

		const least = found === null ? 0 : area(found.box);
		if (found === null || this.#nodeBoxes.some((box) => box.contains(p.x, p.y) && area(box) < least)) {
			return null;
		}

		return found.id;
	}

	// Plays the motion from the last drawing to this one: the camera holds the clicked title where it was, the parts
	// move as the kernel plans, and the camera brings an opened group into view by the least move, or goes back to
	// where it was before it did so when the group closes again.
	#playCollapse(before: DrawnParts, after: DrawnParts, drawn: SVGSVGElement, toggle: { group: string | null; at: number; focus: boolean }, reply: RenderDone): void {
		const partsOf = (measured: DrawnParts) => [...measured.parts.values()].map((p) => p.part);
		const plan = CollapseTransition.plan(partsOf(before), partsOf(after), toggle.group);
		this.#finishTransition();
		const camera = toggle.group === null ? this.#camera : this.#camera.holding(plan.heldFrom, plan.heldTo);
		this.#moved = true;
		this.#setCamera(camera);
		if (!this.#reduced()) {
			// The hit index is measured before the motion starts, because the browser's boxes follow a moving element.
			this.#hits = measure(drawn);
			this.#motions = playCollapse(before, after, drawn, plan);
		}

		let target = camera;
		const group = toggle.group;
		if (group === null) {
			target = Camera.fit(this.#diagram!, this.#viewport, FitPadding, this.#limits);
			this.#flown.clear();
		} else if (plan.opened !== null) {
			target = camera.reveal(plan.opened, this.#viewport, RevealPadding, this.#limits);
			if (target !== camera) {
				const at = camera.toScreen(plan.heldTo.x, plan.heldTo.y);
				this.#flown.set(group, { scale: camera.scale, x: at.x, y: at.y, moves: this.#moves });
			}
		} else {
			const flown = this.#flown.get(group);
			if (flown !== undefined && flown.moves === this.#moves) {
				target = new Camera(flown.scale, flown.x - plan.heldTo.x * flown.scale, flown.y - plan.heldTo.y * flown.scale);
			}

			this.#flown.delete(group);
		}

		if (target !== camera) {
			void this.moveCamera(() => target, { moved: true, animate: true, own: true });
		}

		if (toggle.focus && group !== null) {
			this.#toggles.find((t) => t.id === group)?.element.focus({ preventScroll: true });
		}

		const detail: StmGroupsChangeEventDetail = {
			groups: reply.groups,
			closed: reply.groups.filter((g) => g.collapsed).map((g) => g.id),
			group,
			latency: performance.now() - toggle.at,
			duration: this.#motions?.duration ?? 0,
		};
		this.dispatchEvent(new CustomEvent('stm-groupschange', { detail, bubbles: true, composed: true }));
	}

	// Gives the drawing its player. Another ending of the same source goes on from where the last drawing was, as the
	// kernel's ChooseEnding says, and a new source plays from its start once it is in view.
	#attachPlayer(drawn: SVGSVGElement, source: string, base: string): void {
		const last = this.#player;
		const fresh = source !== this.#drawnSource;
		const sameBase = base === this.#drawnBase;
		this.#drawnSource = source;
		this.#drawnBase = base;
		this.#player = null;
		const metadata = readAnimationMetadata(drawn);
		if (metadata === null) {
			this.#autoplayPending = false;
			return;
		}

		try {
			const timeline = timelineOf(metadata, false);
			const t = now();
			let timing: PlayerTiming;
			if (last !== null && sameBase) {
				timing = last.timing;
				timing.chooseEnding(timeline, t);
			} else {
				timing = new PlayerTiming(timeline, t, this.#reduced(), false);
			}

			this.#player = new StmPlayer(drawn, metadata, timing);
			if (fresh) {
				this.#autoplayPending = this.autoplay;
			}
		} catch {
			// A timeline the kernel refuses plays nothing, and the drawing shows its final state.
			this.#autoplayPending = false;
		}
	}

	#failed(reply: RenderFailed): void {
		this.#pendingDrill = null;
		this.#error.textContent = reply.message;
		this.#error.hidden = false;
		const detail: StmRenderErrorEventDetail = { message: reply.message, diagnostics: reply.diagnostics };
		this.dispatchEvent(new CustomEvent('stm-render-error', { detail, bubbles: true, composed: true }));
	}

	#pointerDown(event: PointerEvent): void {
		if (event.pointerType === 'mouse' && event.button !== 0) {
			return;
		}

		const active = this.#root.activeElement;
		if (!active?.hasAttribute('data-stm-group') && !active?.hasAttribute('data-stm-drill')) {
			this.focus({ preventScroll: true });
		}

		this.#finishTransition();
		this.setPointerCapture(event.pointerId);
		const point = this.#local(event);
		this.#down = this.#pointers.size === 0 ? { id: event.pointerId, x: point.x, y: point.y } : null;
		this.#pointers.set(event.pointerId, point);
		this.classList.add('stm-dragging');
	}

	#pointerMove(event: PointerEvent): void {
		const last = this.#pointers.get(event.pointerId);
		if (last === undefined) {
			if (this.#toggles.length > 0) {
				this.classList.toggle('stm-over-group', this.#groupAt(this.#local(event)) !== null);
			}

			if (this.#drill !== null) {
				this.classList.toggle('stm-over-level', this.#drillAt(this.#local(event)) !== null);
			}

			return;
		}

		const point = this.#local(event);
		if (this.#down !== null && Math.hypot(point.x - this.#down.x, point.y - this.#down.y) > ClickSlop) {
			this.#down = null;
		}

		if (this.#pointers.size === 1) {
			this.#pointers.set(event.pointerId, point);
			void this.moveCamera((_, __, ___, c) => c.pan(point.x - last.x, point.y - last.y), { moved: true, clamp: true });
			return;
		}

		const other = [...this.#pointers].find(([id]) => id !== event.pointerId)?.[1];
		this.#pointers.set(event.pointerId, point);
		if (other === undefined) {
			return;
		}

		// A pinch zooms by the change of the distance between the fingers about the point between them, and pans as that
		// point moves.
		const before = Math.hypot(last.x - other.x, last.y - other.y);
		const after = Math.hypot(point.x - other.x, point.y - other.y);
		const fromMiddle = { x: (last.x + other.x) / 2, y: (last.y + other.y) / 2 };
		const toMiddle = { x: (point.x + other.x) / 2, y: (point.y + other.y) / 2 };
		void this.moveCamera(
			(_, __, l, c) => (before > 0 ? c.zoomAbout(after / before, fromMiddle.x, fromMiddle.y, l) : c).pan(toMiddle.x - fromMiddle.x, toMiddle.y - fromMiddle.y),
			{ moved: true },
		);
	}

	#pointerUp(event: PointerEvent): void {
		this.#pointers.delete(event.pointerId);
		if (this.#pointers.size === 0) {
			this.classList.remove('stm-dragging');
		}

		// A press and a release in one place is a click, which opens or closes the group whose frame or closed node it is
		// on, or makes the move through levels of the part it is on, unless the host prevents its stm-click.
		const down = this.#down;
		this.#down = null;
		if (down !== null && down.id === event.pointerId && event.type === 'pointerup') {
			const point = this.#local(event);
			if (!this.#fireClick('stm-click', point, event)) {
				return;
			}

			const group = this.#groupAt(point);
			if (group !== null && this.changeGroups((state) => state.toggle(group), group)) {
				this.#toggledAt = performance.now();
			}

			if (this.drill(this.#drillAt(point))) {
				this.#toggledAt = performance.now();
			}
		}
	}

	// The move through levels of the part under a pixel of the element, or null.
	#drillAt(point: StmPoint): DrillMove | null {
		const id = this.#drill === null ? null : this.controller.idAt(point);
		return id === null ? null : (this.#drill?.click(id) ?? null);
	}

	// The back button of a mouse goes up a level rather than back in the page's history.
	#mouseBack(event: MouseEvent): void {
		if (event.button === 3 && this.#drill?.canGoUp) {
			event.preventDefault();
			this.drill(this.#drill.up());
		}
	}

	// The element's own listener runs before a host's listener on the element, so a host stops the zoom through a
	// cancelable stm-dblclick rather than by preventing the dblclick.
	#doubleClick(event: MouseEvent): void {
		event.preventDefault();
		const p = this.#local(event);
		if (!this.#fireClick('stm-dblclick', p, event)) {
			return;
		}

		// The second click of a double click on a group's frame or a part that moves through levels is a click on it, not a
		// zoom.
		if (this.#groupAt(p) !== null || performance.now() - this.#toggledAt < 500) {
			return;
		}

		void this.moveCamera((_, __, l, c) => c.zoomAbout(DoubleClickZoom, p.x, p.y, l), { moved: true, animate: true });
	}

	// Fires a cancelable stm-click or stm-dblclick at a pixel of the element, and answers false when a host prevented it.
	#fireClick<E extends MouseEvent>(type: 'stm-click' | 'stm-dblclick', point: StmPoint, originalEvent: E): boolean {
		const p = this.cameraNow().toDiagram(point.x, point.y);
		const id = this.controller.idAt(point);
		const move = id === null ? null : (this.#drill?.click(id) ?? null);
		const detail: StmClickEventDetail<E> = { point, diagramPoint: { x: p.x, y: p.y }, id, drill: move === null ? null : drillMoveOf(move), originalEvent };
		return this.dispatchEvent(new CustomEvent(type, { detail, bubbles: true, composed: true, cancelable: true }));
	}

	#wheel(event: WheelEvent): void {
		const unit = event.deltaMode === WheelEvent.DOM_DELTA_LINE ? LinePixels : event.deltaMode === WheelEvent.DOM_DELTA_PAGE ? this.#viewport.height : 1;
		const dx = event.deltaX * unit;
		const dy = event.deltaY * unit;
		if (event.ctrlKey || event.metaKey) {
			event.preventDefault();
			const p = this.#local(event);
			void this.moveCamera((_, __, l, c) => c.zoomAbout(Math.exp(-dy * WheelZoomRate), p.x, p.y, l), { moved: true });
		} else if (this.#focused()) {
			event.preventDefault();
			void this.moveCamera((_, __, ___, c) => c.pan(-dx, -dy), { moved: true, clamp: true });
		}
	}

	#key(event: KeyboardEvent): void {
		if (event.altKey || event.ctrlKey || event.metaKey) {
			return;
		}

		const active = this.#root.activeElement;
		const focused = active?.getAttribute('data-stm-group') ?? null;
		if (focused !== null && (event.key === 'Enter' || event.key === ' ')) {
			event.preventDefault();
			this.changeGroups((state) => state.toggle(focused), focused, true);
			return;
		}

		const drill = this.#drill;
		if (drill !== null) {
			const part = active?.hasAttribute('data-stm-drill') ? active.id : null;
			const move =
				part !== null && (event.key === 'Enter' || event.key === ' ')
					? drill.click(part)
					: event.key === 'Escape' || event.key === 'Backspace' || event.key === 'BrowserBack'
						? drill.up()
						: event.key === 'PageDown'
							? drill.nextPage()
							: event.key === 'PageUp'
								? drill.previousPage()
								: null;
			if (move !== null) {
				event.preventDefault();
				this.drill(move, active !== null);
				return;
			}
		}

		const pan = event.shiftKey ? ShiftArrowPan : ArrowPan;
		switch (event.key) {
			case '+':
			case '=':
				this.controller.zoomBy(StepZoom);
				break;
			case '-':
			case '_':
				this.controller.zoomBy(1 / StepZoom);
				break;
			case '0':
				void this.controller.fit();
				break;
			case 'ArrowLeft':
				this.controller.panBy(pan, 0);
				break;
			case 'ArrowRight':
				this.controller.panBy(-pan, 0);
				break;
			case 'ArrowUp':
				this.controller.panBy(0, pan);
				break;
			case 'ArrowDown':
				this.controller.panBy(0, -pan);
				break;
			default:
				return;
		}

		event.preventDefault();
	}

	#focused(): boolean {
		return this.matches(':focus');
	}

	#local(event: MouseEvent): StmPoint {
		const box = this.getBoundingClientRect();
		return { x: event.clientX - box.left, y: event.clientY - box.top };
	}
}

/** Defines <stm-diagram>, or the name given, unless the name is defined already. */
export function defineStmDiagram(name = 'stm-diagram'): void {
	if (!customElements.get(name)) {
		customElements.define(name, name === 'stm-diagram' ? StmDiagramElement : class extends StmDiagramElement {});
	}
}

declare global {
	interface HTMLElementTagNameMap {
		'stm-diagram': StmDiagramElement;
	}
}

/** The text without its first and last blank lines, and without the leading spaces and tabs its other lines share. */
export function dedent(text: string): string {
	const lines = text.split('\n');
	while (lines.length > 0 && lines[0]!.trim() === '') {
		lines.shift();
	}

	while (lines.length > 0 && lines[lines.length - 1]!.trim() === '') {
		lines.pop();
	}

	let indent: string | null = null;
	for (const line of lines) {
		if (line.trim() === '') {
			continue;
		}

		let end = 0;
		while (end < line.length && (line[end] === ' ' || line[end] === '\t')) {
			end++;
		}

		const lead = line.slice(0, end);
		if (indent === null) {
			indent = lead;
		} else {
			let shared = 0;
			while (shared < indent.length && shared < lead.length && indent[shared] === lead[shared]) {
				shared++;
			}

			indent = indent.slice(0, shared);
		}
	}

	const cut = indent?.length ?? 0;
	return lines.map((line) => line.slice(Math.min(cut, line.length - line.trimStart().length))).join('\n') + (lines.length > 0 ? '\n' : '');
}

function now(): number {
	return performance.now() / 1000;
}

function sameState(a: StmAnimationState, b: StmAnimationState): boolean {
	return (
		a.step === b.step &&
		a.stepCount === b.stepCount &&
		a.playing === b.playing &&
		a.reducedMotion === b.reducedMotion &&
		a.canGoPrevious === b.canGoPrevious &&
		a.canGoNext === b.canGoNext &&
		a.caption === b.caption &&
		a.ending === b.ending
	);
}

/**
 * The box of a drawing with no viewBox, from its origin to the far corner of what the browser draws, since its user
 * units start at the frame's corner.
 */
function boundsOf(svg: SVGSVGElement): ViewerRect {
	try {
		const box = svg.getBBox();
		return new ViewerRect(0, 0, Math.max(box.x + box.width, 0), Math.max(box.y + box.height, 0));
	} catch {
		return new ViewerRect(0, 0, 0, 0);
	}
}

/**
 * The hit index of a drawing: each element with an id, in drawing order, with the box the browser measures for it in
 * the drawing's viewBox units. Neither RenderedSvg nor AnimatedSvg gives an element's bounds, so the viewer measures
 * them.
 */
function measure(svg: SVGSVGElement): HitIndex {
	const targets: HitTarget[] = [];
	const root = svg.getScreenCTM()?.inverse();
	if (root === undefined) {
		return new HitIndex(targets);
	}

	for (const element of svg.querySelectorAll<SVGGraphicsElement>('[id]')) {
		if (!(element instanceof SVGGraphicsElement) || element.closest(measured) !== null) {
			continue;
		}

		const bounds = boxIn(element, root);
		if (bounds !== null) {
			targets.push(new HitTarget(element.id, bounds));
		}
	}

	return new HitIndex(targets);
}
