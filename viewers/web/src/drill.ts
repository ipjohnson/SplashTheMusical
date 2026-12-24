// The drill through a diagram drawn one level at a time, such as an openapi spec. The viewer kernel's DrillState gives
// the move of a click or a key, and DrillTransition.Plan the slide from one level's drawing to the next. This file turns
// the Worker's level into the kernel's DiagramLevel, and plays the plan with the Web Animations API over copies of the
// two drawings' bands.
import { DiagramCrumb, DiagramLevel, DiagramLevelFilter, DiagramLevelRow } from 'splash-the-musical/core';
import { DrillBand, DrillMove, DrillMoveKind, DrillTransition, type DrillPlan, type DrillState, type ViewerRect } from 'splash-the-musical/viewer';
import type { StmLevel } from './protocol.ts';

const svgNamespace = 'http://www.w3.org/2000/svg';
const easing = 'cubic-bezier(0.4, 0, 0.2, 1)';

/** What a move through levels does: down to a row's level, up to a crumb's, to the next or previous page, or to another filter. */
export type StmDrillKind = 'down' | 'up' | 'next-page' | 'previous-page' | 'switch';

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
}

const kinds: Record<number, StmDrillKind> = {
	[DrillMoveKind.Down]: 'down',
	[DrillMoveKind.Up]: 'up',
	[DrillMoveKind.NextPage]: 'next-page',
	[DrillMoveKind.PreviousPage]: 'previous-page',
	[DrillMoveKind.Switch]: 'switch',
};

export function drillMoveOf(move: DrillMove): StmDrillMove {
	return { kind: kinds[move.kind] ?? 'down', focus: move.focus, page: move.page, filter: move.filter, depth: move.depth };
}

/** The kernel's level of the Worker's, which crossed postMessage as a plain object. */
export function diagramLevel(level: StmLevel): DiagramLevel {
	return new DiagramLevel(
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
	return crumb >= 0 ? state.toCrumb(crumb) : new DrillMove(DrillMoveKind.Down, trail, 0, null, state.depth + 1);
}

/** The copies of the two drawings' bands that slide over the new drawing, and the hiding of its own bands meanwhile. */
export class DrillMotions {
	readonly #animations: Animation[] = [];
	readonly #layer: SVGGElement;
	readonly #timer: ReturnType<typeof setTimeout>;
	#end: () => void = () => {};

	/** Settles when the copies have gone, at the end of the slide or when it is cancelled. */
	readonly ended = new Promise<void>((resolve) => (this.#end = resolve));

	constructor(layer: SVGGElement) {
		this.#layer = layer;
		this.#timer = setTimeout(() => this.cancel(), DrillTransition.Duration * 1000 + 50);
	}

	/** The milliseconds from the start to the end of the last slide. */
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

	/** Ends the slide where it is going: the copies go, and the new drawing's bands show. */
	cancel(): void {
		clearTimeout(this.#timer);
		for (const animation of this.#animations) {
			animation.cancel();
		}

		this.#animations.length = 0;
		this.#layer.remove();
		this.#end();
	}
}

/**
 * Plays the slide of the plan from the level group of the old drawing to that of the new one, which is in the page. Each
 * band with a slide is drawn by a copy of its drawing's level group, clipped to the band's box, which moves and fades
 * as the slide says. The new drawing's own parts of that band are hidden until the copies go. The rest of the frame,
 * its ground, bar and outline, is the new drawing's, still.
 */
export function playDrill(before: SVGGElement, after: SVGGElement, plan: DrillPlan, serial: number): DrillMotions {
	const layer = document.createElementNS(svgNamespace, 'g');
	layer.setAttribute('class', 'stm-drill-ghosts');
	layer.setAttribute('aria-hidden', 'true');
	layer.setAttribute('pointer-events', 'none');
	after.after(layer);
	const motions = new DrillMotions(layer);
	const transform = after.getAttribute('transform');
	const clips = new Map<number, string>();
	const clip = (band: number, box: ViewerRect): string => {
		let id = clips.get(band);
		if (id === undefined) {
			id = `stm-drill-${serial}-${band === DrillBand.Bar ? 'bar' : 'body'}`;
			const path = document.createElementNS(svgNamespace, 'clipPath');
			path.id = id;
			const rect = document.createElementNS(svgNamespace, 'rect');
			for (const [name, value] of [
				['x', box.x],
				['y', box.y],
				['width', box.width],
				['height', box.height],
			] as const) {
				rect.setAttribute(name, String(value));
			}

			path.append(rect);
			layer.append(path);
			clips.set(band, id);
		}

		return id;
	};

	const bands = new Set<number>();
	for (const slide of plan.slides) {
		bands.add(slide.band);
		const wrap = document.createElementNS(svgNamespace, 'g');
		if (transform !== null) {
			wrap.setAttribute('transform', transform);
		}

		wrap.setAttribute('clip-path', `url(#${clip(slide.band, slide.band === DrillBand.Bar ? plan.bar : plan.body)})`);
		const copy = (slide.leaving ? before : after).cloneNode(true) as SVGGElement;
		copy.removeAttribute('transform');
		// The outline is the new drawing's, still, and a copy's would slide across the band.
		copy.querySelector(':scope > .stm-level-frame')?.remove();
		for (const element of [copy, ...copy.querySelectorAll('*')]) {
			for (const name of ['id', 'tabindex', 'role', 'data-stm-drill']) {
				element.removeAttribute(name);
			}
		}

		wrap.append(copy);
		layer.append(wrap);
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

	const hidden = [
		...(bands.has(DrillBand.Bar) ? after.querySelectorAll(':scope > .stm-level-crumbs') : []),
		...(bands.has(DrillBand.Body) ? after.querySelectorAll(':scope > .stm-level-head, :scope > .stm-level-rows, :scope > .stm-level-pager') : []),
	];
	for (const element of hidden) {
		motions.animate(element, [{ visibility: 'hidden' }, { visibility: 'hidden' }], 0, DrillTransition.Duration, 'forwards');
	}

	return motions;
}
