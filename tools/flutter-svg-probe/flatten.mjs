// The spike behind docs/looks-and-svg-writers.md: Chromium resolves STM's stylesheet, and the result is written back
// as presentation attributes with each marker drawn as a g of its shapes at the path's end. That is the form the
// attribute output of SvgWriter is to produce. README.md describes the probe.
//
//   node flatten.mjs <oracle-dir> <probe-dir> <name=svg-file>...
//
// For each file it writes <probe-dir>/png/<name>-chrome.png, Chromium's raster of the SVG as STM wrote it, and two
// files for the Dart test to draw: <probe-dir>/svg/<name>-1-as-written.svg and <probe-dir>/svg/<name>-2-flattened.svg.
import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'
const [, , oracleDir, outDir, ...inputs] = process.argv
const puppeteer = createRequire(path.join(oracleDir, 'package.json'))('puppeteer')
fs.mkdirSync(path.join(outDir, 'png'), { recursive: true })
fs.mkdirSync(path.join(outDir, 'svg'), { recursive: true })
const browser = await puppeteer.launch()
const page = await browser.newPage()
await page.setViewport({ width: 1400, height: 1000, deviceScaleFactor: 2 })
for (const input of inputs) {
	const [name, file] = input.split('=')
	const svg = fs.readFileSync(file, 'utf8')
	await page.setContent(`<body style="margin:0;background:#fff">${svg}</body>`)
	await (await page.$('svg')).screenshot({ path: path.join(outDir, 'png', `${name}-chrome.png`) })
	const flat = await page.evaluate(() => {
		const ns = 'http://www.w3.org/2000/svg'
		const svg = document.querySelector('svg')
		const shapes = 'rect,circle,ellipse,polygon,polyline,line,path,text,tspan'
		const props = ['fill', 'stroke', 'stroke-width', 'stroke-dasharray', 'stroke-linecap', 'stroke-linejoin', 'stroke-opacity', 'fill-opacity', 'opacity', 'font-size', 'font-weight', 'font-style', 'text-anchor']
		const read = el => {
			const cs = getComputedStyle(el)
			const out = {}
			for (const p of props) out[p] = cs.getPropertyValue(p)
			return out
		}
		const write = (el, values) => {
			for (const p of props) {
				const v = values[p]
				if (!v) continue
				if (p === 'stroke-dasharray' && v === 'none') el.removeAttribute(p)
				else el.setAttribute(p, v.replace(/px/g, ''))
			}
			if (el.localName === 'text' || el.localName === 'tspan') el.setAttribute('font-family', 'Liberation Sans')
		}
		const drawn = [...svg.querySelectorAll(shapes)].filter(el => !el.closest('marker'))
		const styles = drawn.map(read)
		const arrows = []
		for (const el of svg.querySelectorAll('path,line,polyline')) {
			if (el.closest('marker')) continue
			const cs = getComputedStyle(el)
			for (const which of ['markerStart', 'markerEnd']) {
				const m = /#([^")]+)/.exec(cs[which] || '')
				const marker = m && document.getElementById(m[1])
				const length = el.getTotalLength()
				if (!marker || !length) continue
				const atEnd = which === 'markerEnd'
				const p = el.getPointAtLength(atEnd ? length : 0)
				const q = el.getPointAtLength(atEnd ? Math.max(0, length - 0.1) : Math.min(length, 0.1))
				let angle = atEnd ? Math.atan2(p.y - q.y, p.x - q.x) : Math.atan2(q.y - p.y, q.x - p.x)
				const orient = marker.getAttribute('orient') ?? '0'
				if (orient === 'auto-start-reverse') angle += atEnd ? 0 : Math.PI
				else if (orient !== 'auto') angle = (parseFloat(orient) || 0) * Math.PI / 180
				const box = marker.viewBox.baseVal
				let scale = box && box.width ? Math.min(marker.markerWidth.baseVal.value / box.width, marker.markerHeight.baseVal.value / box.height) : 1
				if (marker.getAttribute('markerUnits') !== 'userSpaceOnUse') scale *= parseFloat(cs.strokeWidth)
				const g = document.createElementNS(ns, 'g')
				g.setAttribute('transform', `translate(${p.x},${p.y}) rotate(${angle * 180 / Math.PI}) scale(${scale}) translate(${-marker.refX.baseVal.value},${-marker.refY.baseVal.value})`)
				for (const child of marker.children) {
					const copy = child.cloneNode(true)
					const from = [child, ...child.querySelectorAll(shapes)]
					const to = [copy, ...copy.querySelectorAll(shapes)]
					from.forEach((source, i) => write(to[i], read(source)))
					g.appendChild(copy)
				}
				arrows.push([el, g])
			}
		}
		drawn.forEach((el, i) => write(el, styles[i]))
		for (const [el, g] of arrows) el.after(g)
		for (const el of svg.querySelectorAll('style,filter,marker')) el.remove()
		for (const el of svg.querySelectorAll('*')) for (const a of ['marker-start', 'marker-end', 'marker-mid', 'filter', 'class', 'style']) el.removeAttribute(a)
		for (const el of svg.querySelectorAll('defs')) if (!el.children.length) el.remove()
		return new XMLSerializer().serializeToString(svg)
	})
	fs.writeFileSync(path.join(outDir, 'svg', `${name}-1-as-written.svg`), svg.replace(/ font-family="[^"]*"/g, ' font-family="Liberation Sans"').replace('<svg ', '<svg font-family="Liberation Sans" '))
	fs.writeFileSync(path.join(outDir, 'svg', `${name}-2-flattened.svg`), flat)
	console.log(name, svg.length, flat.length)
}
await browser.close()
