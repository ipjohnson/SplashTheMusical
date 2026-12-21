// The custom element <stm-diagram>. It handles input, frame ticks and drawing. Every camera, hit-test and playback
// answer comes from the viewer kernel of splash-the-musical/viewer, as docs/viewers.md says.
import { Camera, CameraEasing, CameraLimits, CameraTransition, HitIndex, HitTarget, PlayerTiming, ViewerRect, ViewerSize } from 'splash-the-musical/viewer';
import { StmPlayer, readAnimationMetadata, timelineOf, type StmAnimationEnding, type StmAnimationState, type StmAnimationStep } from './player.ts';
import type { RenderDone, RenderFailed, RenderReply, StmDiagnostic, StmGroup, StmRenderOptions } from './protocol.ts';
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
/** The milliseconds a first drawing waits for the icons its loaders fetch before it draws without them. */
const IconWait = 300;

const svgNamespace = 'http://www.w3.org/2000/svg';
const measured = 'defs, marker, clipPath, mask, pattern, symbol, style, title, desc, metadata';

const style = `
:host { display: block; position: relative; overflow: hidden; height: 24rem; touch-action: none; contain: content; cursor: grab; }
:host([hidden]) { display: none; }
:host(:focus-visible) { outline: 2px solid Highlight; outline-offset: -2px; }
:host(.stm-dragging) { cursor: grabbing; }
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

	/** Fits the whole diagram in the element, and fits it again on each resize until the camera moves. */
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
}

type CameraMove = (diagram: ViewerRect, viewport: ViewerSize, limits: CameraLimits, camera: Camera) => Camera;

/** Whether a move counts as the reader's, so the element stops fitting on resize, and whether it animates and clamps. */
interface CameraMoveOptions {
	moved: boolean;
	animate?: boolean;
	clamp?: boolean;
}

/**
 * Draws a Mermaid or mockup source, from its source property, its source attribute or its text content, in that
 * order. It renders in the Worker of its renderer, StmRenderer.default unless it is given another, and fires stm-render
 * or stm-render-error after each drawing. It plays the drawing's animation, and fires stm-stepchange,
 * stm-playstatechange and stm-animationchange, each with the controller's animation as its detail.
 */
export class StmDiagramElement extends HTMLElement {
	static readonly observedAttributes = ['source', 'state', 'all-states', 'ending', 'autoplay', 'icons'];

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
	#camera = Camera.identity;
	#transition: CameraTransition | null = null;
	#transitionDone: (() => void)[] = [];
	#frameRequest = 0;
	#moved = false;
	#diagram: ViewerRect | null = null;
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
		const { moved, animate = false, clamp = false } = how;
		const diagram = this.#diagram;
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
			if (transition.isDone(t)) {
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

		return options;
	}

	#finishTransition(): void {
		if (this.#transition !== null) {
			this.#camera = this.#transition.to;
			this.#apply(this.#camera);
			this.#transition = null;
		}

		const done = this.#transitionDone;
		this.#transitionDone = [];
		for (const resolve of done) {
			resolve();
		}
	}

	#setCamera(camera: Camera): void {
		this.#camera = camera;
		this.#apply(camera);
	}

	#apply(camera: Camera): void {
		this.#group.setAttribute('transform', `matrix(${camera.scale} 0 0 ${camera.scale} ${camera.offsetX} ${camera.offsetY})`);
	}

	#resized(viewport: ViewerSize): void {
		this.#viewport = viewport;
		if (this.#moved) {
			void this.moveCamera((_, __, ___, c) => c, { moved: true, clamp: true });
		} else {
			void this.controller.fit();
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
		this.#hits = null;
		this.#attachPlayer(drawn, source, base);
		this.#error.hidden = true;
		this.#error.textContent = '';
		const label = drawn.querySelector(':scope > title')?.textContent;
		if (label) {
			this.setAttribute('aria-label', label);
		}

		if (this.#moved) {
			void this.moveCamera((_, __, ___, c) => c, { moved: true, clamp: true });
		} else {
			void this.moveCamera((d, v, l) => Camera.fit(d, v, FitPadding, l), { moved: false });
		}

		const detail: StmRenderEventDetail = {
			svg: reply.svg,
			diagnostics: reply.diagnostics,
			animated: reply.animated,
			states: reply.states,
			state: reply.state,
			groups: reply.groups,
		};
		// The animation's state is set before stm-render, so a host builds its controls from the controller in that event.
		this.#showPlayer(now());
		this.dispatchEvent(new CustomEvent('stm-render', { detail, bubbles: true, composed: true }));
		this.#startAutoplay();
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
		this.#error.textContent = reply.message;
		this.#error.hidden = false;
		const detail: StmRenderErrorEventDetail = { message: reply.message, diagnostics: reply.diagnostics };
		this.dispatchEvent(new CustomEvent('stm-render-error', { detail, bubbles: true, composed: true }));
	}

	#pointerDown(event: PointerEvent): void {
		if (event.pointerType === 'mouse' && event.button !== 0) {
			return;
		}

		this.focus({ preventScroll: true });
		this.#finishTransition();
		this.setPointerCapture(event.pointerId);
		this.#pointers.set(event.pointerId, this.#local(event));
		this.classList.add('stm-dragging');
	}

	#pointerMove(event: PointerEvent): void {
		const last = this.#pointers.get(event.pointerId);
		if (last === undefined) {
			return;
		}

		const point = this.#local(event);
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
	}

	#doubleClick(event: MouseEvent): void {
		event.preventDefault();
		const p = this.#local(event);
		void this.moveCamera((_, __, l, c) => c.zoomAbout(DoubleClickZoom, p.x, p.y, l), { moved: true, animate: true });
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

		const toScreen = element.getScreenCTM();
		if (toScreen === null) {
			continue;
		}

		let box: DOMRect;
		try {
			box = element.getBBox();
		} catch {
			continue;
		}

		const toDiagram = root.multiply(toScreen);
		let bounds: ViewerRect | null = null;
		for (const [x, y] of [
			[box.x, box.y],
			[box.x + box.width, box.y],
			[box.x, box.y + box.height],
			[box.x + box.width, box.y + box.height],
		] as const) {
			const corner = new DOMPoint(x, y).matrixTransform(toDiagram);
			const point = new ViewerRect(corner.x, corner.y, 0, 0);
			bounds = bounds === null ? point : bounds.union(point);
		}

		if (bounds !== null) {
			targets.push(new HitTarget(element.id, bounds));
		}
	}

	return new HitIndex(targets);
}
