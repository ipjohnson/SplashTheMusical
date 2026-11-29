// The probe behind the table of README.md: one small SVG per element and attribute STM writes, drawn by Chromium and
// by flutter_svg. README.md describes the probe.
//
//   node features.mjs write <dir>     writes <dir>/svg/<feature>.svg and Chromium's raster <dir>/chrome/<feature>.png
//   node features.mjs compare <dir>   compares <dir>/chrome with <dir>/flutter, the PNGs check.sh drew, and writes
//                                     <dir>/report.md and <dir>/sheet-<n>.png, Chromium's raster left of flutter_svg's
//
// The share in the report is the share of inked pixels whose colour differs by more than 64 in a channel. Text differs
// by its antialiasing alone, so a text feature is read from the sheet.
import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'
import { fileURLToPath } from 'node:url'

const here = path.dirname(fileURLToPath(import.meta.url))
const oracle = path.join(here, '..', 'oracle')
const puppeteer = createRequire(path.join(oracle, 'package.json'))('puppeteer')
const [, , mode, dir] = process.argv
if (!['write', 'compare'].includes(mode) || !dir) {
	console.error('usage: node features.mjs write|compare <dir>')
	process.exit(2)
}

const faces = [
	['LiberationSans-Regular.ttf', 'normal', 'normal'],
	['LiberationSans-Bold.ttf', 'bold', 'normal'],
	['LiberationSans-Italic.ttf', 'normal', 'italic'],
	['LiberationSans-BoldItalic.ttf', 'bold', 'italic'],
]
const fontCss = faces.map(([file, weight, style]) =>
	`@font-face{font-family:'Liberation Sans';font-weight:${weight};font-style:${style};src:url(data:font/ttf;base64,${fs.readFileSync(path.join(oracle, 'fonts', file)).toString('base64')})}`).join('')

const label = (x, y, text, attributes = '') => `<text x="${x}" y="${y}" font-size="16"${attributes ? ' ' + attributes : ''}>${text}</text>`
const rule = y => `<line x1="0" y1="${y}" x2="400" y2="${y}" stroke="#d00" stroke-width="1"/>`

// Each feature: [name, body, width, height]. A feature's ids are its own, because each is drawn as its own document.
const features = pngDataUri => {
	const icon = '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20"><circle cx="10" cy="10" r="8" fill="#16a34a"/></svg>'
	const svgDataUri = 'data:image/svg+xml;base64,' + Buffer.from(icon).toString('base64')
	return [
		// Elements.
		['el-g', '<g transform="translate(20,10)" fill="#2563eb"><rect width="60" height="40"/><g fill="#dc2626"><rect x="80" width="60" height="40"/></g></g>'],
		['el-defs', '<defs><rect id="r" width="400" height="60" fill="#dc2626"/></defs><rect x="10" y="10" width="40" height="40" fill="#16a34a"/>'],
		['el-title-desc', '<title>A title</title><desc>A description</desc><g><title>Inner</title><rect x="10" y="10" width="40" height="40" fill="#16a34a"/></g>'],
		['el-rect', '<rect x="10" y="10" width="80" height="40" fill="#eceff4" stroke="#7b8794" stroke-width="2"/><rect x="110" y="10" width="80" height="40" rx="10" ry="10" fill="#dbeafe" stroke="#2563eb"/><rect x="210" y="10" width="80" height="40" rx="5" fill="#dcfce7" stroke="#16a34a"/>'],
		['el-circle', '<circle cx="40" cy="30" r="20" fill="#dbeafe" stroke="#2563eb" stroke-width="2"/>'],
		['el-ellipse', '<ellipse cx="60" cy="30" rx="50" ry="20" fill="#dbeafe" stroke="#2563eb" stroke-width="2"/>'],
		['el-polygon', '<polygon points="10,50 50,10 90,50" fill="#fee2e2" stroke="#dc2626" stroke-width="2"/><polygon points="110,30 130,10 170,10 190,30 170,50 130,50" fill="#dcfce7" stroke="#16a34a"/>'],
		['el-polyline', '<polyline points="10,50 50,10 90,50 130,10" fill="none" stroke="#dc2626" stroke-width="2"/>'],
		['el-line', '<line x1="10" y1="10" x2="190" y2="50" stroke="#2563eb" stroke-width="2"/><line x1="10" y1="50" x2="190" y2="10" stroke="#16a34a"/>'],
		['el-path', '<path d="M10,50 L40,10 C60,10 60,50 80,50 Q100,10 120,30 A20,20 0 0,1 160,30 H190 V50 Z" fill="#dbeafe" stroke="#2563eb" stroke-width="2"/><path d="m210 10 l20 0 c10 0 10 40 20 40 q10 -20 20 0 h20 v-40 z" fill="none" stroke="#dc2626"/>', 320],
		['el-text', label(10, 30, 'Liberation Sans 16') + '<text x="200" y="50" font-size="12" fill="#2563eb">blue 12</text>', 320],
		['el-tspan', '<text font-size="16"><tspan x="10" y="20">first line</tspan><tspan x="10" y="40">second line</tspan></text><text x="150" y="30" font-size="16">a <tspan fill="#dc2626">red</tspan> word</text>', 320],
		['el-marker', '<defs><marker id="m" viewBox="0 0 10 10" refX="5" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse"><path d="M 0 0 L 10 5 L 0 10 z" fill="#333"/></marker></defs><path d="M10,30 L180,30" stroke="#333" stroke-width="1" marker-end="url(#m)" marker-start="url(#m)"/>'],
		['el-image-png', `<image href="${pngDataUri}" width="60" height="40" preserveAspectRatio="none" transform="translate(10,10)"/>`],
		['el-image-png-stretched', `<image href="${pngDataUri}" width="40" height="50" preserveAspectRatio="none" transform="translate(10,5)"/><image href="${pngDataUri}" width="40" height="50" transform="translate(80,5)"/>`],
		['el-image-svg', `<image href="${svgDataUri}" width="40" height="40" preserveAspectRatio="none" transform="translate(10,10)"/>`],
		['el-svg-nested', '<g transform="translate(10,6)"><svg width="48" height="48" viewBox="0 0 80 80"><g><rect width="80" height="80" fill="#087ebf" stroke-width="0px"/><circle cx="40" cy="40" r="20" fill="#fff"/></g></svg></g><g transform="translate(80,6)"><svg width="48" height="48" viewBox="-40 -40 80 80"><circle r="38" fill="#dc2626"/></svg></g>'],
		['el-linearGradient', '<defs><linearGradient id="a" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#2563eb"/><stop offset="1" stop-color="#dc2626" stop-opacity="0.3"/></linearGradient><linearGradient id="b" gradientUnits="userSpaceOnUse" x1="110" y1="0" x2="190" y2="0"><stop offset="0%" stop-color="#16a34a"/><stop offset="100%" stop-color="#ffffff"/></linearGradient></defs><rect x="10" y="10" width="80" height="40" fill="url(#a)"/><rect x="110" y="10" width="80" height="40" fill="url(#b)"/>'],
		['el-radialGradient', '<defs><radialGradient id="a" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="#ffffff"/><stop offset="1" stop-color="#2563eb"/></radialGradient></defs><rect x="10" y="10" width="80" height="40" fill="url(#a)"/>'],
		['el-clipPath', '<defs><clipPath id="c"><circle cx="50" cy="30" r="20"/></clipPath></defs><rect x="10" y="5" width="80" height="50" fill="#2563eb" clip-path="url(#c)"/>'],
		['el-mask', '<defs><mask id="k"><rect x="0" y="0" width="200" height="60" fill="#fff"/><circle cx="50" cy="30" r="15" fill="#000"/></mask></defs><rect x="10" y="5" width="80" height="50" fill="#2563eb" mask="url(#k)"/>'],
		['el-filter', '<defs><filter id="f" height="130%" width="130%"><feDropShadow dx="4" dy="4" stdDeviation="0" flood-opacity="0.5" flood-color="#000000"/></filter><filter id="b"><feGaussianBlur stdDeviation="2"/><feOffset dx="2" dy="2"/><feFlood flood-color="#000"/><feComposite operator="in" in2="SourceAlpha"/><feMerge><feMergeNode/><feMergeNode in="SourceGraphic"/></feMerge><feBlend mode="normal" in="SourceGraphic"/><feColorMatrix type="saturate" values="0"/><feMorphology radius="1"/></filter></defs><rect x="10" y="10" width="60" height="30" fill="#dbeafe" stroke="#2563eb" filter="url(#f)"/><rect x="110" y="10" width="60" height="30" fill="#dbeafe" filter="url(#b)"/>'],
		['el-style', '<style>.a{fill:#dc2626}</style><rect class="a" x="10" y="10" width="40" height="40"/>'],

		// Attributes on the root.
		['at-viewBox', '<rect x="0" y="0" width="40" height="15" fill="#2563eb"/><circle cx="60" cy="15" r="10" fill="#dc2626"/>', 200, 60, 'viewBox="0 0 100 30"'],
		['at-preserveAspectRatio', '<rect x="0" y="0" width="100" height="100" fill="#2563eb"/><circle cx="50" cy="50" r="40" fill="#dc2626"/>', 200, 60, 'viewBox="0 0 100 100" preserveAspectRatio="xMidYMid meet"'],
		['at-metadata', '<g id="n1" class="node default" role="img" aria-roledescription="flowchart" aria-labelledby="t" data-id="A" data-look="classic"><rect id="r" class="basic label-container" x="10" y="10" width="40" height="40" fill="#16a34a"/></g>'],

		// Transforms.
		['at-transform', '<rect transform="translate(20,10)" width="30" height="30" fill="#2563eb"/><rect transform="translate(90,30) rotate(45)" x="-12" y="-12" width="24" height="24" fill="#dc2626"/><rect transform="translate(130,10) scale(2,1)" width="15" height="30" fill="#16a34a"/><rect transform="matrix(1,0,0.5,1,180,10)" width="30" height="30" fill="#7b8794"/><g transform="translate(240, 30) rotate(-30)"><rect x="-15" y="-10" width="30" height="20" fill="#f59e0b"/></g>', 300],

		// Paint.
		['at-fill-hex', '<rect x="10" y="10" width="40" height="40" fill="#2563eb"/><rect x="60" y="10" width="40" height="40" fill="#d22"/><rect x="110" y="10" width="40" height="40" fill="#2563EB"/>'],
		['at-fill-hex-alpha', '<rect x="10" y="10" width="40" height="40" fill="#2563eb80"/><rect x="60" y="10" width="40" height="40" fill="#d228"/><rect x="30" y="30" width="40" height="20" fill="#00000040"/>'],
		['at-fill-named', '<rect x="10" y="10" width="40" height="40" fill="lightgrey"/><rect x="60" y="10" width="40" height="40" fill="black"/><rect x="110" y="10" width="40" height="40" fill="white" stroke="black"/><rect x="160" y="10" width="30" height="40" fill="red"/>'],
		['at-fill-none', '<rect x="10" y="10" width="40" height="40" fill="none" stroke="#2563eb"/><rect x="60" y="10" width="40" height="40" fill="transparent" stroke="#dc2626"/>'],
		['at-fill-transparent', '<rect x="0" y="0" width="200" height="60" fill="#2563eb"/><rect x="20" y="10" width="40" height="40" fill="transparent"/>'],
		['at-fill-rgb', '<rect x="10" y="10" width="40" height="40" fill="rgb(37, 99, 235)"/><rect x="60" y="10" width="40" height="40" fill="rgba(220, 38, 38, 0.5)"/><rect x="110" y="10" width="40" height="40" fill="rgb(22,163,74)"/>'],
		['at-fill-hsl', '<rect x="10" y="10" width="40" height="40" fill="hsl(240, 100%, 46.2745098039%)"/><rect x="60" y="10" width="40" height="40" fill="hsl(80, 100%, 96.2745098039%)"/><rect x="110" y="10" width="40" height="40" fill="hsla(0, 70%, 50%, 0.5)"/>'],
		['at-fill-hsl-negative', '<rect x="10" y="10" width="40" height="40" fill="hsl(-120, 60%, 50%)"/><rect x="60" y="10" width="40" height="40" fill="hsl(-40, 80%, 50%)"/><rect x="110" y="10" width="40" height="40" fill="hsl(-120, 0%, 80%)"/>'],
		['at-color-currentColor', '<g color="#dc2626"><rect x="10" y="10" width="40" height="40" fill="currentColor"/><rect x="60" y="10" width="40" height="40" fill="none" stroke="currentColor" stroke-width="3"/></g>'],
		['at-fill-opacity', '<rect x="0" y="20" width="200" height="20" fill="#000"/><rect x="10" y="10" width="40" height="40" fill="#2563eb" fill-opacity="0.5"/><rect x="60" y="10" width="40" height="40" fill="#2563eb" fill-opacity="0.2" stroke="#dc2626" stroke-width="4"/>'],
		['at-stroke-opacity', '<rect x="0" y="20" width="200" height="20" fill="#000"/><rect x="10" y="10" width="40" height="40" fill="none" stroke="#2563eb" stroke-width="8" stroke-opacity="0.4"/>'],
		['at-opacity-g', '<rect x="0" y="20" width="200" height="20" fill="#000"/><g opacity="0.5"><rect x="10" y="10" width="40" height="40" fill="#2563eb"/><rect x="30" y="20" width="40" height="40" fill="#dc2626"/></g><rect x="110" y="10" width="40" height="40" fill="#16a34a" opacity="0.3"/>'],
		['at-fill-rule', '<path d="M10,10 h60 v40 h-60 z M25,20 h30 v20 h-30 z" fill="#2563eb" fill-rule="evenodd"/><path d="M110,10 h60 v40 h-60 z M125,20 h30 v20 h-30 z" fill="#2563eb"/>'],

		// Strokes.
		['at-stroke', '<rect x="10" y="10" width="40" height="40" fill="none" stroke="#2563eb"/><rect x="60" y="10" width="40" height="40" fill="none" stroke="rgb(220,38,38)"/><rect x="110" y="10" width="40" height="40" fill="none" stroke="black"/>'],
		['at-stroke-width', '<line x1="10" y1="10" x2="190" y2="10" stroke="#333" stroke-width="1"/><line x1="10" y1="25" x2="190" y2="25" stroke="#333" stroke-width="2px"/><line x1="10" y1="45" x2="190" y2="45" stroke="#333" stroke-width="3.5"/><rect x="150" y="50" width="20" height="5" stroke="#333" stroke-width="0px" fill="#dc2626"/>'],
		['at-stroke-dasharray', '<line x1="10" y1="10" x2="190" y2="10" stroke="#333" stroke-width="2" stroke-dasharray="3"/><line x1="10" y1="25" x2="190" y2="25" stroke="#333" stroke-width="2" stroke-dasharray="10,5"/><line x1="10" y1="40" x2="190" y2="40" stroke="#333" stroke-width="2" stroke-dasharray="0 4 0"/><line x1="10" y1="52" x2="190" y2="52" stroke="#333" stroke-width="2" stroke-dasharray="8 4" stroke-dashoffset="4"/>'],
		['at-stroke-dasharray-fill-none', '<line x1="10" y1="10" x2="190" y2="10" stroke="#333" stroke-width="2" stroke-dasharray="3" fill="none"/><path d="M10,25 L190,25" stroke="#333" stroke-width="2" stroke-dasharray="7.0,7.0" fill="none"/><path d="M10,40 C60,30 140,50 190,40" stroke="#333" stroke-width="2" stroke-dasharray="3 3" fill="none"/><path d="M10,52 L190,52" stroke="#333" stroke-width="2" stroke-dasharray="180 51" fill="none"/>'],
		...[['1-0', '1,0'], ['0', '0'], ['0-0', '0, 0'], ['none', 'none']].map(([suffix, value]) =>
			[`at-stroke-dasharray-${suffix}`, `<path d="M10,30 L190,30" stroke="#333" stroke-width="2" stroke-dasharray="${value}" fill="none"/><rect x="10" y="40" width="60" height="15" fill="none" stroke="#333" stroke-dasharray="${value}"/>`]),
		['at-stroke-dasharray-1-0-markers', ['M 0 0 L 10 5 L 0 10 z', 'M 1,1 l 9,9 M 10,1 l -9,9', 'M 1,1 L 14,14 M 1,14 L 14,1', 'M 0 0 L 6 5 L 0 10 M 4 0 L 10 5 L 4 10', 'M 1 1 L 11 6 L 1 11'].map((d, i) =>
			`<g transform="translate(${10 + 36 * i},15) scale(2)"><path d="${d}" stroke="#333" stroke-width="1" stroke-dasharray="1,0" fill="none"/></g>`).join('')],
		['at-stroke-linecap', '<line x1="20" y1="15" x2="180" y2="15" stroke="#333" stroke-width="10" stroke-linecap="butt"/><line x1="20" y1="30" x2="180" y2="30" stroke="#333" stroke-width="10" stroke-linecap="round"/><line x1="20" y1="45" x2="180" y2="45" stroke="#333" stroke-width="10" stroke-linecap="square"/><line x1="0" y1="0" x2="0" y2="0"/><line x1="20" y1="0" x2="20" y2="60" stroke="#d00"/><line x1="180" y1="0" x2="180" y2="60" stroke="#d00"/>'],
		['at-stroke-linejoin', '<polyline points="10,50 30,10 50,50" fill="none" stroke="#333" stroke-width="8" stroke-linejoin="miter"/><polyline points="70,50 90,10 110,50" fill="none" stroke="#333" stroke-width="8" stroke-linejoin="round"/><polyline points="130,50 150,10 170,50" fill="none" stroke="#333" stroke-width="8" stroke-linejoin="bevel"/>'],
		['at-stroke-miterlimit', '<polyline points="10,50 20,10 30,50" fill="none" stroke="#333" stroke-width="6" stroke-miterlimit="2"/><polyline points="70,50 80,10 90,50" fill="none" stroke="#333" stroke-width="6" stroke-miterlimit="10"/>'],

		// Text.
		['at-font-family', '<text x="10" y="25" font-size="16" font-family="Liberation Sans">Liberation Sans</text><text x="10" y="50" font-size="16" font-family="&quot;trebuchet ms&quot;, verdana, arial, sans-serif">trebuchet list</text>', 300, 60, 'font-family="Times"'],
		['at-font-size', '<text x="10" y="25" font-size="12">twelve</text><text x="90" y="25" font-size="16px">sixteen px</text><text x="10" y="52" font-size="24">twenty-four</text>', 300],
		['at-font-weight', '<text x="10" y="20" font-size="16" font-weight="bold">bold</text><text x="70" y="20" font-size="16" font-weight="700">700</text><text x="120" y="20" font-size="16" font-weight="normal">normal</text><text x="190" y="20" font-size="16" font-weight="400">400</text><text x="10" y="50" font-size="16" font-weight="600">600</text><text x="70" y="50" font-size="16" font-weight="bolder">bolder</text><g font-weight="bold"><text x="150" y="50" font-size="16">inherited</text></g>', 320],
		['at-font-style', '<text x="10" y="25" font-size="16" font-style="italic">italic</text><text x="90" y="25" font-size="16" font-style="normal">normal</text><text x="10" y="50" font-size="16" font-style="italic" font-weight="bold">bold italic</text>', 260],
		['at-text-anchor', '<line x1="150" y1="0" x2="150" y2="80" stroke="#d00"/><text x="150" y="20" font-size="16" text-anchor="start">start</text><text x="150" y="45" font-size="16" text-anchor="middle">middle</text><text x="150" y="70" font-size="16" text-anchor="end">end</text><g text-anchor="middle"><text x="250" y="70" font-size="12">g middle</text></g>', 300, 80],
		['at-text-anchor-tspan', '<line x1="150" y1="0" x2="150" y2="60" stroke="#d00"/><text x="150" y="20" font-size="16" text-anchor="middle"><tspan x="150" dy="0">first line</tspan><tspan x="150" dy="20">second</tspan></text>', 300],
		['at-dominant-baseline', rule(30) + label(10, 30, 'central', 'dominant-baseline="central"') + label(90, 30, 'middle', 'dominant-baseline="middle"') + label(170, 30, 'hanging', 'dominant-baseline="hanging"') + label(260, 30, 'plain'), 320],
		['at-alignment-baseline', rule(30) + label(10, 30, 'central', 'alignment-baseline="central"') + label(90, 30, 'middle', 'alignment-baseline="middle"') + label(170, 30, 'math', 'alignment-baseline="mathematical"') + label(260, 30, 'plain'), 320],
		['at-baseline-shift', rule(30) + label(10, 30, 'x<tspan baseline-shift="super" font-size="10">super</tspan>') + label(150, 30, 'x<tspan baseline-shift="-5">down</tspan>'), 320],
		['at-dy-number', rule(20) + label(10, 20, 'dy 16', 'dy="16"') + label(90, 20, 'dy -4', 'dy="-4"') + '<text x="170" y="20" font-size="16"><tspan x="170" dy="16">tspan 16</tspan></text>', 320],
		['at-dy-em', rule(20) + label(10, 20, 'dy 1em', 'dy="1em"') + '<text x="110" y="20" font-size="16"><tspan x="110" dy="1em">tspan 1em</tspan></text>' + label(230, 20, 'dy 0.35em', 'dy="0.35em"'), 340],
		['at-dx', '<line x1="50" y1="0" x2="50" y2="60" stroke="#d00"/><text x="50" y="25" font-size="16" dx="20">dx 20</text><text x="50" y="50" font-size="16"><tspan dx="20">tspan dx</tspan></text>'],
		['at-text-decoration', label(10, 25, 'underline', 'text-decoration="underline"') + label(110, 25, 'through', 'text-decoration="line-through"') + label(10, 50, 'overline', 'text-decoration="overline"'), 260],
		['at-letter-spacing', label(10, 25, 'spaced', 'letter-spacing="4"') + label(10, 50, 'normal'), 200],
		['at-word-spacing', label(10, 25, 'two words', 'word-spacing="20"') + label(10, 50, 'two words'), 200],
		['at-paint-order', '<text x="10" y="40" font-size="32" font-weight="bold" fill="#2563eb" stroke="#f59e0b" stroke-width="6" paint-order="stroke">stroke</text><text x="150" y="40" font-size="32" font-weight="bold" fill="#2563eb" stroke="#f59e0b" stroke-width="6">fill</text>', 260],
		['at-text-fill-stroke', '<text x="10" y="40" font-size="32" fill="#fee2e2" stroke="#dc2626" stroke-width="1">outlined</text>', 260],

		// Visibility.
		['at-display', '<rect x="10" y="10" width="40" height="40" fill="#dc2626" display="none"/><g display="none"><rect x="60" y="10" width="40" height="40" fill="#dc2626"/></g><rect x="110" y="10" width="40" height="40" fill="#16a34a"/>'],
		['at-visibility', '<rect x="10" y="10" width="40" height="40" fill="#dc2626" visibility="hidden"/><rect x="110" y="10" width="40" height="40" fill="#16a34a"/>'],
	].map(([name, body, width = 200, height = 60, root = '']) =>
		[name, `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}" ${root || `viewBox="0 0 ${width} ${height}"`}${root.includes('font-family') ? '' : ' font-family="Liberation Sans"'}>${body}</svg>`])
}

const browser = await puppeteer.launch()
const page = await browser.newPage()
await page.setViewport({ width: 1400, height: 1000, deviceScaleFactor: 2 })

const loadFonts = async () => {
	await page.evaluate(async () => {
		for (const weight of ['normal', 'bold']) for (const style of ['normal', 'italic']) await document.fonts.load(`${style} ${weight} 16px "Liberation Sans"`)
		await document.fonts.ready
		await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)))
	})
}

if (mode === 'write') {
	fs.mkdirSync(path.join(dir, 'svg'), { recursive: true })
	fs.mkdirSync(path.join(dir, 'chrome'), { recursive: true })
	await page.setContent('<canvas width="30" height="20"></canvas>')
	const png = await page.evaluate(() => {
		const canvas = document.querySelector('canvas')
		const context = canvas.getContext('2d')
		context.fillStyle = '#f59e0b'
		context.fillRect(0, 0, 30, 20)
		context.fillStyle = '#2563eb'
		context.fillRect(0, 0, 15, 10)
		return canvas.toDataURL('image/png')
	})
	for (const [name, svg] of features(png)) {
		fs.writeFileSync(path.join(dir, 'svg', `${name}.svg`), svg)
		await page.setContent(`<style>${fontCss}</style><body style="margin:0;background:#fff">${svg}</body>`)
		await loadFonts()
		await (await page.$('svg')).screenshot({ path: path.join(dir, 'chrome', `${name}.png`) })
	}
	console.log(`wrote ${features(png).length} features to ${dir}`)
} else {
	const names = fs.readdirSync(path.join(dir, 'chrome')).filter(f => f.endsWith('.png')).map(f => f.slice(0, -4)).sort()
	const uri = file => fs.existsSync(file) ? 'data:image/png;base64,' + fs.readFileSync(file).toString('base64') : ''
	const rows = []
	for (const name of names) {
		const chrome = uri(path.join(dir, 'chrome', `${name}.png`))
		const flutter = uri(path.join(dir, 'flutter', `${name}.png`))
		const share = !flutter ? null : await page.evaluate(async (a, b) => {
			const load = src => new Promise(resolve => { const image = new Image(); image.onload = () => resolve(image); image.src = src })
			const [x, y] = [await load(a), await load(b)]
			const width = Math.max(x.width, y.width), height = Math.max(x.height, y.height)
			const pixels = image => {
				const canvas = new OffscreenCanvas(width, height)
				const context = canvas.getContext('2d')
				context.fillStyle = '#fff'
				context.fillRect(0, 0, width, height)
				context.drawImage(image, 0, 0)
				return context.getImageData(0, 0, width, height).data
			}
			const [p, q] = [pixels(x), pixels(y)]
			let inked = 0, differing = 0
			for (let i = 0; i < p.length; i += 4) {
				if (Math.min(p[i], p[i + 1], p[i + 2], q[i], q[i + 1], q[i + 2]) > 245) continue
				inked++
				if (Math.max(Math.abs(p[i] - q[i]), Math.abs(p[i + 1] - q[i + 1]), Math.abs(p[i + 2] - q[i + 2])) > 64) differing++
			}
			return inked ? differing / inked : 0
		}, chrome, flutter)
		rows.push({ name, chrome, flutter, share })
	}
	const report = ['| Feature | Differing share of inked pixels |', '|---|---:|', ...rows.map(r => `| ${r.name} | ${r.share === null ? 'not drawn' : (100 * r.share).toFixed(1) + '%'} |`)]
	fs.writeFileSync(path.join(dir, 'report.md'), report.join('\n') + '\n')
	console.log(report.join('\n'))
	const perSheet = 12
	for (let s = 0; s * perSheet < rows.length; s++) {
		const cells = rows.slice(s * perSheet, (s + 1) * perSheet).map(r =>
			`<tr><td>${r.name}<br>${r.share === null ? 'not drawn' : (100 * r.share).toFixed(1) + '%'}</td><td><img src="${r.chrome}" style="zoom:0.5"></td><td>${r.flutter ? `<img src="${r.flutter}" style="zoom:0.5">` : ''}</td></tr>`).join('')
		await page.setContent(`<body style="margin:0;background:#fff;font:12px sans-serif"><table border="1" cellspacing="0" cellpadding="4"><tr><th>feature</th><th>Chromium</th><th>flutter_svg</th></tr>${cells}</table></body>`)
		await (await page.$('table')).screenshot({ path: path.join(dir, `sheet-${s + 1}.png`) })
	}
}
await browser.close()
