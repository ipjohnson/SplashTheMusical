// Runs @upsetjs/venn.js on the sets mermaid's venn renderer hands it for every accepted venn case of the corpus, and on
// a few documents of four and more sets, and writes the circles and text centres it gives. tools/oracle/README.md
// describes the file.
//
//   node venn.mjs <corpus folder> <venn file>
//
// mermaid's vennRenderer calls venn.js twice: its VennDiagram chart draws the circles and set labels, and its layout()
// places the text nodes. Both are run here as they are. The chart is called with a selection that ignores what it
// writes, and returns the circles and text centres it computed. The sets come from mermaid's own parser, which runs in
// Node with dompurify replaced by a module that returns its input, because DOMPurify needs a DOM and only sanitizes the
// title, whose text venn.js never reads. The run fails when node_modules does not match package-lock.json.
import fs from 'node:fs'
import path from 'node:path'
import { register } from 'node:module'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { checkPinned } from './pinned.mjs'

const [, , corpusDir, vennFile] = process.argv
if (!corpusDir || !vennFile) {
	console.error('usage: node venn.mjs <corpus folder> <venn file>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
const lock = JSON.parse(fs.readFileSync(path.join(root, 'package-lock.json'), 'utf8'))
const installed = name => JSON.parse(fs.readFileSync(path.join(root, 'node_modules', name, 'package.json'), 'utf8')).version
const vennVersion = installed('@upsetjs/venn.js')
if (vennVersion !== lock.packages['node_modules/@upsetjs/venn.js']?.version)
	problems.push(`node_modules has @upsetjs/venn.js ${vennVersion}, package-lock.json pins ${lock.packages['node_modules/@upsetjs/venn.js']?.version}`)
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

const purify = 'export default { addHook() {}, removeHook() {}, removeHooks() {}, removeAllHooks() {}, sanitize: text => String(text), isSupported: true }'
register('data:text/javascript,' + encodeURIComponent(`export async function resolve(specifier, context, next) {
	if (specifier === 'dompurify') return { url: 'data:text/javascript,' + encodeURIComponent(${JSON.stringify(purify)}), shortCircuit: true }
	return next(specifier, context)
}`))

const mermaidDir = path.join(root, 'node_modules', 'mermaid')
const { default: mermaid } = await import(pathToFileURL(path.join(mermaidDir, 'dist', 'mermaid.core.mjs')))
const venn = await import(pathToFileURL(path.join(root, 'node_modules', '@upsetjs', 'venn.js', 'build', 'venn.esm.js')))

// The venn chunk of mermaid.core, which mermaid's loader imports when it first meets a venn diagram. Importing the same
// file gives the same module, so its db holds what the last parse read.
const chunks = path.join(mermaidDir, 'dist', 'chunks', 'mermaid.core')
const vennChunks = fs.readdirSync(chunks).filter(f => /^vennDiagram-.*\.mjs$/.test(f))
if (vennChunks.length !== 1) throw new Error(`${vennChunks.length} venn chunks in mermaid.core; the bundle changed`)
const vennChunk = path.join(chunks, vennChunks[0])
const { diagram } = await import(pathToFileURL(vennChunk))
const rendererCode = fs.readFileSync(vennChunk, 'utf8')

// The renderer's code this script reproduces. A mermaid whose renderer differs fails the run here.
for (const part of [
	'const renderSets = ensurePairwiseSubsets(sets);',
	'const svgWidth = config?.width ?? 800;',
	'const svgHeight = config?.height ?? 450;',
	'const REFERENCE_WIDTH = 1600;',
	'const scale = svgWidth / REFERENCE_WIDTH;',
	'const titleHeight = title ? 48 * scale : 0;',
	'const vennDiagram = venn.VennDiagram().width(svgWidth).height(svgHeight - titleHeight);',
	'padding: config?.padding ?? 15',
]) {
	if (!rendererCode.includes(part)) throw new Error(`mermaid's vennRenderer no longer holds "${part}"`)
}
const ensureStart = rendererCode.indexOf('function ensurePairwiseSubsets(')
const ensureEnd = rendererCode.indexOf('\n}\n', ensureStart)
if (ensureStart < 0 || ensureEnd < 0) throw new Error('ensurePairwiseSubsets not found in the venn chunk')
const ensurePairwiseSubsets = new Function(`${rendererCode.slice(ensureStart, ensureEnd + 2)}\nreturn ensurePairwiseSubsets`)()

// mulberry32. venn.js calls Math.random only to start its constrained MDS layout, for four sets and more. Each call of
// venn.js starts it again from the seed, so STM's port can be given the same numbers.
const seed = 1
function seeded() {
	let state = seed
	return () => {
		state = (state + 0x6d2b79f5) | 0
		let t = Math.imul(state ^ (state >>> 15), 1 | state)
		t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
		return ((t ^ (t >>> 14)) >>> 0) / 4294967296
	}
}
const jsRandom = Math.random
function withSeed(run) {
	Math.random = seeded()
	try {
		return run()
	} finally {
		Math.random = jsRandom
	}
}

// A d3 selection that ignores what is written through it, for the chart.
function inertSelection(datum) {
	const selection = new Proxy({}, { get: (_, name) => (name === 'datum' ? () => datum : () => selection) })
	return selection
}

const setsText = sets => JSON.stringify(sets.map(String))
const number = value => (Object.is(value, -0) ? '-0' : String(value))

async function inputs(text) {
	mermaid.initialize({ startOnLoad: false })
	await mermaid.parse(text)
	const db = diagram.db
	const config = db.getConfig()
	const svgWidth = config?.width ?? 800
	const svgHeight = config?.height ?? 450
	const titleHeight = db.getDiagramTitle?.() ? 48 * (svgWidth / 1600) : 0
	return {
		areas: ensurePairwiseSubsets(db.getSubsetData()),
		width: svgWidth,
		height: svgHeight - titleHeight,
		padding: config?.padding ?? 15,
	}
}

function record(lines, name, { areas, width, height, padding }) {
	lines.push(['case', name].join('\t'))
	for (const area of areas) lines.push(['area', setsText(area.sets), number(area.size)].join('\t'))

	const chart = withSeed(() => venn.VennDiagram().width(width).height(height)(inertSelection(areas)))
	lines.push(['chart', number(width), number(height), '15'].join('\t'))
	for (const [set, circle] of Object.entries(chart.circles))
		lines.push(['circle', setsText([set]), number(circle.x), number(circle.y), number(circle.radius)].join('\t'))
	for (const [key, centre] of Object.entries(chart.textCentres))
		lines.push(['text', JSON.stringify(key), number(centre.x), number(centre.y), centre.disjoint ? 'disjoint' : ''].join('\t'))

	const placed = withSeed(() => venn.layout(areas, { width, height, padding }))
	lines.push(['layout', number(width), number(height), number(padding)].join('\t'))
	const circles = new Map()
	for (const area of placed)
		for (const circle of area.circles) if (circle) circles.set(circle.set, circle)
	for (const circle of circles.values())
		lines.push(['circle', setsText([circle.set]), number(circle.x), number(circle.y), number(circle.radius)].join('\t'))
	for (const area of placed)
		lines.push(['text', JSON.stringify(area.data.sets.join(',')), number(area.text.x), number(area.text.y), area.text.disjoint ? 'disjoint' : ''].join('\t'))
}

// Documents the corpus lacks: four and more sets, which venn.js starts from a constrained MDS layout as well as its
// greedy one, sets apart, a subset, a set of size 0 and set names that are array indexes.
const extras = [
	['four-sets', 'venn-beta\n  set A\n  set B\n  set C\n  set D\n  union A,B\n  union B,C\n  union C,D\n  union A,D\n'],
	['four-sets-chain', 'venn-beta\n  set A:20\n  set B:12\n  set C:8\n  set D:5\n  union A,B:4\n  union B,C:2\n  union C,D:1\n  union A,C:1\n'],
	['five-sets', 'venn-beta\n  set A:30\n  set B:20\n  set C:15\n  set D:10\n  set E:5\n  union A,B:6\n  union A,C:4\n  union B,C:3\n  union C,D:2\n  union D,E:1\n  union A,B,C:1\n'],
	['six-sets', 'venn-beta\n  set A\n  set B\n  set C\n  set D\n  set E\n  set F\n  union A,B\n  union B,C\n  union C,D\n  union D,E\n  union E,F\n  union F,A\n'],
	['disjoint-three', 'venn-beta\n  set A:10\n  set B:6\n  set C:3\n'],
	['disjoint-six', 'venn-beta\n  set A:10\n  set B:9\n  set C:8\n  set D:7\n  set E:6\n  set F:5\n  union A,B:2\n'],
	['subset', 'venn-beta\n  set A:10\n  set B:2\n  union A,B:2\n'],
	['subset-three', 'venn-beta\n  set A:20\n  set B:5\n  set C:8\n  union A,B:5\n  union A,C:3\n  union B,C:1\n  union A,B,C:1\n'],
	['empty-set', 'venn-beta\n  set A:10\n  set B:0\n  set C:4\n  union A,C:1\n'],
	['index-names', 'venn-beta\n  set "10":8\n  set B:6\n  set "2":4\n  union "10",B:2\n  union B,"2":1\n'],
	['titled', 'venn-beta\n  title Sets\n  set A:4\n  set B:9\n  union A,B:3\n'],
]

const lines = [
	'# @upsetjs/venn.js circles and text centres. Refresh with: mise run venn',
	`# mermaid ${installed('mermaid')}`,
	`# @upsetjs/venn.js ${vennVersion}`,
	`# Math.random is mulberry32 from seed ${seed} for each call of venn.js`,
]
const folder = path.join(corpusDir, 'venn')
for (const file of fs.readdirSync(folder).filter(f => f.endsWith('.mmd')).sort()) {
	const name = file.slice(0, -4)
	const facts = path.join(folder, `${name}.facts.txt`)
	if (!fs.existsSync(facts) || !fs.readFileSync(facts, 'utf8').split('\n').includes('accept\tyes')) continue
	record(lines, name, await inputs(fs.readFileSync(path.join(folder, file), 'utf8')))
}
for (const [name, text] of extras) record(lines, `extra-${name}`, await inputs(text))
fs.writeFileSync(vennFile, lines.join('\n') + '\n')
