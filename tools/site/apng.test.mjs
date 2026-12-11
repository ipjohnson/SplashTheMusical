// Tests the playground's APNG writer by reading its chunks back and drawing each frame over the one before, as a
// viewer does.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import zlib from 'node:zlib'
import { encodeApng, changed } from '../../site/.vitepress/theme/animation/apng.js'

function chunks(bytes) {
	assert.deepEqual([...bytes.subarray(0, 8)], [0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a])
	const view = new DataView(bytes.buffer, bytes.byteOffset)
	const out = []
	for (let at = 8; at < bytes.length;) {
		const length = view.getUint32(at)
		const type = String.fromCharCode(...bytes.subarray(at + 4, at + 8))
		const data = bytes.subarray(at + 8, at + 8 + length)
		assert.equal(view.getUint32(at + 8 + length), zlib.crc32(bytes.subarray(at + 4, at + 8 + length)), `the CRC of ${type}`)
		out.push({ type, data, view: new DataView(data.buffer, data.byteOffset, data.length) })
		at += 12 + length
	}
	return out
}

function unfilter(data, width, height, channels) {
	const row = width * channels
	const out = new Uint8Array(row * height)
	for (let y = 0; y < height; y++) {
		const filter = data[y * (row + 1)]
		for (let i = 0; i < row; i++) {
			const a = i >= channels ? out[y * row + i - channels] : 0
			const b = y > 0 ? out[(y - 1) * row + i] : 0
			const c = i >= channels && y > 0 ? out[(y - 1) * row + i - channels] : 0
			const p = a + b - c
			const paeth = Math.abs(p - a) <= Math.abs(p - b) && Math.abs(p - a) <= Math.abs(p - c) ? a : Math.abs(p - b) <= Math.abs(p - c) ? b : c
			const predicted = [0, a, b, (a + b) >> 1, paeth][filter]
			out[y * row + i] = (data[y * (row + 1) + 1 + i] + predicted) & 0xff
		}
	}
	return out
}

// Each frame of the animation as RGBA of the whole image, with its delay, and the default image.
function play(bytes) {
	const all = chunks(bytes)
	assert.equal(all[0].type, 'IHDR')
	assert.equal(all.at(-1).type, 'IEND')
	const width = all[0].view.getUint32(0)
	const height = all[0].view.getUint32(4)
	const channels = all[0].data[9] === 6 ? 4 : 3
	const rgba = pixels => {
		if (channels === 4) return pixels
		const out = new Uint8Array(pixels.length / 3 * 4)
		for (let i = 0, j = 0; i < pixels.length; i += 3, j += 4) out.set([pixels[i], pixels[i + 1], pixels[i + 2], 255], j)
		return out
	}
	const actl = all.find(c => c.type === 'acTL')
	const idat = all.findIndex(c => c.type === 'IDAT')
	assert.ok(all.findIndex(c => c.type === 'acTL') < idat, 'acTL comes before IDAT')
	assert.ok(all.findIndex(c => c.type === 'fcTL') > idat, 'the default image is not a frame')
	const still = rgba(unfilter(zlib.inflateSync(all[idat].data), width, height, channels))

	const frames = []
	let canvas = new Uint8Array(width * height * 4)
	let sequence = 0
	for (let i = 0; i < all.length; i++) {
		if (all[i].type !== 'fcTL') continue
		const { view } = all[i]
		assert.equal(view.getUint32(0), sequence++)
		const [w, h, x, y] = [view.getUint32(4), view.getUint32(8), view.getUint32(12), view.getUint32(16)]
		const delay = view.getUint16(20) / view.getUint16(22) * 1000
		const data = all[i + 1]
		assert.equal(data.type, 'fdAT')
		assert.equal(data.view.getUint32(0), sequence++)
		const part = rgba(unfilter(zlib.inflateSync(data.data.subarray(4)), w, h, channels))
		canvas = canvas.slice()
		for (let r = 0; r < h; r++) canvas.set(part.subarray(r * w * 4, (r + 1) * w * 4), ((y + r) * width + x) * 4)
		frames.push({ rgba: canvas, delay })
	}
	assert.equal(actl.view.getUint32(0), frames.length)
	return { width, height, channels, still, frames, plays: actl.view.getUint32(4) }
}

function frame(width, height, paint) {
	const rgba = new Uint8ClampedArray(width * height * 4)
	for (let y = 0; y < height; y++) {
		for (let x = 0; x < width; x++) rgba.set(paint(x, y), (y * width + x) * 4)
	}
	return rgba
}

const white = () => [255, 255, 255, 255]
const square = (left, top) => (x, y) => (x >= left && x < left + 3 && y >= top && y < top + 3 ? [20, 90, 200, 255] : [255, 255, 255, 255])

test('each frame reads back as it was given, cut to where it changed', async () => {
	const [w, h] = [17, 11]
	const given = [frame(w, h, white), frame(w, h, square(2, 2)), frame(w, h, square(9, 5)), frame(w, h, square(13, 7))]
	const bytes = await encodeApng({
		width: w,
		height: h,
		still: given[3],
		frames: given.map((rgba, i) => ({ rgba, delay: i === 3 ? 800 : 50 })),
		plays: 0,
	})
	const read = play(bytes)
	assert.equal(read.channels, 3)
	assert.equal(read.plays, 0)
	assert.deepEqual(read.still, new Uint8Array(given[3]))
	assert.deepEqual(read.frames.map(f => f.delay), [50, 50, 50, 800])
	read.frames.forEach((f, i) => assert.deepEqual(f.rgba, new Uint8Array(given[i]), `frame ${i}`))

	const fctl = chunks(bytes).filter(c => c.type === 'fcTL').map(c => [c.view.getUint32(4), c.view.getUint32(8)])
	assert.deepEqual(fctl[0], [w, h])
	assert.deepEqual(fctl[2], [10, 6], 'the third frame covers only the two squares')
})

test('a frame equal to the one before lengthens it', async () => {
	const a = frame(5, 5, white)
	const b = frame(5, 5, square(1, 1))
	const read = play(await encodeApng({
		width: 5,
		height: 5,
		still: b,
		frames: [{ rgba: a, delay: 50 }, { rgba: a.slice(), delay: 50 }, { rgba: b, delay: 50 }, { rgba: b.slice(), delay: 700 }],
		plays: 1,
	}))
	assert.equal(read.plays, 1)
	assert.deepEqual(read.frames.map(f => f.delay), [100, 750])
})

test('a frame with transparency keeps its alpha', async () => {
	const clear = frame(4, 4, (x, y) => (x === y ? [0, 0, 0, 128] : [0, 0, 0, 0]))
	const read = play(await encodeApng({ width: 4, height: 4, still: clear, frames: [{ rgba: clear, delay: 100 }], plays: 0 }))
	assert.equal(read.channels, 4)
	assert.deepEqual(read.frames[0].rgba, new Uint8Array(clear))
})

test('changed finds the rectangle where two frames differ', () => {
	const a = frame(8, 6, white)
	assert.equal(changed(a, a.slice(), 8, 6), undefined)
	assert.deepEqual(changed(a, frame(8, 6, square(4, 2)), 8, 6), { x: 4, y: 2, width: 3, height: 3 })
})
