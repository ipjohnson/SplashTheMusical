// The same-picture test of docs/looks-and-svg-writers.md: rasterizes STM's stylesheet output and attribute output of
// each accepted corpus case in Chromium, with filter: none and animation: none forced on the stylesheet output, and
// scores them as L4 does. A case fails under 0.99.
//
//   node same-picture.mjs <corpus-dir> <stylesheet-svg-dir> <attribute-svg-dir> <out-dir> [exceptions-file]
//
// The exceptions file is same-picture-exceptions.txt unless named, such as an empty file for the look cases
// LookSvgsTests writes as a corpus of their own. same-picture-exceptions.txt lists the cases that score under 0.99, each with its cause and its issue. A listed case under the floor
// is reported as listed. The run fails on a case under the floor the list does not name, and on a listed case that
// scores 0.99 or more, so the list stays the set of cases under it.
//
// <out-dir>/scores.txt gets each case's outcome and score, and <out-dir>/<case>.png the two rasters side by side of
// each case under the floor. With STM_RASTER_CASES, a comma-separated list of case names, only those cases are scored,
// and each is drawn side by side.
//
// With SAME_PICTURE_PAIR=compact the two folders hold one output without and with the look option CompactOutput, as
// mise run same-picture-compact writes them. Both SVGs are then drawn with their filters and a rule of animation: none,
// so a shadow the compact output lost would show.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { caseCache, pageCount, pool, sha256 } from './case-cache.mjs'
import { openPage, pageFiles } from './l4-page.mjs'

const [, , corpusDir, stylesheetDir, attributeDir, outDir, exceptionsFile] = process.argv
if (!corpusDir || !stylesheetDir || !attributeDir || !outDir) {
	console.error('usage: node same-picture.mjs <corpus-dir> <stylesheet-svg-dir> <attribute-svg-dir> <out-dir> [exceptions-file]')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))

// Both outputs are drawn at full size, but Chromium cannot screenshot a stage much longer than this, such as the
// flowchart of a 1524px font, so a longer stage is scaled down to it.
const maxStageSide = 8192
const fitted = ({ width, height }) => {
	const scale = Math.min(1, maxStageSide / Math.max(width, height))
	return { width: Math.max(1, Math.round(width * scale)), height: Math.max(1, Math.round(height * scale)) }
}
const problems = checkPinned(root)
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

const threshold = 0.99
const pair = process.env.SAME_PICTURE_PAIR ?? 'outputs'
if (!['outputs', 'compact'].includes(pair)) {
	console.error(`SAME_PICTURE_PAIR is outputs or compact, not ${pair}`)
	process.exit(2)
}
const [firstOptions, secondOptions] = pair === 'compact' ? [{}, {}] : [{ still: true }, {}]
const labels = pair === 'compact' ? ['plain', 'compact'] : ['stylesheet', 'attributes']
// A compact pair keeps its filters and stops its animations with a rule of its own after the root's start tag.
const paused = svg => (pair === 'compact' ? svg.replace(/^(<svg[^>]*>)/, '$1<style>*{animation:none!important}</style>') : svg)

// The cases allowed under the floor, by name, with their causes and issues.
const exceptionLines = fs.readFileSync(exceptionsFile ?? path.join(root, 'same-picture-exceptions.txt'), 'utf8').split('\n')
	.filter(line => line.trim() && !line.startsWith('#'))
	.map(line => line.split('\t').map(part => part.trim()))
const malformed = exceptionLines.filter(([name, cause, issue, ...rest]) => !name || !cause || !/^#\d+$/.test(issue ?? '') || rest.length)
if (malformed.length) {
	console.error(`same-picture-exceptions.txt needs the case, a tab, the cause, a tab and the issue as #<number> on each line:\n${malformed.map(l => l.join('\t')).join('\n')}`)
	process.exit(1)
}
const exceptions = new Map(exceptionLines.map(([name, cause, issue]) => [name, `${cause}\t${issue}`]))

const filesUnder = dir =>
	fs.existsSync(dir)
		? fs.readdirSync(dir, { recursive: true, withFileTypes: true })
			.filter(e => e.isFile())
			.map(e => path.relative(dir, path.join(e.parentPath, e.name)).split(path.sep).join('/'))
			.sort()
		: []
const accepted = name =>
	fs.readFileSync(path.join(corpusDir, name + '.facts.txt'), 'utf8').split('\n').includes('accept\tyes')
const readSvg = (dir, name) => {
	const file = path.join(dir, name + '.svg')
	return fs.existsSync(file) ? fs.readFileSync(file, 'utf8') : undefined
}

const corpusNames = filesUnder(corpusDir).filter(f => f.endsWith('.mmd')).map(f => f.slice(0, -4))
const unlisted = [...exceptions.keys()].filter(n => !corpusNames.includes(n))
if (unlisted.length) {
	console.error(`same-picture-exceptions.txt names cases the corpus does not have: ${unlisted.join(', ')}`)
	process.exit(1)
}
const wanted = new Set((process.env.STM_RASTER_CASES ?? '').split(',').map(n => n.trim()).filter(n => n))
const unknown = [...wanted].filter(n => !corpusNames.includes(n))
if (unknown.length) {
	console.error(`not corpus cases: ${unknown.join(', ')}`)
	process.exit(1)
}

fs.rmSync(outDir, { recursive: true, force: true })
fs.mkdirSync(outDir, { recursive: true })
const pages = await Promise.all(Array.from({ length: pageCount() }, () => openPage({ fullSize: true })))
const pageKey = sha256(await pages[0].browser.version(), fs.readFileSync(fileURLToPath(import.meta.url)), ...pageFiles())
const cache = caseCache(process.env.SAME_PICTURE_CACHE)
const names = wanted.size ? corpusNames.filter(n => wanted.has(n)) : corpusNames.filter(accepted)
const results = await pool(names, pages, async (name, page) => {
	const stylesheet = readSvg(stylesheetDir, name)
	const attributes = readSvg(attributeDir, name)
	if (stylesheet === undefined || attributes === undefined) return { name, outcome: 'not drawn' }
	// A score is reused while both SVGs, Chromium, this script and the bundled fonts are unchanged. A case under the floor
	// is drawn again for its image.
	const key = sha256(pageKey, pair, sha256(stylesheet), sha256(attributes))
	let score = cache.get(name, key)
	let drawn
	if (score === undefined || score < threshold || wanted.size) {
		const { width, height } = fitted(await page.stageOf(stylesheet))
		const before = await page.rasterize(paused(stylesheet), width, height, firstOptions)
		const after = await page.rasterize(paused(attributes), width, height, secondOptions)
		score = (await page.similarity(before, after)).mean
		cache.set(name, key, score)
		drawn = { before, after, width, height }
	}
	const listed = exceptions.has(name)
	const outcome = score >= threshold ? (listed ? 'stale' : 'pass') : listed ? 'listed' : 'fail'
	if (score < threshold || wanted.size) {
		await page.sideBySide(outDir, name, [[labels[0], drawn.before], [labels[1], drawn.after]], drawn.width, drawn.height, `similarity ${score.toFixed(4)}, threshold ${threshold}`)
	}
	return { name, outcome, score, listed }
})
await Promise.all(pages.map(p => p.browser.close()))
const pruned = wanted.size ? 0 : cache.prune()

const lines = []
const failures = []
const counts = { pass: 0, fail: 0, listed: 0, stale: 0, 'not drawn': 0 }
for (const { name, outcome, score, listed } of results) {
	counts[outcome]++
	if (outcome === 'not drawn') {
		lines.push(`${name}\tnot drawn`)
		continue
	}
	lines.push([name, outcome, score.toFixed(4), listed ? exceptions.get(name) : ''].join('\t').replace(/\t+$/, ''))
	if (outcome === 'fail') failures.push(`${name}\t${score.toFixed(4)}`)
	if (outcome === 'stale') failures.push(`${name}\t${score.toFixed(4)}\tlisted in same-picture-exceptions.txt, but at or over the floor`)
}

fs.writeFileSync(path.join(outDir, 'scores.txt'), ['# Same-picture scores. Written by tools/oracle/same-picture.mjs', ...lines].join('\n') + '\n')
console.log(Object.entries(counts).map(([k, v]) => `${v} ${k}`).join(', ') + `. Scores in ${path.join(outDir, 'scores.txt')}`)
if (process.env.SAME_PICTURE_CACHE) console.log(`scores: ${cache.hits} reused, ${cache.misses} drawn, ${pruned} deleted`)
if (failures.length) {
	console.error(`same-picture: ${failures.length} cases fail:\n${failures.join('\n')}`)
	process.exit(1)
}
