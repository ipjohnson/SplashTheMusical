// Draws the stills STM gives for an animated diagram, FrameAt at a fixed rate and the final state, on a canvas and
// writes them as an animated PNG. The frames are SVGs of the attribute output, drawn as images, so each carries the
// font it is measured in as a data URL: an SVG drawn as an image cannot use the page's fonts.
import { encodeApng } from './apng.js'

const base64 = bytes => {
	let text = ''
	for (let i = 0; i < bytes.length; i += 0x8000) text += String.fromCharCode(...bytes.subarray(i, i + 0x8000))
	return btoa(text)
}

const faces = [
	['Regular', 'normal', 'normal'],
	['Bold', 'bold', 'normal'],
	['Italic', 'normal', 'italic'],
	['BoldItalic', 'bold', 'italic'],
]

let fontRules

async function fontStyle(fontUrl) {
	fontRules ??= Promise.all(
		faces.map(async ([file, weight, style]) => {
			const bytes = new Uint8Array(await (await fetch(fontUrl(file))).arrayBuffer())
			return { italic: style === 'italic', rule: `@font-face{font-family:"Liberation Sans";font-weight:${weight};font-style:${style};src:url(data:font/ttf;base64,${base64(bytes)})}` }
		}),
	).catch(error => {
		fontRules = undefined
		throw error
	})
	return fontRules
}

// The frame as an image of the given size, with the fonts and the playground's rule that draws every text in them.
async function image(svg, width, height, rules) {
	const document = new DOMParser().parseFromString(svg, 'image/svg+xml')
	const root = document.documentElement
	root.setAttribute('width', width)
	root.setAttribute('height', height)
	root.removeAttribute('style')
	const style = document.createElementNS('http://www.w3.org/2000/svg', 'style')
	const italic = /italic/.test(svg)
	style.textContent = rules.filter(r => italic || !r.italic).map(r => r.rule).join('')
		+ '*{font-family:"Liberation Sans",Arial,sans-serif !important}'
	root.insertBefore(style, root.firstChild)
	const url = URL.createObjectURL(new Blob([new XMLSerializer().serializeToString(document)], { type: 'image/svg+xml' }))
	try {
		const img = new Image()
		img.src = url
		await img.decode()
		return img
	} finally {
		URL.revokeObjectURL(url)
	}
}

/**
 * The bytes of the animated PNG of an animated diagram.
 * @param {object} input
 * @param {string} input.manifest The manifest STM's AnimatedSvg gives, for its viewBox, duration, loop and hold.
 * @param {string} input.still FrameAt at the end of the cycle, the default image.
 * @param {string[]} input.frames FrameAt every 1 / fps seconds from 0.
 * @param {number} input.fps
 * @param {string} input.background The colour under the drawing.
 * @param {(face: string) => string} input.fontUrl The address of LiberationSans-<face>.ttf.
 * @param {(done: number, total: number) => void} [input.progress]
 */
export async function animatedPng({ manifest, still, frames, fps, background, fontUrl, progress }) {
	const { viewBox, loop, hold } = JSON.parse(manifest)
	const [, , boxWidth, boxHeight] = viewBox
	// Two pixels a unit for a sharp image on a dense screen, and at most 2400 pixels a side.
	const scale = Math.min(2, 2400 / Math.max(boxWidth, boxHeight))
	const pad = Math.round(16 * scale)
	const drawWidth = Math.round(boxWidth * scale)
	const drawHeight = Math.round(boxHeight * scale)
	const width = drawWidth + 2 * pad
	const height = drawHeight + 2 * pad
	const canvas = new OffscreenCanvas(width, height)
	const context = canvas.getContext('2d', { willReadFrequently: true })
	const rules = await fontStyle(fontUrl)

	const draw = img => {
		context.fillStyle = background
		context.fillRect(0, 0, width, height)
		context.drawImage(img, pad, pad, drawWidth, drawHeight)
		return context.getImageData(0, 0, width, height).data
	}

	const total = frames.length + 1
	const last = draw(await image(still, drawWidth, drawHeight, rules))
	const stills = []
	// The browser decodes several images at once, and the fonts in each make decoding most of the time.
	const ahead = 8
	const decoding = frames.slice(0, ahead).map(svg => image(svg, drawWidth, drawHeight, rules))
	for (let index = 0; index < frames.length; index++) {
		progress?.(index + 1, total)
		const img = await decoding[index]
		if (index + ahead < frames.length) decoding[index + ahead] = image(frames[index + ahead], drawWidth, drawHeight, rules)
		decoding[index] = undefined
		stills.push({ rgba: draw(img), delay: 1000 / fps })
	}
	// The cycle ends on the final state, held for the rest before the next loop.
	stills.push({ rgba: last, delay: loop ? Math.max(hold, 1 / fps) * 1000 : 1000 })
	progress?.(total, total)
	return encodeApng({ width, height, still: last, frames: stills, plays: loop ? 0 : 1 })
}
