// L4 of the parity plan: rasterizes the mermaid.js SVG and STM's SVG of every corpus case in one headless Chromium
// page and scores their structural similarity. tools/oracle/README.md describes the outputs.
//
//   node raster.mjs <corpus-dir> <oracle-svg-dir> <stm-svg-dir> <outcomes-dir> <images-dir> [oracle-raster-dir]
//
// The outcomes of each type's cases are written to <outcomes-dir>/<type>.txt.
//
// A case's oracle acceptance comes from its facts file, and STM's from whether stm-svg-dir has its SVG. The threshold
// of a type comes from <corpus-dir>/tolerances/<type>.json. The run fails when an accepted case has no oracle SVG.
// With oracle-raster-dir, mermaid.js's raster of each accepted case is kept there and reused while its SVG, Chromium,
// this script and the bundled fonts are unchanged.
//
// With STM_RASTER_CASES, a comma-separated list of case names such as flowchart/basic, the run takes only those cases and
// draws each side by side whatever its outcome. It then deletes nothing from oracle-raster-dir.
//
// With STM_RASTER_DIR, STM's raster of every case STM draws is written there as <name>.png, for the site's comparison
// section. The folder is emptied first.
import fs from 'node:fs'
import path from 'node:path'
import crypto from 'node:crypto'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { openPage, pageFiles } from './l4-page.mjs'

const [, , corpusDir, oracleSvgDir, stmSvgDir, outcomesDir, imagesDir, rasterDir] = process.argv
if (!corpusDir || !oracleSvgDir || !stmSvgDir || !outcomesDir || !imagesDir) {
	console.error('usage: node raster.mjs <corpus-dir> <oracle-svg-dir> <stm-svg-dir> <outcomes-dir> <images-dir> [oracle-raster-dir]')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

// The starting threshold of section 7 of the parity plan, for a type whose tolerance file has no raster key.
const startThreshold = 0.9
// A run writes side-by-side images of at most this many failing cases per type.
const imagesPerType = 10

const sha256 = (...parts) => {
	const hash = crypto.createHash('sha256')
	for (const part of parts) hash.update(part)
	return hash.digest('hex')
}

const filesUnder = dir =>
	fs.existsSync(dir)
		? fs.readdirSync(dir, { recursive: true, withFileTypes: true })
			.filter(e => e.isFile())
			.map(e => path.relative(dir, path.join(e.parentPath, e.name)).split(path.sep).join('/'))
			.sort()
		: []

function tolerance(type) {
	const file = path.join(corpusDir, 'tolerances', type + '.json')
	const json = fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : {}
	return { threshold: json.raster ?? startThreshold, reportOnly: json.rasterReportOnly === true }
}

const oracleAccepts = name =>
	fs.readFileSync(path.join(corpusDir, name + '.facts.txt'), 'utf8').split('\n').includes('accept\tyes')
const readSvg = (dir, name) => {
	const file = path.join(dir, name + '.svg')
	return fs.existsSync(file) ? fs.readFileSync(file, 'utf8') : undefined
}

// Both SVGs are drawn in the bundled font on l4-page.mjs's page.
const { browser, stageOf, rasterize, similarity, sideBySide: drawSideBySide } = await openPage()

// What a cached raster depends on besides its SVG.
const rasterKey = sha256(await browser.version(), fs.readFileSync(fileURLToPath(import.meta.url)), ...pageFiles())
const cached = { read: 0, drawn: 0 }

// mermaid.js's raster of a case and its stage, from oracle-raster-dir when <name>.key there holds the raster key and the
// SVG's hash. Otherwise it is drawn and, with oracle-raster-dir, written there.
async function oracleRaster(name, svg) {
	const svgHash = sha256(svg)
	const keyFile = rasterDir && path.join(rasterDir, name + '.key')
	const pngFile = rasterDir && path.join(rasterDir, name + '.png')
	if (rasterDir && fs.existsSync(keyFile) && fs.existsSync(pngFile)) {
		const [key, hash, width, height] = fs.readFileSync(keyFile, 'utf8').trim().split('\t')
		if (key === rasterKey && hash === svgHash) {
			cached.read++
			return { png: fs.readFileSync(pngFile).toString('base64'), width: Number(width), height: Number(height) }
		}
	}
	const { width, height } = await stageOf(svg)
	const png = await rasterize(svg, width, height)
	if (rasterDir) {
		cached.drawn++
		fs.mkdirSync(path.dirname(pngFile), { recursive: true })
		fs.writeFileSync(pngFile, Buffer.from(png, 'base64'))
		fs.writeFileSync(keyFile, [rasterKey, svgHash, width, height].join('\t') + '\n')
	}
	return { png, width, height }
}

// mermaid.js's raster on the left and STM's on the right, under a caption with the case, the score and the threshold. A
// side without an SVG is grey.
const sideBySide = (name, oracle, stm, width, height, caption) =>
	drawSideBySide(imagesDir, name, [['mermaid.js', oracle], ['STM', stm]], width, height, caption)

fs.rmSync(imagesDir, { recursive: true, force: true })
fs.mkdirSync(imagesDir, { recursive: true })
const stmRasterDir = process.env.STM_RASTER_DIR || undefined
if (stmRasterDir) {
	fs.rmSync(stmRasterDir, { recursive: true, force: true })
	fs.mkdirSync(stmRasterDir, { recursive: true })
}
const corpusNames = filesUnder(corpusDir).filter(f => f.endsWith('.mmd')).map(f => f.slice(0, -4))
const wanted = new Set((process.env.STM_RASTER_CASES ?? '').split(',').map(n => n.trim()).filter(n => n))
const unknown = [...wanted].filter(n => !corpusNames.includes(n))
if (unknown.length) {
	console.error(`not corpus cases: ${unknown.join(', ')}`)
	await browser.close()
	process.exit(1)
}
const names = wanted.size ? corpusNames.filter(n => wanted.has(n)) : corpusNames
const outcomes = []
const scores = []
const images = new Map()
const kept = new Set()
const counts = { pass: 0, fail: 0, 'n/a': 0, report: 0 }
for (const name of names) {
	const type = name.split('/')[0]
	const { threshold, reportOnly } = tolerance(type)
	const accepts = oracleAccepts(name)
	const oracle = accepts ? readSvg(oracleSvgDir, name) : undefined
	if (accepts && oracle === undefined) {
		console.error(`${name}: mermaid.js accepts it and ${oracleSvgDir} has no SVG for it. Run facts.mjs with an svg folder first`)
		await browser.close()
		process.exit(1)
	}
	const stm = readSvg(stmSvgDir, name)
	if (oracle === undefined && stm === undefined) {
		counts['n/a']++
		outcomes.push(`${name}\tn/a`)
		scores.push(`${name}\tn/a`)
		continue
	}

	// A case is drawn only when it is scored or gets an image. With oracle-raster-dir, mermaid.js's side of every accepted
	// case is drawn, so the folder holds it when STM starts drawing the case.
	const both = oracle !== undefined && stm !== undefined
	const imageDue = wanted.size > 0 || (images.get(type) ?? 0) < imagesPerType
	let score
	let oraclePng
	let stmPng
	let width = 1
	let height = 1
	if (oracle !== undefined && (both || imageDue || rasterDir)) {
		kept.add(name)
		const drawn = await oracleRaster(name, oracle)
		oraclePng = drawn.png
		width = drawn.width
		height = drawn.height
	}
	if (both || imageDue || (stmRasterDir && stm !== undefined)) {
		// Both rasters take the size of mermaid.js's SVG, or of STM's when mermaid.js refuses the case.
		if (oracle === undefined) {
			const stage = await stageOf(stm)
			width = stage.width
			height = stage.height
		}
		stmPng = stm && await rasterize(stm, width, height)
		if (both) score = await similarity(oraclePng, stmPng)
		if (stmRasterDir && stmPng) {
			const file = path.join(stmRasterDir, name + '.png')
			fs.mkdirSync(path.dirname(file), { recursive: true })
			fs.writeFileSync(file, Buffer.from(stmPng, 'base64'))
		}
	}
	const passed = score !== undefined && score >= threshold
	const outcome = reportOnly ? 'report' : passed ? 'pass' : 'fail'
	counts[outcome]++
	outcomes.push(`${name}\t${outcome}`)
	scores.push([name, outcome, score === undefined ? '' : score.toFixed(4)].join('\t').replace(/\t+$/, ''))
	if ((!passed || wanted.size) && imageDue) {
		images.set(type, (images.get(type) ?? 0) + 1)
		const caption = score === undefined
			? oracle === undefined ? 'mermaid.js refuses it' : 'STM drew nothing'
			: `similarity ${score.toFixed(4)}, threshold ${threshold}`
		await sideBySide(name, oraclePng, stmPng, width, height, caption)
	}
}
await browser.close()

// Rasters of cases that left the corpus or that mermaid.js now refuses.
let pruned = 0
for (const file of rasterDir && !wanted.size ? filesUnder(rasterDir) : []) {
	if (!kept.has(file.replace(/\.(png|key)$/, ''))) {
		fs.rmSync(path.join(rasterDir, file))
		pruned++
	}
}

// One file per type, so branches that change different types change different files. A full run deletes the file of a
// type that left the corpus.
const byType = Map.groupBy(outcomes, line => line.split('/')[0])
fs.mkdirSync(outcomesDir, { recursive: true })
for (const file of wanted.size ? [] : fs.readdirSync(outcomesDir).filter(f => f.endsWith('.txt'))) {
	if (!byType.has(file.slice(0, -4))) fs.rmSync(path.join(outcomesDir, file))
}
for (const [type, lines] of byType) {
	fs.writeFileSync(path.join(outcomesDir, type + '.txt'), [`# L4 outcomes of ${type}. Refresh with: mise run raster`, ...lines].join('\n') + '\n')
}
fs.writeFileSync(path.join(imagesDir, 'scores.txt'), ['# L4 scores. Written by tools/oracle/raster.mjs', ...scores].join('\n') + '\n')
const imageCount = [...images.values()].reduce((a, b) => a + b, 0)
console.log(`${names.length} cases: ${counts.pass} pass, ${counts.fail} fail, ${counts.report} report-only, ${counts['n/a']} n/a. ${imageCount} side-by-side images`)
if (rasterDir) console.log(`mermaid.js rasters: ${cached.read} read from ${rasterDir}, ${cached.drawn} drawn, ${pruned} files deleted`)
