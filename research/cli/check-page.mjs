// Opens a pick page in headless Chromium, answers every pair by keyboard, downloads the picks and checks them.
//
//   node research/cli/check-page.mjs <page.html> [--shots n]
//
// The window is 1440 by 900, the one a round is built for, and each pick must record a shown scale at its kind's
// floor or above, with each drawing inside its frame. The keys are a, b and s in turn, with one step back, so the picks say nothing about drawings. The downloaded file is
// marked as simulated and written to .artifacts/research/simulated. --shots writes screenshots of that many pairs to
// .artifacts/research/pick-page/shots, to look at.
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { createRequire } from 'node:module'
import { pathToFileURL } from 'node:url'
import { options, out, repo } from '../lib/paths.mjs'

const opt = options(process.argv.slice(2))
const puppeteer = createRequire(path.join(repo, 'tools/oracle/package.json'))('puppeteer')
const browser = await puppeteer.launch({ headless: true })
const page = await browser.newPage()
await page.setViewport({ width: 1440, height: 900 })
const errors = []
page.on('pageerror', e => errors.push(e.message))
const downloads = fs.mkdtempSync(path.join(os.tmpdir(), 'stm-research-picks-'))
const client = await page.createCDPSession()
await client.send('Browser.setDownloadBehavior', { behavior: 'allow', downloadPath: downloads })
await page.goto(pathToFileURL(path.resolve(opt._[0])).href)
const total = await page.evaluate(() => DATA.trials.length)
const overflow = []
const shots = Number(opt.shots ?? 0)
const shotDir = path.join(out, 'pick-page', 'shots')
if (shots) fs.mkdirSync(shotDir, { recursive: true })
const keys = ['a', 'b', 's']
for (let i = 0; i < total; i++) {
	// Each drawing must lie whole inside its frame at the size the page chose.
	const out = await page.evaluate(() => [...document.querySelectorAll('.side')].some(s => {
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
await browser.close()
const problems = [...errors]
if (overflow.length) problems.push(`the drawing does not fit its frame on trials ${overflow.join(', ')}`)
if (done !== 'block') problems.push('the page does not show Done after the last pair')
if (!file) problems.push('no picks file was downloaded')
else {
	const body = JSON.parse(fs.readFileSync(path.join(downloads, file), 'utf8'))
	if (body.picks.length !== total) problems.push(`${body.picks.length} picks for ${total} pairs`)
	const counts = Object.fromEntries(['a', 'b', 'same'].map(k => [k, body.picks.filter(p => p.pick === k).length]))
	if (!counts.a || !counts.b || !counts.same) problems.push(`the picks hold ${JSON.stringify(counts)}`)
	if (body.picks.some(p => !p.a.hash || !p.b.hash || !p.a.values)) problems.push('a pick does not name both drawings by hash with their values')
	const floor = { controlled: 0.9, trade: 0.9, natural: 0.7 }
	const small = body.picks.filter(p => !(p.shown?.scale >= floor[p.kind]))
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
