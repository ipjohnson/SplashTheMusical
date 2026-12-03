// Lays out generated graphs without compound nodes with cytoscape-cose-bilkent, as mermaid's cose-bilkent layout calls
// it, and writes each node's position for CoseLayoutTests. It also writes V8's Math.log and Math.pow of the values
// cose-base's cooling gives them and of a seeded sample, for JsMathTests. tools/oracle/README.md describes the files.
//
//   node cose-fixture.mjs <layouts-file> <math-file>
//
// A few cases set cose-bilkent's quality to default or draft, or randomize to false, where mermaid sets proof and leaves
// randomize at true, so that the port's options are held too.
// The cytoscape instance, the node sizes and the layout options are those of createCytoscapeInstance in mermaid's
// rendering-util/layout-algorithms/cose-bilkent, which the run reads from mermaid's dist and fails on when it changed.
// Two inputs mermaid does not fix are set per case and written with it: layout-base's RandomSeed.seed, which mermaid
// leaves to grow from 1 over every layout of a page, and Math.random, which cose-base calls when it places a pruned
// tree node beside two or more free sides. The case's Math.random is mulberry32 from the case's random seed, so the
// port can draw the same numbers. A graph with two or more nodes without edges is left out, because cose-base tiles
// them in a compound node.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import cytoscape from 'cytoscape'
import coseBilkent from 'cytoscape-cose-bilkent'
import coseBase from 'cose-base'
import { checkPinned } from './pinned.mjs'

const [, , layoutsFile, mathFile] = process.argv
if (!layoutsFile || !mathFile) {
	console.error('usage: node cose-fixture.mjs <layouts-file> <math-file>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
const lock = JSON.parse(fs.readFileSync(path.join(root, 'package-lock.json'), 'utf8'))
const installed = name => JSON.parse(fs.readFileSync(path.join(root, 'node_modules', name, 'package.json'), 'utf8')).version
for (const name of ['cytoscape', 'cytoscape-cose-bilkent', 'cose-base', 'layout-base']) {
	const pinned = lock.packages[`node_modules/${name}`]?.version
	if (installed(name) !== pinned) problems.push(`node_modules has ${name} ${installed(name)}, package-lock.json pins ${pinned}`)
}
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

// The calls of mermaid's cytoscape setup this script reproduces.
const chunks = path.join(root, 'node_modules', 'mermaid', 'dist', 'chunks', 'mermaid.core')
const setupFiles = fs.readdirSync(chunks).filter(f => f.endsWith('.mjs') && fs.readFileSync(path.join(chunks, f), 'utf8').includes('// src/rendering-util/layout-algorithms/cose-bilkent/cytoscape-setup.ts'))
if (setupFiles.length !== 1) throw new Error(`${setupFiles.length} mermaid.core chunks hold the cose-bilkent setup; the bundle changed`)
const setup = fs.readFileSync(path.join(chunks, setupFiles[0]), 'utf8')
const expected = [
	'position: {\n        x: node.x ?? 0,\n        y: node.y ?? 0\n      }',
	'n.layoutDimensions = () => {\n        const nodeData = n.data();\n        return { w: nodeData.width, h: nodeData.height };\n      };',
	'const layoutConfig = {\n      name: "cose-bilkent",\n      // @ts-ignore Types for cose-bilkent are not correct?\n      quality: "proof",\n      styleEnabled: false,\n      animate: false\n    };',
	'cy.layout(layoutConfig).run();',
	'style: [\n        {\n          selector: "edge",\n          style: {\n            "curve-style": "bezier"\n          }\n        }\n      ]',
]
for (const line of expected) if (!setup.includes(line)) throw new Error(`the cose-bilkent setup no longer holds: ${line}`)

cytoscape.use(coseBilkent)
const RandomSeed = coseBase.layoutBase.RandomSeed

const mulberry32 = start => {
	let seed = start | 0
	return () => {
		seed = (seed + 0x6d2b79f5) | 0
		let t = Math.imul(seed ^ (seed >>> 15), 1 | seed)
		t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
		return ((t ^ (t >>> 14)) >>> 0) / 4294967296
	}
}

// The generator of the cases, separate from each case's Math.random.
const random = mulberry32(0x0c05eb1)
const int = (lo, hi) => lo + Math.floor(random() * (hi - lo + 1))
const pick = items => items[Math.floor(random() * items.length)]

const sizes = {
	mindmap: () => [int(40, 260) + pick([0, 0.5, 0.25, 0.3359375]), int(30, 90) + pick([0, 0.5, 0.75])],
	uniform: () => [50, 50],
	small: () => [int(1, 20), int(1, 20)],
	wide: () => [int(200, 600), int(10, 40)],
	mixed: () => pick([sizes.mindmap, sizes.uniform, sizes.small, sizes.wide])(),
}

// Edges as [source, target] index pairs.
const treeEdges = (n, from = 0) => {
	const edges = []
	for (let i = from + 1; i < from + n; i++) {
		const parent = pick([() => from, () => int(from, i - 1), () => i - 1])()
		edges.push(random() < 0.5 ? [parent, i] : [i, parent])
	}
	return edges
}

const forestEdges = (counts, isolated) => {
	const edges = []
	let at = 0
	for (const n of counts) {
		edges.push(...treeEdges(n, at))
		at += n
	}
	return { n: at + (isolated ? 1 : 0), edges }
}

// A connected graph: a tree with extra edges that close cycles.
const cyclicEdges = (n, extra, from = 0) => {
	const edges = treeEdges(n, from)
	const has = (a, b) => edges.some(([s, t]) => (s === a && t === b) || (s === b && t === a))
	for (let k = 0, tries = 0; k < extra && tries < 1000; tries++) {
		const a = int(from, from + n - 1)
		const b = int(from, from + n - 1)
		if (a === b || has(a, b)) continue
		edges.push([a, b])
		k++
	}
	return edges
}

// A cycle with trees hanging from it, so the reduction prunes in several steps.
const cycleWithTrees = (cycle, trees, treeSize) => {
	const edges = []
	for (let i = 0; i < cycle; i++) edges.push([i, (i + 1) % cycle])
	let at = cycle
	for (let t = 0; t < trees; t++) {
		const size = int(1, treeSize)
		const sub = treeEdges(size, at)
		edges.push(...sub, [int(0, cycle - 1), at])
		at += size
	}
	return { n: at, edges }
}

const cases = []
const add = (name, n, edges, size, options = {}) => {
	const nodes = Array.from({ length: n }, () => {
		const [w, h] = size()
		const at = options.positions ? [int(-500, 500) + random(), int(-500, 500) + random()] : [0, 0]
		return [w, h, ...at]
	})
	cases.push({
		name, nodes, edges,
		seed: options.seed ?? 1,
		randomSeed: options.randomSeed ?? int(1, 2 ** 30),
		quality: options.quality ?? 'proof',
		randomize: options.randomize ?? true,
	})
}

add('single-node', 1, [], sizes.mindmap)
add('two-nodes', 2, [[0, 1]], sizes.mindmap)
add('path-3', 3, [[0, 1], [1, 2]], sizes.uniform)
add('star-6', 6, [[0, 1], [0, 2], [0, 3], [0, 4], [0, 5]], sizes.mindmap)
add('star-6-reversed', 6, [[1, 0], [2, 0], [3, 0], [4, 0], [5, 0]], sizes.mindmap)
add('triangle', 3, [[0, 1], [1, 2], [2, 0]], sizes.uniform)
add('square', 4, [[0, 1], [1, 2], [2, 3], [3, 0]], sizes.mindmap)
add('triangle-and-isolated', 4, [[0, 1], [1, 2], [2, 0]], sizes.mindmap)
add('tree-and-isolated', 5, [[0, 1], [0, 2], [2, 3]], sizes.mindmap)
add('self-loops-and-duplicates', 5, [[0, 1], [1, 0], [0, 1], [1, 1], [1, 2], [2, 3], [3, 3], [3, 1], [1, 3], [3, 4]], sizes.mindmap)
add('triangle-seed-37', 3, [[0, 1], [1, 2], [2, 0]], sizes.uniform, { seed: 37 })
add('square-seed-1000', 4, [[0, 1], [1, 2], [2, 3], [3, 0]], sizes.mindmap, { seed: 1000 })
add('tree-with-positions', 12, treeEdges(12), sizes.mindmap, { positions: true })
add('cycle-with-positions', 12, cyclicEdges(12, 3), sizes.mindmap, { positions: true })
add('complete-5', 5, [[0, 1], [0, 2], [0, 3], [0, 4], [1, 2], [1, 3], [1, 4], [2, 3], [2, 4], [3, 4]], sizes.uniform)
add('tiny-nodes', 8, cyclicEdges(8, 2), () => [1, 1])

for (let i = 0; i < 25; i++) {
	const n = int(2, 60)
	add(`tree-${String(i).padStart(2, '0')}`, n, treeEdges(n), pick([sizes.mindmap, sizes.mindmap, sizes.mixed, sizes.uniform]))
}
for (let i = 0; i < 12; i++) {
	const counts = Array.from({ length: int(2, 6) }, () => int(2, 15))
	const { n, edges } = forestEdges(counts, random() < 0.4)
	add(`forest-${String(i).padStart(2, '0')}`, n, edges, pick([sizes.mindmap, sizes.mixed]))
}
for (let i = 0; i < 25; i++) {
	const n = int(3, 50)
	add(`cyclic-${String(i).padStart(2, '0')}`, n, cyclicEdges(n, int(1, Math.max(1, Math.floor(n / 4)))), pick([sizes.mindmap, sizes.mixed, sizes.uniform]), { seed: pick([1, 1, 1, int(2, 5000)]) })
}
for (let i = 0; i < 15; i++) {
	const { n, edges } = cycleWithTrees(int(3, 8), int(1, 8), int(1, 12))
	add(`pruned-${String(i).padStart(2, '0')}`, n, edges, pick([sizes.mindmap, sizes.mixed, sizes.uniform]), { seed: pick([1, int(2, 5000)]) })
}
for (let i = 0; i < 8; i++) {
	const parts = Array.from({ length: int(2, 4) }, () => int(3, 15))
	const edges = []
	let at = 0
	for (const p of parts) {
		edges.push(...(random() < 0.6 ? cyclicEdges(p, int(1, 3), at) : treeEdges(p, at)))
		at += p
	}
	const isolated = random() < 0.5
	add(`components-${String(i).padStart(2, '0')}`, at + (isolated ? 1 : 0), edges, pick([sizes.mindmap, sizes.mixed]))
}
for (let i = 0; i < 6; i++) {
	const n = int(8, 30)
	add(`dense-${String(i).padStart(2, '0')}`, n, cyclicEdges(n, n * int(1, 3)), pick([sizes.uniform, sizes.mindmap]))
}
add('tree-200', 200, treeEdges(200), sizes.mindmap)
add('cyclic-200', 200, cyclicEdges(200, 30), sizes.mindmap)
add('pruned-300', ...Object.values(cycleWithTrees(12, 40, 12)), sizes.mixed)
add('cyclic-600', 600, cyclicEdges(600, 80), sizes.mindmap)
add('tree-1100', 1100, treeEdges(1100), sizes.mindmap)
add('cyclic-1100', 1100, cyclicEdges(1100, 150), sizes.mindmap)
for (const quality of ['default', 'draft']) {
	add(`quality-${quality}-tree`, 30, treeEdges(30), sizes.mindmap, { quality })
	add(`quality-${quality}-cyclic`, 40, cyclicEdges(40, 6), sizes.mixed, { quality })
	const { n, edges } = cycleWithTrees(5, 6, 6)
	add(`quality-${quality}-pruned`, n, edges, sizes.mindmap, { quality })
}
add('randomize-false-tree', 20, treeEdges(20), sizes.mindmap, { randomize: false, positions: true })
add('randomize-false-cyclic', 30, cyclicEdges(30, 5), sizes.mixed, { randomize: false, positions: true })
add('randomize-false-1100', 1100, cyclicEdges(1100, 100), sizes.mindmap, { randomize: false, positions: true })

const number = n => String(n)
const lines = [
	"# cytoscape-cose-bilkent's layouts of graphs without compound nodes, with mermaid's options. Refresh with: mise run cose-fixture",
	`# mermaid ${installed('mermaid')}`,
	`# cytoscape ${installed('cytoscape')}, cytoscape-cose-bilkent ${installed('cytoscape-cose-bilkent')}, cose-base ${installed('cose-base')}, layout-base ${installed('layout-base')}`,
]
const mathRandom = Math.random
for (const c of cases) {
	const degree = new Array(c.nodes.length).fill(0)
	for (const [s, t] of c.edges) if (s !== t) degree[s]++, degree[t]++
	if (degree.filter(d => d === 0).length > 1) throw new Error(`${c.name} has two or more nodes without edges`)

	const cy = cytoscape({ headless: true, styleEnabled: true, style: [{ selector: 'edge', style: { 'curve-style': 'bezier' } }] })
	c.nodes.forEach(([w, h, x, y], i) => cy.add({ group: 'nodes', data: { id: `n${i}`, width: w, height: h, padding: 0 }, position: { x, y } }))
	c.edges.forEach(([s, t], i) => cy.add({ group: 'edges', data: { id: `e${i}`, source: `n${s}`, target: `n${t}` } }))
	cy.nodes().forEach(n => {
		n.layoutDimensions = () => {
			const data = n.data()
			return { w: data.width, h: data.height }
		}
	})

	RandomSeed.seed = c.seed
	const draw = mulberry32(c.randomSeed)
	let calls = 0
	Math.random = () => (calls++, draw())
	try {
		cy.layout({ name: 'cose-bilkent', quality: c.quality, randomize: c.randomize, styleEnabled: false, animate: false }).run()
	} finally {
		Math.random = mathRandom
	}

	lines.push(`graph\t${c.name}\t${c.seed}\t${c.randomSeed}\t${c.quality}\t${c.randomize}`)
	for (const [w, h, x, y] of c.nodes) lines.push(`node\t${number(w)}\t${number(h)}\t${number(x)}\t${number(y)}`)
	for (const [s, t] of c.edges) lines.push(`edge\t${s}\t${t}`)
	lines.push(`result\t${RandomSeed.seed}\t${calls}`)
	c.nodes.forEach((_, i) => {
		const p = cy.getElementById(`n${i}`).position()
		lines.push(`at\t${number(p.x)}\t${number(p.y)}`)
	})
	cy.destroy()
}

fs.mkdirSync(path.dirname(layoutsFile), { recursive: true })
fs.writeFileSync(layoutsFile, `${lines.join('\n')}\n`)
console.log(`${cases.length} layouts written to ${layoutsFile}`)

// cose-base's cooling takes Math.log of 100 * (initial - final temperature) and of the cooling cycles, and Math.pow of
// each cycle, where the initial temperature falls with the node count past 1,000. The sample adds arguments of every
// size and sign, written as the bits of the result.
const bits = x => {
	const view = new DataView(new ArrayBuffer(8))
	view.setFloat64(0, x)
	return view.getBigUint64(0).toString(16).padStart(16, '0')
}
const math = [
	"# V8's Math.log and Math.pow, the result as the bits of the double. Refresh with: mise run cose-fixture",
	`# node ${process.versions.node}, V8 ${process.versions.v8}, ${process.platform} ${process.arch}`,
]
const finalTemperature = 100 / 2500
for (let s = 0; s <= 6000; s += 211) {
	const initial = s > 1000 ? Math.max(0.33, 1.0 - (s - 1000) / (5000 - 1000) * (1 - 0.33)) : 1.0
	for (const start of [initial, 0.5]) {
		const exponent = Math.log(100 * (start - finalTemperature)) / Math.log(25)
		math.push(`log\t${100 * (start - finalTemperature)}\t${bits(Math.log(100 * (start - finalTemperature)))}`)
		for (let cycle = 1; cycle <= Math.ceil(Math.max(s * 5, 2500) / 100) + 1; cycle++)
			math.push(`pow\t${cycle}\t${exponent}\t${bits(Math.pow(cycle, exponent))}`)
	}
}
math.push(`log\t25\t${bits(Math.log(25))}`)
const sample = mulberry32(0x6a7)
for (let i = 0; i < 1000; i++) {
	const x = [sample() * 100, sample() * 1e-3, sample() * 1e6, 1 + sample() * 1e-6, Math.exp((sample() - 0.5) * 1400), sample() * 2][i % 6]
	math.push(`log\t${x}\t${bits(Math.log(x))}`)
	const y = [(sample() - 0.5) * 10, sample() * 3, (sample() - 0.5) * 200, Math.floor(sample() * 20) - 10, 0.5][i % 5]
	math.push(`pow\t${x}\t${y}\t${bits(Math.pow(x, y))}`)
	const negative = -(Math.floor(sample() * 30) + sample() * (i % 2))
	const integer = Math.floor((sample() - 0.5) * 20)
	math.push(`pow\t${Object.is(negative, -0) ? "-0" : negative}\t${integer}\t${bits(Math.pow(negative, integer))}`)
}
fs.mkdirSync(path.dirname(mathFile), { recursive: true })
fs.writeFileSync(mathFile, `${math.join('\n')}\n`)
console.log(`${math.length - 2} results written to ${mathFile}`)
