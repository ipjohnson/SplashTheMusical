// L4 of the parity plan: rasterizes the mermaid.js SVG and STM's SVG of every corpus case in headless Chromium, on one
// page per core or ORACLE_PAGES pages, and scores their structural similarity. tools/oracle/README.md describes the outputs.
//
//   node raster.mjs <corpus-dir> <oracle-svg-dir> <stm-svg-dir> <outcomes-dir> <images-dir> [oracle-raster-dir]
//
// The outcomes of each type's cases are written to <outcomes-dir>/<type>.txt.
//
// A case's oracle acceptance comes from its facts file, and STM's from whether stm-svg-dir has its SVG. The threshold
// of a type comes from <corpus-dir>/tolerances/<type>.json through tolerances.mjs. A case passes when its mean similarity
// is at least the threshold. Its worst region is reported and does not decide the outcome. The run fails when an
// accepted case has no oracle SVG. Both SVGs of a case pass through generated-ids.mjs before they are drawn.
// With oracle-raster-dir, mermaid.js's raster of each accepted case is kept there and reused while its SVG, Chromium,
// this script and the bundled fonts are unchanged.
//
// With STM_RASTER_CASES, a comma-separated list of case names such as flowchart/basic, the run takes only those cases and
// draws each side by side whatever its outcome. It then deletes nothing from oracle-raster-dir.
//
// With STM_RASTER_DIR, STM's raster of every case STM draws is written there as <name>.png, for the site's comparison
// section. The folder is emptied first.
//
// With STM_RASTER_CACHE, STM's raster and score of each case are kept in that folder and reused while both SVGs, the
// stage, Chromium, this script and the bundled fonts are unchanged.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { caseCache, pageCount, pool, sha256 } from './case-cache.mjs'
import { openPage, pageFiles, regionSide } from './l4-page.mjs'
import { sameGeneratedIds } from './generated-ids.mjs'
import { rasterTolerance } from './tolerances.mjs'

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

// A run writes side-by-side images of at most this many failing cases per type.
const imagesPerType = 10

const filesUnder = dir =>
	fs.existsSync(dir)
		? fs.readdirSync(dir, { recursive: true, withFileTypes: true })
			.filter(e => e.isFile())
			.map(e => path.relative(dir, path.join(e.parentPath, e.name)).split(path.sep).join('/'))
			.sort()
		: []

const oracleAccepts = name =>
	fs.readFileSync(path.join(corpusDir, name + '.facts.txt'), 'utf8').split('\n').includes('accept\tyes')
const readSvg = (dir, name) => {
	const file = path.join(dir, name + '.svg')
	return fs.existsSync(file) ? fs.readFileSync(file, 'utf8') : undefined
}
// A case's SVG as L4 draws it.
const drawnSvg = (dir, name) =>
	sameGeneratedIds(name.split('/')[0], fs.readFileSync(path.join(corpusDir, name + '.mmd'), 'utf8'), readSvg(dir, name))

// Both SVGs are drawn in the bundled font on l4-page.mjs's page, one page per core.
const pages = await Promise.all(Array.from({ length: pageCount() }, () => openPage()))
const closePages = () => Promise.all(pages.map(p => p.browser.close()))

// What a cached raster or score depends on besides its SVG, among them the scoring in l4-page.mjs.
const rasterKey = sha256(
	await pages[0].browser.version(),
	fs.readFileSync(fileURLToPath(import.meta.url)),
	fs.readFileSync(path.join(root, 'generated-ids.mjs')),
	...pageFiles(),
)
const cached = { read: 0, drawn: 0 }

// mermaid.js's raster of a case and its stage, from oracle-raster-dir when <name>.key there holds the raster key and the
// SVG's hash. Otherwise it is drawn and, with oracle-raster-dir, written there. Only the scoring pass counts the reads.
async function oracleRaster(page, name, svg, { count = true } = {}) {
	const svgHash = sha256(svg)
	const keyFile = rasterDir && path.join(rasterDir, name + '.key')
	const pngFile = rasterDir && path.join(rasterDir, name + '.png')
	if (rasterDir && fs.existsSync(keyFile) && fs.existsSync(pngFile)) {
		const [key, hash, width, height] = fs.readFileSync(keyFile, 'utf8').trim().split('\t')
		if (key === rasterKey && hash === svgHash) {
			if (count) cached.read++
			return { png: fs.readFileSync(pngFile).toString('base64'), width: Number(width), height: Number(height) }
		}
	}
	const { width, height } = await page.stageOf(svg)
	const png = await page.rasterize(svg, width, height)
	if (rasterDir) {
		cached.drawn++
		fs.mkdirSync(path.dirname(pngFile), { recursive: true })
		fs.writeFileSync(pngFile, Buffer.from(png, 'base64'))
		fs.writeFileSync(keyFile, [rasterKey, svgHash, width, height].join('\t') + '\n')
	}
	return { png, width, height }
}

// STM's raster of a case at a stage, and its score against mermaid.js's raster when there is one, from STM_RASTER_CACHE
// while the raster key, both SVGs and the stage are unchanged. A score is what l4-page.mjs's similarity returns.
const stmCache = caseCache(process.env.STM_RASTER_CACHE)
async function stmRaster(page, name, stm, oracle, oraclePng, width, height) {
	const key = sha256(rasterKey, sha256(stm), oracle === undefined ? '' : sha256(oracle), String(width), String(height))
	const hit = stmCache.get(name, key)
	if (hit) return hit
	const png = await page.rasterize(stm, width, height)
	const score = oraclePng === undefined ? undefined : await page.similarity(oraclePng, png)
	stmCache.set(name, key, { png, score })
	return { png, score }
}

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
	await closePages()
	process.exit(1)
}
const names = wanted.size ? corpusNames.filter(n => wanted.has(n)) : corpusNames
const missing = names.filter(name => oracleAccepts(name) && readSvg(oracleSvgDir, name) === undefined)
if (missing.length) {
	console.error(`${missing[0]}: mermaid.js accepts it and ${oracleSvgDir} has no SVG for it. Run facts.mjs with an svg folder first`)
	await closePages()
	process.exit(1)
}

// Each case is scored on whichever page is free. A case is drawn only when it is scored or STM_RASTER_DIR wants STM's
// raster. With oracle-raster-dir, mermaid.js's side of every accepted case is drawn, so the folder holds it when STM
// starts drawing the case.
const kept = new Set()
const results = await pool(names, pages, async (name, page) => {
	const type = name.split('/')[0]
	const { threshold, reportOnly } = rasterTolerance(corpusDir, type)
	const oracle = oracleAccepts(name) ? drawnSvg(oracleSvgDir, name) : undefined
	const stm = drawnSvg(stmSvgDir, name)
	if (oracle === undefined && stm === undefined) return { name, type, outcome: 'n/a' }
	const both = oracle !== undefined && stm !== undefined
	let score
	if (oracle !== undefined && (both || rasterDir)) {
		kept.add(name)
		const drawn = await oracleRaster(page, name, oracle)
		if (stm !== undefined) {
			const ours = await stmRaster(page, name, stm, oracle, drawn.png, drawn.width, drawn.height)
			score = ours.score
			if (stmRasterDir) writePng(stmRasterDir, name, ours.png)
		}
	} else if (stmRasterDir && stm !== undefined) {
		// Both rasters take the size of mermaid.js's SVG, or of STM's when mermaid.js refuses the case.
		const { width, height } = await page.stageOf(stm)
		writePng(stmRasterDir, name, (await stmRaster(page, name, stm, undefined, undefined, width, height)).png)
	}
	const passed = score !== undefined && score.mean >= threshold
	return { name, type, threshold, score, passed, outcome: reportOnly ? 'report' : passed ? 'pass' : 'fail', oracle, stm }
})

// The image pass below reads the cache again, so the counts are those of the scoring pass.
const stmCounts = { hits: stmCache.hits, misses: stmCache.misses }

function writePng(dir, name, png) {
	const file = path.join(dir, name + '.png')
	fs.mkdirSync(path.dirname(file), { recursive: true })
	fs.writeFileSync(file, Buffer.from(png, 'base64'))
}

const outcomes = []
const scores = []
const images = new Map()
const counts = { pass: 0, fail: 0, 'n/a': 0, report: 0 }
const imageCases = []
for (const r of results) {
	counts[r.outcome]++
	outcomes.push(`${r.name}\t${r.outcome}`)
	const { region } = r.score ?? {}
	const score = r.score === undefined ? [] : [r.score.mean.toFixed(4), r.score.worst.toFixed(4), region.x, region.y, region.side]
	scores.push([r.name, r.outcome, ...score].join('\t'))
	if (r.outcome === 'n/a') continue
	// The first imagesPerType failing cases of each type in name order, or every wanted case.
	const imageDue = wanted.size > 0 || (images.get(r.type) ?? 0) < imagesPerType
	if ((!r.passed || wanted.size) && imageDue) {
		images.set(r.type, (images.get(r.type) ?? 0) + 1)
		imageCases.push(r)
	}
}

// mermaid.js's raster on the left and STM's on the right, under a caption with the case, the similarity, its
// threshold and the worst region's score. A side without an SVG is grey.
await pool(imageCases, pages, async (r, page) => {
	let oraclePng
	let width = 1
	let height = 1
	if (r.oracle !== undefined) {
		if (rasterDir) kept.add(r.name)
		const drawn = await oracleRaster(page, r.name, r.oracle, { count: false })
		oraclePng = drawn.png
		width = drawn.width
		height = drawn.height
	} else {
		const stage = await page.stageOf(r.stm)
		width = stage.width
		height = stage.height
	}
	const stmPng = r.stm && (await stmRaster(page, r.name, r.stm, r.oracle, oraclePng, width, height)).png
	// Rasters that score 1 in every block have no block to mark.
	const region = r.score?.worst < 1 ? r.score.region : undefined
	const caption = r.score === undefined
		? r.oracle === undefined ? 'mermaid.js refuses it' : 'STM drew nothing'
		: `similarity ${r.score.mean.toFixed(4)}, threshold ${r.threshold}; least similar ${regionSide} by ${regionSide} block ${r.score.worst.toFixed(4)}${region ? ', marked in red' : ''}`
	await page.sideBySide(imagesDir, r.name, [['mermaid.js', oraclePng], ['STM', stmPng]], width, height, caption, region)
})
await closePages()
const stmPruned = wanted.size ? 0 : stmCache.prune()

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
const imageCount = imageCases.length
console.log(`${names.length} cases: ${counts.pass} pass, ${counts.fail} fail, ${counts.report} report-only, ${counts['n/a']} n/a. ${imageCount} side-by-side images`)
if (rasterDir) console.log(`mermaid.js rasters: ${cached.read} read from ${rasterDir}, ${cached.drawn} drawn, ${pruned} files deleted`)
if (process.env.STM_RASTER_CACHE) console.log(`STM rasters and scores: ${stmCounts.hits} reused, ${stmCounts.misses} drawn, ${stmPruned} deleted`)
