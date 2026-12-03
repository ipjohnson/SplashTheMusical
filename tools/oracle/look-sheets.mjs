// Draws a sheet per look of STM's own: a row per diagram of LookSpread, with mermaid.js's SVG, STM's SVG in the look as
// Chromium draws it, and STM's attribute output in the look as flutter_svg draws it, each on the look's background.
//
//   node look-sheets.mjs <look-svg-dir> <mermaid-svg-dir> <flutter-png-dir> <out-dir>
//
// look-svg-dir is the folder LookSvgsTests writes, with svg/<look>/<case>.svg and looks.txt, the background of each
// look. mermaid-svg-dir holds mermaid.js's SVG of each case, as facts.mjs writes it, under <case>.svg.
// flutter-png-dir holds <look>/<case with / as ->.png, as tools/flutter-svg-probe/check.sh draws them. Each sheet is
// written to <out-dir>/<look>.png, and a picture of each look's flowchart with groups to <out-dir>/<look>-flowchart.png.
import fs from 'node:fs'
import path from 'node:path'
import { filesUnder } from './oracle.mjs'
import { openPage } from './l4-page.mjs'

const [, , lookDir, mermaidDir, flutterDir, outDir] = process.argv
if (!outDir) {
	console.error('usage: node look-sheets.mjs <look-svg-dir> <mermaid-svg-dir> <flutter-png-dir> <out-dir>')
	process.exit(2)
}

const looks = fs.readFileSync(path.join(lookDir, 'looks.txt'), 'utf8').trim().split('\n').map(line => line.split('\t'))
const panel = { width: 460, height: 520 }
const columns = ['mermaid.js', 'STM in Chromium', 'STM through flutter_svg']
const { browser, page, stageOf, rasterize } = await openPage({ fullSize: true })

// A raster of an SVG at twice its size on a background, as base64.
async function draw(svg, background) {
	const { width, height } = await stageOf(svg)
	await page.evaluate(background => { document.getElementById('stage').style.background = background }, background)
	return { png: await rasterize(svg, width * 2, height * 2), width: width * 2, height: height * 2 }
}

// Panels under column titles, a row per case, laid out in the page's canvas and returned as base64.
async function sheet(title, rows, background) {
	return page.evaluate(async (title, columns, rows, panel, background) => {
		const gap = 24, head = 64, label = 28, scale = 2
		const width = gap + columns.length * (panel.width + gap)
		const height = head + rows.length * (label + panel.height + gap)
		const canvas = new OffscreenCanvas(width * scale, height * scale)
		const context = canvas.getContext('2d')
		context.scale(scale, scale)
		context.fillStyle = '#ffffff'
		context.fillRect(0, 0, width, height)
		context.fillStyle = '#111111'
		context.font = 'bold 22px "Liberation Sans"'
		context.fillText(title, gap, 36)
		context.font = '14px "Liberation Sans"'
		columns.forEach((column, i) => context.fillText(column, gap + i * (panel.width + gap), 58))
		for (let r = 0; r < rows.length; r++) {
			const top = head + r * (label + panel.height + gap)
			context.fillStyle = '#111111'
			context.font = '13px "Liberation Sans"'
			context.fillText(rows[r].name, gap, top + 18)
			for (let c = 0; c < columns.length; c++) {
				const x = gap + c * (panel.width + gap)
				const y = top + label
				const cell = rows[r].cells[c]
				context.fillStyle = c === 0 ? '#ffffff' : background
				context.fillRect(x, y, panel.width, panel.height)
				if (cell) {
					const image = new Image()
					image.src = 'data:image/png;base64,' + cell.png
					await image.decode()
					const fit = Math.min(1, panel.width / (image.width / 2), panel.height / (image.height / 2)) / 2
					const w = image.width * fit, h = image.height * fit
					context.drawImage(image, x + (panel.width - w) / 2, y + (panel.height - h) / 2, w, h)
				} else {
					context.fillStyle = '#999999'
					context.fillText('missing', x + 8, y + 20)
				}
				context.strokeStyle = '#cccccc'
				context.strokeRect(x - 0.5, y - 0.5, panel.width + 1, panel.height + 1)
			}
		}
		const bytes = new Uint8Array(await (await canvas.convertToBlob({ type: 'image/png' })).arrayBuffer())
		let text = ''
		for (const b of bytes) text += String.fromCharCode(b)
		return btoa(text)
	}, title, columns, rows, panel, background)
}

fs.mkdirSync(outDir, { recursive: true })
const mermaid = new Map()
for (const [name, background] of looks) {
	const folder = path.join(lookDir, 'svg', name)
	const rows = []
	for (const file of filesUnder(folder).filter(f => f.endsWith('.svg'))) {
		const id = file.replace(/\.svg$/, '')
		const own = await draw(fs.readFileSync(path.join(folder, file), 'utf8'), background)
		const mermaidFile = path.join(mermaidDir, id + '.svg')
		if (!mermaid.has(id)) {
			mermaid.set(id, fs.existsSync(mermaidFile) ? await draw(fs.readFileSync(mermaidFile, 'utf8'), '#ffffff') : null)
		}
		const flutterFile = path.join(flutterDir, name, id.replaceAll('/', '-') + '.png')
		const flutter = fs.existsSync(flutterFile) ? { png: fs.readFileSync(flutterFile).toString('base64') } : null
		rows.push({ name: id, cells: [mermaid.get(id), own, flutter] })
		if (id === 'flowchart/mermaider-rfc-build-flow' || id === 'flowchart/semantic-classes') {
			const picture = id.endsWith('semantic-classes') ? `${name}-classes.png` : `${name}-flowchart.png`
			fs.writeFileSync(path.join(outDir, picture), await page.evaluate(async (png, background) => {
				const image = new Image()
				image.src = 'data:image/png;base64,' + png
				await image.decode()
				const canvas = new OffscreenCanvas(image.width, image.height)
				const context = canvas.getContext('2d')
				context.fillStyle = background
				context.fillRect(0, 0, image.width, image.height)
				context.drawImage(image, 0, 0)
				const bytes = new Uint8Array(await (await canvas.convertToBlob({ type: 'image/png' })).arrayBuffer())
				let text = ''
				for (const b of bytes) text += String.fromCharCode(b)
				return btoa(text)
			}, own.png, background), 'base64')
		}
	}
	const title = `${name}: STM's look ${name}, drawn on ${background}, beside mermaid.js`
	fs.writeFileSync(path.join(outDir, name + '.png'), await sheet(title, rows, background), 'base64')
	console.log(`${name}: ${rows.length} diagrams`)
}
await browser.close()
