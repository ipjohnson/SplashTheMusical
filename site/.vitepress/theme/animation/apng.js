// Writes an animated PNG from RGBA frames, with no dependency, as https://www.w3.org/TR/png-3/ sets out the acTL, fcTL
// and fdAT chunks. The default image is the final state and is not a frame of the animation, so a viewer that does not
// play APNG shows the whole diagram, as mermaid.js draws it. Each frame after the first is only the rectangle that
// differs from the frame before, and a frame equal to the one before lengthens that one.

const signature = [0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a]

const crcTable = (() => {
	const table = new Uint32Array(256)
	for (let n = 0; n < 256; n++) {
		let c = n
		for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1
		table[n] = c >>> 0
	}
	return table
})()

function crc32(bytes) {
	let c = 0xffffffff
	for (let i = 0; i < bytes.length; i++) c = crcTable[(c ^ bytes[i]) & 0xff] ^ (c >>> 8)
	return (c ^ 0xffffffff) >>> 0
}

function chunk(type, data) {
	const out = new Uint8Array(12 + data.length)
	const view = new DataView(out.buffer)
	view.setUint32(0, data.length)
	for (let i = 0; i < 4; i++) out[4 + i] = type.charCodeAt(i)
	out.set(data, 8)
	view.setUint32(8 + data.length, crc32(out.subarray(4, 8 + data.length)))
	return out
}

function words(...fields) {
	const out = new Uint8Array(fields.reduce((sum, [, size]) => sum + size, 0))
	const view = new DataView(out.buffer)
	let at = 0
	for (const [value, size] of fields) {
		if (size === 4) view.setUint32(at, value)
		else if (size === 2) view.setUint16(at, value)
		else view.setUint8(at, value)
		at += size
	}
	return out
}

const paeth = (a, b, c) => {
	const p = a + b - c
	const pa = Math.abs(p - a)
	const pb = Math.abs(p - b)
	const pc = Math.abs(p - c)
	return pa <= pb && pa <= pc ? a : pb <= pc ? b : c
}

// The rectangle x, y, width, height of rgba, a frame of the given stride in pixels, as filtered PNG scanlines of RGB or
// RGBA. Each row takes the filter whose bytes have the least sum of absolute values, the heuristic libpng uses.
function scanlines(rgba, stride, x, y, width, height, channels) {
	const row = width * channels
	const out = new Uint8Array(height * (row + 1))
	let previous = new Uint8Array(row)
	let current = new Uint8Array(row)
	const candidate = new Uint8Array(row)
	const best = new Uint8Array(row)
	for (let r = 0; r < height; r++) {
		const from = ((y + r) * stride + x) * 4
		for (let p = 0, q = 0; p < width; p++) {
			current[q++] = rgba[from + p * 4]
			current[q++] = rgba[from + p * 4 + 1]
			current[q++] = rgba[from + p * 4 + 2]
			if (channels === 4) current[q++] = rgba[from + p * 4 + 3]
		}
		let bestFilter = 0
		let bestSum = Infinity
		for (let filter = 0; filter < 5; filter++) {
			let sum = 0
			for (let i = 0; i < row; i++) {
				const a = i >= channels ? current[i - channels] : 0
				const b = previous[i]
				const c = i >= channels ? previous[i - channels] : 0
				const predicted = filter === 0 ? 0 : filter === 1 ? a : filter === 2 ? b : filter === 3 ? (a + b) >> 1 : paeth(a, b, c)
				const value = (current[i] - predicted) & 0xff
				candidate[i] = value
				sum += value < 128 ? value : 256 - value
			}
			if (sum < bestSum) {
				bestSum = sum
				bestFilter = filter
				best.set(candidate)
			}
		}
		out[r * (row + 1)] = bestFilter
		out.set(best, r * (row + 1) + 1)
		;[previous, current] = [current, previous]
	}
	return out
}

async function zlib(bytes) {
	const stream = new Blob([bytes]).stream().pipeThrough(new CompressionStream('deflate'))
	return new Uint8Array(await new Response(stream).arrayBuffer())
}

// The smallest rectangle where two frames of the same size differ, or undefined when they are equal.
export function changed(before, after, width, height) {
	let left = width
	let right = -1
	let top = height
	let bottom = -1
	const a = new Uint32Array(before.buffer, before.byteOffset, width * height)
	const b = new Uint32Array(after.buffer, after.byteOffset, width * height)
	for (let y = 0; y < height; y++) {
		const row = y * width
		for (let x = 0; x < width; x++) {
			if (a[row + x] !== b[row + x]) {
				if (x < left) left = x
				if (x > right) right = x
				if (y < top) top = y
				bottom = y
			}
		}
	}
	return right < 0 ? undefined : { x: left, y: top, width: right - left + 1, height: bottom - top + 1 }
}

const opaque = frames => frames.every(rgba => {
	for (let i = 3; i < rgba.length; i += 4) if (rgba[i] !== 255) return false
	return true
})

/**
 * The bytes of an animated PNG.
 * @param {object} image
 * @param {number} image.width
 * @param {number} image.height
 * @param {Uint8ClampedArray|Uint8Array} image.still The default image, RGBA, which the animation does not show.
 * @param {{ rgba: Uint8ClampedArray|Uint8Array, delay: number }[]} image.frames Each frame, RGBA of the whole image,
 * with the milliseconds it shows.
 * @param {number} image.plays How many times the animation plays, 0 for without end.
 */
export async function encodeApng({ width, height, still, frames, plays }) {
	const channels = opaque([still, ...frames.map(f => f.rgba)]) ? 3 : 4
	const parts = [
		Uint8Array.from(signature),
		chunk('IHDR', words([width, 4], [height, 4], [8, 1], [channels === 4 ? 6 : 2, 1], [0, 1], [0, 1], [0, 1])),
	]

	// A frame equal to the one before lengthens it, and each other is cut to where it differs.
	const kept = []
	for (const frame of frames) {
		const previous = kept.at(-1)
		const box = previous ? changed(previous.rgba, frame.rgba, width, height) : { x: 0, y: 0, width, height }
		if (box) kept.push({ rgba: frame.rgba, delay: frame.delay, box })
		else previous.delay += frame.delay
	}

	parts.push(chunk('acTL', words([kept.length, 4], [plays, 4])))
	parts.push(chunk('IDAT', await zlib(scanlines(still, width, 0, 0, width, height, channels))))
	let sequence = 0
	for (const frame of kept) {
		const { x, y, width: w, height: h } = frame.box
		const delay = Math.min(65535, Math.max(1, Math.round(frame.delay)))
		parts.push(chunk('fcTL', words([sequence++, 4], [w, 4], [h, 4], [x, 4], [y, 4], [delay, 2], [1000, 2], [0, 1], [0, 1])))
		const data = await zlib(scanlines(frame.rgba, width, x, y, w, h, channels))
		const body = new Uint8Array(4 + data.length)
		body.set(words([sequence++, 4]))
		body.set(data, 4)
		parts.push(chunk('fdAT', body))
	}
	parts.push(chunk('IEND', new Uint8Array(0)))

	const out = new Uint8Array(parts.reduce((sum, part) => sum + part.length, 0))
	let at = 0
	for (const part of parts) {
		out.set(part, at)
		at += part.length
	}
	return out
}
