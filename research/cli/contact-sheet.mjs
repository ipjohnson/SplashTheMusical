// Draws the pairs of a round to look at: the unflawed drawing with the flawed one, each at the scale and in the layout
// the pick page shows it in the round's window, with a ring where the flaw is.
//
//   node research/cli/contact-sheet.mjs [--round name] [--kind controlled|natural] [--only p001,p002] [--tall 1500] [--no-ring]
//
// Writes pick-page/contact-<round>.html and, of that page, one PNG per sheet of about --tall px to
// pick-page/contact-<round>/. --kind is controlled when the round has such pairs and natural otherwise. A pair of
// another kind than controlled has its side A first.
import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'
import { pathToFileURL } from 'node:url'
import { options, out, repo } from '../lib/paths.mjs'
import { plain } from '../lib/plain.mjs'
import { sizeOf } from '../lib/shown.mjs'
import { kept } from '../lib/store.mjs'

const opt = options(process.argv.slice(2), ['no-ring'])
const name = opt.round ?? 'round-1'
const round = JSON.parse(fs.readFileSync(path.join(out, 'rounds', `${name}.json`), 'utf8'))
const kind = opt.kind ?? (round.trials.some(t => t.kind === 'controlled') ? 'controlled' : 'natural')
const only = opt.only ? opt.only.split(',') : null
const trials = round.trials.filter(t => !t.repeatOf && t.kind === kind && (!only || only.includes(t.id))).sort((a, b) => `${a.perturbation} ${['small', 'medium', 'large'].indexOf(a.size)} ${a.id}`.localeCompare(`${b.perturbation} ${['small', 'medium', 'large'].indexOf(b.size)} ${b.id}`))
const esc = s => String(s).replaceAll('&', '&amp;').replaceAll('<', '&lt;')
const tall = Number(opt.tall ?? 1500)
const sheets = [[]]
const index = [[]]
let height = 0
for (const t of trials) {
	const [first, second] = t.kind === 'controlled' && t.a.flaws.length ? [t.b, t.a] : [t.a, t.b]
	const drawn = [first, second].map(s => {
		const f = kept(s.hash)
		const flaw = s.flaws[0]
		const size = sizeOf(f)
		const svg = plain(f, { marks: flaw?.at && !opt['no-ring'] ? [{ at: flaw.at, label: flaw.perturbation, colour: '#d00' }] : [] })
			.replace('r="11" fill="#d00" fill-opacity="0.12"', 'r="20" fill="none"')
			.replace(/width="[^"]*" height="[^"]*"/, `width="${size.w * t.shown.scale}" height="${size.h * t.shown.scale}"`)
		return { svg, h: size.h * t.shown.scale, title: s.flaws.length ? 'flawed' : t.kind === 'controlled' ? 'unflawed' : s.origin }
	})
	const flaw = second.flaws[0]
	const h = 34 + (t.shown.layout === 'stack' ? drawn[0].h + drawn[1].h + 50 : Math.max(drawn[0].h, drawn[1].h) + 24)
	if (height + h > tall && sheets[sheets.length - 1].length) {
		sheets.push([])
		index.push([])
		height = 0
	}
	height += h
	const caption = `${t.id} ${t.perturbation} ${t.size}${flaw?.px ? `, ${Math.round(flaw.px * 10) / 10} px in the drawing, ${Math.round(flaw.px * t.shown.scale * 10) / 10} px as shown` : ''} &middot; ${esc(t.case)} &middot; ${esc(first.origin)} &middot; shown at ${t.shown.scale}`
	index[index.length - 1].push(`${t.id} ${t.perturbation} ${t.size}`)
	sheets[sheets.length - 1].push(`<section class="${t.shown.layout}" id="${t.id}"><h2>${caption}</h2><div class="pair">${drawn.map(d => `<figure><figcaption>${esc(d.title)}</figcaption>${d.svg}</figure>`).join('')}</div></section>`)
}
const html = `<!doctype html><meta charset="utf-8"><title>${esc(name)}: ${trials.length} ${kind} pairs</title>
<style>body{margin:0;background:#e9e9e9;font-family:Helvetica,Arial,sans-serif}.sheet{width:1560px;padding:10px;box-sizing:border-box}section{background:#fff;margin:0 0 10px;padding:6px}h2{font-size:13px;font-weight:normal;margin:0 0 4px}.pair{display:flex;gap:10px;align-items:flex-start}.stack .pair{flex-direction:column}figure{margin:0}figcaption{font-size:11px;color:#777}svg{display:block}</style>
${sheets.map(s => `<div class="sheet">${s.join('')}</div>`).join('\n')}`
const file = path.join(out, 'pick-page', `contact-${name}${kind === 'controlled' ? '' : '-' + kind}.html`)
fs.mkdirSync(path.dirname(file), { recursive: true })
fs.writeFileSync(file, html)
const dir = file.replace(/\.html$/, '')
fs.rmSync(dir, { recursive: true, force: true })
fs.mkdirSync(dir, { recursive: true })
const puppeteer = createRequire(path.join(repo, 'tools/oracle/package.json'))('puppeteer')
const browser = await puppeteer.launch({ headless: true })
const page = await browser.newPage()
await page.setViewport({ width: 1560, height: 1000 })
await page.goto(pathToFileURL(file).href)
const parts = await page.$$('.sheet')
for (let i = 0; i < parts.length; i++) await parts[i].screenshot({ path: path.join(dir, `sheet-${String(i + 1).padStart(2, '0')}.png`) })
await browser.close()
fs.writeFileSync(path.join(dir, 'sheets.txt'), index.map((ids, i) => `sheet-${String(i + 1).padStart(2, '0')}: ${ids.join(', ')}`).join('\n') + '\n')
console.log(`${trials.length} ${kind} pairs on ${parts.length} sheets. Wrote ${path.relative(repo, file)} and ${path.relative(repo, dir)}/sheet-NN.png`)
