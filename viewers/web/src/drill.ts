// The moves through a diagram drawn one level at a time, such as an openapi spec, and the rows of a data document that
// open in place. The viewer kernel's DrillState gives the move of a click or a key, DrillTransition.Plan the slide from
// one level's drawing to the next, and OutlineTransition.Plan the motion of a row in place. This file turns the Worker's
// level into the kernel's DiagramLevel, and plays each plan with the Web Animations API over copies of the two drawings'
// bands.
import { DiagramBox, DiagramCrumb, DiagramLevel, DiagramLevelFilter, DiagramLevelRow, DiagramOutline, DiagramOutlineMark, DiagramOutlineRow } from 'splash-the-musical/core';
import { DrillBand, DrillMove, DrillMoveKind, DrillTransition, OutlineBandKind, OutlineTransition, type DrillPlan, type DrillState, type OutlinePlan } from 'splash-the-musical/viewer';
import type { StmBox, StmLevel, StmOutline, StmOutlineMark } from './protocol.ts';

const svgNamespace = 'http://www.w3.org/2000/svg';
const easing = 'cubic-bezier(0.4, 0, 0.2, 1)';

/** The attribute of a drawing whose motion may draw under its viewBox, as a frame that gets lower does. */
export const motionAttribute = 'data-stm-motion';

/**
 * What a move does: down to a row's level, up to a crumb's, to the next or previous page, to another filter, or opens or
 * closes a row of a data document's outline in place.
 */
export type StmDrillKind = 'down' | 'up' | 'next-page' | 'previous-page' | 'switch' | 'open-row' | 'close-row';

/** A move through levels, as the kernel's DrillMove gives it. */
export interface StmDrillMove {
	kind: StmDrillKind;
	/** The trail of the level the move draws. */
	focus: string;
	/** The page it draws, from 0. */
	page: number;
	/** The filter it draws, or null for the filter the level shows first. */
	filter: string | null;
	/** The number of levels above the one it draws. */
	depth: number;
	/** The list of open rows it draws an outline with. Left out for a level that is not an outline. */
	openRows?: string[];
	/** The trail of the row that open-row opens or close-row closes. Left out for every other move. */
	row?: string;
}

const kinds: Record<number, StmDrillKind> = {
	[DrillMoveKind.Down]: 'down',
	[DrillMoveKind.Up]: 'up',
	[DrillMoveKind.NextPage]: 'next-page',
	[DrillMoveKind.PreviousPage]: 'previous-page',
	[DrillMoveKind.Switch]: 'switch',
	[DrillMoveKind.OpenRow]: 'open-row',
	[DrillMoveKind.CloseRow]: 'close-row',
};

const marks: Record<StmOutlineMark, number> = {
	none: DiagramOutlineMark.None,
	open: DiagramOutlineMark.Open,
	close: DiagramOutlineMark.Close,
	top: DiagramOutlineMark.Top,
	up: DiagramOutlineMark.Up,
	more: DiagramOutlineMark.More,
};

export function drillMoveOf(move: DrillMove): StmDrillMove {
	const made: StmDrillMove = { kind: kinds[move.kind] ?? 'down', focus: move.focus, page: move.page, filter: move.filter, depth: move.depth };
	if (move.openRows !== null) {
		made.openRows = [...move.openRows];
	}

	if (move.row !== null) {
		made.row = move.row;
	}

	return made;
}

/** Whether a move opens or closes a row in place, which leaves the level, its page and the camera as they are. */
export function isInPlace(move: DrillMove): boolean {
	return move.kind === DrillMoveKind.OpenRow || move.kind === DrillMoveKind.CloseRow;
}

/** Whether two moves ask for the same drawing. */
export function sameDrawing(a: DrillMove, b: DrillMove): boolean {
	const key = (m: DrillMove) => JSON.stringify([m.focus, m.page, m.filter, m.openRows]);
	return key(a) === key(b);
}

/** The kernel's level of the Worker's, which crossed postMessage as a plain object. */
export function diagramLevel(level: StmLevel): DiagramLevel {
	const made = new DiagramLevel(
		level.svgId,
		level.focus,
		level.crumbs.map((c) => new DiagramCrumb(c.text, c.focus, c.page)),
		level.rows.map((r) => new DiagramLevelRow(r.name, r.focus)),
		level.filters.map((f) => new DiagramLevelFilter(f.name, [...f.rows])),
		level.filter,
		level.page,
		level.pages,
		level.rowsPerPage,
		level.width,
		level.height,
		level.barHeight,
	);
	made.outline = level.outline === null ? null : diagramOutline(level.outline);
	return made;
}

function diagramOutline(outline: StmOutline): DiagramOutline {
	const box = (b: StmBox) => new DiagramBox(b.x, b.y, b.width, b.height);
	return new DiagramOutline(
		outline.rows.map((r) => new DiagramOutlineRow(r.name, r.trail, r.indent, marks[r.mark], r.id, box(r.box), r.focus)),
		[...outline.openRows],
		box(outline.head),
		outline.height,
	);
}

/**
 * The move to the level a trail names. The trail of a crumb above the level drawn goes up to it, as toCrumb does, with
 * the page and filter it showed. Any other trail goes down to its level on its first page with its first filter. null
 * for the trail drawn.
 */
export function trailMove(state: DrillState, trail: string): DrillMove | null {
	const level = state.level;
	if (trail === level.focus) {
		return null;
	}

	const crumb = level.crumbs.findIndex((c) => c.focus === trail);
	if (crumb >= 0) {
		return state.toCrumb(crumb);
	}

	const move = new DrillMove(DrillMoveKind.Down, trail, 0, null, state.depth + 1);
	move.openRows = state.openRows;
	return move;
}

/** The copies of the two drawings' bands that move over the new drawing, and the hiding of its own bands meanwhile. */
export class DrillMotions {
	readonly #animations: Animation[] = [];
	readonly #drawn: Element | null;
	readonly #layer: SVGGElement;
	readonly #timer: ReturnType<typeof setTimeout>;
	#end: () => void = () => {};

	/** Settles when the copies have gone, at the end of the motion or when it is cancelled. */
	readonly ended = new Promise<void>((resolve) => (this.#end = resolve));

	/** seconds is the length of the motion, and drawn the drawing that may draw under its viewBox until it ends. */
	constructor(layer: SVGGElement, seconds: number, drawn: Element | null) {
		this.#layer = layer;
		this.#drawn = drawn;
		drawn?.setAttribute(motionAttribute, '');
		this.#timer = setTimeout(() => this.cancel(), seconds * 1000 + 50);
	}

	/** The milliseconds from the start to the end of the last motion. */
	get duration(): number {
		let end = 0;
		for (const animation of this.#animations) {
			end = Math.max(end, Number(animation.effect?.getComputedTiming().endTime ?? 0));
		}

		return end;
	}

	animate(element: Element, keyframes: Keyframe[], begin: number, end: number, fill: FillMode): void {
		this.#animations.push(element.animate(keyframes, { duration: Math.max(end - begin, 0) * 1000, delay: begin * 1000, easing, fill }));
	}

	/** Hides a part of the new drawing until the copies go. */
	hide(element: Element, seconds: number): void {
		this.animate(element, [{ visibility: 'hidden' }, { visibility: 'hidden' }], 0, seconds, 'forwards');
	}

	/** Ends the motion where it is going: the copies go, and the new drawing's bands show. */
	cancel(): void {
		clearTimeout(this.#timer);
		for (const animation of this.#animations) {
			animation.cancel();
		}

		this.#animations.length = 0;
		this.#layer.remove();
		this.#drawn?.removeAttribute(motionAttribute);
		this.#end();
	}
}

/**
 * Plays the slide of the plan from the level group of the old drawing to that of the new one, which is in the page. Each
 * band with a slide is drawn by a copy of its drawing's level group, clipped to the band's box, which moves and fades
 * as the slide says. The new drawing's own parts of that band are hidden until the copies go. The rest of the frame,
 * its ground, bar and outline, is the new drawing's, still. Between two outlines, whose drawings may differ in height,
 * the ground and the outline go from the old height to the new one, and nothing is drawn outside them.
 */
export function playDrill(before: SVGGElement, after: SVGGElement, plan: DrillPlan, from: DiagramLevel, to: DiagramLevel, serial: number): DrillMotions {
	const outlined = from.outline !== null && to.outline !== null;
	const layer = layerOver(after);
	const motions = new DrillMotions(layer, DrillTransition.Duration, outlined ? after.ownerSVGElement : null);
	const shown = outlined ? frameMotion(motions, layer, after, from.outline!.height, to.outline!.height, DrillTransition.Duration, serial) : layer;
	const bands = new Set<number>();
	for (const slide of plan.slides) {
		// The root of an outline has no crumbs, and its head is at the top of the frame, in the plan's bar.
		const bare = ((slide.leaving ? from : to).outline?.head.y ?? to.barHeight) < to.barHeight;
		if (bare && slide.band === DrillBand.Bar) {
			continue;
		}

		bands.add(slide.band);
		const body = bare ? plan.bar.union(plan.body) : plan.body;
		const name = `stm-drill-${serial}-${slide.band === DrillBand.Bar ? 'bar' : 'body'}${bare ? '-bare' : ''}`;
		const wrap = document.createElementNS(svgNamespace, 'g');
		wrap.setAttribute('clip-path', `url(#${clipTo(layer, name, slide.band === DrillBand.Bar ? plan.bar : body)})`);
		const copy = copyOf(slide.leaving ? before : after);
		wrap.append(copy);
		shown.append(wrap);
		motions.animate(
			copy,
			[
				{ translate: `${slide.fromX}px 0px`, opacity: slide.fromOpacity },
				{ translate: `${slide.toX}px 0px`, opacity: slide.toOpacity },
			],
			slide.begin,
			slide.end,
			'both',
		);
	}

	const bar = '.stm-level-crumbs';
	const body = '.stm-level-head, .stm-level-rows, .stm-level-pager';
	for (const part of after.children) {
		// An outline's dividers and its bar are at another height in the old drawing, or not in it, so they go with their band.
		const inBar = part.matches(bar) || (outlined && (part.matches('.stm-level-bar') || (to.outline!.head.y > 0 && dividerAt(part) === to.barHeight)));
		const inBody = !inBar && (part.matches(body) || (outlined && dividerAt(part) !== null));
		if ((inBar && bands.has(DrillBand.Bar)) || (inBody && bands.has(DrillBand.Body))) {
			motions.hide(part, DrillTransition.Duration);
		}
	}

	return motions;
}

/**
 * Plays the plan of a row of an outline that opened or closed in place, from the level group of the old drawing to that
 * of the new one, which is in the page. The rows of the plan's still boxes are the new drawing's own. Each band is a copy
 * of its drawing's level group, clipped to the band's box, which moves and fades with the clip. The rows of the new
 * drawing that a band draws are hidden until the copies go.
 */
export function playOutline(before: SVGGElement, after: SVGGElement, plan: OutlinePlan, level: DiagramLevel, serial: number): DrillMotions {
	const layer = layerOver(after);
	const motions = new DrillMotions(layer, OutlineTransition.Duration, after.ownerSVGElement);
	const shown = frameMotion(motions, layer, after, plan.fromHeight, plan.toHeight, OutlineTransition.Duration, serial);
	plan.bands.forEach((band, i) => {
		const leaving = band.kind === OutlineBandKind.Leave;
		const box = leaving ? band.from : band.to;
		const wrap = document.createElementNS(svgNamespace, 'g');
		wrap.setAttribute('clip-path', `url(#${clipTo(layer, `stm-drill-${serial}-band-${i}`, box)})`);
		wrap.append(copyOf(leaving ? before : after));
		shown.append(wrap);
		motions.animate(
			wrap,
			[
				{ translate: `0px ${band.from.y - box.y}px`, opacity: band.fromOpacity },
				{ translate: `0px ${band.to.y - box.y}px`, opacity: band.toOpacity },
			],
			band.begin,
			band.end,
			'both',
		);
	});

	const outline = level.outline;
	if (outline === null) {
		return motions;
	}

	const still = (y: number) => plan.still.some((box) => y >= box.y && y <= box.y + box.height);
	const rows = new Map(outline.rows.map((row) => [row.id, row]));
	for (const part of after.querySelectorAll(':scope > .stm-level-rows > [id]')) {
		const row = rows.get(part.id);
		if (row !== undefined && !still(row.box.y + row.box.height / 2)) {
			motions.hide(part, OutlineTransition.Duration);
		}
	}

	// The pager and the line over it are under the last row.
	const last = outline.rows[outline.rows.length - 1]?.box ?? outline.head;
	const bottom = last.y + last.height;
	if (!still((bottom + outline.height) / 2)) {
		for (const part of after.children) {
			if (part.matches('.stm-level-pager') || (dividerAt(part) ?? 0) >= bottom) {
				motions.hide(part, OutlineTransition.Duration);
			}
		}
	}

	return motions;
}

// The group that a motion's copies are drawn in, over the new drawing's level group.
function layerOver(after: SVGGElement): SVGGElement {
	const layer = document.createElementNS(svgNamespace, 'g');
	layer.setAttribute('class', 'stm-drill-ghosts');
	layer.setAttribute('aria-hidden', 'true');
	layer.setAttribute('pointer-events', 'none');
	const transform = after.getAttribute('transform');
	if (transform !== null) {
		layer.setAttribute('transform', transform);
	}

	after.after(layer);
	return layer;
}

// A copy of a drawing's level group with no id and no button in it. The outline is the new drawing's, and a copy's would
// move across the band.
function copyOf(level: SVGGElement): SVGGElement {
	const copy = level.cloneNode(true) as SVGGElement;
	copy.removeAttribute('transform');
	copy.querySelector(':scope > .stm-level-frame')?.remove();
	for (const element of [copy, ...copy.querySelectorAll('*')]) {
		for (const name of ['id', 'tabindex', 'role', 'aria-expanded', 'data-stm-drill']) {
			element.removeAttribute(name);
		}
	}

	return copy;
}

// The id of a clip of the layer with the box given, added on its first use.
function clipTo(layer: SVGGElement, id: string, box: { x: number; y: number; width: number; height: number }, radius = 0): string {
	if (layer.querySelector(`:scope > #${id}`) === null) {
		const path = document.createElementNS(svgNamespace, 'clipPath');
		path.id = id;
		const rect = document.createElementNS(svgNamespace, 'rect');
		for (const [name, value] of [
			['x', box.x],
			['y', box.y],
			['width', box.width],
			['height', box.height],
			['rx', radius],
		] as const) {
			rect.setAttribute(name, String(value));
		}

		path.append(rect);
		layer.append(path);
	}

	return id;
}

// Moves the ground and the outline of the new drawing from one height to the other, and answers the group of the layer
// whose content is clipped to what is inside the outline meanwhile.
function frameMotion(motions: DrillMotions, layer: SVGGElement, after: SVGGElement, from: number, to: number, seconds: number, serial: number): SVGGElement {
	const ground = after.querySelector<SVGRectElement>(':scope > .stm-level-ground');
	const shown = document.createElementNS(svgNamespace, 'g');
	layer.append(shown);
	if (ground === null) {
		return shown;
	}

	const inset = OutlineTransition.Outline;
	const width = ground.width.baseVal.value + 2 * ground.x.baseVal.value;
	const inner = { x: inset, y: inset, width: width - 2 * inset, height: to - 2 * inset };
	const id = clipTo(layer, `stm-drill-${serial}-frame`, inner, Math.max(ground.rx.baseVal.value - inset / 2, 0));
	shown.setAttribute('clip-path', `url(#${id})`);
	if (from !== to) {
		const rects = [ground, after.querySelector<SVGRectElement>(':scope > .stm-level-frame'), layer.querySelector<SVGRectElement>(`:scope > #${id} > rect`)];
		for (const rect of rects) {
			if (rect !== null) {
				const height = rect.height.baseVal.value;
				motions.animate(rect, [{ height: `${Math.max(height + from - to, 0)}px` }, { height: `${height}px` }], 0, seconds, 'both');
			}
		}
	}

	return shown;
}

// The y of a line of the level group that divides its parts, or null for any other part.
function dividerAt(part: Element): number | null {
	return part instanceof SVGLineElement && part.matches('.stm-level-divider') ? part.y1.baseVal.value : null;
}
