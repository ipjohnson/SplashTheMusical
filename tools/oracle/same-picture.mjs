// The same-picture test of docs/looks-and-svg-writers.md: rasterizes STM's stylesheet output and attribute output of
// each accepted corpus case in Chromium, with filter: none and animation: none forced on the stylesheet output, and
// scores them as L4 does. A case fails under 0.99.
//
//   node same-picture.mjs <corpus-dir> <stylesheet-svg-dir> <attribute-svg-dir> <out-dir>
//
// Until steps 3 and 4 of the design draw markers and fold baselines, a case is in scope only when its stylesheet output
// has no marker-start, marker-mid or marker-end, no dominant-baseline or alignment-baseline and no dy in em. With
// STM_SAME_PICTURE_ALL=1 the other cases are scored too, and reported without failing the run.
//
// <out-dir>/scores.txt gets each case's outcome and score, and <out-dir>/<case>.png the two rasters side by side of
// each failing case. With STM_RASTER_CASES, a comma-separated list of case names, only those cases are scored, in scope
// or not, and each is drawn side by side.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { checkPinned } from './pinned.mjs'
import { openPage } from './l4-page.mjs'

const [, , corpusDir, stylesheetDir, attributeDir, outDir] = process.argv
if (!corpusDir || !stylesheetDir || !attributeDir || !outDir) {
	console.error('usage: node same-picture.mjs <corpus-dir> <stylesheet-svg-dir> <attribute-svg-dir> <out-dir>')
	process.exit(2)
}

const problems = checkPinned(path.dirname(fileURLToPath(import.meta.url)))
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

const threshold = 0.99

// Why a stylesheet output is out of this step's scope, or undefined when it is in.
const outOfScope = svg =>
	/ marker-(start|mid|end)="/.test(svg) ? 'marker'
		: / (dominant|alignment)-baseline="/.test(svg) ? 'baseline'
			: / dy="[^"]*em"/.test(svg) ? 'dy in em'
				: undefined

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
const wanted = new Set((process.env.STM_RASTER_CASES ?? '').split(',').map(n => n.trim()).filter(n => n))
const unknown = [...wanted].filter(n => !corpusNames.includes(n))
if (unknown.length) {
	console.error(`not corpus cases: ${unknown.join(', ')}`)
	process.exit(1)
}
const all = process.env.STM_SAME_PICTURE_ALL === '1'

fs.rmSync(outDir, { recursive: true, force: true })
fs.mkdirSync(outDir, { recursive: true })
const { browser, stageOf, rasterize, similarity, sideBySide } = await openPage()
const lines = []
const failures = []
const counts = { pass: 0, fail: 0, report: 0, 'out of scope': 0, 'not drawn': 0 }
for (const name of wanted.size ? corpusNames.filter(n => wanted.has(n)) : corpusNames.filter(accepted)) {
	const stylesheet = readSvg(stylesheetDir, name)
	const attributes = readSvg(attributeDir, name)
	if (stylesheet === undefined || attributes === undefined) {
		counts['not drawn']++
		lines.push(`${name}\tnot drawn`)
		continue
	}
	const reason = outOfScope(stylesheet)
	if (reason && !all && !wanted.size) {
		counts['out of scope']++
		lines.push(`${name}\tout of scope\t${reason}`)
		continue
	}
	const { width, height } = await stageOf(stylesheet)
	const before = await rasterize(stylesheet, width, height, { still: true })
	const after = await rasterize(attributes, width, height)
	const score = await similarity(before, after)
	const outcome = reason ? 'report' : score >= threshold ? 'pass' : 'fail'
	counts[outcome]++
	lines.push([name, outcome, score.toFixed(4), reason ?? ''].join('\t').replace(/\t+$/, ''))
	if (outcome === 'fail') failures.push(`${name}\t${score.toFixed(4)}`)
	if (outcome === 'fail' || wanted.size) {
		await sideBySide(outDir, name, [['stylesheet', before], ['attributes', after]], width, height, `similarity ${score.toFixed(4)}, threshold ${threshold}`)
	}
}
await browser.close()

fs.writeFileSync(path.join(outDir, 'scores.txt'), ['# Same-picture scores. Written by tools/oracle/same-picture.mjs', ...lines].join('\n') + '\n')
console.log(Object.entries(counts).map(([k, v]) => `${v} ${k}`).join(', ') + `. Scores in ${path.join(outDir, 'scores.txt')}`)
if (failures.length) {
	console.error(`same-picture: ${failures.length} cases score under ${threshold}:\n${failures.join('\n')}`)
	process.exit(1)
}
