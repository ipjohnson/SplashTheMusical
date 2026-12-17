// Scores the PNGs SplashTheMusical.Raster drew against Chromium's raster of the same SVGs, as docs/raster.md describes.
//
//   node raster-package.mjs <drawn-dir> <out-dir>
//
// <drawn-dir> holds <case>.svg and <case>.png pairs, which RasterComparisonWriter in tests/SplashTheMusical.Tests writes
// at scale 1. Each SVG is drawn in Chromium at its PNG's size, in the bundled Liberation Sans, and the two rasters are
// scored by the structural similarity of L4. <out-dir>/scores.txt gets each case's score and worst region, and
// <out-dir>/<case>.png the two rasters side by side. The run fails no case.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { openPage } from './l4-page.mjs'

const [, , drawnDir, outDir] = process.argv
if (!drawnDir || !outDir) {
	console.error('usage: node raster-package.mjs <drawn-dir> <out-dir>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

const names = fs.readdirSync(drawnDir, { recursive: true, withFileTypes: true })
	.filter(e => e.isFile() && e.name.endsWith('.svg'))
	.map(e => path.relative(drawnDir, path.join(e.parentPath, e.name)).split(path.sep).join('/').slice(0, -4))
	.filter(name => fs.existsSync(path.join(drawnDir, name + '.png')))
	.sort()
if (!names.length) {
	console.error(`no SVG and PNG pairs in ${drawnDir}`)
	process.exit(1)
}

// The width and height of a PNG, from its IHDR chunk.
const pngSize = bytes => ({ width: bytes.readUInt32BE(16), height: bytes.readUInt32BE(20) })

// The package sizes an SVG without a viewBox by its width and height from the origin, where the L4 page would take the
// box of what it draws, so such an SVG gets that viewBox before Chromium draws it.
const withViewBox = svg => {
	const start = svg.match(/^<svg[^>]*>/)?.[0]
	if (!start || /\sviewBox="/.test(start)) return svg
	const width = start.match(/\swidth="([\d.]+)"/)?.[1]
	const height = start.match(/\sheight="([\d.]+)"/)?.[1]
	return width && height ? svg.replace(/^<svg/, `<svg viewBox="0 0 ${width} ${height}"`) : svg
}

fs.rmSync(outDir, { recursive: true, force: true })
fs.mkdirSync(outDir, { recursive: true })
const page = await openPage({ fullSize: true })
const lines = []
for (const name of names) {
	const png = fs.readFileSync(path.join(drawnDir, name + '.png'))
	const { width, height } = pngSize(png)
	const chromium = await page.rasterize(withViewBox(fs.readFileSync(path.join(drawnDir, name + '.svg'), 'utf8')), width, height)
	const drawn = png.toString('base64')
	const { mean, worst, region } = await page.similarity(chromium, drawn)
	await page.sideBySide(outDir, name, [['Chromium', chromium], ['SplashTheMusical.Raster', drawn]], width, height,
		`similarity ${mean.toFixed(4)}, worst region ${worst.toFixed(4)}`, region)
	lines.push(`${name}\t${mean.toFixed(4)}\t${worst.toFixed(4)}`)
	console.log(lines.at(-1))
}
await page.browser.close()

fs.writeFileSync(path.join(outDir, 'scores.txt'),
	['# SplashTheMusical.Raster against Chromium: case, similarity, worst region. Written by tools/oracle/raster-package.mjs', ...lines].join('\n') + '\n')
console.log(`${names.length} cases. Scores in ${path.join(outDir, 'scores.txt')}`)
