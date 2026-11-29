// Writes Chromium's computed style of every element with an id in the cascade cases, for AttributeOutputTests.
//
//   node cascade-fixture.mjs <cases.txt> <computed.txt>
//
// Each case is drawn as SvgWriter's stylesheet output draws it: an svg with the id c, a style element whose rules are
// scoped under #c, then the case's markup. A line of the output is the case, the element's id, a property and its value
// in the attribute output's terms: a colour as #rrggbb with its alpha times the opacity property in fill-opacity or
// stroke-opacity, a length as a number of pixels, and the dash array as Chromium's lengths and the offset after a |.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import puppeteer from 'puppeteer'
import { checkPinned } from './pinned.mjs'

const [, , casesFile, outFile] = process.argv
if (!casesFile || !outFile) {
	console.error('usage: node cascade-fixture.mjs <cases.txt> <computed.txt>')
	process.exit(2)
}

const problems = checkPinned(path.dirname(fileURLToPath(import.meta.url)))
if (problems.length) {
	for (const p of problems) console.error(p)
	process.exit(1)
}

const cases = []
for (const line of fs.readFileSync(casesFile, 'utf8').split('\n')) {
	if (line.startsWith('case ')) cases.push({ name: line.slice(5).trim(), rules: [], svg: '' })
	else if (line.startsWith('rule ')) {
		const text = line.slice(5)
		const colon = text.indexOf(': ')
		cases.at(-1).rules.push({ selectors: text.slice(0, colon).split(','), declarations: text.slice(colon + 2) })
	} else if (line.startsWith('svg ')) cases.at(-1).svg = line.slice(4)
}

const css = rules => rules.map(rule => {
	const selectors = rule.selectors.map(s => s.trim() === '&' ? '#c' : `#c ${s.trim()}`).join(',')
	return `${selectors}{${rule.declarations}}`
}).join('\n')

const browser = await puppeteer.launch({ headless: 'shell' })
const page = await browser.newPage()
const lines = ['# Chromium\'s computed styles of cases.txt. Written by tools/oracle/cascade-fixture.mjs', `# ${await browser.version()}`]
for (const c of cases) {
	const svg = `<svg xmlns="http://www.w3.org/2000/svg" id="c" viewBox="0 0 100 100"><style>${css(c.rules)}</style>${c.svg}</svg>`
	await page.setContent(`<!doctype html><html><body>${svg}</body></html>`)
	const computed = await page.evaluate(() => {
		const rgba = text => {
			const m = /^rgba?\(([^)]*)\)$/.exec(text)
			if (!m) return undefined
			const [r, g, b, a = '1'] = m[1].split(/[,\s/]+/).filter(p => p)
			const hex = [r, g, b].map(v => Math.round(Number(v)).toString(16).padStart(2, '0')).join('')
			return { hex: '#' + hex, alpha: Number(a) }
		}
		const paint = (value, opacity) => {
			const color = rgba(value)
			if (color) return [color.hex, color.alpha * Number(opacity)]
			const url = /^url\("?([^")]*)"?\)/.exec(value)
			return [url ? `url(${url[1]})` : value, Number(opacity)]
		}
		const px = value => String(parseFloat(value))
		const out = []
		for (const e of document.querySelectorAll('#c [id]')) {
			if (['linearGradient', 'stop', 'defs'].includes(e.tagName)) continue
			const s = getComputedStyle(e)
			const [fill, fillOpacity] = paint(s.fill, s.fillOpacity)
			const [stroke, strokeOpacity] = paint(s.stroke, s.strokeOpacity)
			const dashes = s.strokeDasharray === 'none' ? 'none' : s.strokeDasharray.split(/[,\s]+/).filter(p => p).map(px).join(',')
			out.push(
				[e.id, 'fill', fill],
				[e.id, 'fill-opacity', String(fillOpacity)],
				[e.id, 'stroke', stroke],
				[e.id, 'stroke-opacity', String(strokeOpacity)],
				[e.id, 'stroke-width', px(s.strokeWidth)],
				[e.id, 'stroke-dasharray', `${dashes}|${px(s.strokeDashoffset)}`],
				[e.id, 'font-size', px(s.fontSize)],
				[e.id, 'font-weight', s.fontWeight],
				[e.id, 'opacity', s.opacity],
				[e.id, 'display', s.display === 'none' ? 'none' : 'inline'],
				[e.id, 'text-anchor', s.textAnchor],
			)
		}
		return out
	})
	for (const line of computed) lines.push([c.name, ...line].join('\t'))
}
await browser.close()
fs.writeFileSync(outFile, lines.join('\n') + '\n')
console.log(`${cases.length} cases, ${lines.length - 2} values written to ${outFile}`)
