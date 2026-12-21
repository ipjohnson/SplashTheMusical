// The animation of one drawing of STM's stylesheet output, as docs/animation.md's "The stylesheet output" sets out. The
// timing is the viewer kernel's PlayerTiming. This file reads the drawing's metadata element and shows the frame at a
// time of the cycle through the Web Animations API.
import { PlayerEnding, PlayerStep, PlayerTimeline, PlayerTiming } from 'splash-the-musical/viewer';

/** A step of an animation, as docs/animation/metadata.schema.json defines it. Times are seconds from the cycle's start. */
export interface StmAnimationStep {
	begin: number;
	end: number;
	/** The step's caption. */
	label: string;
	/** The source id of the start of the step's first travel, or null. */
	from: string | null;
	/** The source id of the end of the step's first travel, or null. */
	to: string | null;
}

/** An ending of an animation with endings. */
export interface StmAnimationEnding {
	name: string;
	/** The end of the steps every ending shares, in seconds. */
	begin: number;
}

/** The JSON of the stylesheet output's metadata element with the class stm-animation. */
export interface StmAnimationMetadata {
	duration: number;
	loop: boolean;
	hold: number;
	intro: number;
	steps: StmAnimationStep[];
	/** The label of each id a step's from or to names. */
	names: Record<string, string>;
	/** Every ending in source order, and empty for an animation without endings. */
	endings: StmAnimationEnding[];
	/** The index in endings of the ending the drawing plays, or -1. */
	ending: number;
}

/** What a control bar shows of an animation. The element replaces the object when one of its members changes. */
export interface StmAnimationState {
	/** The index of the current step, from 0. */
	step: number;
	stepCount: number;
	playing: boolean;
	reducedMotion: boolean;
	/** Whether a step ends before the current time. */
	canGoPrevious: boolean;
	/** Whether a step ends after the current time. */
	canGoNext: boolean;
	/** "Step n of m: from → to · label", or the caption alone for an animation of one step. */
	caption: string;
	/** The name of the ending played, or null for an animation without endings. */
	ending: string | null;
}

/** The animation of a drawing of STM's stylesheet output, or null when it has none or it cannot be read. */
export function readAnimationMetadata(svg: Element): StmAnimationMetadata | null {
	const text = svg.querySelector(':scope > metadata.stm-animation')?.textContent;
	if (!text) {
		return null;
	}

	let value: Record<string, unknown>;
	try {
		value = JSON.parse(text) as Record<string, unknown>;
	} catch {
		return null;
	}

	const duration = value['duration'];
	const steps = value['steps'];
	if (value['version'] !== 1 || typeof duration !== 'number' || !(duration > 0) || !Array.isArray(steps) || steps.length === 0) {
		return null;
	}

	const number = (member: string) => (typeof value[member] === 'number' ? (value[member] as number) : 0);
	const endings = Array.isArray(value['endings']) ? (value['endings'] as StmAnimationEnding[]).map((e) => ({ name: e.name, begin: e.begin })) : [];
	const ending = typeof value['ending'] === 'number' && value['ending'] < endings.length ? value['ending'] : -1;
	return {
		duration,
		loop: value['loop'] === true,
		hold: number('hold'),
		intro: number('intro'),
		steps: steps as StmAnimationStep[],
		names: (value['names'] as Record<string, string> | undefined) ?? {},
		endings,
		ending,
	};
}

/**
 * The caption of a step: "Step n of m", then the ends of its travel by their names and its label, as
 * "Step 2 of 7: Browser → API gateway · POST /login". A label that repeats the ends is left out. An animation of one
 * step has no count.
 */
export function stepCaption(metadata: StmAnimationMetadata, index: number): string {
	const step = metadata.steps[index];
	if (!step) {
		return '';
	}

	const name = (id: string) => metadata.names[id] ?? id;
	const route = step.from && step.to ? `${name(step.from)} → ${name(step.to)}` : '';
	const detail = [route, step.label === route ? '' : step.label].filter(Boolean).join(' · ');
	if (metadata.steps.length === 1) {
		return detail;
	}

	return `Step ${index + 1} of ${metadata.steps.length}${detail ? `: ${detail}` : ''}`;
}

/** The kernel's timeline of a drawing's metadata. It throws as PlayerTimeline does on steps out of time order. */
export function timelineOf(metadata: StmAnimationMetadata, autoplay: boolean): PlayerTimeline {
	return new PlayerTimeline(
		metadata.duration,
		autoplay,
		metadata.loop,
		metadata.hold,
		metadata.intro,
		metadata.steps.map((step) => new PlayerStep(step.begin, step.end)),
		metadata.endings.map((ending) => new PlayerEnding(ending.name, ending.begin)),
		metadata.ending,
	);
}

/** The animation of one drawing: its metadata, the kernel's timing of it, and the frame the drawing shows. */
export class StmPlayer {
	readonly metadata: StmAnimationMetadata;
	readonly timing: PlayerTiming;
	readonly #svg: SVGSVGElement;
	#animations: { animation: Animation; delay: number }[] = [];
	#shown = Number.NaN;

	constructor(svg: SVGSVGElement, metadata: StmAnimationMetadata, timing: PlayerTiming) {
		this.#svg = svg;
		this.metadata = metadata;
		this.timing = timing;
	}

	/** What a control bar shows now. */
	state(): StmAnimationState {
		const { timing, metadata } = this;
		const step = timing.currentStep;
		return {
			step,
			stepCount: metadata.steps.length,
			playing: timing.isPlaying,
			reducedMotion: timing.reducedMotion,
			canGoPrevious: timing.canGoPrevious,
			canGoNext: timing.canGoNext,
			caption: stepCaption(metadata, step),
			ending: metadata.endings[metadata.ending]?.name ?? null,
		};
	}

	/**
	 * Shows the frame at a time of the cycle: each animation of the drawing's scoped keyframes, paused, at the time plus
	 * its delay. mermaid's own edge animations are not among them.
	 */
	show(time: number): void {
		if (time === this.#shown && this.#animations.length > 0) {
			return;
		}

		if (this.#animations.length === 0) {
			// The browser gives the animations of a drawing only once it is in a rendered tree.
			const prefix = `${this.#svg.id}-stm-anim-`;
			for (const animation of this.#svg.getAnimations({ subtree: true })) {
				if (animation instanceof CSSAnimation && animation.animationName.startsWith(prefix)) {
					animation.pause();
					this.#animations.push({ animation, delay: animation.effect?.getTiming().delay ?? 0 });
				}
			}
		}

		for (const { animation, delay } of this.#animations) {
			animation.currentTime = time * 1000 + delay;
		}

		this.#shown = time;
	}
}
