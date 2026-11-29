// Writes Chromium's ends of every element in the marker cases, for MarkerTests: the point at each end and the
// direction there, from getPointAtLength.
//
//   node marker-fixture.mjs <cases.txt> <ends.txt>
//
// A case line is "case <name>" followed by a tab and the markup of one path, line or polyline. An output line is the
// case, start or end, x, y and the angle in degrees. The angle at the start is that of the step from the point at
// length 0 to the point a little way along, and at the end that of the step from a little way back to the end, so a
// zero-length segment at an end takes the direction of the segment beside it, as Chromium turns a marker there.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import puppeteer from 'puppeteer'
import { checkPinned } from './pinned.mjs'

const [, , casesFile, outFile] = process.argv
if (!casesFile || !outFile) {
	console.error('usage: node marker-fixture.mjs <cases.txt> <ends.txt>')
	process.exit(2)
}

const problems = checkPinned(path.dirname(fileURLToPath(import.meta.url)))
if (problems.length) {
	for (const p of problems) console.error(p)
	process.exit(1)
}

const cases = fs.readFileSync(casesFile, 'utf8').split('\n')
	.filter(line => line.startsWith('case '))
	.map(line => {
		const [name, markup] = line.slice(5).split('\t')
		return { name: name.trim(), markup }
	})

const browser = await puppeteer.launch({ headless: 'shell' })
const page = await browser.newPage()
const lines = ['# Chromium\'s ends of the elements of cases.txt. Written by tools/oracle/marker-fixture.mjs', `# ${await browser.version()}`]
for (const c of cases) {
	await page.setContent(`<!doctype html><html><body><svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 200 200">${c.markup}</svg></body></html>`)
	const ends = await page.evaluate(() => {
		const e = document.querySelector('svg > *')
		const total = e.getTotalLength()
		const step = Math.min(0.05, total)
		const at = length => {
			const p = e.getPointAtLength(length)
			return [p.x, p.y]
		}
		const angle = (from, to) => {
			const [dx, dy] = [to[0] - from[0], to[1] - from[1]]
			return dx === 0 && dy === 0 ? 0 : Math.atan2(dy, dx) * 180 / Math.PI
		}
		const start = at(0)
		const end = at(total)
		return [
			['start', ...start, angle(start, at(step))],
			['end', ...end, angle(at(total - step), end)],
		]
	})
	for (const [which, x, y, angle] of ends) {
		lines.push([c.name, which, x.toFixed(4), y.toFixed(4), angle.toFixed(4)].join('\t'))
	}
}
await browser.close()
fs.writeFileSync(outFile, lines.join('\n') + '\n')
console.log(`${cases.length} cases written to ${outFile}`)
