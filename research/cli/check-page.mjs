// Opens a pick page in headless Chromium, answers every pair by keyboard, downloads the picks and checks them.
//
//   node research/cli/check-page.mjs <page.html> [--shots n]
//
// The window is the one the round was built for. Each pick must record a shown scale at its kind's floor or above,
// with each drawing inside its frame when the page is not zoomed, and no pair may show the warning that the window
// is too small. The header must fit that window, and one of 1147 by 586 with the warning in it. The keys are a, b and s
// in turn, with one step back, so the picks say nothing about drawings. On one pair it zooms with +, - and 0 and
// checks that both sides grow and scroll together, that the pick records the largest scale seen and the zoom at the
// pick, and that the next pair opens fitted at its top left. It then loads the downloaded picks into a fresh page, in
// part and whole, and a file of another build. The downloaded file is marked as simulated and written to
// .artifacts/research/simulated. --shots writes screenshots of that many pairs to .artifacts/research/pick-page/shots,
// to look at.
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { createRequire } from 'node:module'
import { pathToFileURL } from 'node:url'
import { options, out, repo } from '../lib/paths.mjs'
import { Floor } from '../lib/shown.mjs'

const opt = options(process.argv.slice(2))
const puppeteer = createRequire(path.join(repo, 'tools/oracle/package.json'))('puppeteer')
const browser = await puppeteer.launch({ headless: true })
const page = await browser.newPage()
const errors = []
page.on('pageerror', e => errors.push(e.message))
const downloads = fs.mkdtempSync(path.join(os.tmpdir(), 'stm-research-picks-'))
const client = await page.createCDPSession()
await client.send('Browser.setDownloadBehavior', { behavior: 'allow', downloadPath: downloads })
await page.goto(pathToFileURL(path.resolve(opt._[0])).href)
const window = await page.evaluate(() => DATA.window)
await page.setViewport({ width: window.w, height: window.h })
await page.reload()
const total = await page.evaluate(() => DATA.trials.length)
const overflow = []
const shots = Number(opt.shots ?? 0)
const shotDir = path.join(out, 'pick-page', 'shots')
if (shots) fs.mkdirSync(shotDir, { recursive: true })
const keys = ['a', 'b', 's']
const wait = ms => new Promise(r => setTimeout(r, ms))
// The page's zoom, its scale, and each side's drawn width over its width at full size.
const state = () => page.evaluate(() => ({
	zoom, scale: now.scale, label: document.getElementById('zoom').textContent,
	drawn: ['a', 'b'].map(id => document.getElementById(id).querySelector('svg').getBoundingClientRect().width / DATA.sizes[DATA.trials[picks.length][id].hash][0]),
	scroll: ['a', 'b'].map(id => { const f = document.getElementById(id).querySelector('.frame'); return [f.scrollLeft, f.scrollTop, f.scrollWidth - f.clientWidth, f.scrollHeight - f.clientHeight] }),
}))
const zoomProblems = []
const warned = []
// What the two zoomed picks must record: [trial, scale, zoom].
const expected = []
const near = (a, b) => Math.abs(a - b) < 0.002
for (let i = 0; i < total; i++) {
	if (i === 6) {
		// Zoom in twice, scroll one side, fit, zoom in once, and pick: the pick holds the largest scale and the last zoom.
		await wait(200)
		const fitted = await state()
		await page.keyboard.press('-')
		if (!near((await state()).zoom, 1)) zoomProblems.push('- zooms out past the fitted size')
		await page.keyboard.press('+')
		await page.keyboard.press('=')
		const twice = await state()
		if (!near(twice.zoom, 1.5625) || !near(twice.scale, fitted.scale * 1.5625)) zoomProblems.push(`two presses of + give a zoom of ${twice.zoom} and a scale of ${twice.scale}`)
		if (!twice.drawn.every(d => near(d, twice.scale))) zoomProblems.push(`the sides are drawn at ${twice.drawn.join(' and ')} of full size, not ${twice.scale}`)
		if (twice.label !== `${Math.round(twice.scale * 100)}%`) zoomProblems.push(`the header says ${twice.label} at a scale of ${twice.scale}`)
		if (i < shots) await page.screenshot({ path: path.join(shotDir, 'zoomed.png') })
		await page.evaluate(() => { const f = document.getElementById('a').querySelector('.frame'); f.scrollLeft = f.scrollWidth; f.scrollTop = f.scrollHeight })
		await wait(200)
		const moved = (await state()).scroll
		if (!(moved[0][2] > 0 || moved[0][3] > 0)) zoomProblems.push('a zoomed side has nowhere to scroll')
		// Two drawings of different sizes have different room to scroll, so the other side follows as far as it can.
		if ([0, 1].some(k => Math.abs(Math.min(moved[0][k], moved[1][k + 2]) - moved[1][k]) > 1)) zoomProblems.push(`one side scrolled to ${moved[0].slice(0, 2)} and the other to ${moved[1].slice(0, 2)} of ${moved[1].slice(2)}`)
		await page.keyboard.press('0')
		if (!near((await state()).scale, fitted.scale)) zoomProblems.push('0 does not fit the pair again')
		await page.keyboard.press('+')
		await page.evaluate(() => { const f = document.getElementById('a').querySelector('.frame'); f.scrollLeft = f.scrollWidth; f.scrollTop = f.scrollHeight })
		expected.push([i + 1, fitted.scale * 1.5625, 1.25])
	}
	if (i === 7) {
		// The next pair opens fitted and at its top left, whatever the zoom and the scroll of the pair before.
		await wait(200)
		const next = await state()
		if (!near(next.zoom, 1) || next.scroll.some(f => f[0] !== 0 || f[1] !== 0)) zoomProblems.push(`the next pair opens at a zoom of ${next.zoom}, scrolled to ${next.scroll.map(f => f.slice(0, 2)).join(' and ')}`)
	}
	if (i === 3) {
		// The header keeps its buttons inside the window, also in a smaller window where it warns.
		await wait(200)
		const header = () => page.evaluate(() => ({ right: Math.max(...[...document.querySelector('header').children].filter(c => getComputedStyle(c).display !== 'none' && c.id !== 'small').map(c => c.getBoundingClientRect().right)), width: innerWidth, warns: getComputedStyle(document.getElementById('small')).display !== 'none', smaller: now.scale < DATA.trials[picks.length].shown.scale * 0.95, third: document.getElementById('same').textContent }))
		const full = await header()
		if (full.right > full.width) zoomProblems.push(`the header's buttons reach ${full.right} px in a window of ${full.width}`)
		if (full.third !== 'no preference') zoomProblems.push(`the third answer reads ${full.third}`)
		// 1147 by 586 is the window of the owner's rounds of 2026-12-30, and the narrowest the header is made for.
		const narrow = window.w > 1147 ? { width: 1147, height: 586 } : { width: window.w, height: Math.round(window.h * 0.7) }
		await page.setViewport(narrow)
		await wait(200)
		const less = await header()
		// A pair that the smaller window still shows within a twentieth of the planned scale needs no warning.
		if (less.warns !== less.smaller) zoomProblems.push(`a window of ${narrow.width} by ${narrow.height} ${less.warns ? 'warns about a pair it shows as planned' : 'shows a pair smaller than planned with no warning'}`)
		if (less.right > less.width) zoomProblems.push(`the header's buttons reach ${less.right} px in a window of ${less.width}`)
		await page.setViewport({ width: window.w, height: window.h })
		await wait(200)
	}
	if (await page.evaluate(() => zoom === 1 && getComputedStyle(document.getElementById('small')).display !== 'none')) warned.push(i + 1)
	// Each drawing must lie whole inside its frame at the size the page chose, when it is not zoomed.
	const out = await page.evaluate(() => zoom === 1 && [...document.querySelectorAll('.side')].some(s => {
		const f = s.querySelector('.frame').getBoundingClientRect(), g = s.querySelector('svg').getBoundingClientRect()
		return g.left < f.left - 0.5 || g.top < f.top - 0.5 || g.right > f.right + 0.5 || g.bottom > f.bottom + 0.5
	}))
	if (out) overflow.push(i + 1)
	if (i < shots) await page.screenshot({ path: path.join(shotDir, `pair-${String(i + 1).padStart(2, '0')}.png`) })
	await page.keyboard.press(i === 0 ? 'ArrowLeft' : i === 1 ? 'ArrowRight' : i === 2 ? 'Space' : keys[i % 3])
	await new Promise(r => setTimeout(r, 140))
	if (i === 4) {
		// One step back and the same answer again.
		await page.keyboard.press('u')
		await page.keyboard.press(keys[i % 3])
		await new Promise(r => setTimeout(r, 140))
	}
}
await new Promise(r => setTimeout(r, 400))
const done = await page.evaluate(() => getComputedStyle(document.getElementById('done')).display)
await page.keyboard.press('d')
let file
for (let i = 0; i < 50 && !file; i++) {
	await new Promise(r => setTimeout(r, 100))
	file = fs.readdirSync(downloads).find(f => f.endsWith('.json'))
}
const problems = [...errors, ...zoomProblems]
if (warned.length) problems.push(`the page warns that the window is too small on trials ${warned.join(', ')}, in the window the round was built for`)
if (file) problems.push(...await loading(path.join(downloads, file)))
await browser.close()
if (overflow.length) problems.push(`the drawing does not fit its frame on trials ${overflow.join(', ')}`)
if (done !== 'block') problems.push('the page does not show Done after the last pair')
if (!file) problems.push('no picks file was downloaded')
else {
	const body = JSON.parse(fs.readFileSync(path.join(downloads, file), 'utf8'))
	if (body.picks.length !== total) problems.push(`${body.picks.length} picks for ${total} pairs`)
	const counts = Object.fromEntries(['a', 'b', 'same'].map(k => [k, body.picks.filter(p => p.pick === k).length]))
	if (!counts.a || !counts.b || !counts.same) problems.push(`the picks hold ${JSON.stringify(counts)}`)
	if (body.picks.some(p => !p.a.hash || !p.b.hash || !p.a.values)) problems.push('a pick does not name both drawings by hash with their values')
	for (const [trial, scale, zoom] of expected) {
		const shown = body.picks[trial - 1].shown
		if (!near(shown.scale, scale) || !near(shown.zoom, zoom)) problems.push(`trial ${trial} records a scale of ${shown.scale} at a zoom of ${shown.zoom}, not ${scale} at ${zoom}`)
	}
	if (body.picks.some((p, i) => !expected.some(e => e[0] === i + 1) && p.shown?.zoom !== 1)) problems.push('a pick that was not zoomed records a zoom')
	const small = body.picks.filter(p => !(p.shown?.scale >= Floor[p.kind] - 0.001))
	if (small.length) problems.push(`${small.length} picks record a shown scale under their kind's floor, such as ${small[0].pair} at ${small[0].shown?.scale}`)
	const saved = path.join(out, 'simulated', `SCRIPTED-${file}`)
	fs.mkdirSync(path.dirname(saved), { recursive: true })
	fs.writeFileSync(saved, JSON.stringify({ ...body, simulated: true, judge: 'simulated: check-page.mjs pressed a, b and s in turn' }, null, 1))
	console.log(`${total} pairs answered by keyboard, ${JSON.stringify(counts)}. Downloaded ${file}, kept as ${path.relative(repo, saved)}`)
}
if (problems.length) {
	console.error(problems.join('\n'))
	process.exit(1)
}

// Loads picks into a page with no picks of its own: the first ten, a file of another build, and the whole file.
async function loading(picksFile) {
	const found = []
	const body = JSON.parse(fs.readFileSync(picksFile, 'utf8'))
	const write = (name, value) => { const f = path.join(downloads, name); fs.writeFileSync(f, JSON.stringify(value)); return f }
	const context = await browser.createBrowserContext()
	const fresh = await context.newPage()
	await fresh.setViewport({ width: window.w, height: window.h })
	const said = []
	fresh.on('dialog', d => { said.push(d.message()); d.accept() })
	await fresh.goto(pathToFileURL(path.resolve(opt._[0])).href)
	const load = async f => { await (await fresh.$('#file')).uploadFile(f); await wait(300) }
	const held = () => fresh.evaluate(() => [picks.length, document.getElementById('count').textContent, getComputedStyle(document.getElementById('done')).display])
	await load(write('part.json', { ...body, picks: body.picks.slice(0, 10) }))
	let [count, text] = await held()
	if (count !== 10 || text !== `11 of ${total}`) found.push(`after loading 10 picks the page holds ${count} and says ${text}`)
	await load(write('other.json', { ...body, built: 'another build' }))
	;[count] = await held()
	if (count !== 10 || said.length !== 1) found.push(`a file of another build left ${count} picks and ${said.length} warnings`)
	await load(picksFile)
	const [all, , done] = await held()
	if (all !== total || done !== 'block') found.push(`after loading the whole file the page holds ${all} picks and Done is ${done}`)
	// A file with fewer picks than the page holds replaces them only after a question.
	await load(write('part.json', { ...body, picks: body.picks.slice(0, 10) }))
	;[count] = await held()
	if (count !== 10 || said.length !== 2) found.push(`loading fewer picks left ${count} picks after ${said.length} questions`)
	await context.close()
	return found
}
