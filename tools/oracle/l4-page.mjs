// The headless Chromium page of L4, shared by raster.mjs and same-picture.mjs: it draws an SVG in the bundled Liberation
// Sans, sizes a stage for it, screenshots it and scores two screenshots by their structural similarity.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import puppeteer from 'puppeteer'

const root = path.dirname(fileURLToPath(import.meta.url))

// The longest side of a raster, in CSS pixels. A larger SVG is scaled down to it.
export const maxSide = 800

// The side of the square blocks, in raster pixels, whose least similarity is a raster's worst region.
export const regionSide = 32

export const fontFaces = [
	{ file: 'LiberationSans-Regular.ttf', weight: '400', style: 'normal' },
	{ file: 'LiberationSans-Bold.ttf', weight: '700', style: 'normal' },
	{ file: 'LiberationSans-Italic.ttf', weight: '400', style: 'italic' },
	{ file: 'LiberationSans-BoldItalic.ttf', weight: '700', style: 'italic' },
]

// The files a raster depends on besides its SVG and Chromium.
export const pageFiles = () => [
	fs.readFileSync(fileURLToPath(import.meta.url)),
	...fontFaces.map(face => fs.readFileSync(path.join(root, 'fonts', face.file))),
]

// The page serves only the bundled font from a made-up origin, as facts.mjs's page does, so every SVG is drawn in the
// font the oracle measured it in and a run never reaches the network. With fullSize, a stage is the SVG's own size,
// not scaled down to maxSide, because Chromium rounds a font's ascent and descent in device pixels and a scaled stage
// moves a dominant-baseline by up to half a pixel.
export async function openPage({ fullSize = false } = {}) {
	const origin = 'http://oracle.invalid'
	const browser = await puppeteer.launch({ headless: 'shell' })
	const page = await browser.newPage()
	await page.setViewport({ width: maxSide, height: maxSide, deviceScaleFactor: 1 })
	await page.setRequestInterception(true)
	page.on('request', request => {
		const url = new URL(request.url())
		if (url.protocol === 'data:') return request.continue()
		if (url.origin !== origin) return request.abort()
		if (url.pathname === '/') {
			return request.respond({
				contentType: 'text/html',
				body: '<!doctype html><html><body style="margin:0;background:#fff"><div id="stage"></div></body></html>',
			})
		}
		const file = path.join(root, 'fonts', path.basename(decodeURIComponent(url.pathname)))
		if (!url.pathname.startsWith('/fonts/') || !fs.existsSync(file)) return request.respond({ status: 404, body: '' })
		request.respond({ contentType: 'font/ttf', body: fs.readFileSync(file) })
	})
	await page.goto(origin + '/')
	await page.evaluate(async faces => {
		for (const face of faces) {
			const f = new FontFace('Liberation Sans', await (await fetch('/fonts/' + face.file)).arrayBuffer(), { weight: face.weight, style: face.style })
			await f.load()
			document.fonts.add(f)
		}
		const style = document.createElement('style')
		style.textContent = `* { font-family: "Liberation Sans" !important; }
			#stage { position: absolute; left: 0; top: 0; overflow: hidden; background: #fff; }
			#stage > svg { display: block; width: 100% !important; height: 100% !important; max-width: none !important; }`
		document.head.append(style)
	}, fontFaces)

	// The size of an SVG: its viewBox, or the box of what it draws when it has none, as for mermaid's info diagram.
	async function sizeOf(svg) {
		return page.evaluate(svg => {
			const stage = document.getElementById('stage')
			stage.style.width = stage.style.height = ''
			stage.innerHTML = svg
			const element = stage.querySelector('svg')
			if (!element) return undefined
			const box = element.viewBox?.baseVal
			if (box && box.width > 0 && box.height > 0) return { width: box.width, height: box.height }
			const drawn = element.getBoundingClientRect()
			return { width: drawn.width, height: drawn.height }
		}, svg)
	}

	// The stage of a case: the size of an SVG, scaled down so its longer side is at most maxSide unless fullSize.
	async function stageOf(svg) {
		const size = (await sizeOf(svg)) ?? { width: 1, height: 1 }
		const scale = fullSize ? 1 : Math.min(1, maxSide / Math.max(size.width, size.height, 1))
		return { width: Math.max(1, Math.round(size.width * scale)), height: Math.max(1, Math.round(size.height * scale)) }
	}

	// Draws an SVG to fill a width by height stage, keeping its aspect ratio, and screenshots the stage as a PNG. With
	// still, every element gets filter: none and animation: none as inline !important styles, which win over any rule.
	async function rasterize(svg, width, height, { still = false } = {}) {
		const viewport = page.viewport()
		if (width > viewport.width || height > viewport.height) {
			await page.setViewport({ width: Math.max(viewport.width, width), height: Math.max(viewport.height, height), deviceScaleFactor: 1 })
		}
		await page.evaluate((svg, width, height, still) => {
			const stage = document.getElementById('stage')
			stage.style.width = width + 'px'
			stage.style.height = height + 'px'
			stage.innerHTML = svg
			const element = stage.querySelector('svg')
			if (still) {
				for (const e of stage.querySelectorAll('*')) {
					e.style?.setProperty('filter', 'none', 'important')
					e.style?.setProperty('animation', 'none', 'important')
				}
			}
			if (element && !element.getAttribute('viewBox')) {
				const drawn = element.getBBox()
				element.setAttribute('viewBox', `${drawn.x} ${drawn.y} ${Math.max(drawn.width, 1)} ${Math.max(drawn.height, 1)}`)
			}
		}, svg, width, height, still)
		const png = await page.screenshot({ clip: { x: 0, y: 0, width, height }, encoding: 'base64', captureBeyondViewport: false })
		await page.evaluate(() => { document.getElementById('stage').innerHTML = '' })
		return png
	}

	// The structural similarity of two PNGs of the same size, over the luma of 8 by 8 windows a stride of 4 apart, with
	// the constants of Wang et al. 2004. An image smaller than a window is one window. mean is the mean of every window.
	// worst is the least mean of the windows of one regionSide by regionSide block of the image, where a window belongs to
	// the block its top left corner is in, so a block at the right or bottom edge has the windows that start in it. region
	// is the first such block in row order, as its top left corner and side.
	async function similarity(a, b) {
		return page.evaluate(async (a, b, regionSide) => {
			const luma = async png => {
				const image = new Image()
				image.src = 'data:image/png;base64,' + png
				await image.decode()
				const canvas = new OffscreenCanvas(image.width, image.height)
				const context = canvas.getContext('2d')
				context.drawImage(image, 0, 0)
				const { data, width, height } = context.getImageData(0, 0, image.width, image.height)
				const y = new Float64Array(width * height)
				for (let i = 0; i < y.length; i++) y[i] = 0.299 * data[i * 4] + 0.587 * data[i * 4 + 1] + 0.114 * data[i * 4 + 2]
				return { y, width, height }
			}
			const x = await luma(a)
			const y = await luma(b)
			const c1 = (0.01 * 255) ** 2
			const c2 = (0.03 * 255) ** 2
			const w = Math.min(8, x.width)
			const h = Math.min(8, x.height)
			const starts = (size, window) => {
				const s = []
				for (let i = 0; i + window <= size; i += 4) s.push(i)
				if (s.at(-1) !== size - window) s.push(size - window)
				return s
			}
			let total = 0
			let count = 0
			const columns = Math.ceil(x.width / regionSide)
			const blockTotals = new Float64Array(columns * Math.ceil(x.height / regionSide))
			const blockCounts = new Uint32Array(blockTotals.length)
			for (const top of starts(x.height, h)) {
				for (const left of starts(x.width, w)) {
					let mx = 0, my = 0
					for (let r = top; r < top + h; r++) for (let c = left; c < left + w; c++) { mx += x.y[r * x.width + c]; my += y.y[r * x.width + c] }
					const n = w * h
					mx /= n
					my /= n
					let vx = 0, vy = 0, cov = 0
					for (let r = top; r < top + h; r++) {
						for (let c = left; c < left + w; c++) {
							const dx = x.y[r * x.width + c] - mx
							const dy = y.y[r * x.width + c] - my
							vx += dx * dx
							vy += dy * dy
							cov += dx * dy
						}
					}
					vx /= n - 1 || 1
					vy /= n - 1 || 1
					cov /= n - 1 || 1
					const s = ((2 * mx * my + c1) * (2 * cov + c2)) / ((mx * mx + my * my + c1) * (vx + vy + c2))
					total += s
					count++
					const block = Math.floor(top / regionSide) * columns + Math.floor(left / regionSide)
					blockTotals[block] += s
					blockCounts[block]++
				}
			}
			let worst = Infinity
			let at = 0
			for (let i = 0; i < blockTotals.length; i++) {
				if (blockCounts[i] && blockTotals[i] / blockCounts[i] < worst) {
					worst = blockTotals[i] / blockCounts[i]
					at = i
				}
			}
			const region = { x: (at % columns) * regionSide, y: Math.floor(at / columns) * regionSide, side: regionSide }
			return { mean: total / count, worst, region }
		}, a, b, regionSide)
	}

	// Two rasters side by side under a caption with the case and the score, each under its label, on an image wide
	// enough for the caption. A side without a raster is grey. With a region, such as similarity's, a red square marks it on both sides. The image is written to
	// <imagesDir>/<name>.png.
	async function sideBySide(imagesDir, name, [left, right], width, height, caption, region) {
		const base64 = await page.evaluate(async (name, sides, width, height, caption, region) => {
			const gap = 16
			const top = 40
			const font = '12px "Liberation Sans"'
			const measure = new OffscreenCanvas(1, 1).getContext('2d')
			measure.font = font
			const captionWidth = Math.ceil(measure.measureText(`${name}: ${caption}`).width) + gap * 2
			const canvas = new OffscreenCanvas(Math.max(width * 2 + gap * 3, captionWidth), height + top + gap)
			const context = canvas.getContext('2d')
			context.fillStyle = '#ffffff'
			context.fillRect(0, 0, canvas.width, canvas.height)
			context.fillStyle = '#000000'
			context.font = font
			context.fillText(`${name}: ${caption}`, gap, 16)
			for (let i = 0; i < 2; i++) {
				const x = gap + i * (width + gap)
				const [label, png] = sides[i]
				context.fillStyle = '#000000'
				context.fillText(png ? label : `${label}: no SVG`, x, 34)
				if (png) {
					const image = new Image()
					image.src = 'data:image/png;base64,' + png
					await image.decode()
					context.drawImage(image, x, top)
				} else {
					context.fillStyle = '#dddddd'
					context.fillRect(x, top, width, height)
				}
				context.strokeStyle = '#999999'
				context.strokeRect(x - 0.5, top - 0.5, width + 1, height + 1)
				if (region) {
					context.strokeStyle = '#e00000'
					context.strokeRect(x + region.x - 0.5, top + region.y - 0.5, Math.min(region.side, width - region.x) + 1, Math.min(region.side, height - region.y) + 1)
				}
			}
			const blob = await canvas.convertToBlob({ type: 'image/png' })
			const bytes = new Uint8Array(await blob.arrayBuffer())
			let text = ''
			for (const b of bytes) text += String.fromCharCode(b)
			return btoa(text)
		}, name, [left, right], width, height, caption, region)
		const file = path.join(imagesDir, name + '.png')
		fs.mkdirSync(path.dirname(file), { recursive: true })
		fs.writeFileSync(file, Buffer.from(base64, 'base64'))
	}

	return { browser, page, stageOf, rasterize, similarity, sideBySide }
}
