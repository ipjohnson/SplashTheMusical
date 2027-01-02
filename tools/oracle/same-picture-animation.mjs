// The browser check of docs/animation.md's Testing section: draws STM's stylesheet output of each animated diagram in
// Chromium, pauses every animation of svg.getAnimations({ subtree: true }), seeks STM's animations to a time as a host
// does, and holds the drawing to STM's still of that time, FrameAt(t) or FrameAtStep(n). After the seek each animation
// writes its values to inline style with commitStyles() and is cancelled. Chromium draws a group with a paused animation
// of opacity on a layer of its own at whole pixels, so on a stage that puts the drawing a fraction of a pixel off, as a
// viewBox of a fractional side does, the paused drawing and the still differ by that fraction.
//
//   node same-picture-animation.mjs <animation-svg-dir> <out-dir>
//
// AnimationSvgsTests writes the folder: a folder per case with stylesheet.svg, time-<ms>.svg, FrameAt at each sampled
// time in milliseconds, the cycle's end among them, and step-<n>.svg, FrameAtStep(n). Each time is drawn without reduced
// motion. Each step is drawn at the end the stylesheet output's metadata element gives it, without and with
// prefers-reduced-motion: reduce. The print frame is drawn with the media type print and without a seek, and is held to
// the last step's file. A frame fails on any of three scores:
//
// - whole: the structural similarity of the two rasters, as same-picture.mjs scores them, under 0.99.
// - moved: the mean similarity of the windows where either raster differs from its own frame at the cycle's end, under
//   0.96. The whole score dilutes a difference in one edge's highlight with the rest of the diagram. Antialiasing of a
//   thin line costs these windows up to about 0.03.
// - dots: the travel dots Chromium shows, .stm-anim-dot, and those FrameAt draws, circles without a class outside a
//   node, outside the clipped groups the attribute output draws its markers in, such as the requirement diagram's
//   contains, but not outside the clipped picture of a diagram with a frame, and other than a journey face's eyes, a
//   quadrant chart's points, a Wardley map's components, a railroad rule's start and end markers, a tone's sign, and a
//   git graph's commits and a legend's samples, differ in number or a centre moves by more than a pixel. A dot of
//   radius 4 changes too few windows for either similarity.
//
// The run also fails on a case whose steps differ in number from its step files, and on a case without an animation of
// the SVG's scoped keyframes. There is no exceptions file.
//
// <out-dir>/scores.txt gets each frame's outcome and scores, and <out-dir>/<case>/<frame>.png the two rasters side by
// side of each failing frame. With STM_RASTER_CASES, a comma-separated list of case names, only those cases are scored,
// and each frame is drawn side by side.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { pageCount, pool } from './case-cache.mjs'
import { openPage } from './l4-page.mjs'

const [, , svgDir, outDir] = process.argv
if (!svgDir || !outDir) {
	console.error('usage: node same-picture-animation.mjs <animation-svg-dir> <out-dir>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

const wholeFloor = 0.99
const movedFloor = 0.96
const dotTolerance = 1

const caseNames = fs.existsSync(svgDir)
	? fs.readdirSync(svgDir, { recursive: true, withFileTypes: true })
		.filter(e => e.isFile() && e.name === 'stylesheet.svg')
		.map(e => path.relative(svgDir, e.parentPath).split(path.sep).join('/'))
		.sort()
	: []
if (!caseNames.length) {
	console.error(`no case folder with a stylesheet.svg under ${svgDir}`)
	process.exit(1)
}
const wanted = new Set((process.env.STM_RASTER_CASES ?? '').split(',').map(n => n.trim()).filter(n => n))
const unknown = [...wanted].filter(n => !caseNames.includes(n))
if (unknown.length) {
	console.error(`not animation cases: ${unknown.join(', ')}`)
	process.exit(1)
}

// The SVG's metadata element and the number of animations: all of svg.getAnimations({ subtree: true }), and STM's, whose
// animationName starts with the SVG's id and -stm-anim-.
async function inspect(page, svg) {
	return page.evaluate(svg => {
		const stage = document.getElementById('stage')
		stage.innerHTML = svg
		const element = stage.querySelector('svg')
		const metadata = element?.querySelector(':scope > metadata.stm-animation')?.textContent
		const animations = element?.getAnimations({ subtree: true }) ?? []
		const ours = animations.filter(a => a.animationName?.startsWith(`${element.id}-stm-anim-`))
		stage.innerHTML = ''
		return { metadata, all: animations.length, ours: ours.length }
	}, svg)
}

// Draws an SVG on the stage and screenshots it, with the centres of the dots the selector finds that show. Every element
// gets filter: none, because the attribute output writes no filter. With ms, every animation is paused and STM's own are
// sought to ms of the cycle as docs/animation.md's host does.
async function draw(handle, svg, width, height, { ms, dots }) {
	const { page } = handle
	const viewport = page.viewport()
	if (width > viewport.width || height > viewport.height) {
		await page.setViewport({ width: Math.max(viewport.width, width), height: Math.max(viewport.height, height), deviceScaleFactor: 1 })
	}
	const shown = await page.evaluate((svg, width, height, ms, dots) => {
		const stage = document.getElementById('stage')
		stage.style.width = width + 'px'
		stage.style.height = height + 'px'
		stage.innerHTML = svg
		for (const e of stage.querySelectorAll('*')) e.style?.setProperty('filter', 'none', 'important')
		const element = stage.querySelector('svg')
		if (ms !== undefined) {
			const animations = element.getAnimations({ subtree: true })
			for (const a of animations) a.pause()
			for (const a of animations.filter(a => a.animationName?.startsWith(`${element.id}-stm-anim-`))) {
				a.currentTime = ms + a.effect.getTiming().delay
			}
			const committed = animations.filter(a => {
				try {
					a.commitStyles()
					return true
				} catch {
					return false
				}
			})
			for (const a of committed) a.cancel()
		}
		const opacity = e => {
			let value = 1
			for (let n = e; n && n !== stage; n = n.parentElement) {
				const style = getComputedStyle(n)
				if (style.display === 'none' || style.visibility === 'hidden') return 0
				value *= Number(style.opacity)
			}
			return value
		}
		const origin = stage.getBoundingClientRect()
		return [...element.querySelectorAll(dots)]
			.filter(e => opacity(e) > 0.01)
			.map(e => e.getBoundingClientRect())
			.filter(r => r.width > 0 && r.height > 0)
			.map(r => [r.x + r.width / 2 - origin.x, r.y + r.height / 2 - origin.y])
	}, svg, width, height, ms, dots)
	const png = await page.screenshot({ clip: { x: 0, y: 0, width, height }, encoding: 'base64', captureBeyondViewport: false })
	await page.evaluate(() => { document.getElementById('stage').innerHTML = '' })
	return { png, dots: shown }
}

// The mean structural similarity of a and b over the windows where a differs from aEnd or b from bEnd, with the windows
// and constants of l4-page.mjs's similarity, or 1 when no window differs.
async function movedSimilarity(page, a, b, aEnd, bEnd) {
	return page.evaluate(async (pngs) => {
		const luma = async png => {
			const image = new Image()
			image.src = 'data:image/png;base64,' + png
			await image.decode()
			const canvas = new OffscreenCanvas(image.width, image.height)
			const context = canvas.getContext('2d')
			context.drawImage(image, 0, 0)
			const { data, width, height } = context.getImageData(0, 0, image.width, image.height)
			const y = new Float64Array(width * height)
			for (let i = 0; i < y.length; i++) y[i] = 0.299 * data[i * 4] + 0.587 * data[i * 4 + 1] + 0.114 * data[i * 4 + 2]
			return { y, width, height }
		}
		const [x, y, xEnd, yEnd] = await Promise.all(pngs.map(luma))
		const c1 = (0.01 * 255) ** 2
		const c2 = (0.03 * 255) ** 2
		const w = Math.min(8, x.width)
		const h = Math.min(8, x.height)
		const starts = (size, window) => {
			const s = []
			for (let i = 0; i + window <= size; i += 4) s.push(i)
			if (s.at(-1) !== size - window) s.push(size - window)
			return s
		}
		let total = 0
		let count = 0
		for (const top of starts(x.height, h)) {
			for (const left of starts(x.width, w)) {
				let moved = false
				let mx = 0, my = 0
				for (let r = top; r < top + h; r++) {
					for (let c = left; c < left + w; c++) {
						const i = r * x.width + c
						mx += x.y[i]
						my += y.y[i]
						if (x.y[i] !== xEnd.y[i] || y.y[i] !== yEnd.y[i]) moved = true
					}
				}
				if (!moved) continue
				const n = w * h
				mx /= n
				my /= n
				let vx = 0, vy = 0, cov = 0
				for (let r = top; r < top + h; r++) {
					for (let c = left; c < left + w; c++) {
						const dx = x.y[r * x.width + c] - mx
						const dy = y.y[r * x.width + c] - my
						vx += dx * dx
						vy += dy * dy
						cov += dx * dy
					}
				}
				vx /= n - 1 || 1
				vy /= n - 1 || 1
				cov /= n - 1 || 1
				total += ((2 * mx * my + c1) * (2 * cov + c2)) / ((mx * mx + my * my + c1) * (vx + vy + c2))
				count++
			}
		}
		return count ? total / count : 1
	}, [a, b, aEnd, bEnd])
}

// Why two sets of dot centres differ, or undefined when each of one is within the tolerance of its own of the other.
function dotDifference(browser, stm) {
	const format = dots => dots.map(([x, y]) => `(${x.toFixed(1)}, ${y.toFixed(1)})`).join(' ') || 'none'
	const left = [...stm]
	for (const [x, y] of browser) {
		const i = left.findIndex(([u, v]) => Math.hypot(u - x, v - y) <= dotTolerance)
		if (i < 0) return `Chromium's dots ${format(browser)}, STM's ${format(stm)}`
		left.splice(i, 1)
	}
	return left.length ? `Chromium's dots ${format(browser)}, STM's ${format(stm)}` : undefined
}

// Sets the media type and prefers-reduced-motion in one call, because each Emulation.setEmulatedMedia replaces both.
const sessions = new WeakMap()
async function emulate(handle, { reduced = false, print = false } = {}) {
	let session = sessions.get(handle.page)
	if (!session) sessions.set(handle.page, session = await handle.page.createCDPSession())
	await session.send('Emulation.setEmulatedMedia', {
		media: print ? 'print' : '',
		features: [{ name: 'prefers-reduced-motion', value: reduced ? 'reduce' : 'no-preference' }],
	})
}

const browserDots = '.stm-anim-dot'
// A state diagram's end state is two circles without a class in its node, an architecture service's icon may draw some,
// a journey face's eyes are two in the group after the face, a quadrant chart's points are circles in g.data-point, and
// a Wardley map's components are circles in g.wardley-node, a railroad rule's markers are circles in g.railroad-start
// and g.railroad-end, and a tone's sign, such as a critical task's, is one in g.stm-tone-sign.
const stillDots = 'circle:not([class]):not(g.node circle):not([clip-path]:not(.stm-framed-picture) *):not(.architecture-service circle):not(circle.face + g circle):not(.data-point circle):not(.wardley-node circle):not(.railroad-start circle):not(.railroad-end circle):not(.stm-tone-sign circle):not(.stm-git-commit circle):not(.stm-frame circle)'

fs.rmSync(outDir, { recursive: true, force: true })
fs.mkdirSync(outDir, { recursive: true })
const pages = await Promise.all(Array.from({ length: pageCount() }, () => openPage({ fullSize: true })))
const names = wanted.size ? caseNames.filter(n => wanted.has(n)) : caseNames
const results = await pool(names, pages, async (name, handle) => {
	const folder = path.join(svgDir, name)
	const read = file => fs.readFileSync(path.join(folder, file), 'utf8')
	const files = fs.readdirSync(folder)
	const stylesheet = read('stylesheet.svg')
	const { metadata, all, ours } = await inspect(handle.page, stylesheet)
	const errors = []
	if (!metadata) errors.push('no metadata element of the class stm-animation')
	if (!ours) errors.push(`none of its ${all} animations is one of STM's`)
	const { steps = [], duration = 0 } = metadata ? JSON.parse(metadata) : {}
	const stepFiles = files.filter(f => /^step-\d+\.svg$/.test(f))
	if (stepFiles.length !== steps.length) errors.push(`${steps.length} steps in the metadata element and ${stepFiles.length} step files`)
	const endFile = `time-${Math.round(duration * 1000)}.svg`
	if (!files.includes(endFile)) errors.push(`no ${endFile}, the frame at the cycle's end`)
	if (errors.length) return { name, errors, frames: [] }

	// Each frame: its name, the time it is sought to in milliseconds, whether motion is reduced, whether the media type
	// is print, and STM's still. The print frame is not sought, because the stylesheet's print rule picks its time.
	const times = files.map(f => /^time-(\d+)\.svg$/.exec(f)).filter(m => m).map(m => Number(m[1])).sort((a, b) => a - b)
	const frames = [
		...times.map(ms => ({ frame: `time-${ms}`, ms, reduced: false, still: `time-${ms}.svg` })),
		...[false, true].flatMap(reduced => steps.map((step, n) => ({
			frame: `step-${n}${reduced ? '-reduced' : ''}`,
			ms: step.end * 1000,
			reduced,
			still: `step-${n}.svg`,
		}))),
		{ frame: 'print', reduced: false, print: true, still: `step-${steps.length - 1}.svg` },
	]
	const { width, height } = await handle.stageOf(stylesheet)
	await emulate(handle)
	const browserEnd = await draw(handle, stylesheet, width, height, { ms: duration * 1000, dots: browserDots })
	const stmEnd = await draw(handle, read(endFile), width, height, { dots: stillDots })
	const scored = []
	for (const { frame, ms, reduced, print, still } of frames) {
		await emulate(handle, { reduced, print })
		const browser = await draw(handle, stylesheet, width, height, { ms, dots: browserDots })
		const reference = await draw(handle, read(still), width, height, { dots: stillDots })
		await emulate(handle)
		const whole = (await handle.similarity(browser.png, reference.png)).mean
		const moved = await movedSimilarity(handle.page, browser.png, reference.png, browserEnd.png, stmEnd.png)
		const dots = dotDifference(browser.dots, reference.dots)
		const failed = whole < wholeFloor || moved < movedFloor || dots !== undefined
		if (failed || wanted.size) {
			const caption = `${frame}${ms === undefined ? '' : ` at ${ms} ms`}${reduced ? ', reduced motion' : ''}: whole ${whole.toFixed(4)}, moved ${moved.toFixed(4)}${dots ? `, ${dots}` : ''}`
			await handle.sideBySide(path.join(outDir, name), frame, [['Chromium', browser.png], [still, reference.png]], width, height, caption)
		}
		scored.push({ frame, failed, whole, moved, dots })
	}
	return { name, errors, frames: scored }
})
await Promise.all(pages.map(p => p.browser.close()))

const lines = []
const failures = []
let passed = 0
for (const { name, errors, frames } of results) {
	for (const error of errors) {
		lines.push(`${name}\terror\t${error}`)
		failures.push(`${name}\t${error}`)
	}
	for (const { frame, failed, whole, moved, dots } of frames) {
		const line = [name, frame, failed ? 'fail' : 'pass', `whole ${whole.toFixed(4)}`, `moved ${moved.toFixed(4)}`, dots ?? ''].join('\t').replace(/\t+$/, '')
		lines.push(line)
		if (failed) failures.push(line)
		else passed++
	}
}

fs.writeFileSync(path.join(outDir, 'scores.txt'), ['# Animation frame scores. Written by tools/oracle/same-picture-animation.mjs', ...lines].join('\n') + '\n')
console.log(`${results.length} cases, ${passed} frames pass, ${failures.length} fail. Scores in ${path.join(outDir, 'scores.txt')}`)
if (failures.length) {
	console.error(`same-picture-animation: ${failures.length} failures, under ${wholeFloor} whole, under ${movedFloor} moved, or with other dots:\n${failures.join('\n')}`)
	process.exit(1)
}
