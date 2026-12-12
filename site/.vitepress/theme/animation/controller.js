// @ts-check
// Plays, pauses, seeks and steps the animation of STM's stylesheet output through the Web Animations API, as
// docs/animation.md's "The stylesheet output" sets out. It imports nothing, so any host can use it.

/**
 * A step of the `metadata` element, as `docs/animation/manifest.schema.json` defines it.
 * @typedef {object} AnimationStep
 * @property {number} begin Seconds from the start of the cycle.
 * @property {number} end Seconds from the start of the cycle.
 * @property {string} label The step's caption.
 * @property {string | null} from The source id of the start of the step's first travel, or the mark's `from`.
 * @property {string | null} to The source id of the end of the step's first travel, or the mark's `to`.
 */

/**
 * The JSON of the stylesheet output's `metadata` element with the class `stm-animation`.
 * @typedef {object} AnimationMetadata
 * @property {1} version
 * @property {number} duration The cycle's length in seconds.
 * @property {boolean} autoplay Whether the diagram plays when it is shown.
 * @property {boolean} loop Whether the cycle repeats from `intro` after `hold`.
 * @property {number} hold The seconds the final state stays before a loop repeats.
 * @property {number} intro The end of the steps that play once, before the ones a loop repeats, or 0.
 * @property {AnimationStep[]} steps At least one, in time order, without gaps.
 * @property {Record<string, string>} names The label of each id a step's `from` or `to` names.
 */

/**
 * @typedef {object} ControllerOptions
 * @property {boolean} [reducedMotion] Whether to step without motion. Left out, the controller follows the
 *   `prefers-reduced-motion: reduce` media query.
 * @property {boolean} [autoplay] Whether to play when the controller attaches. Left out, the metadata's `autoplay`.
 */

/**
 * What a control bar shows. The controller replaces the object when one of its members changes.
 * @typedef {object} AnimationState
 * @property {number} step The index of the current step, from 0.
 * @property {number} stepCount
 * @property {boolean} playing
 * @property {boolean} reducedMotion
 * @property {boolean} canGoPrevious Whether a step ends before the current time.
 * @property {boolean} canGoNext Whether a step ends after the current time.
 * @property {string} caption "Step n of m: from → to · label", or the caption alone for an animation of one step, as
 *   {@link stepCaption} writes it.
 */

/**
 * The part of a `CSSAnimation` the controller uses.
 * @typedef {object} PlayableAnimation
 * @property {string} [animationName]
 * @property {number | null} currentTime Milliseconds.
 * @property {{ getTiming(): { delay?: number } } | null} effect
 * @property {() => void} play
 * @property {() => void} pause
 * @property {(type: string, listener: (event: Event) => void) => void} addEventListener
 * @property {(type: string, listener: (event: Event) => void) => void} removeEventListener
 */

/**
 * The part of an `SVGSVGElement` the controller uses.
 * @typedef {object} AnimatedSvg
 * @property {string} id
 * @property {(selector: string) => { textContent: string | null } | null} querySelector
 * @property {(options: { subtree: boolean }) => PlayableAnimation[]} getAnimations
 */

// Seconds. Keyframe percentages are rounded down to a millionth of the cycle.
const epsilon = 1e-4

/**
 * Reads the animation of an SVG of STM's stylesheet output.
 * @param {AnimatedSvg | null | undefined} svg
 * @returns {AnimationMetadata | null} The metadata, or null when the SVG has none or it cannot be read.
 */
export function readAnimationMetadata(svg) {
	const text = svg?.querySelector(':scope > metadata.stm-animation')?.textContent
	if (!text) return null
	let value
	try {
		value = JSON.parse(text)
	} catch {
		return null
	}
	if (value?.version !== 1 || !(value.duration > 0) || !Array.isArray(value.steps) || value.steps.length === 0) return null
	const intro = typeof value.intro === 'number' && value.intro > 0 && value.intro < value.duration ? value.intro : 0
	return {
		version: 1,
		duration: value.duration,
		autoplay: value.autoplay === true,
		loop: value.loop === true,
		hold: typeof value.hold === 'number' && value.hold > 0 ? value.hold : 0,
		intro,
		steps: value.steps,
		names: value.names ?? {},
	}
}

/**
 * The caption of a step: "Step n of m", then the ends of its travel by their names and its label, as
 * "Step 2 of 7: Browser → API gateway · POST /login". A label that repeats the ends is left out. An animation of one
 * step has no count, so its caption is the ends and the label alone.
 * @param {AnimationMetadata} metadata
 * @param {number} index The step's index, from 0.
 * @returns {string}
 */
export function stepCaption(metadata, index) {
	const step = metadata.steps[index]
	if (!step) return ''
	const name = (/** @type {string} */ id) => metadata.names[id] ?? id
	const route = step.from && step.to ? `${name(step.from)} → ${name(step.to)}` : ''
	const detail = [route, step.label === route ? '' : step.label].filter(Boolean).join(' · ')
	if (metadata.steps.length === 1) return detail
	return `Step ${index + 1} of ${metadata.steps.length}${detail ? `: ${detail}` : ''}`
}

/**
 * The step a time of the cycle is in. A step's end belongs to it, so a seek to a step's end shows that step.
 * @param {AnimationStep[]} steps
 * @param {number} time Seconds.
 * @returns {number}
 */
export function stepAt(steps, time) {
	const index = steps.findIndex(step => time <= step.end + epsilon)
	return index < 0 ? steps.length - 1 : index
}

/**
 * The animations of an SVG's scoped `@keyframes` rules, named `<svg id>-stm-anim-<k>`. mermaid's own edge animations
 * are not among them.
 * @param {AnimatedSvg} svg
 * @returns {PlayableAnimation[]}
 */
export function animationsOf(svg) {
	const prefix = `${svg.id}-stm-anim-`
	return svg.getAnimations({ subtree: true }).filter(a => typeof a.animationName === 'string' && a.animationName.startsWith(prefix))
}

const delayOf = (/** @type {PlayableAnimation} */ animation) => animation.effect?.getTiming().delay ?? 0

/**
 * Drives the animation of one SVG of STM's stylesheet output. It plays from the start when it attaches when the
 * metadata's `autoplay` or the options ask, and otherwise starts paused at the final state. Play runs the cycle from
 * its start, or from where Pause left it. When `loop` is true, the final state stays for `hold`, and the cycle plays
 * again from `intro`, so the steps before it play once. Next and previous seek to the end of the next or the previous
 * step and pause. With reduced motion, Play jumps from step end to step end, holding each step for its duration, and
 * loops the same way, and nothing moves.
 *
 * It dispatches `stepchange` when the current step changes, `playstatechange` when it starts or stops playing, and
 * `change` after either or any other member of {@link AnimationState} changes. Each event's `detail` is the state.
 */
export class AnimationController extends EventTarget {
	/** @type {AnimatedSvg} */ #svg
	/** @type {AnimationMetadata} */ #metadata
	/** @type {boolean} */ #reduced
	/** @type {MediaQueryList | null} */ #media = null
	#playing = false
	// The time of the cycle while paused, and while playing with reduced motion.
	#time = 0
	// Where the clock started while playing, for an SVG whose animations the browser does not give.
	#clock = { at: 0, time: 0 }
	/** @type {ReturnType<typeof setTimeout> | undefined} */ #timer
	/** @type {Set<PlayableAnimation>} */ #pending = new Set()
	#animated = false
	/** @type {Set<PlayableAnimation>} */ #listened = new Set()
	/** @type {AnimationState} */ #state
	#destroyed = false

	/**
	 * A controller for the SVG, or null when the SVG has no animation metadata.
	 * @param {AnimatedSvg | null | undefined} svg
	 * @param {ControllerOptions} [options]
	 * @returns {AnimationController | null}
	 */
	static attach(svg, options = {}) {
		const metadata = readAnimationMetadata(svg)
		return svg && metadata ? new AnimationController(svg, metadata, options) : null
	}

	/**
	 * @param {AnimatedSvg} svg
	 * @param {AnimationMetadata} metadata
	 * @param {ControllerOptions} [options]
	 */
	constructor(svg, metadata, options = {}) {
		super()
		this.#svg = svg
		this.#metadata = metadata
		if (options.reducedMotion === undefined) {
			this.#media = globalThis.matchMedia?.('(prefers-reduced-motion: reduce)') ?? null
			this.#reduced = this.#media?.matches ?? false
			this.#media?.addEventListener('change', this.#onMedia)
		} else {
			this.#reduced = options.reducedMotion
		}
		this.#time = metadata.duration
		this.#frame(metadata.duration)
		this.#state = this.#snapshot()
		if (options.autoplay ?? metadata.autoplay) this.play()
	}

	/** @returns {AnimationMetadata} */
	get metadata() {
		return this.#metadata
	}

	/** @returns {AnimationStep[]} */
	get steps() {
		return this.#metadata.steps
	}

	/** @returns {AnimationState} */
	get state() {
		return this.#state
	}

	/** @returns {number} The index of the current step, from 0. */
	get step() {
		return this.#state.step
	}

	/** @returns {boolean} */
	get playing() {
		return this.#playing
	}

	/** @returns {boolean} */
	get reducedMotion() {
		return this.#reduced
	}

	/** @returns {number} The current time of the cycle in seconds. */
	get time() {
		if (!this.#playing || this.#reduced) return this.#time
		for (const animation of animationsOf(this.#svg)) {
			if (typeof animation.currentTime === 'number') return this.#clamp((animation.currentTime - delayOf(animation)) / 1000)
		}
		return this.#clamp(this.#clock.time + (Date.now() - this.#clock.at) / 1000)
	}

	/**
	 * Calls the listener with the state on each `change`, as React's `useSyncExternalStore` subscribes.
	 * @param {(state: AnimationState) => void} listener
	 * @returns {() => void} Removes the listener.
	 */
	subscribe(listener) {
		const handler = (/** @type {Event} */ event) => listener(/** @type {CustomEvent<AnimationState>} */ (event).detail)
		this.addEventListener('change', handler)
		return () => this.removeEventListener('change', handler)
	}

	/** Plays from the current time, or from the start when the cycle is at its end. */
	play() {
		if (this.#playing || this.#destroyed) return
		let time = this.#time
		if (time >= this.#metadata.duration - epsilon) time = 0
		this.#playing = true
		if (this.#reduced) this.#showStep(this.#reducedStart(time))
		else this.#run(time)
		this.#update()
	}

	/** Stops where the cycle is. */
	pause() {
		if (!this.#playing) return
		const animations = animationsOf(this.#svg)
		for (const animation of animations) animation.pause()
		const time = this.time
		this.#stop()
		this.#time = time
		this.#frame(time)
		this.#update()
	}

	/** Plays when paused and pauses when playing. */
	toggle() {
		if (this.#playing) this.pause()
		else this.play()
	}

	/**
	 * Shows the frame at a time of the cycle, paused.
	 * @param {number} time Seconds, clamped to the cycle.
	 */
	seek(time) {
		if (this.#destroyed) return
		const t = this.#clamp(Number.isFinite(time) ? time : 0)
		this.#stop()
		this.#time = t
		this.#frame(t)
		this.#update()
	}

	/**
	 * Seeks to the end of a step and pauses.
	 * @param {number} index The step's index, from 0.
	 */
	goToStep(index) {
		const step = this.#metadata.steps[index]
		if (step) this.seek(step.end)
	}

	/**
	 * Seeks to the first step end after the current time and pauses.
	 * @returns {boolean} False when no step ends after it, and nothing changed.
	 */
	nextStep() {
		const time = this.time
		const step = this.#metadata.steps.find(s => s.end > time + epsilon)
		if (!step) return false
		this.seek(step.end)
		return true
	}

	/**
	 * Seeks to the last step end before the current time and pauses.
	 * @returns {boolean} False when no step ends before it, and nothing changed.
	 */
	previousStep() {
		const time = this.time
		const step = this.#metadata.steps.findLast(s => s.end < time - epsilon)
		if (!step) return false
		this.seek(step.end)
		return true
	}

	/**
	 * Steps with or without motion from now on, in place of the media query. A diagram that plays is paused.
	 * @param {boolean} value
	 */
	setReducedMotion(value) {
		this.#media?.removeEventListener('change', this.#onMedia)
		this.#media = null
		this.#changeReduced(value)
	}

	/** Stops the timers and lets go of the SVG's animations and the media query. The animations stay where they are. */
	destroy() {
		if (this.#destroyed) return
		this.#stop()
		for (const animation of this.#listened) animation.removeEventListener('finish', this.#onFinish)
		this.#listened.clear()
		this.#media?.removeEventListener('change', this.#onMedia)
		this.#media = null
		this.#destroyed = true
	}

	#onMedia = () => {
		if (this.#media) this.#changeReduced(this.#media.matches)
	}

	/** @param {boolean} value */
	#changeReduced(value) {
		if (value === this.#reduced) return
		this.pause()
		this.#reduced = value
		this.#update()
	}

	/** @param {number} time */
	#clamp(time) {
		return Math.min(Math.max(time, 0), this.#metadata.duration)
	}

	/** @param {number} time */
	#frame(time) {
		for (const animation of animationsOf(this.#svg)) {
			animation.pause()
			animation.currentTime = time * 1000 + delayOf(animation)
		}
	}

	#stop() {
		clearTimeout(this.#timer)
		this.#timer = undefined
		this.#pending.clear()
		this.#playing = false
	}

	/** @param {number} time */
	#run(time) {
		clearTimeout(this.#timer)
		this.#time = time
		const animations = animationsOf(this.#svg)
		this.#animated = animations.length > 0
		this.#pending = new Set(animations)
		for (const animation of animations) {
			if (!this.#listened.has(animation)) {
				animation.addEventListener('finish', this.#onFinish)
				this.#listened.add(animation)
			}
			// play() moves a time before 0 to 0, which the cycle's negative delay makes its end, so the seek follows it.
			animation.play()
			animation.currentTime = time * 1000 + delayOf(animation)
		}
		this.#clock = { at: Date.now(), time }
		this.#tick()
	}

	// Moves the current step on at each step end while the animations play.
	#tick = () => {
		if (!this.#playing || this.#reduced) return
		const time = this.time
		this.#update()
		if (!this.#animated && time >= this.#metadata.duration - epsilon) {
			this.#finish()
			return
		}
		const steps = this.#metadata.steps
		const index = stepAt(steps, time)
		if (index === steps.length - 1 && this.#animated) return
		this.#timer = setTimeout(this.#tick, Math.max(1, (steps[index].end - time) * 1000 + 1))
	}

	#onFinish = (/** @type {Event} */ event) => {
		if (!this.#playing || this.#reduced) return
		if (!this.#pending.delete(/** @type {PlayableAnimation} */ (event.target)) || this.#pending.size > 0) return
		this.#finish()
	}

	/** @param {number} time */
	#reducedStart(time) {
		if (time <= epsilon) return 0
		const index = this.#metadata.steps.findIndex(s => s.end > time + epsilon)
		return index < 0 ? 0 : index
	}

	/** @param {number} index */
	#showStep(index) {
		const step = this.#metadata.steps[index]
		this.#time = step.end
		this.#frame(step.end)
		this.#update()
		this.#timer = setTimeout(() => {
			if (!this.#playing) return
			if (index + 1 < this.#metadata.steps.length) this.#showStep(index + 1)
			else this.#finish()
		}, (step.end - step.begin) * 1000)
	}

	// The cycle reached its end while playing: it waits `hold` and starts again from `intro` when it loops, and stops
	// otherwise.
	#finish() {
		clearTimeout(this.#timer)
		const { duration, intro, steps } = this.#metadata
		this.#time = duration
		if (this.#metadata.loop) {
			this.#update()
			this.#timer = setTimeout(() => {
				if (!this.#playing) return
				if (this.#reduced) this.#showStep(Math.max(0, steps.findIndex(s => s.begin >= intro - epsilon)))
				else this.#run(intro)
				this.#update()
			}, this.#metadata.hold * 1000)
			return
		}
		this.#stop()
		this.#frame(duration)
		this.#update()
	}

	/** @returns {AnimationState} */
	#snapshot() {
		const time = this.time
		const steps = this.#metadata.steps
		const step = stepAt(steps, time)
		return Object.freeze({
			step,
			stepCount: steps.length,
			playing: this.#playing,
			reducedMotion: this.#reduced,
			canGoPrevious: steps.some(s => s.end < time - epsilon),
			canGoNext: steps.some(s => s.end > time + epsilon),
			caption: stepCaption(this.#metadata, step),
		})
	}

	#update() {
		const before = this.#state
		const after = this.#snapshot()
		const keys = /** @type {(keyof AnimationState)[]} */ (Object.keys(after))
		if (before && keys.every(key => before[key] === after[key])) return
		this.#state = after
		if (!before) return
		if (after.step !== before.step) this.dispatchEvent(new CustomEvent('stepchange', { detail: after }))
		if (after.playing !== before.playing) this.dispatchEvent(new CustomEvent('playstatechange', { detail: after }))
		this.dispatchEvent(new CustomEvent('change', { detail: after }))
	}
}
