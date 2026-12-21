// The custom element <stm-diagram>. It handles input, frame ticks and drawing. Every camera and hit-test answer comes
// from the viewer kernel of splash-the-musical/viewer, as docs/viewers.md says.
import { Camera, CameraEasing, CameraLimits, CameraTransition, HitIndex, HitTarget, ViewerRect, ViewerSize } from 'splash-the-musical/viewer';
import type { RenderDone, RenderFailed, StmDiagnostic } from './protocol.ts';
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
	states: string[];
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
 * or stm-render-error after each source.
 */
export class StmDiagramElement extends HTMLElement {
	static readonly observedAttributes = ['source'];

	readonly controller = new StmDiagramController(this);
	readonly #root: ShadowRoot;
	readonly #group: SVGGElement;
	readonly #frame: SVGSVGElement;
	readonly #error: HTMLElement;
	readonly #limits = CameraLimits.default_;
	readonly #pointers = new Map<number, StmPoint>();
	#sourceProperty: string | null = null;
	#renderer: StmRenderer | null = null;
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
		this.#queueRender();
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
		this.#queueRender();
	}

	disconnectedCallback(): void {
		this.#resize?.disconnect();
		this.#text?.disconnect();
		this.#resize = null;
		this.#text = null;
		this.#finishTransition();
	}

	attributeChangedCallback(): void {
		this.#queueRender();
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
		if (!animate || reducedMotion()) {
			this.#setCamera(to);
			return Promise.resolve();
		}

		this.#transition = new CameraTransition(from, to, now(), CameraTransition.DefaultDuration, CameraEasing.EaseOut);
		return new Promise((resolve) => {
			this.#transitionDone.push(resolve);
			this.#frameRequest = requestAnimationFrame(() => this.#tick());
		});
	}

	#tick(): void {
		const transition = this.#transition;
		if (transition === null) {
			return;
		}

		const t = now();
		this.#apply(transition.at(t));
		if (transition.isDone(t)) {
			this.#finishTransition();
		} else {
			this.#frameRequest = requestAnimationFrame(() => this.#tick());
		}
	}

	#finishTransition(): void {
		if (this.#transition !== null) {
			cancelAnimationFrame(this.#frameRequest);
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
		if (source === this.#rendered || !this.isConnected) {
			return;
		}

		this.#rendered = source;
		const seq = ++this.#renderSeq;
		this.setAttribute('aria-busy', 'true');
		const reply = await this.renderer.render(source);
		if (seq !== this.#renderSeq) {
			return;
		}

		this.removeAttribute('aria-busy');
		if (reply.ok) {
			this.#draw(reply);
		} else {
			this.#failed(reply);
		}
	}

	#draw(reply: RenderDone): void {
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
		this.#diagram = diagram;
		this.#hits = null;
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

		const detail: StmRenderEventDetail = { svg: reply.svg, diagnostics: reply.diagnostics, animated: reply.animated, states: reply.states };
		this.dispatchEvent(new CustomEvent('stm-render', { detail, bubbles: true, composed: true }));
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

function reducedMotion(): boolean {
	return typeof matchMedia === 'function' && matchMedia('(prefers-reduced-motion: reduce)').matches;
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
