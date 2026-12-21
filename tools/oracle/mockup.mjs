// The oracle of the mockup diagram type, which mermaid.js does not have: Chromium's layout of the HTML page STM writes
// of each case, as tests/SplashTheMusical.Conformance/Mockups/MockupPage.cs describes it.
//
//   node tools/oracle/mockup.mjs <pages> <corpus> [<screenshots>]
//
// <pages> holds <case>.html, and <case>.svg, STM's drawing, when screenshots are wanted. For each page it writes
// <corpus>/<case>.chromium.txt: a line for each element in document order with its path, its tag and its border box,
// and a line `#text` for each line box of a text. A run of a line is listed as an element, with the box of its parts,
// and a br is not listed. A line break that white-space: pre keeps has a box of no width, which is not listed. An
// element with display: none is `none`, and nothing under it is listed. Nothing inside an input, a select, a textarea,
// an img or an icon is listed either. It also writes
// <corpus>/<case>.chromium.png, Chromium's picture of the page at one pixel per CSS pixel, which MockupPictureTests
// scores STM's raster against. With <screenshots> it writes <case>.png there, Chromium's picture on the left and STM's
// SVG drawn in Chromium on the right.
// Every page is drawn in the bundled Liberation Sans, and its --mono in the bundled Liberation Mono, which STM measures
// monospace with. A run never reaches the network.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import puppeteer from 'puppeteer'
import { fontFaces } from './l4-page.mjs'

const root = path.dirname(fileURLToPath(import.meta.url))
const [pages, corpus, screenshots] = process.argv.slice(2)
if (!pages || !corpus) {
	console.error('usage: node tools/oracle/mockup.mjs <pages> <corpus> [<screenshots>]')
	process.exit(2)
}

// l4-page.mjs's faces key every L4 raster, so the monospaced ones are listed here and not there.
const monoFaces = [
	{ file: 'LiberationMono-Regular.ttf', weight: '400', style: 'normal' },
	{ file: 'LiberationMono-Bold.ttf', weight: '700', style: 'normal' },
	{ file: 'LiberationMono-Italic.ttf', weight: '400', style: 'italic' },
	{ file: 'LiberationMono-BoldItalic.ttf', weight: '700', style: 'italic' },
]
const faces = [
	...fontFaces.map(face => ({ ...face, family: 'Liberation Sans' })),
	...monoFaces.map(face => ({ ...face, family: 'Liberation Mono' })),
].map(face => ({ ...face, data: fs.readFileSync(path.join(root, 'fonts', face.file)).toString('base64') }))

async function addFonts(page) {
	await page.evaluate(async faces => {
		for (const face of faces) {
			const bytes = Uint8Array.from(atob(face.data), c => c.charCodeAt(0))
			const font = new FontFace(face.family, bytes.buffer, { weight: face.weight, style: face.style })
			await font.load()
			document.fonts.add(font)
		}
		await document.fonts.ready
	}, faces)
}

function boxes() {
	const lines = []
	const round = n => +n.toFixed(2) + 0
	const line = (path, tag, b) => lines.push(`${path} ${tag} ${round(b.x)} ${round(b.y)} ${round(b.width)} ${round(b.height)}`)
	function walk(element, path) {
		const tag = element.tagName.toLowerCase()
		if (getComputedStyle(element).display === 'none') {
			lines.push(`${path} ${tag} none`)
			return
		}
		line(path, tag, element.getBoundingClientRect())
		// A control, an img and an icon hold nothing in a mockup: a select's option and a textarea's value are the page's.
		if (['input', 'select', 'textarea', 'img', 'icon'].includes(tag)) return
		// The page wraps a text that an ellipsis cuts in a mockup-text block, whose text is its element's, and a text of
		// runs in a mockup-line block, whose texts and runs are its element's.
		const children = [...element.childNodes].flatMap(child => child.nodeName === 'MOCKUP-LINE' ? [...child.childNodes] : [child])
		for (const child of children) {
			const node = child.nodeName === 'MOCKUP-TEXT' ? child.firstChild : child
			if (!node || node.nodeType !== Node.TEXT_NODE || !node.textContent.trim()) continue
			const range = document.createRange()
			range.selectNodeContents(node)
			for (const rect of range.getClientRects()) if (rect.width > 0) line(path, '#text', rect)
		}
		let index = 0
		for (const child of children) {
			// A br's break shows in the lines around it, so it is not listed.
			if (child.nodeType === Node.ELEMENT_NODE && !['MOCKUP-TEXT', 'BR'].includes(child.tagName)) walk(child, `${path === '/' ? '' : path}/${index++}`)
		}
	}
	walk(document.documentElement, '/')
	return lines
}

const browser = await puppeteer.launch({ headless: 'shell' })
const page = await browser.newPage()
await page.setViewport({ width: 1600, height: 1200, deviceScaleFactor: 1 })
await page.setJavaScriptEnabled(true)
if (screenshots) fs.mkdirSync(screenshots, { recursive: true })

const names = fs.readdirSync(pages).filter(f => f.endsWith('.html')).map(f => f.slice(0, -5)).sort()
// Shows the content in a new document, because a page keeps its adopted stylesheet when its content is replaced.
async function show(html) {
	await page.goto('about:blank')
	await page.setContent(html, { waitUntil: 'load' })
	await addFonts(page)
}

for (const name of names) {
	await show(fs.readFileSync(path.join(pages, name + '.html'), 'utf8'))
	const lines = await page.evaluate(boxes)
	fs.writeFileSync(path.join(corpus, name + '.chromium.txt'), lines.join('\n') + '\n')
	const [, , width, height] = lines[0].split(' ').slice(2).map(Number)
	const clip = { x: 0, y: 0, width: Math.max(1, Math.ceil(width)), height: Math.max(1, Math.ceil(height)) }
	const chromium = await page.screenshot({ clip, encoding: 'base64' })
	fs.writeFileSync(path.join(corpus, name + '.chromium.png'), Buffer.from(chromium, 'base64'))
	if (!screenshots) continue

	const svg = fs.readFileSync(path.join(pages, name + '.svg'), 'utf8')
	await show(`<body style="margin:0">${svg}</body>`)
	const stm = await page.screenshot({ clip, encoding: 'base64' })
	const label = 'font: 12px sans-serif; color: #555; margin: 0 0 4px'
	await show(
		`<body style="margin:12px;background:#e9e9ee;display:flex;gap:12px;width:max-content">` +
		`<div><p style="${label}">Chromium</p><img src="data:image/png;base64,${chromium}"></div>` +
		`<div><p style="${label}">STM</p><img src="data:image/png;base64,${stm}"></div></body>`)
	const size = await page.evaluate(() => {
		const boxes = [...document.images].map(image => image.getBoundingClientRect())
		return { width: Math.max(...boxes.map(b => b.right)), height: Math.max(...boxes.map(b => b.bottom)) }
	})
	await page.screenshot({ path: path.join(screenshots, name + '.png'), clip: { x: 0, y: 0, width: Math.ceil(size.width) + 12, height: Math.ceil(size.height) + 12 } })
}

await browser.close()
console.log(`Chromium laid out ${names.length} mockup pages.`)
