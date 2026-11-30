// Writes Chromium's baseline of every text and tspan with an id in the text cases, for TextBaselineTests: the y, in the
// text's own coordinates, of the alphabetic baseline its first character is drawn on, after dy and dominant-baseline
// or alignment-baseline have moved it.
//
//   node text-fixture.mjs <cases.txt> <baselines.txt>
//
// A case line is "case <name>" followed by a tab and the markup of the root's children. Each case is drawn in the
// bundled Liberation Sans at a scale of 1, because Chromium rounds a font's ascent and descent in device pixels.
// getStartPositionOfChar leaves the baseline shift out, so the baseline is read from getExtentOfChar: the top of the
// character's cell, less that of the same font drawn on the baseline 0.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { openPage } from './l4-page.mjs'

const [, , casesFile, outFile] = process.argv
if (!casesFile || !outFile) {
	console.error('usage: node text-fixture.mjs <cases.txt> <baselines.txt>')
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

const { browser, page } = await openPage()
const lines = ['# Chromium\'s baseline of the first character of each text and tspan with an id in cases.txt. Written by tools/oracle/text-fixture.mjs', `# ${await browser.version()}`]
for (const c of cases) {
	const baselines = await page.evaluate(markup => {
		const host = document.createElement('div')
		host.style.cssText = 'position:absolute;left:0;top:0'
		host.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" width="400" height="200" viewBox="0 0 400 200">${markup}</svg>`
		document.body.append(host)
		const svg = host.querySelector('svg')
		const result = []
		for (const e of svg.querySelectorAll('text[id], tspan[id]')) {
			const style = getComputedStyle(e)
			const reference = document.createElementNS('http://www.w3.org/2000/svg', 'text')
			reference.setAttribute('y', '0')
			reference.setAttribute('font-size', style.fontSize)
			reference.setAttribute('font-weight', style.fontWeight)
			reference.textContent = e.textContent[0]
			svg.append(reference)
			const top = reference.getExtentOfChar(0).y
			reference.remove()
			result.push([e.id, e.getExtentOfChar(0).y - top])
		}
		host.remove()
		return result
	}, c.markup)
	for (const [id, y] of baselines) lines.push([c.name, id, y.toFixed(4)].join('\t'))
}
await browser.close()
fs.writeFileSync(outFile, lines.join('\n') + '\n')
console.log(`${cases.length} cases written to ${outFile}`)
