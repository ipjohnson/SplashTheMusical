// Writes Chromium's placement of text for TextBaselineTests, in two files.
//
//   node text-fixture.mjs <cases.txt> <baselines.txt> <painted.txt>
//
// baselines.txt: for every text and tspan with an id in the cases, the y of the alphabetic baseline its first character
// is laid out on, after dy and dominant-baseline or alignment-baseline have moved it, then the y it is laid out on
// with every dominant-baseline and alignment-baseline removed. A case line is "case <name>" followed by a tab and the
// markup of the root's children. getStartPositionOfChar leaves a dominant-baseline out, so the baseline is read from
// getExtentOfChar: the top of the character's cell, less that of the same font drawn on the baseline 0.
//
// painted.txt: the whole pixel Chromium paints a line's baseline on, for each dominant-baseline value, at bases a
// quarter pixel apart, with the characters in the text, in a tspan, and in a tspan with the value as its alignment-baseline. It is found by drawing the line and plain lines
// on each whole pixel, and taking the one whose pixels are the same. Chromium rounds a tspan's position before it
// shifts the baseline, and the extent does not show that.
//
// Every case is drawn in the bundled Liberation Sans at a scale of 1, because Chromium rounds a font's ascent and
// descent in device pixels.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { openPage } from './l4-page.mjs'

const [, , casesFile, baselinesFile, paintedFile] = process.argv
if (!casesFile || !baselinesFile || !paintedFile) {
	console.error('usage: node text-fixture.mjs <cases.txt> <baselines.txt> <painted.txt>')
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
const version = await browser.version()
const lines = ['# Chromium\'s baseline and start y of the first character of each text and tspan with an id in cases.txt. Written by tools/oracle/text-fixture.mjs', `# ${version}`]
for (const c of cases) {
	const baselines = await page.evaluate(markup => {
		const host = document.createElement('div')
		host.style.cssText = 'position:absolute;left:0;top:0'
		host.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" width="400" height="200" viewBox="0 0 400 200">${markup}</svg>`
		document.body.append(host)
		const svg = host.querySelector('svg')
		const baselines = () => {
			const result = new Map()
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
				result.set(e.id, e.getExtentOfChar(0).y - top)
			}
			return result
		}
		const shifted = baselines()
		for (const e of svg.querySelectorAll('*')) {
			e.removeAttribute('dominant-baseline')
			e.removeAttribute('alignment-baseline')
		}
		const unshifted = baselines()
		host.remove()
		return [...shifted].map(([id, y]) => [id, y, unshifted.get(id)])
	}, c.markup)
	for (const [id, y, start] of baselines) lines.push([c.name, id, y.toFixed(4), start.toFixed(4)].join('\t'))
}
fs.writeFileSync(baselinesFile, lines.join('\n') + '\n')

// The painted pixel of a line: the whole-pixel y of the plain line whose raster is the same.
const size = 300
const shot = async body => {
	await page.evaluate((body, size) => {
		const stage = document.getElementById('stage')
		stage.style.width = stage.style.height = size + 'px'
		stage.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" width="${size}" height="${size}" viewBox="0 0 ${size} ${size}"><rect width="${size}" height="${size}" fill="#fff"/>${body}</svg>`
	}, body, size)
	return page.screenshot({ clip: { x: 0, y: 0, width: size, height: size }, encoding: 'base64' })
}
const same = (a, b) => page.evaluate(async (a, b, size) => {
	const read = async png => {
		const image = new Image()
		image.src = 'data:image/png;base64,' + png
		await image.decode()
		const context = new OffscreenCanvas(size, size).getContext('2d')
		context.drawImage(image, 0, 0)
		return context.getImageData(0, 0, size, size).data
	}
	const [x, y] = [await read(a), await read(b)]
	for (let k = 0; k < x.length; k++) if (x[k] !== y[k]) return false
	return true
}, a, b, size)
const plain = new Map()
const painted = []
const forms = [
	['central', 16, 400], ['middle', 16, 400], ['hanging', 20, 400], ['mathematical', 14, 700], ['text-before-edge', 14, 400],
	['ideographic', 12, 400], ['central', 11, 400],
]
for (const [baseline, fontSize, weight] of forms) {
	const font = `x="20" font-family="Liberation Sans" font-size="${fontSize}" font-weight="${weight}"`
	for (const base of [100, 100.25, 100.5, 100.75]) {
		for (const form of ['text', 'tspan', 'tspan-alignment']) {
			const line = form === 'text'
				? `<text ${font} y="${base}" dominant-baseline="${baseline}">Database Server</text>`
				: form === 'tspan'
					? `<text ${font} y="${base - 3}" dominant-baseline="${baseline}"><tspan x="20" dy="3">Database Server</tspan></text>`
					: `<text ${font} y="${base - 3}"><tspan x="20" dy="3" alignment-baseline="${baseline}">Database Server</tspan></text>`
			const target = await shot(line)
			let found
			for (let y = 80; y <= 130 && found === undefined; y++) {
				const key = `${fontSize}/${weight}/${y}`
				if (!plain.has(key)) plain.set(key, await shot(`<text ${font} y="${y}">Database Server</text>`))
				if (await same(target, plain.get(key))) found = y
			}
			painted.push([baseline, fontSize, weight, base, form, found ?? 'none'].join('\t'))
		}
	}
}
await browser.close()
fs.writeFileSync(paintedFile, ['# The whole pixel Chromium paints a line\'s baseline on: dominant-baseline, font size, weight, y, whether the characters are in the text or in a tspan, and the pixel. Written by tools/oracle/text-fixture.mjs', `# ${version}`, ...painted].join('\n') + '\n')
console.log(`${cases.length} cases written to ${baselinesFile}, ${painted.length} lines to ${paintedFile}`)
