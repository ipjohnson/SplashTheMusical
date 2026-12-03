// Lays out treemap sources with d3-hierarchy's treemap as mermaid's treemap renderer configures it, and writes each
// node's rectangle. tools/oracle/README.md describes the file.
//
//   node treemaps.mjs <corpus-dir> <treemaps-file>
//
// The hierarchy and the config come from mermaid's own parser and db, so frontmatter and directives apply as they do in
// the browser. The treemap call is the renderer's, which the run reads from mermaid's dist and fails on when it changed.
// The run fails when node_modules does not match package-lock.json.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { hierarchy, treemap } from 'd3-hierarchy'
import mermaid from 'mermaid'
import { checkPinned } from './pinned.mjs'

const [, , corpusDir, treemapsFile] = process.argv
if (!corpusDir || !treemapsFile) {
	console.error('usage: node treemaps.mjs <corpus-dir> <treemaps-file>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
const lock = JSON.parse(fs.readFileSync(path.join(root, 'package-lock.json'), 'utf8'))
const installed = name => JSON.parse(fs.readFileSync(path.join(root, 'node_modules', name, 'package.json'), 'utf8')).version
const pinnedHierarchy = lock.packages['node_modules/d3-hierarchy']?.version
if (installed('d3-hierarchy') !== pinnedHierarchy)
	problems.push(`node_modules has d3-hierarchy ${installed('d3-hierarchy')}, package-lock.json pins ${pinnedHierarchy}`)
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

// The renderer's constants and calls this script reproduces. A mermaid whose renderer differs fails the run, so the
// file never holds layouts the renderer no longer makes.
const chunks = path.join(root, 'node_modules', 'mermaid', 'dist', 'chunks', 'mermaid.core')
const rendererFiles = fs.readdirSync(chunks).filter(f => f.endsWith('.mjs') && fs.readFileSync(path.join(chunks, f), 'utf8').includes('// src/diagrams/treemap/renderer.ts'))
if (rendererFiles.length !== 1) throw new Error(`${rendererFiles.length} mermaid.core chunks hold the treemap renderer; the bundle changed`)
const renderer = fs.readFileSync(path.join(chunks, rendererFiles[0]), 'utf8')
const expected = [
	'var DEFAULT_INNER_PADDING = 10;',
	'var SECTION_INNER_PADDING = 10;',
	'var SECTION_HEADER_HEIGHT = 25;',
	'const treemapInnerPadding = config.padding ?? DEFAULT_INNER_PADDING;',
	'const width = config.nodeWidth ? config.nodeWidth * SECTION_INNER_PADDING : 960;',
	'const height = config.nodeHeight ? config.nodeHeight * SECTION_INNER_PADDING : 500;',
	'const hierarchyRoot = hierarchy(root).sum((d) => d.value ?? 0).sort((a, b) => (b.value ?? 0) - (a.value ?? 0));',
	'const treemapLayout = treemap().size([width, height]).paddingTop(\n    (d) => d.children && d.children.length > 0 ? SECTION_HEADER_HEIGHT + SECTION_INNER_PADDING : 0\n  ).paddingInner(treemapInnerPadding).paddingLeft((d) => d.children && d.children.length > 0 ? SECTION_INNER_PADDING : 0).paddingRight((d) => d.children && d.children.length > 0 ? SECTION_INNER_PADDING : 0).paddingBottom((d) => d.children && d.children.length > 0 ? SECTION_INNER_PADDING : 0).round(true);',
]
for (const line of expected) if (!renderer.includes(line)) throw new Error(`the treemap renderer no longer holds: ${line}`)
const SECTION_INNER_PADDING = 10
const SECTION_HEADER_HEIGHT = 25
const DEFAULT_INNER_PADDING = 10

// mulberry32, so the generated sources are the same on every run.
let seed = 0x7ee3a9
const random = () => {
	seed = (seed + 0x6d2b79f5) | 0
	let t = Math.imul(seed ^ (seed >>> 15), 1 | seed)
	t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
	return ((t ^ (t >>> 14)) >>> 0) / 4294967296
}
const pick = items => items[Math.floor(random() * items.length)]

function source(config, lines) {
	const front = Object.keys(config).length
		? `---\nconfig:\n  treemap:\n${Object.entries(config).map(([k, v]) => `    ${k}: ${v}\n`).join('')}---\n`
		: ''
	return `${front}treemap-beta\n${lines.join('\n')}\n`
}

const value = () => pick([
	() => String(Math.floor(random() * 100) + 1),
	() => String(Math.floor(random() * 10000) / 100),
	() => '0',
	() => String(Math.floor(random() * 1e9)),
	() => `0.00${Math.floor(random() * 9) + 1}`,
	() => pick(['5', '10', '25']),
])()

// A random tree of sections and leaves, written with two spaces per level.
function randomLines(depth, maxDepth, prefix, lines) {
	const count = Math.floor(random() * (depth === 0 ? 6 : 8)) + (depth === 0 ? 1 : 0)
	for (let i = 0; i < count; i++) {
		const name = `${prefix}${i}`
		const indent = '  '.repeat(depth + 1)
		if (depth < maxDepth && random() < 0.35) {
			lines.push(`${indent}"S${name}"`)
			randomLines(depth + 1, maxDepth, `${name}.`, lines)
		} else {
			lines.push(`${indent}"L${name}": ${value()}`)
		}
	}
	return lines
}

const leaves = (indent, values) => values.map((v, i) => `${indent}"L${i}": ${v}`)
const generated = [
	['single-leaf', source({}, ['  "Only": 7'])],
	['single-section', source({}, ['  "S"', '    "A": 3', '    "B": 1'])],
	['empty-section', source({}, ['  "S"', '  "Empty"', '  "A": 4', '  "B": 2'])],
	['only-empty-sections', source({}, ['  "E1"', '  "E2"'])],
	['zero-values', source({}, ['  "S"', ...leaves('    ', ['0', '0', '3']), '  "Z": 0'])],
	['all-zero', source({}, leaves('  ', ['0', '0', '0']))],
	['ties', source({}, leaves('  ', Array(12).fill('5')))],
	['ties-nested', source({}, ['  "A"', ...leaves('    ', ['2', '2', '2']), '  "B"', ...leaves('    ', ['2', '2', '2'])])],
	['decimals', source({}, leaves('  ', ['0.5', '1.25', '2.125', '0.001', '3.3333']))],
	['large', source({}, leaves('  ', ['1000000000', '999999999', '1', '2']))],
	['many', source({}, leaves('  ', Array.from({ length: 100 }, (_, i) => String((i * 37) % 23 + 1))))],
	['many-ties', source({}, leaves('  ', Array.from({ length: 90 }, (_, i) => String(i % 3 + 1))))],
	['deep', source({}, Array.from({ length: 7 }, (_, d) => `${'  '.repeat(d + 1)}"S${d}"`).concat(leaves('  '.repeat(8), ['1', '2', '3'])))],
	['deep-small', source({ nodeWidth: 8, nodeHeight: 6 }, Array.from({ length: 5 }, (_, d) => `${'  '.repeat(d + 1)}"S${d}"`).concat(leaves('  '.repeat(6), ['1', '2'])))],
	['tall', source({ nodeWidth: 20, nodeHeight: 120 }, leaves('  ', ['9', '7', '5', '3', '1']))],
	['wide', source({ nodeWidth: 300, nodeHeight: 10 }, leaves('  ', ['9', '7', '5', '3', '1']))],
	['padding-zero', source({ padding: 0 }, ['  "S"', ...leaves('    ', ['4', '3', '2', '1'])])],
	['padding-wide', source({ padding: 40 }, ['  "S"', ...leaves('    ', ['4', '3', '2', '1']), '  "T"', ...leaves('    ', ['1', '1'])])],
	['padding-odd', source({ padding: 3 }, ['  "S"', ...leaves('    ', ['5', '8', '13']), '  "A": 21'])],
	['directive', `%%{init: {"treemap": {"padding": 6, "nodeWidth": 75}}}%%\n${source({}, ['  "S"', ...leaves('    ', ['3', '6', '9'])])}`],
]
for (let i = 0; i < 80; i++) {
	const config = {}
	if (random() < 0.4) config.nodeWidth = Math.floor(random() * 150) + 5
	if (random() < 0.4) config.nodeHeight = Math.floor(random() * 80) + 5
	if (random() < 0.4) config.padding = Math.floor(random() * 25)
	generated.push([`random-${String(i).padStart(2, '0')}`, source(config, randomLines(0, Math.floor(random() * 4), '', []))])
}

const corpus = fs.readdirSync(path.join(corpusDir, 'treemap'))
	.filter(f => f.endsWith('.mmd'))
	.sort()
	.map(f => [f.slice(0, -'.mmd'.length), fs.readFileSync(path.join(corpusDir, 'treemap', f), 'utf8')])

const number = n => String(n)
const lines = [
	"# d3-hierarchy treemaps with mermaid's tiling and padding. Refresh with: mise run treemaps",
	`# mermaid ${installed('mermaid')}`,
	`# d3-hierarchy ${installed('d3-hierarchy')}`,
]
let written = 0
for (const [name, text] of [...corpus, ...generated]) {
	let diagram
	try {
		await mermaid.parse(text)
		diagram = await mermaid.mermaidAPI.getDiagramFromText(text)
	} catch (e) {
		if (generated.some(g => g[0] === name)) throw new Error(`mermaid refuses the generated source ${name}: ${e.message}`)
		continue
	}
	if (diagram.type !== 'treemap') throw new Error(`${name} is a ${diagram.type}`)
	const db = diagram.db
	const config = db.getConfig()
	const data = db.getRoot()
	const inner = config.padding ?? DEFAULT_INNER_PADDING
	const width = config.nodeWidth ? config.nodeWidth * SECTION_INNER_PADDING : 960
	const height = config.nodeHeight ? config.nodeHeight * SECTION_INNER_PADDING : 500

	const tree = hierarchy(data).sum(d => d.value ?? 0).sort((a, b) => (b.value ?? 0) - (a.value ?? 0))
	const section = d => d.children && d.children.length > 0
	const layout = round => treemap().size([width, height])
		.paddingTop(d => section(d) ? SECTION_HEADER_HEIGHT + SECTION_INNER_PADDING : 0)
		.paddingInner(inner)
		.paddingLeft(d => section(d) ? SECTION_INNER_PADDING : 0)
		.paddingRight(d => section(d) ? SECTION_INNER_PADDING : 0)
		.paddingBottom(d => section(d) ? SECTION_INNER_PADDING : 0)
		.round(round)
	const box = n => `${number(n.x0)},${number(n.y0)},${number(n.x1)},${number(n.y1)}`
	const byData = new Map()
	layout(false)(tree)
	tree.descendants().forEach((n, i) => byData.set(n.data, { exact: box(n), descendant: i, leaf: '' }))
	tree.leaves().forEach((n, i) => { byData.get(n.data).leaf = i })
	layout(true)(tree)
	for (const n of tree.descendants()) byData.get(n.data).rounded = box(n)

	lines.push(`treemap\t${name}\t${number(width)}\t${number(height)}\t${number(inner)}`)
	// The nodes in the db's order, depth first, before the sort.
	const visit = (d, depth) => {
		const placed = byData.get(d)
		const value = d.value === undefined ? '' : number(d.value)
		lines.push(`node\t${depth}\t${value}\t${placed.descendant}\t${placed.leaf}\t${placed.exact}\t${placed.rounded}\t${JSON.stringify(d.name)}`)
		for (const child of d.children ?? []) visit(child, depth + 1)
	}
	visit(data, 0)
	written++
}

fs.writeFileSync(treemapsFile, `${lines.join('\n')}\n`)
console.log(`${written} treemaps written to ${treemapsFile}`)
