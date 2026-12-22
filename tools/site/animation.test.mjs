import { test, mock, beforeEach, afterEach } from 'node:test'
import assert from 'node:assert/strict'
import fs from 'node:fs'
import { AnimationController, readAnimationMetadata, stepCaption, stepAt } from '../../site/.vitepress/theme/animation/controller.js'

// The metadata of the animation guide's flowchart-steps example, which `mise run site-animation` writes with `stm render`.
const flowSvg = fs.readFileSync(new URL('./fixtures/flowchart-steps.svg', import.meta.url), 'utf8')
const flow = JSON.parse(/<metadata class="stm-animation">([^<]*)<\/metadata>/.exec(flowSvg)[1])

// The example's metadata as STM writes it with Autoplay off and loop: false, with no intro.
const still = { ...flow, autoplay: false, loop: false, intro: 0 }

// A CSS animation as the Web Animations API gives it, one cycle long. Without Autoplay it has the delay STM writes, so
// the currentTime of 0 is the final state. With it, the delay is 0 and it runs from the start. Its clock is Date.now,
// which the tests mock with setTimeout.
class StubAnimation extends EventTarget {
	#held
	#at = 0
	#timer
	playState = 'paused'
	plays = 0

	constructor(animationName, seconds, autoplay = false) {
		super()
		this.animationName = animationName
		this.duration = seconds * 1000
		this.delay = autoplay ? 0 : -seconds * 1000
		this.effect = { getTiming: () => ({ delay: this.delay, duration: this.duration }) }
		this.#held = 0
		if (autoplay) {
			this.#at = Date.now()
			this.playState = 'running'
			this.#schedule()
		}
	}

	get end() {
		return this.delay + this.duration
	}

	get currentTime() {
		return this.playState === 'running' ? Math.min(this.#held + Date.now() - this.#at, this.end) : this.#held
	}

	set currentTime(value) {
		this.#held = value
		this.#at = Date.now()
		if (this.playState === 'finished') this.playState = 'paused'
		if (this.playState === 'running') this.#schedule()
	}

	pause() {
		this.#held = this.currentTime
		this.playState = 'paused'
		clearTimeout(this.#timer)
	}

	// As the Web Animations API's play() does, a time before 0 or at the end goes back to 0. With the cycle's negative
	// delay, 0 is the end, so a host seeks after play().
	play() {
		this.plays++
		const time = this.currentTime
		if (time < 0 || time >= this.end) this.#held = 0
		this.#at = Date.now()
		this.playState = 'running'
		this.#schedule()
	}

	#schedule() {
		clearTimeout(this.#timer)
		this.#timer = setTimeout(() => {
			this.#held = this.end
			this.playState = 'finished'
			this.dispatchEvent(new Event('finish'))
		}, this.end - this.#held)
	}

	// The cycle's time the animation shows, in seconds.
	get cycleTime() {
		return (this.currentTime - this.delay) / 1000
	}
}

function stubSvg(metadata, { id = 'diagram', count = 3 } = {}) {
	const animations = Array.from(
		{ length: count },
		(_, i) => new StubAnimation(`${id}-stm-anim-${i}`, metadata?.duration ?? 1, metadata?.autoplay === true),
	)
	// mermaid's own edge animation, which the controller leaves alone.
	const dash = new StubAnimation('dash', 1)
	dash.playState = 'running'
	return {
		id,
		animations,
		dash,
		querySelector: selector =>
			selector === ':scope > metadata.stm-animation' && metadata ? { textContent: JSON.stringify(metadata) } : null,
		getAnimations: options => {
			assert.deepEqual(options, { subtree: true })
			return [...animations, dash]
		},
	}
}

function recorder(controller) {
	const events = []
	for (const type of ['stepchange', 'playstatechange', 'change']) {
		controller.addEventListener(type, event => events.push([type, event.detail.step, event.detail.playing]))
	}
	return events
}

// One tick of the mocked timers does not run the timers its callbacks start, so time moves on in slices.
function advance(milliseconds) {
	for (let left = milliseconds; left > 0; left -= 10) mock.timers.tick(Math.min(10, left))
}

const ends = flow.steps.map(s => s.end)
const cycleTimes = svg => svg.animations.map(a => +a.cycleTime.toFixed(6))
const atTime = (svg, time) => svg.animations.map(() => time)

beforeEach(() => mock.timers.enable({ apis: ['setTimeout', 'Date'], now: 1_000_000 }))
afterEach(() => mock.timers.reset())

test('the metadata of an SVG without it is null, and so is its controller', () => {
	const svg = stubSvg(undefined)
	assert.equal(readAnimationMetadata(svg), null)
	assert.equal(AnimationController.attach(svg), null)
	assert.equal(readAnimationMetadata({ querySelector: () => ({ textContent: '{not json' }) }), null)
	assert.equal(readAnimationMetadata({ querySelector: () => ({ textContent: '{"version":2}' }) }), null)
})

test('the committed example carries the fixture steps', () => {
	const fixture = JSON.parse(
		fs.readFileSync(new URL('../../tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.steps.json', import.meta.url), 'utf8'),
	)
	assert.deepEqual(readAnimationMetadata(stubSvg(still)).steps, fixture)
})

test('captions name the ends and the label', () => {
	assert.equal(stepCaption(flow, 0), 'Step 1 of 7: Browser')
	assert.equal(stepCaption(flow, 1), 'Step 2 of 7: Browser → API gateway · The browser posts the login form')
	const repeated = { ...flow, steps: [flow.steps[0], { begin: 1, end: 2, label: 'Browser → API gateway', from: 'Client', to: 'API' }] }
	assert.equal(stepCaption(repeated, 1), 'Step 2 of 2: Browser → API gateway')
	const unnamed = { ...flow, names: {}, steps: [flow.steps[0], { begin: 1, end: 2, label: '', from: 'a', to: 'b' }] }
	assert.equal(stepCaption(unnamed, 1), 'Step 2 of 2: a → b')
})

test('the caption of an animation of one step is its caption alone', () => {
	const point = { ...still, duration: 4, steps: [{ begin: 0, end: 4, label: 'Dogs', from: null, to: null }] }
	assert.equal(stepCaption(point, 0), 'Dogs')
	const travel = { ...still, duration: 1, names: { a: 'Balancer' }, steps: [{ begin: 0, end: 1, label: 'Orders DB', from: 'a', to: 'b' }] }
	assert.equal(stepCaption(travel, 0), 'Balancer → b · Orders DB')
	const controller = AnimationController.attach(stubSvg(point), { reducedMotion: false })
	assert.equal(controller.state.stepCount, 1)
	assert.equal(controller.state.caption, 'Dogs')
	controller.destroy()
})

test('a step end belongs to its step', () => {
	assert.equal(stepAt(flow.steps, 0), 0)
	assert.equal(stepAt(flow.steps, 0.8), 0)
	assert.equal(stepAt(flow.steps, 0.81), 1)
	assert.equal(stepAt(flow.steps, 6), 6)
})

test('it starts paused at the final state', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	assert.equal(controller.playing, false)
	assert.equal(controller.step, 6)
	assert.equal(controller.time, 6)
	assert.deepEqual(svg.animations.map(a => a.playState), ['paused', 'paused', 'paused'])
	assert.deepEqual(cycleTimes(svg), atTime(svg, 6))
	assert.equal(controller.state.caption, 'Step 7 of 7: API gateway → Browser · 200 OK with the token')
	assert.equal(svg.dash.playState, 'running')
})

test('seek lands on step ends', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	const events = recorder(controller)
	for (const [index, end] of ends.entries()) {
		controller.seek(end)
		assert.equal(controller.step, index)
		assert.deepEqual(cycleTimes(svg), atTime(svg, end))
		assert.ok(svg.animations.every(a => a.currentTime === end * 1000 + a.delay))
	}
	controller.goToStep(3)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 3.2))
	controller.seek(-4)
	assert.equal(controller.time, 0)
	controller.seek(99)
	assert.equal(controller.time, 6)
	assert.deepEqual(events.slice(0, 2), [['stepchange', 0, false], ['change', 0, false]])
	assert.ok(svg.animations.every(a => a.plays === 0))
})

test('next and previous walk the step ends and stop at the ends', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	assert.equal(controller.state.canGoNext, false)
	assert.equal(controller.nextStep(), false)
	assert.equal(controller.time, 6)
	const visited = []
	while (controller.previousStep()) visited.push(controller.time)
	assert.deepEqual(visited, ends.slice(0, -1).reverse())
	assert.equal(controller.step, 0)
	assert.equal(controller.state.canGoPrevious, false)
	assert.equal(controller.previousStep(), false)
	assert.equal(controller.nextStep(), true)
	assert.equal(controller.step, 1)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 1.6))
	controller.seek(1)
	assert.equal(controller.nextStep(), true)
	assert.equal(controller.time, 1.6, 'next from inside a step goes to that step end')
	controller.seek(1)
	assert.equal(controller.previousStep(), true)
	assert.equal(controller.time, 0.8)
})

test('play runs from the start, moves the step on and stops at the end without loop', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	const steps = []
	controller.addEventListener('stepchange', event => steps.push(event.detail.step))
	controller.play()
	assert.equal(controller.playing, true)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 0))
	assert.deepEqual(svg.animations.map(a => a.playState), ['running', 'running', 'running'])
	advance(2500)
	assert.equal(controller.step, 3)
	assert.ok(Math.abs(controller.time - 2.5) < 1e-9)
	advance(3500)
	assert.equal(controller.playing, false)
	assert.equal(controller.step, 6)
	assert.deepEqual(steps, [0, 1, 2, 3, 4, 5, 6])
	advance(10_000)
	assert.equal(controller.playing, false)
	assert.ok(svg.animations.every(a => a.plays === 1))
	assert.deepEqual(cycleTimes(svg), atTime(svg, 6))
})

test('pause stops where the cycle is, and play goes on from there', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	controller.play()
	advance(1000)
	controller.pause()
	assert.equal(controller.playing, false)
	assert.equal(controller.step, 1)
	assert.deepEqual(svg.animations.map(a => a.playState), ['paused', 'paused', 'paused'])
	advance(5000)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 1))
	controller.play()
	assert.deepEqual(cycleTimes(svg), atTime(svg, 1))
	advance(5000)
	assert.equal(controller.playing, false)
	assert.equal(controller.step, 6)
})

test('play from a step end moves on to the next step at once', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	controller.goToStep(5)
	assert.equal(controller.step, 5)
	controller.play()
	advance(100)
	assert.equal(controller.step, 6)
	assert.equal(controller.playing, true)
	advance(1100)
	assert.equal(controller.playing, false)
})

test('next and previous pause a playing diagram on a step end', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	controller.play()
	advance(1000)
	assert.equal(controller.nextStep(), true)
	assert.equal(controller.playing, false)
	assert.equal(controller.time, 1.6)
	advance(10_000)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 1.6))
})

test('a loop repeats only after Play, after its hold', () => {
	const looped = { ...still, loop: true, hold: 0.8 }
	const svg = stubSvg(looped)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	advance(60_000)
	assert.equal(controller.playing, false)
	assert.ok(svg.animations.every(a => a.plays === 0))
	controller.play()
	advance(6000)
	assert.equal(controller.playing, true, 'it holds the final state while it loops')
	assert.equal(controller.step, 6)
	assert.ok(svg.animations.every(a => a.plays === 1))
	advance(799)
	assert.ok(svg.animations.every(a => a.plays === 1))
	advance(1)
	assert.ok(svg.animations.every(a => a.plays === 2))
	assert.deepEqual(cycleTimes(svg), atTime(svg, 0))
	assert.equal(controller.step, 0)
	advance(6800 * 2)
	assert.ok(svg.animations.every(a => a.plays === 4))
	controller.pause()
	advance(60_000)
	assert.equal(controller.playing, false)
	assert.ok(svg.animations.every(a => a.plays === 4))
})

test('pausing during the hold stops the loop at the final state', () => {
	const svg = stubSvg({ ...still, loop: true, hold: 2 })
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	controller.play()
	advance(7000)
	controller.pause()
	advance(60_000)
	assert.equal(controller.time, 6)
	assert.ok(svg.animations.every(a => a.plays === 1))
})

test('the committed example plays on load, loops by default and has an intro', () => {
	const metadata = readAnimationMetadata(stubSvg(flow))
	assert.equal(metadata.autoplay, true)
	assert.equal(metadata.loop, true)
	assert.equal(metadata.intro, 0.8)
	const older = readAnimationMetadata({ querySelector: () => ({ textContent: JSON.stringify({ ...flow, autoplay: undefined, intro: 9 }) }) })
	assert.equal(older.autoplay, false)
	assert.equal(older.intro, 0, 'an intro outside the cycle is none')
})

test('autoplay plays from the start on attach, and a loop repeats from the intro after its hold', () => {
	const svg = stubSvg(flow)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	assert.equal(controller.playing, true)
	assert.equal(controller.step, 0)
	assert.equal(controller.state.caption, 'Step 1 of 7: Browser')
	assert.deepEqual(cycleTimes(svg), atTime(svg, 0))
	assert.deepEqual(svg.animations.map(a => a.playState), ['running', 'running', 'running'])
	const steps = []
	controller.addEventListener('stepchange', event => steps.push(event.detail.step))
	advance(6000)
	assert.equal(controller.playing, true, 'it holds the final state while it loops')
	assert.equal(controller.step, 6)
	assert.deepEqual(steps, [1, 2, 3, 4, 5, 6])
	advance(799)
	assert.equal(controller.step, 6)
	advance(1)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 0.8), 'the repeat starts at the end of the intro, without a fade')
	assert.equal(controller.step, 0)
	advance(100)
	assert.equal(controller.step, 1, 'the intro step does not play again')
	advance(5100 + 800)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 0.8))
	assert.deepEqual(steps, [1, 2, 3, 4, 5, 6, 0, 1, 2, 3, 4, 5, 6, 0])
})

test('Pause, Previous and Next work on a diagram that plays on load', () => {
	const svg = stubSvg(flow)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	advance(1000)
	controller.pause()
	assert.equal(controller.playing, false)
	assert.equal(controller.step, 1)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 1))
	assert.equal(controller.previousStep(), true)
	assert.equal(controller.time, 0.8)
	assert.equal(controller.nextStep(), true)
	assert.equal(controller.time, 1.6)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 1.6))
	controller.play()
	assert.equal(controller.nextStep(), true)
	assert.equal(controller.playing, false)
	assert.equal(controller.time, 2.4)
	advance(10_000)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 2.4))
})

test('the autoplay option overrides the metadata', () => {
	const paused = AnimationController.attach(stubSvg(flow), { reducedMotion: false, autoplay: false })
	assert.equal(paused.playing, false)
	assert.equal(paused.time, 6)
	const playing = AnimationController.attach(stubSvg(still), { reducedMotion: false, autoplay: true })
	assert.equal(playing.playing, true)
	assert.equal(playing.step, 0)
})

test('with reduced motion, autoplay steps from step end to step end and loops from the intro', () => {
	const svg = stubSvg(flow)
	const controller = AnimationController.attach(svg, { reducedMotion: true })
	assert.equal(controller.playing, true)
	assert.equal(controller.time, 0.8)
	assert.deepEqual(cycleTimes(svg), atTime(svg, 0.8))
	advance(800 * 6)
	assert.equal(controller.step, 6)
	advance(1200 + 799)
	assert.equal(controller.step, 6, 'the last step stays for its duration and the hold')
	assert.equal(controller.playing, true)
	advance(1)
	assert.equal(controller.step, 1, 'the loop starts again after the intro')
	assert.equal(controller.time, 1.6)
	assert.ok(svg.animations.every(a => a.playState === 'paused' || a.plays === 0))
})

test('with reduced motion, play jumps from step end to step end and nothing moves', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: true })
	const steps = []
	controller.addEventListener('stepchange', event => steps.push(event.detail.step))
	controller.play()
	assert.equal(controller.playing, true)
	const seen = [controller.time]
	for (const step of flow.steps.slice(0, -1)) {
		advance((step.end - step.begin) * 1000)
		seen.push(controller.time)
		assert.ok(svg.animations.every(a => a.playState === 'paused'))
		assert.deepEqual(cycleTimes(svg), atTime(svg, controller.time))
	}
	assert.deepEqual(seen, ends)
	assert.deepEqual(steps, [0, 1, 2, 3, 4, 5, 6])
	advance(1200)
	assert.equal(controller.playing, false)
	assert.ok(svg.animations.every(a => a.plays === 0))
})

test('with reduced motion, play goes on from the step it is paused on, and steps stay still', () => {
	const svg = stubSvg({ ...still, loop: true, hold: 1 })
	const controller = AnimationController.attach(svg, { reducedMotion: true })
	controller.goToStep(2)
	controller.play()
	assert.equal(controller.step, 3)
	controller.pause()
	assert.equal(controller.time, 3.2)
	controller.previousStep()
	assert.equal(controller.time, 2.4)
	controller.play()
	advance(800 * 3 + 1200)
	assert.equal(controller.step, 6)
	assert.equal(controller.playing, true)
	advance(1000)
	assert.equal(controller.step, 0, 'a loop starts again after its hold')
	assert.ok(svg.animations.every(a => a.plays === 0))
})

test('the reduced-motion media query decides the mode and a change pauses', () => {
	const media = new EventTarget()
	media.matches = false
	globalThis.matchMedia = query => {
		assert.equal(query, '(prefers-reduced-motion: reduce)')
		return media
	}
	try {
		const svg = stubSvg(still)
		const controller = AnimationController.attach(svg)
		assert.equal(controller.reducedMotion, false)
		controller.play()
		advance(1000)
		media.matches = true
		media.dispatchEvent(new Event('change'))
		assert.equal(controller.reducedMotion, true)
		assert.equal(controller.playing, false)
		assert.equal(controller.state.reducedMotion, true)
		controller.destroy()
		media.matches = false
		media.dispatchEvent(new Event('change'))
		assert.equal(controller.reducedMotion, true)
	} finally {
		delete globalThis.matchMedia
	}
})

test('subscribe gives each new state until it is removed', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	const states = []
	const unsubscribe = controller.subscribe(state => states.push(state))
	controller.goToStep(0)
	controller.goToStep(0)
	unsubscribe()
	controller.goToStep(1)
	assert.equal(states.length, 1)
	assert.equal(states[0].step, 0)
	assert.notEqual(controller.state, states[0])
	assert.ok(Object.isFrozen(states[0]))
})

test('destroy stops a playing diagram from moving its state on', () => {
	const svg = stubSvg(still)
	const controller = AnimationController.attach(svg, { reducedMotion: false })
	const events = recorder(controller)
	controller.play()
	const before = events.length
	controller.destroy()
	advance(10_000)
	assert.equal(events.length, before)
	controller.play()
	assert.equal(events.length, before)
})
