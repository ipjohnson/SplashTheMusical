// The motion of a click that opens or closes a group of a flowchart. The viewer kernel plans it: CollapseTransition.Plan
// gives each node and frame its motion between the old drawing and the new one. This file measures the two drawings
// and plays the plan with the Web Animations API, and moves the lines, which the kernel does not plan.
import { CollapseMotionKind, CollapsePart, CollapseTransition, ViewerPoint, ViewerRect, type CollapseMotion, type CollapsePlan } from 'splash-the-musical/viewer';

const svgNamespace = 'http://www.w3.org/2000/svg';
const easing = 'cubic-bezier(0.4, 0, 0.2, 1)';

/** A node or a group's frame of a drawing, with what the motion needs of it. */
export interface DrawnPart {
	part: CollapsePart;
	element: SVGGraphicsElement;
	/** The rectangle of an open group's frame. */
	rect: SVGGraphicsElement | null;
	/** The title of an open group's frame. */
	label: SVGGraphicsElement | null;
	/** The matrix from the element's parent to the drawing's units. */
	parent: DOMMatrix;
}

/** A line of a drawing. */
export interface DrawnEdge {
	element: SVGPathElement;
	parent: DOMMatrix;
}

/** The nodes, the frames and the lines of a drawing, each by its source id. */
export interface DrawnParts {
	parts: Map<string, DrawnPart>;
	edges: Map<string, DrawnEdge>;
}

/** The box the browser measures for an element, in the units the matrix leads to, or null for one it does not draw. */
export function boxIn(element: SVGGraphicsElement, toRoot: DOMMatrix): ViewerRect | null {
	const toScreen = element.getScreenCTM();
	if (toScreen === null) {
		return null;
	}

	let box: DOMRect;
	try {
		box = element.getBBox();
	} catch {
		return null;
	}

	const matrix = toRoot.multiply(toScreen);
	let bounds: ViewerRect | null = null;
	for (const [x, y] of [
		[box.x, box.y],
		[box.x + box.width, box.y],
		[box.x, box.y + box.height],
		[box.x + box.width, box.y + box.height],
	] as const) {
		const corner = new DOMPoint(x, y).matrixTransform(matrix);
		const point = new ViewerRect(corner.x, corner.y, 0, 0);
		bounds = bounds === null ? point : bounds.union(point);
	}

	return bounds;
}

/**
 * Measures the nodes, the frames and the lines of a drawing that is in the page. A frame's box is its rectangle's, and
 * its title is the middle of its label, which stays under the pointer through a click.
 */
export function measureDrawing(svg: SVGSVGElement): DrawnParts {
	const parts = new Map<string, DrawnPart>();
	const edges = new Map<string, DrawnEdge>();
	const toRoot = svg.getScreenCTM()?.inverse();
	if (toRoot === undefined) {
		return { parts, edges };
	}

	const parentOf = (element: Element) => {
		const parent = element.parentElement;
		const matrix = parent instanceof SVGGraphicsElement ? parent.getScreenCTM() : null;
		return matrix === null ? new DOMMatrix() : toRoot.multiply(matrix);
	};
	for (const element of svg.querySelectorAll<SVGGraphicsElement>('g.node[data-id], g.cluster[data-id]')) {
		const id = element.getAttribute('data-id')!;
		if (parts.has(id) || element.closest('.stm-ghosts') !== null) {
			continue;
		}

		const group = element.classList.contains('cluster');
		const rect = group ? element.querySelector<SVGGraphicsElement>(':scope > rect') : null;
		const label = group ? element.querySelector<SVGGraphicsElement>(':scope > .cluster-label') : null;
		const bounds = boxIn(rect ?? element, toRoot);
		if (bounds === null) {
			continue;
		}

		const labelBox = label === null ? null : boxIn(label, toRoot);
		const title = labelBox === null || !(labelBox.width > 0) ? null : new ViewerPoint(labelBox.x + labelBox.width / 2, labelBox.y + labelBox.height / 2);
		parts.set(id, { part: new CollapsePart(id, group, bounds, group ? (title ?? new ViewerPoint(bounds.x + bounds.width / 2, bounds.y)) : null), element, rect, label, parent: parentOf(element) });
	}

	for (const element of svg.querySelectorAll<SVGPathElement>('.edgePaths path[id]')) {
		if (element.closest('.stm-ghosts') === null) {
			edges.set(element.id, { element, parent: parentOf(element) });
		}
	}

	return { parts, edges };
}

/** The motions that play in a drawing, and the copies of what left it. */
export class CollapseMotions {
	readonly #animations: Animation[] = [];
	#ghosts: SVGGElement | null = null;
	#timer: ReturnType<typeof setTimeout> | undefined;

	/** The milliseconds from the start to the end of the last motion. */
	get duration(): number {
		let end = 0;
		for (const animation of this.#animations) {
			end = Math.max(end, Number(animation.effect?.getComputedTiming().endTime ?? 0));
		}

		return end;
	}

	/** How many elements move. */
	get count(): number {
		return this.#animations.length;
	}

	animate(element: Element, keyframes: Keyframe[], begin: number, end: number, fill: FillMode = 'backwards'): void {
		this.#animations.push(element.animate(keyframes, { duration: Math.max(end - begin, 0) * 1000, delay: begin * 1000, easing, fill }));
	}

	/** The group that holds the copies of what left, over the drawing, made on the first call. */
	ghosts(svg: SVGSVGElement): SVGGElement {
		if (this.#ghosts === null) {
			this.#ghosts = document.createElementNS(svgNamespace, 'g');
			this.#ghosts.setAttribute('class', 'stm-ghosts');
			this.#ghosts.setAttribute('aria-hidden', 'true');
			this.#ghosts.setAttribute('pointer-events', 'none');
			svg.append(this.#ghosts);
			this.#timer = setTimeout(() => this.#removeGhosts(), CollapseTransition.Duration * 1000 + 50);
		}

		return this.#ghosts;
	}

	/** Ends every motion where it is going, and takes the copies away. */
	cancel(): void {
		for (const animation of this.#animations) {
			animation.cancel();
		}

		this.#animations.length = 0;
		this.#removeGhosts();
	}

	#removeGhosts(): void {
		clearTimeout(this.#timer);
		this.#ghosts?.remove();
		this.#ghosts = null;
	}
}

/**
 * Plays the plan in the new drawing, which is in the page, from the measures of the old drawing and of the new one.
 * A line that keeps its commands changes shape, and the others fade: the old ones out and the new ones in.
 */
export function playCollapse(before: DrawnParts, after: DrawnParts, svg: SVGSVGElement, plan: CollapsePlan): CollapseMotions {
	const motions = new CollapseMotions();
	const shiftX = plan.heldTo.x - plan.heldFrom.x;
	const shiftY = plan.heldTo.y - plan.heldFrom.y;
	const duration = CollapseTransition.Duration;
	const copy = (element: SVGGraphicsElement, parent: DOMMatrix): { wrap: SVGGElement; clone: SVGGraphicsElement } => {
		const wrap = document.createElementNS(svgNamespace, 'g');
		wrap.setAttribute('transform', `matrix(${parent.a} ${parent.b} ${parent.c} ${parent.d} ${parent.e + shiftX} ${parent.f + shiftY})`);
		const clone = element.cloneNode(true) as SVGGraphicsElement;
		clone.removeAttribute('id');
		clone.removeAttribute('tabindex');
		wrap.append(clone);
		motions.ghosts(svg).append(wrap);
		return { wrap, clone };
	};

	for (const motion of plan.motions) {
		const now = after.parts.get(motion.id);
		const was = before.parts.get(motion.id);
		switch (motion.kind) {
			case CollapseMotionKind.Move:
				if (now !== undefined) {
					if (now.rect !== null) {
						frame(motions, now, motion, motion.from, motion.to);
					} else {
						const dx = motion.from.x + motion.from.width / 2 - (motion.to.x + motion.to.width / 2);
						const dy = motion.from.y + motion.from.height / 2 - (motion.to.y + motion.to.height / 2);
						motions.animate(now.element, [{ translate: `${dx}px ${dy}px` }, { translate: '0px 0px' }], motion.begin, motion.end);
					}
				}

				break;
			case CollapseMotionKind.Grow:
				if (now !== undefined) {
					frame(motions, now, motion, motion.from, motion.to);
				}

				break;
			case CollapseMotionKind.Appear:
				if (now !== undefined) {
					motions.animate(now.element, [{ opacity: 0 }, { opacity: 1 }], motion.begin, motion.end);
				}

				break;
			case CollapseMotionKind.Leave:
				if (was !== undefined) {
					motions.animate(copy(was.element, was.parent).wrap, [{ opacity: 1 }, { opacity: 0 }], motion.begin, motion.end, 'both');
				}

				break;
			case CollapseMotionKind.Shrink:
				if (was !== undefined) {
					const { wrap, clone } = copy(was.element, was.parent);
					const rect = clone.querySelector<SVGGraphicsElement>(':scope > rect');
					if (rect !== null) {
						// The copy's rectangle is drawn at the old box moved by the shift, which is the motion's from.
						motions.animate(rect, geometry(rect, motion.from, motion.from, motion.to), motion.begin, motion.end, 'both');
					}

					motions.animate(wrap, [{ opacity: 1 }, { opacity: 1, offset: 0.6 }, { opacity: 0 }], motion.begin, motion.end, 'both');
				}

				break;
		}
	}

	for (const [id, edge] of after.edges) {
		const old = before.edges.get(id);
		const d = edge.element.getAttribute('d') ?? '';
		const oldD = old?.element.getAttribute('d') ?? '';
		if (old !== undefined && commands(d) === commands(oldD)) {
			// The path data is in the coordinates of the line's parent, which a frame around the picture may move.
			const x = shiftX + old.parent.e - edge.parent.e;
			const y = shiftY + old.parent.f - edge.parent.f;
			motions.animate(edge.element, [{ d: `path("${oldD}")`, translate: `${x}px ${y}px` }, { d: `path("${d}")`, translate: '0px 0px' }], 0, duration);
		} else {
			motions.animate(edge.element, [{ opacity: 0 }, { opacity: 1 }], CollapseTransition.LateBegin, duration);
			if (old !== undefined) {
				const { wrap, clone } = copy(old.element, old.parent);
				clone.removeAttribute('marker-end');
				clone.removeAttribute('marker-start');
				motions.animate(wrap, [{ opacity: 0.6 }, { opacity: 0 }], 0, CollapseTransition.EarlyEnd, 'both');
			}
		}
	}

	for (const [id, old] of before.edges) {
		if (!after.edges.has(id)) {
			const { wrap, clone } = copy(old.element, old.parent);
			clone.removeAttribute('marker-end');
			clone.removeAttribute('marker-start');
			motions.animate(wrap, [{ opacity: 0.6 }, { opacity: 0 }], 0, CollapseTransition.EarlyEnd, 'both');
		}
	}

	for (const label of svg.querySelectorAll('.edgeLabels > g')) {
		motions.animate(label, [{ opacity: 0 }, { opacity: 1 }], CollapseTransition.LateBegin, duration);
	}

	return motions;
}

// Moves a frame's rectangle from one box to another, and its title with the middle of the box's top.
function frame(motions: CollapseMotions, now: DrawnPart, motion: CollapseMotion, from: ViewerRect, to: ViewerRect): void {
	if (now.rect !== null) {
		motions.animate(now.rect, geometry(now.rect, to, from, to), motion.begin, motion.end);
	}

	// The title of the group that opened is held by the camera, so it does not move. Another frame's title moves with
	// its box.
	if (now.label !== null && motion.kind === CollapseMotionKind.Move) {
		const dx = from.x + from.width / 2 - (to.x + to.width / 2);
		const dy = from.y - to.y;
		motions.animate(now.label, [{ translate: `${dx}px ${dy}px` }, { translate: '0px 0px' }], motion.begin, motion.end);
	}
}

// The keyframes that take a rectangle, drawn now at the box `drawn`, from the box `from` to the box `to`.
function geometry(rect: SVGGraphicsElement, drawn: ViewerRect, from: ViewerRect, to: ViewerRect): Keyframe[] {
	const x = Number(rect.getAttribute('x') ?? 0);
	const y = Number(rect.getAttribute('y') ?? 0);
	const at = (box: ViewerRect): Keyframe => ({
		x: `${x + box.x - drawn.x}px`,
		y: `${y + box.y - drawn.y}px`,
		width: `${Math.max(box.width, 0)}px`,
		height: `${Math.max(box.height, 0)}px`,
	});
	return [at(from), at(to)];
}

// The letters of a path's commands, which two paths share when one can change shape into the other.
function commands(d: string): string {
	let letters = '';
	for (const character of d) {
		if ((character >= 'A' && character <= 'Z') || (character >= 'a' && character <= 'z')) {
			letters += character;
		}
	}

	return letters;
}
