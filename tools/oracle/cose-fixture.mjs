// Lays out generated graphs, with and without compound nodes, with cytoscape-cose-bilkent, as mermaid's cose-bilkent layout calls
// it, and writes each node's position for CoseLayoutTests. It also writes V8's Math.log and Math.pow of the values
// cose-base's cooling gives them and of a seeded sample, for JsMathLogPowTests, and the Math.sin and Math.cos of the
// Chromium puppeteer pins, which the oracle's mermaid.js runs in, for JsMathChromiumTrigTests. tools/oracle/README.md
// describes the files.
//
//   node cose-fixture.mjs <layouts-file> <math-file> <chromium-trig-file>
//
// A few cases set cose-bilkent's quality to default or draft, or randomize to false, where mermaid sets proof and leaves
// randomize at true, so that the port's options are held too.
// The cytoscape instance, the node sizes and the layout options are those of createCytoscapeInstance in mermaid's
// rendering-util/layout-algorithms/cose-bilkent, which the run reads from mermaid's dist and fails on when it changed.
// Two inputs mermaid does not fix are set per case and written with it: layout-base's RandomSeed.seed, which mermaid
// leaves to grow from 1 over every layout of a page, and Math.random, which cose-base calls when it places a pruned
// tree node beside two or more free sides. The case's Math.random is mulberry32 from the case's random seed, so the
// port can draw the same numbers. The compound cases nest nodes through cytoscape's parent, and with the isolated
// cases they reach cose-base's tiling. Each node line holds the start cytoscape gives the node, which for a compound
// node is the centre of its children, and its padding style. A layout cose-base throws on is written as an error line.
// The Math.pow, Math.sin and Math.cos of these layouts are Node's V8's, which differ in the last bit from the Chromium
// the oracle runs on some arguments.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import cytoscape from 'cytoscape'
import coseBilkent from 'cytoscape-cose-bilkent'
import coseBase from 'cose-base'
import puppeteer from 'puppeteer'
import { checkPinned } from './pinned.mjs'

const [, , layoutsFile, mathFile, trigFile] = process.argv
if (!layoutsFile || !mathFile || !trigFile) {
	console.error('usage: node cose-fixture.mjs <layouts-file> <math-file> <chromium-trig-file>')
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
		parents: options.parents ?? nodes.map(() => -1),
		ids: options.ids ?? nodes.map((_, i) => `n${i}`),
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

// Compound nodes: node i's parent is -1 or a node before it, so cytoscape takes each node after its parent. The first
// `compounds` nodes may hold others, and nest. Leaves without edges are tiled in a dummy compound per graph, and a
// compound whose members have no edges is tiled in its own box.
const ancestorOf = (parents, a, b) => {
	for (let p = parents[b]; p !== -1; p = parents[p]) if (p === a) return true
	return false
}
const compoundGraph = ({ n, compounds, connected, compoundEdges = 0, nested = 0.5 }) => {
	const parents = new Array(n).fill(-1)
	for (let i = 1; i < n; i++) {
		if (i < compounds) parents[i] = random() < nested ? int(-1, i - 1) : -1
		else parents[i] = random() < 0.8 ? int(0, compounds - 1) : -1
	}
	const isParent = new Array(n).fill(false)
	for (const p of parents) if (p >= 0) isParent[p] = true
	const leaves = [...Array(n).keys()].filter(i => !isParent[i] && random() < connected)
	const edges = []
	for (let k = 1; k < leaves.length; k++) {
		const other = leaves[int(0, k - 1)]
		edges.push(random() < 0.5 ? [leaves[k], other] : [other, leaves[k]])
	}
	for (let k = 0, tries = 0; k < Math.floor(leaves.length / 5) && tries < 100; tries++) {
		const a = pick(leaves), b = pick(leaves)
		if (a === b || edges.some(([s, t]) => (s === a && t === b) || (s === b && t === a))) continue
		edges.push([a, b])
		k++
	}
	for (let k = 0, tries = 0; k < compoundEdges && tries < 100; tries++) {
		const a = int(0, n - 1), b = int(0, compounds - 1)
		if (a === b || !isParent[b] || ancestorOf(parents, a, b) || ancestorOf(parents, b, a)) continue
		edges.push([a, b])
		k++
	}
	return { parents, edges }
}
// Ids that make JavaScript's key order differ from insertion order: array indexes in a shuffled order, and names.
const mixedIds = n => {
	const numbers = [...Array(n).keys()].map(i => i * 3 + int(0, 2))
	for (let i = numbers.length - 1; i > 0; i--) {
		const j = int(0, i)
		;[numbers[i], numbers[j]] = [numbers[j], numbers[i]]
	}
	return numbers.map(k => random() < 0.6 ? String(k) : `c${k}`)
}
const addCompound = (name, n, size, graph, options = {}) => {
	const { parents, edges } = compoundGraph({ n, ...graph })
	add(name, n, edges, size, { ...options, parents })
}

for (let i = 0; i < 20; i++)
	addCompound(`compound-${String(i).padStart(2, '0')}`, int(4, 40), pick([sizes.mindmap, sizes.mixed, sizes.uniform]),
		{ compounds: int(1, 6), connected: pick([0.5, 0.8, 1]), compoundEdges: int(0, 3) },
		{ seed: pick([1, int(2, 5000)]), ids: undefined })
for (let i = 0; i < 10; i++) {
	const n = int(6, 30)
	addCompound(`compound-ids-${String(i).padStart(2, '0')}`, n, pick([sizes.mindmap, sizes.mixed]),
		{ compounds: int(2, 6), connected: pick([0.3, 0.6]), compoundEdges: int(0, 2) }, { ids: mixedIds(n) })
}
for (let i = 0; i < 8; i++) {
	const n = int(8, 30)
	addCompound(`compound-tiled-${String(i).padStart(2, '0')}`, n, pick([sizes.mindmap, sizes.mixed, sizes.small]),
		{ compounds: int(2, 6), connected: pick([0, 0.2, 0.4]), nested: 0.7 }, { ids: random() < 0.5 ? mixedIds(n) : undefined })
}
for (let i = 0; i < 10; i++) {
	const tree = int(2, 30)
	const isolated = int(2, 9)
	const edges = random() < 0.5 ? treeEdges(tree) : cyclicEdges(Math.max(tree, 3), int(1, 3))
	const n = Math.max(tree, 3) + isolated
	add(`isolated-${String(i).padStart(2, '0')}`, n, edges, pick([sizes.mindmap, sizes.mixed, sizes.small]), { ids: random() < 0.5 ? mixedIds(n) : undefined })
}
add('only-isolated', 7, [], sizes.mixed)
add('only-isolated-uniform', 12, [], sizes.uniform)
add('compound-nested-edges', 9, [[3, 7], [7, 8], [4, 5], [0, 6], [2, 8]], sizes.mindmap, { parents: [-1, 0, 1, 1, 0, -1, 5, 2, -1] })
add('compound-invalid-edge', 5, [[0, 1], [1, 2], [3, 4]], sizes.mindmap, { parents: [-1, 0, 0, -1, -1] })
add('compound-empty-members', 6, [[1, 4]], sizes.mindmap, { parents: [-1, 0, 0, 0, -1, 4] })
add('zero-width-isolated', 4, [], () => [0, int(5, 20)])
addCompound('compound-randomize-false', 30, sizes.mindmap, { compounds: 5, connected: 0.7, compoundEdges: 2 }, { randomize: false, positions: true })
addCompound('compound-draft', 30, sizes.mixed, { compounds: 5, connected: 0.7, compoundEdges: 2 }, { quality: 'draft' })
addCompound('compound-400', 400, sizes.mindmap, { compounds: 30, connected: 0.9, compoundEdges: 10 })

// Stars of leaves of differing sizes. findCenterOfTree picks a leaf of a star, so the radial layout puts the root a ring
// out from it and the other leaves on the next ring. The first has the node sizes of
// corpus/mindmap/stm-mindmap-text.mmd, where Node's Math.cos and Chromium's differ in the last bit on one leaf's angle.
const star = n => Array.from({ length: n - 1 }, (_, i) => [0, i + 1])
const listed = list => { let i = 0; return () => list[i++ % list.length] }
add('star-mindmap-text', 9, star(9), listed([[67.578125, 34], [127.515625, 34], [104, 44], [80.03125, 58], [72.90625, 68], [240, 58], [134.28125, 34], [136.0625, 34], [125.375, 34]]))
for (const n of [5, 9, 13, 21]) add(`star-${n}`, n, star(n), sizes.mindmap)
add('star-16-mixed', 16, star(16), sizes.mixed)
add('star-12-reversed', 12, star(12).map(([s, t]) => [t, s]), sizes.mindmap)

const number = n => String(n)
const lines = [
	"# cytoscape-cose-bilkent's layouts, with mermaid's options. Refresh with: mise run cose-fixture",
	`# mermaid ${installed('mermaid')}`,
	`# cytoscape ${installed('cytoscape')}, cytoscape-cose-bilkent ${installed('cytoscape-cose-bilkent')}, cose-base ${installed('cose-base')}, layout-base ${installed('layout-base')}`,
]
const mathRandom = Math.random
for (const c of cases) {
	const cy = cytoscape({ headless: true, styleEnabled: true, style: [{ selector: 'edge', style: { 'curve-style': 'bezier' } }] })
	c.nodes.forEach(([w, h, x, y], i) => {
		const data = { id: c.ids[i], width: w, height: h, padding: 0 }
		if (c.parents[i] !== -1) data.parent = c.ids[c.parents[i]]
		cy.add({ group: 'nodes', data, position: { x, y } })
	})
	c.edges.forEach(([s, t], i) => cy.add({ group: 'edges', data: { id: `e${i}`, source: c.ids[s], target: c.ids[t] } }))
	cy.nodes().forEach(n => {
		n.layoutDimensions = () => {
			const data = n.data()
			return { w: data.width, h: data.height }
		}
	})
	const order = cy.nodes().map(n => n.id()).join(' ')
	if (order !== c.ids.join(' ')) throw new Error(`${c.name}: cytoscape holds the nodes in another order: ${order}`)
	// The centre each node starts at as cose-bilkent reads it, which for a compound node is the centre of its children,
	// and its padding style, which is 10 for a compound node.
	const starts = c.ids.map(id => ({ ...cy.getElementById(id).position() }))
	const paddings = c.ids.map(id => parseInt(cy.getElementById(id).css('padding')))

	RandomSeed.seed = c.seed
	const draw = mulberry32(c.randomSeed)
	let calls = 0
	let error
	Math.random = () => (calls++, draw())
	try {
		cy.layout({ name: 'cose-bilkent', quality: c.quality, randomize: c.randomize, styleEnabled: false, animate: false }).run()
	} catch (e) {
		error = String(e?.message ?? e).split('\n')[0]
	} finally {
		Math.random = mathRandom
	}

	lines.push(`graph\t${c.name}\t${c.seed}\t${c.randomSeed}\t${c.quality}\t${c.randomize}`)
	c.nodes.forEach(([w, h], i) =>
		lines.push(`node\t${number(w)}\t${number(h)}\t${number(starts[i].x)}\t${number(starts[i].y)}\t${c.parents[i]}\t${paddings[i]}\t${c.ids[i]}`))
	for (const [s, t] of c.edges) lines.push(`edge\t${s}\t${t}`)
	if (error !== undefined) {
		lines.push(`error\t${error}`)
	} else {
		lines.push(`result\t${RandomSeed.seed}\t${calls}`)
		for (const id of c.ids) {
			const n = cy.getElementById(id)
			const p = n.position()
			lines.push(`at\t${number(p.x)}\t${number(p.y)}${n.isParent() ? '\tparent' : ''}`)
		}
	}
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

// Chromium builds V8 with other Math.sin and Math.cos than Node's fdlibm. The arguments are the angles
// branchRadialLayout gives the children of a node, the RandomSeed.seed values scatter takes the sine of, and a seeded
// sample.
const trigArguments = []
const twoPi = 2 * Math.PI
for (let children = 1; children <= 40; children++) {
	for (const [start, end] of [[0, 359], [90, 135.5], [300.25, 30.75]]) {
		const step = Math.abs(end - start) / children
		for (let branch = 0; branch < children; branch++) {
			const childStart = (start + branch * step) % 360
			const childEnd = (childStart + step) % 360
			let half = ((childEnd - childStart) + 1) / 2
			if (half < 0) half += 180
			trigArguments.push((((half + childStart) % 360) * twoPi) / 360)
		}
	}
}
for (let seed = 1; seed <= 1000; seed++) trigArguments.push(seed)
const trigSample = mulberry32(0x5179)
for (let i = 0; i < 1000; i++) trigArguments.push([(trigSample() - 0.5) * 16, trigSample() * twoPi, (trigSample() - 0.5) * 4000, trigSample() * 1e-6][i % 4])
const browser = await puppeteer.launch({ headless: 'shell' })
const page = await browser.newPage()
const trigResults = await page.evaluate(xs => {
	const bits = x => {
		const view = new DataView(new ArrayBuffer(8))
		view.setFloat64(0, x)
		return view.getBigUint64(0).toString(16).padStart(16, '0')
	}
	return xs.map(x => [bits(Math.sin(x)), bits(Math.cos(x))])
}, trigArguments)
const trig = [
	"# Chromium's Math.sin and Math.cos, the result as the bits of the double. Refresh with: mise run cose-fixture",
	`# ${await browser.version()}, ${process.platform} ${process.arch}`,
]
await browser.close()
trigArguments.forEach((x, i) => {
	trig.push(`sin\t${x}\t${trigResults[i][0]}`)
	trig.push(`cos\t${x}\t${trigResults[i][1]}`)
})
fs.mkdirSync(path.dirname(trigFile), { recursive: true })
fs.writeFileSync(trigFile, `${trig.join('\n')}\n`)
console.log(`${trig.length - 2} results written to ${trigFile}`)
