// Builds the cytoscape graph mermaid's architecture renderer hands cytoscape-fcose for every accepted architecture case
// of the corpus and for generated architecture sources, runs fcose's spectral layout on it with mermaid's options and
// seed, and writes the graph and the spectral positions for FcoseSpectralTests. It then lays out each graph with fcose
// as the renderer does, and writes each run for FcoseLayoutTests. tools/oracle/README.md describes both files.
//
//   node fcose-fixture.mjs <corpus-dir> <spectral-file> <layouts-file>
//
// The services, junctions, groups, edges and config come from mermaid's own parser and db, so frontmatter and
// directives apply as they do in the browser. The cytoscape calls are those of layoutArchitecture in mermaid's
// architectureRenderer.ts, which the run reads from mermaid's dist and fails on when they changed. The spectral layout is
// the spectralLayout function of the cytoscape-fcose bundle mermaid imports, taken out of the bundle as it is, and runs
// on the options fcose's Layout builds from mermaid's: fcose's defaults under mermaid's options, with cy and eles as
// cytoscape's cy.layout adds them. Math.random is mermaid's withSeededRandom of the case's seed. fcose runs the spectral
// layout only when randomize is true, which mermaid's config leaves false, so the script runs it on every case. The
// alignment and relative placement constraints are left out, because the spectral layout does not read them.
//
// The layouts are fcose's own run through cytoscape's cy.layout, with the options, the constraints and the second run
// on layoutstop of layoutArchitecture. getAlignments, getRelativeConstraints, getSegmentWeights and withSeededRandom
// are taken out of mermaid's renderer chunk as they are. Each run writes the centre of cytoscape's bounding box of the
// elements before it, which fcose moves the result back to. Headless cytoscape leaves labels out of that box, which
// the browser's renderer measures, so the centre is the headless one and the positions differ from the browser's by a
// translation.
import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'
import { fileURLToPath } from 'node:url'
import cytoscape from 'cytoscape'
import DOMPurify from 'dompurify'
import mermaid from 'mermaid'
import { checkPinned } from './pinned.mjs'

// DOMPurify needs a DOM, which Node lacks. mermaid sanitizes the titles and accessibility texts with it, and none of
// them reaches fcose's graph, so they pass through unchanged.
if (typeof DOMPurify.addHook !== 'function') {
	DOMPurify.addHook = () => {}
	DOMPurify.sanitize = text => text
}

const [, , corpusDir, spectralFile, layoutsFile] = process.argv
if (!corpusDir || !spectralFile || !layoutsFile) {
	console.error('usage: node fcose-fixture.mjs <corpus-dir> <spectral-file> <layouts-file>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const problems = checkPinned(root)
const lock = JSON.parse(fs.readFileSync(path.join(root, 'package-lock.json'), 'utf8'))
const installed = name => JSON.parse(fs.readFileSync(path.join(root, 'node_modules', name, 'package.json'), 'utf8')).version
for (const name of ['cytoscape', 'cytoscape-fcose', 'cytoscape-fcose/node_modules/cose-base', 'cytoscape-fcose/node_modules/layout-base']) {
	const pinned = lock.packages[`node_modules/${name}`]?.version
	if (installed(name) !== pinned) problems.push(`node_modules has ${name} ${installed(name)}, package-lock.json pins ${pinned}`)
}
if (problems.length) {
	for (const p of problems) console.error(p)
	console.error('run npm ci in tools/oracle with the Node mise.toml pins')
	process.exit(1)
}

// The calls of mermaid's architecture renderer this script reproduces.
const chunks = path.join(root, 'node_modules', 'mermaid', 'dist', 'chunks', 'mermaid.core')
const rendererFiles = fs.readdirSync(chunks).filter(f => f.endsWith('.mjs') && fs.readFileSync(path.join(chunks, f), 'utf8').includes('// src/diagrams/architecture/architectureRenderer.ts'))
if (rendererFiles.length !== 1) throw new Error(`${rendererFiles.length} mermaid.core chunks hold the architecture renderer; the bundle changed`)
const renderer = fs.readFileSync(path.join(chunks, rendererFiles[0]), 'utf8')
const expected = [
	// withSeededRandom
	'if (seed === 0) {\n    return fn();\n  }\n  const original = Math.random;\n  let state = seed >>> 0;\n  Math.random = function() {\n    state = state + 1831565813 >>> 0;\n    let t = state;\n    t = Math.imul(t ^ t >>> 15, t | 1);\n    t ^= t + Math.imul(t ^ t >>> 7, t | 61);\n    return ((t ^ t >>> 14) >>> 0) / 4294967296;\n  };',
	// addServices, addJunctions, addGroups and addEdges
	'data: {\n        type: "service",\n        id: service.id,\n        icon: service.icon,\n        label: service.title,\n        parent: service.in,\n        width: db.getConfigField("iconSize"),\n        height: db.getConfigField("iconSize")\n      },\n      classes: "node-service"',
	'data: {\n        type: "junction",\n        id: junction.id,\n        parent: junction.in,\n        width: db.getConfigField("iconSize"),\n        height: db.getConfigField("iconSize")\n      },\n      classes: "node-junction"',
	'data: {\n        type: "group",\n        id: group.id,\n        icon: group.icon,\n        label: group.title,\n        parent: group.in\n      },\n      classes: "node-group"',
	'const edgeType = isArchitectureDirectionXY(parsedEdge.lhsDir, parsedEdge.rhsDir) ? "segments" : "straight";',
	'id: `${lhsId}-${rhsId}`,',
	'cy.add({\n      group: "edges",\n      data: edge,\n      classes: edgeType\n    });',
	// layoutArchitecture
	'addGroups(groups, cy);\n    addServices(services, cy, db);\n    addJunctions(junctions, cy, db);\n    addEdges(edges, cy);',
	'selector: ".node-service",\n          style: {\n            label: "data(label)",\n            width: "data(width)",\n            height: "data(height)"\n          }',
	'selector: ".node-junction",\n          style: {\n            width: "data(width)",\n            height: "data(height)"\n          }',
	'selector: ".node-group",\n          style: {\n            // @ts-ignore Incorrect library types\n            padding: `${db.getConfigField("padding")}px`\n          }',
	'const layout = cy.layout({\n      name: "fcose",\n      quality: "proof",\n      randomize: db.getConfigField("randomize"),\n      nodeSeparation: db.getConfigField("nodeSeparation"),\n      numIter: db.getConfigField("numIter"),\n      styleEnabled: false,\n      animate: false,\n      nodeDimensionsIncludeLabels: false,',
	'const seed = db.getConfigField("seed");',
	'withSeededRandom(seed, () => layout.run());',
	// the constraints, the edge functions and the second run on layoutstop
	'const layoutHints = db.getLayoutHints();\n    const alignmentConstraint = getAlignments(db, spatialMaps, groupAlignments, layoutHints);\n    const relativePlacementConstraint = getRelativeConstraints(spatialMaps, db, layoutHints);\n    const iconSize = db.getConfigField("iconSize");\n    const sameGroupIdealLength = db.getConfigField("idealEdgeLengthMultiplier") * iconSize;\n    const crossGroupIdealLength = 0.5 * iconSize;\n    const sameGroupElasticity = db.getConfigField("edgeElasticity");',
	'idealEdgeLength(edge) {\n        const [nodeA, nodeB] = edge.connectedNodes();\n        const { parent: parentA } = nodeData(nodeA);\n        const { parent: parentB } = nodeData(nodeB);\n        return parentA === parentB ? sameGroupIdealLength : crossGroupIdealLength;\n      },\n      edgeElasticity(edge) {\n        const [nodeA, nodeB] = edge.connectedNodes();\n        const { parent: parentA } = nodeData(nodeA);\n        const { parent: parentB } = nodeData(nodeB);\n        return parentA === parentB ? sameGroupElasticity : 1e-3;\n      },\n      alignmentConstraint,\n      relativePlacementConstraint\n    });\n    layout.one("layoutstop", () => {\n      function getSegmentWeights(',
	'cy.startBatch();\n      for (const edge of Object.values(cy.edges())) {\n        if (edge.data?.()) {\n          const { x: sX, y: sY } = edge.source().position();\n          const { x: tX, y: tY } = edge.target().position();\n          if (sX !== tX && sY !== tY) {\n            const sEP = edge.sourceEndpoint();\n            const tEP = edge.targetEndpoint();\n            const { sourceDir } = edgeData(edge);\n            const [pointX, pointY] = isArchitectureDirectionY(sourceDir) ? [sEP.x, tEP.y] : [tEP.x, sEP.y];\n            const { weights, distances } = getSegmentWeights(sEP, tEP, pointX, pointY);\n            edge.style("segment-distances", distances);\n            edge.style("segment-weights", weights);\n          }\n        }\n      }\n      cy.endBatch();\n      withSeededRandom(seed, () => layout.run());\n    });\n    try {\n      withSeededRandom(seed, () => layout.run());',
	'const ds = db.getDataStructures();',
]
for (const line of expected) if (!renderer.includes(line)) throw new Error(`the architecture renderer no longer holds: ${line}`)

// The cytoscape-fcose bundle as mermaid imports it, with its spectralLayout handed out as the bundle defines it.
const bundleFile = path.join(root, 'node_modules', 'cytoscape-fcose', 'cytoscape-fcose.js')
const bundle = fs.readFileSync(bundleFile, 'utf8')
const exportLine = 'module.exports = { spectralLayout: spectralLayout };'
if (bundle.split(exportLine).length !== 2) throw new Error('the cytoscape-fcose bundle no longer exports spectralLayout once')
let spectralLayout
const bundleModule = { exports: {} }
new Function('module', 'exports', 'require', '__oracleSpectral', bundle.replace(exportLine, `${exportLine} __oracleSpectral(spectralLayout);`))(
	bundleModule, bundleModule.exports, createRequire(bundleFile), fn => { spectralLayout = fn })
let FcoseLayout
bundleModule.exports((type, name, impl) => { if (type === 'layout' && name === 'fcose') FcoseLayout = impl })
if (!spectralLayout || !FcoseLayout) throw new Error('the cytoscape-fcose bundle did not hand out spectralLayout and its Layout')

const seeded = seed => {
	let state = seed >>> 0
	return () => {
		state = state + 1831565813 >>> 0
		let t = state
		t = Math.imul(t ^ t >>> 15, t | 1)
		t ^= t + Math.imul(t ^ t >>> 7, t | 61)
		return ((t ^ t >>> 14) >>> 0) / 4294967296
	}
}

// mulberry32, so the generated sources are the same on every run.
const random = seeded(0xfc05e)
const int = (lo, hi) => lo + Math.floor(random() * (hi - lo + 1))
const pick = items => items[Math.floor(random() * items.length)]
const directions = ['L', 'R', 'T', 'B']

// A random architecture source: groups nested in earlier groups, services and junctions in groups or at the top, and
// edges between them, with `count` connected pieces.
function generate({ groups, services, junctions, edges, seed, config = {}, hints = 0 }) {
	const lines = []
	const configLines = Object.entries({ ...config, ...(seed === undefined ? {} : { seed }) }).map(([k, v]) => `    ${k}: ${v}`)
	if (configLines.length) lines.push('---', 'config:', '  architecture:', ...configLines, '---')
	lines.push('architecture-beta')
	const groupIds = []
	for (let i = 0; i < groups; i++) {
		const parent = groupIds.length && random() < 0.4 ? ` in ${pick(groupIds)}` : ''
		groupIds.push(`g${i}`)
		lines.push(`  group g${i}(cloud)[Group ${i}]${parent}`)
	}
	const nodeIds = []
	const place = () => (groupIds.length && random() < 0.7 ? ` in ${pick(groupIds)}` : '')
	for (let i = 0; i < services; i++) {
		nodeIds.push(`s${i}`)
		lines.push(`  service s${i}(server)[Service ${i}]${place()}`)
	}
	for (let i = 0; i < junctions; i++) {
		nodeIds.push(`j${i}`)
		lines.push(`  junction j${i}${place()}`)
	}
	const seen = new Set()
	for (let k = 0, tries = 0; k < edges && tries < 10 * edges; tries++) {
		const a = pick(nodeIds)
		const b = pick(nodeIds)
		if (seen.has(`${a}-${b}`)) continue
		seen.add(`${a}-${b}`)
		lines.push(`  ${a}:${pick(directions)} ${pick(['--', '-->', '<--', '<-->'])} ${pick(directions)}:${b}`)
		k++
	}
	// align directives, each axis on nodes no other directive of that axis names
	for (const axis of hints ? ['row', 'column'] : []) {
		const free = [...nodeIds]
		for (let h = 0; h < hints && free.length >= 2; h++) {
			const members = []
			for (let m = int(2, Math.min(4, free.length)); m > 0; m--) members.push(free.splice(Math.floor(random() * free.length), 1)[0])
			lines.push(`  align ${axis} ${members.join(' ')}`)
		}
	}
	return `${lines.join('\n')}\n`
}

const generated = [
	['self-loop', 'architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:R -- L:c\n  b:T -- B:b\n'],
	['two-services', 'architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  a:R -- L:b\n'],
	['one-service', 'architecture-beta\n  service a(server)[A]\n'],
	['empty-group', 'architecture-beta\n  group g(cloud)[G]\n  service a(server)[A]\n  service b(server)[B]\n  a:R -- L:b\n'],
	['empty-group-and-service', 'architecture-beta\n  group g(cloud)[G]\n  service a(server)[A]\n'],
	['groups-without-edges', 'architecture-beta\n  group g(cloud)[G]\n  group h(cloud)[H] in g\n  service a(server)[A] in g\n  service b(server)[B] in h\n  service c(server)[C] in h\n  service d(server)[D]\n'],
	['group-of-groups', 'architecture-beta\n  group g(cloud)[G]\n  group h(cloud)[H] in g\n  group i(cloud)[I] in g\n  service a(server)[A] in h\n  service b(server)[B] in i\n  service c(server)[C]\n  a:R -- L:c\n'],
	['parallel-edges', 'architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:T -- B:a\n  b:R -- L:c\n'],
	['group-named-constructor', 'architecture-beta\n  group constructor(cloud)[C]\n  group x(cloud)[X] in constructor\n  service a(server)[A] in x\n  service b(server)[B] in x\n  service c(server)[C]\n  a:R -- L:c\n'],
	['group-named-toString-with-one-child', 'architecture-beta\n  group toString(cloud)[T]\n  service a(server)[A] in toString\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:R -- L:c\n'],
	['service-named-dummy1', 'architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service dummy1(server)[D]\n  a:R -- L:b\n'],
	['seed-zero', '---\nconfig:\n  architecture:\n    seed: 0\n---\narchitecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n'],
]
for (let i = 0; i < 12; i++)
	generated.push([`small-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 3), services: int(3, 8), junctions: int(0, 2), edges: int(0, 8), seed: pick([undefined, int(1, 2 ** 31)]) })])
for (let i = 0; i < 12; i++)
	generated.push([`medium-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 6), services: int(8, 24), junctions: int(0, 4), edges: int(4, 30), seed: pick([undefined, int(1, 2 ** 31)]) })])
for (let i = 0; i < 8; i++)
	generated.push([`large-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 10), services: int(26, 90), junctions: int(0, 10), edges: int(20, 120), seed: pick([undefined, int(1, 2 ** 31)]) })])
for (let i = 0; i < 4; i++)
	generated.push([`separation-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 3), services: int(5, 30), junctions: 0, edges: int(5, 30), config: { nodeSeparation: pick([10, 37.5, 120, 300]) } })])
generated.push(['negative-seed', generate({ groups: 2, services: 10, junctions: 1, edges: 9, seed: -7 })])
generated.push(['seed-above-32-bits', generate({ groups: 2, services: 10, junctions: 1, edges: 9, seed: 2 ** 32 + 5 })])

// Sources only the layouts are written for, so the spectral file stays as it was.
const layoutOnly = [
	['align-row-and-column', 'architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  service d(server)[D]\n  a:R -- L:b\n  b:B -- T:d\n  a:B -- T:c\n  align row c d\n  align column a c\n'],
	['contradicting-align', 'architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:R -- L:c\n  align row c a\n'],
	['services-named-dummy', 'architecture-beta\n  service dummy0(server)[D0]\n  service dummy1(server)[D1]\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  dummy0:R -- L:a\n  a:R -- L:b\n  dummy1:B -- T:b\n  b:B -- T:c\n  align column dummy0 c\n'],
	['groups-across-alignment', 'architecture-beta\n  group g(cloud)[G]\n  group h(cloud)[H]\n  service a(server)[A] in g\n  service b(server)[B] in h\n  service c(server)[C] in g\n  service d(server)[D] in h\n  a:R -- L:b\n  c:R -- L:d\n  a:B -- T:c\n'],
	['few-iterations', '---\nconfig:\n  architecture:\n    numIter: 30\n---\narchitecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:B -- T:c\n'],
	['randomize-flat', '---\nconfig:\n  architecture:\n    randomize: true\n---\narchitecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  service d(server)[D]\n  a:R -- L:b\n  b:R -- L:c\n  c:B -- T:d\n'],
]
for (let i = 0; i < 8; i++)
	layoutOnly.push([`hinted-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 4), services: int(4, 16), junctions: int(0, 2), edges: int(2, 16), hints: int(1, 3), seed: pick([undefined, int(1, 2 ** 31)]) })])
for (let i = 0; i < 6; i++)
	layoutOnly.push([`randomized-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 4), services: int(4, 20), junctions: int(0, 2), edges: int(3, 20), hints: int(0, 2), seed: pick([undefined, int(1, 2 ** 31)]), config: { randomize: true } })])
for (let i = 0; i < 4; i++)
	layoutOnly.push([`knobs-${String(i).padStart(2, '0')}`, generate({ groups: int(0, 3), services: int(4, 14), junctions: int(0, 2), edges: int(3, 14), config: { idealEdgeLengthMultiplier: pick([0.5, 3]), edgeElasticity: pick([0.05, 0.9]), padding: pick([10, 37.5]) } })])

// The cytoscape graph of layoutArchitecture, headless.
function buildCy(cytoscape, db) {
	const cy = cytoscape({
		headless: true,
		styleEnabled: true,
		style: [
			{ selector: 'edge', style: { 'curve-style': 'straight', 'source-endpoint': 'data(sourceEndpoint)', 'target-endpoint': 'data(targetEndpoint)' } },
			{ selector: 'edge[label]', style: { label: 'data(label)' } },
			{ selector: 'edge.segments', style: { 'curve-style': 'segments', 'segment-weights': '0', 'segment-distances': [0.5], 'edge-distances': 'endpoints', 'source-endpoint': 'data(sourceEndpoint)', 'target-endpoint': 'data(targetEndpoint)' } },
			{ selector: 'node', style: { 'compound-sizing-wrt-labels': 'include' } },
			{ selector: 'node[label]', style: { 'text-valign': 'bottom', 'text-halign': 'center', 'font-size': `${db.getConfigField('fontSize')}px` } },
			{ selector: '.node-service', style: { label: 'data(label)', width: 'data(width)', height: 'data(height)' } },
			{ selector: '.node-junction', style: { width: 'data(width)', height: 'data(height)' } },
			{ selector: '.node-group', style: { padding: `${db.getConfigField('padding')}px` } },
		],
	})
	for (const group of db.getGroups())
		cy.add({ group: 'nodes', data: { type: 'group', id: group.id, icon: group.icon, label: group.title, parent: group.in }, classes: 'node-group' })
	for (const service of db.getServices())
		cy.add({ group: 'nodes', data: { type: 'service', id: service.id, icon: service.icon, label: service.title, parent: service.in, width: db.getConfigField('iconSize'), height: db.getConfigField('iconSize') }, classes: 'node-service' })
	for (const junction of db.getJunctions())
		cy.add({ group: 'nodes', data: { type: 'junction', id: junction.id, parent: junction.in, width: db.getConfigField('iconSize'), height: db.getConfigField('iconSize') }, classes: 'node-junction' })
	for (const e of db.getEdges()) {
		const xy = (e.lhsDir === 'L' || e.lhsDir === 'R') !== (e.rhsDir === 'L' || e.rhsDir === 'R')
		const endpoint = dir => (dir === 'L' ? '0 50%' : dir === 'R' ? '100% 50%' : dir === 'T' ? '50% 0' : '50% 100%')
		cy.add({
			group: 'edges',
			data: { id: `${e.lhsId}-${e.rhsId}`, label: e.title, source: e.lhsId, sourceDir: e.lhsDir, sourceArrow: e.lhsInto, sourceGroup: e.lhsGroup, sourceEndpoint: endpoint(e.lhsDir), target: e.rhsId, targetDir: e.rhsDir, targetArrow: e.rhsInto, targetGroup: e.rhsGroup, targetEndpoint: endpoint(e.rhsDir) },
			classes: xy ? 'segments' : 'straight',
		})
	}
	return cy
}

// The accepted cases are those the oracle wrote boxes for.
const corpus = fs.readdirSync(path.join(corpusDir, 'architecture'))
	.filter(f => f.endsWith('.mmd') && fs.existsSync(path.join(corpusDir, 'architecture', `${f.slice(0, -'.mmd'.length)}.boxes.txt`)))
	.sort()
	.map(f => [f.slice(0, -'.mmd'.length), fs.readFileSync(path.join(corpusDir, 'architecture', f), 'utf8')])

const number = n => (typeof n === 'number' ? String(n) : 'NaN')
const field = s => {
	if (/[\t\n]/.test(s)) throw new Error(`the id ${JSON.stringify(s)} holds a tab or a line break`)
	return s
}
const lines = [
	"# cytoscape-fcose's spectral layouts of mermaid's architecture graphs, with mermaid's options and seed. Refresh with: mise run fcose-fixture",
	`# mermaid ${installed('mermaid')}`,
	`# cytoscape ${installed('cytoscape')}, cytoscape-fcose ${installed('cytoscape-fcose')}, cose-base ${installed('cytoscape-fcose/node_modules/cose-base')}, layout-base ${installed('cytoscape-fcose/node_modules/layout-base')}`,
]
let written = 0
let leftOut = 0
let empty = 0
let errors = 0
for (const [name, text] of [...corpus, ...generated]) {
	if (text === null) continue
	let diagram
	try {
		await mermaid.parse(text)
		diagram = await mermaid.mermaidAPI.getDiagramFromText(text)
	} catch (e) {
		if (generated.some(g => g[0] === name)) throw new Error(`mermaid refuses the generated source ${name}: ${e.message}`)
		throw new Error(`mermaid refuses the accepted case ${name}: ${e.message}`)
	}
	if (diagram.type !== 'architecture') throw new Error(`${name} is a ${diagram.type}`)
	const db = diagram.db
	const seed = db.getConfigField('seed')
	if (seed === 0) {
		leftOut++
		continue
	}

	const cy = buildCy(cytoscape, db)

	// fcose's Layout as cy.layout makes it, so its options are fcose's defaults under mermaid's.
	const layout = new FcoseLayout(Object.assign({}, {
		name: 'fcose',
		quality: 'proof',
		randomize: db.getConfigField('randomize'),
		nodeSeparation: db.getConfigField('nodeSeparation'),
		numIter: db.getConfigField('numIter'),
		styleEnabled: false,
		animate: false,
		nodeDimensionsIncludeLabels: false,
		idealEdgeLength: () => 0,
		edgeElasticity: () => 0,
	}, { cy, eles: cy.$() }))

	// fcose's run calls the spectral layout only on a graph with nodes.
	if (cy.nodes().length === 0) {
		cy.destroy()
		empty++
		continue
	}

	const mathRandom = Math.random
	const draw = seeded(seed)
	let calls = 0
	Math.random = () => (calls++, draw())
	let result
	let error
	try {
		result = spectralLayout(layout.options)
	} catch (e) {
		if (!(e instanceof TypeError)) throw e
		error = e.message
	} finally {
		Math.random = mathRandom
	}

	lines.push(`graph\t${field(name)}\t${number(seed)}\t${number(db.getConfigField('nodeSeparation'))}`)
	for (const node of cy.nodes()) {
		const p = node.position()
		lines.push(`node\t${field(node.id())}\t${field(node.parent().length ? node.parent().id() : '')}\t${number(node.outerWidth())}\t${number(p.x)}\t${number(p.y)}`)
	}
	for (const edge of cy.edges()) lines.push(`edge\t${field(edge.source().id())}\t${field(edge.target().id())}`)
	if (error !== undefined) {
		lines.push(`error\t${error}`)
		errors++
	} else {
		lines.push(`result\t${calls}`)
		for (const [id, index] of result.nodeIndexes) lines.push(`at\t${field(id)}\t${number(result.xCoords[index])}\t${number(result.yCoords[index])}`)
	}
	cy.destroy()
	written++
}

fs.mkdirSync(path.dirname(spectralFile), { recursive: true })
fs.writeFileSync(spectralFile, `${lines.join('\n')}\n`)
console.log(`${written} graphs written to ${spectralFile}, ${errors} of them with the error fcose throws, ${leftOut} with seed 0 and ${empty} without nodes left out`)

// mermaid's functions the layout calls, from the renderer chunk as they are.
const mermaidFunctions = (() => {
	const take = (start, end) => {
		const i = renderer.indexOf(start)
		const j = i < 0 ? -1 : renderer.indexOf(end, i)
		if (j < 0) throw new Error(`the architecture renderer no longer holds ${start}`)
		return renderer.slice(i, j + end.length)
	}
	const code = [
		take('var ArchitectureDirectionName = {', '};'),
		take('var isArchitectureDirectionX = ', '}, "isArchitectureDirectionX");'),
		take('var isArchitectureDirectionY = ', '}, "isArchitectureDirectionY");'),
		take('var getOppositeArchitectureDirection = ', '}, "getOppositeArchitectureDirection");'),
		take('var architectureGroupAlignmentKey = ', '}, "architectureGroupAlignmentKey");'),
		take('var edgeData = ', '}, "edgeData");'),
		take('var nodeData = ', '}, "nodeData");'),
		take('function withSeededRandom(', '__name(withSeededRandom, "withSeededRandom");'),
		take('function getAlignments(', '__name(getAlignments, "getAlignments");'),
		take('function getRelativeConstraints(', '__name(getRelativeConstraints, "getRelativeConstraints");'),
		take('function getSegmentWeights(', '__name(getSegmentWeights, "getSegmentWeights");'),
	].join('\n')
	return new Function('__name', `${code}\nreturn { isArchitectureDirectionY, edgeData, nodeData, withSeededRandom, getAlignments, getRelativeConstraints, getSegmentWeights }`)(fn => fn)
})()
const { isArchitectureDirectionY, edgeData, nodeData, withSeededRandom, getAlignments, getRelativeConstraints, getSegmentWeights } = mermaidFunctions

// cytoscape with the bundle's fcose registered, as mermaid's cytoscape.use(fcose) registers it.
bundleModule.exports(cytoscape)

const layoutLines = [
	"# cytoscape-fcose's layouts of mermaid's architecture graphs, run as mermaid's renderer runs them. Refresh with: mise run fcose-fixture",
	`# mermaid ${installed('mermaid')}`,
	`# cytoscape ${installed('cytoscape')}, cytoscape-fcose ${installed('cytoscape-fcose')}, cose-base ${installed('cytoscape-fcose/node_modules/cose-base')}, layout-base ${installed('cytoscape-fcose/node_modules/layout-base')}`,
]
let laidOut = 0
let layoutErrors = 0
for (const [name, text] of [...corpus, ...generated, ...layoutOnly]) {
	let diagram
	try {
		await mermaid.parse(text)
		diagram = await mermaid.mermaidAPI.getDiagramFromText(text)
	} catch (e) {
		throw new Error(`mermaid refuses ${name}: ${e.message}`)
	}
	const db = diagram.db
	const seed = db.getConfigField('seed')
	if (seed === 0) continue
	const { spatialMaps, groupAlignments } = db.getDataStructures()
	const cy = buildCy(cytoscape, db)
	if (cy.nodes().length === 0) {
		cy.destroy()
		continue
	}

	// layoutArchitecture's options
	const layoutHints = db.getLayoutHints()
	const alignmentConstraint = getAlignments(db, spatialMaps, groupAlignments, layoutHints)
	const relativePlacementConstraint = getRelativeConstraints(spatialMaps, db, layoutHints)
	const iconSize = db.getConfigField('iconSize')
	const sameGroupIdealLength = db.getConfigField('idealEdgeLengthMultiplier') * iconSize
	const crossGroupIdealLength = 0.5 * iconSize
	const sameGroupElasticity = db.getConfigField('edgeElasticity')
	const constraints = JSON.parse(JSON.stringify({ alignmentConstraint, relativePlacementConstraint }))
	const layout = cy.layout({
		name: 'fcose',
		quality: 'proof',
		randomize: db.getConfigField('randomize'),
		nodeSeparation: db.getConfigField('nodeSeparation'),
		numIter: db.getConfigField('numIter'),
		styleEnabled: false,
		animate: false,
		nodeDimensionsIncludeLabels: false,
		idealEdgeLength(edge) {
			const [nodeA, nodeB] = edge.connectedNodes()
			const { parent: parentA } = nodeData(nodeA)
			const { parent: parentB } = nodeData(nodeB)
			return parentA === parentB ? sameGroupIdealLength : crossGroupIdealLength
		},
		edgeElasticity(edge) {
			const [nodeA, nodeB] = edge.connectedNodes()
			const { parent: parentA } = nodeData(nodeA)
			const { parent: parentB } = nodeData(nodeB)
			return parentA === parentB ? sameGroupElasticity : 1e-3
		},
		alignmentConstraint,
		relativePlacementConstraint,
	})

	const runs = []
	let current
	const positions = () => cy.nodes().map(node => ({ id: node.id(), parent: node.isParent(), x: node.position().x, y: node.position().y }))
	layout.on('layoutstop', () => {
		current.after = positions()
	})
	const run = () => {
		const box = cy.$().boundingBox()
		const record = { x: box.x1 + box.w / 2, y: box.y1 + box.h / 2, start: positions(), calls: 0 }
		runs.push(record)
		const inner = Math.random
		Math.random = () => (record.calls++, inner())
		const outer = current
		current = record
		try {
			layout.run()
		} finally {
			Math.random = inner
			current = outer
		}
	}
	layout.one('layoutstop', () => {
		cy.startBatch()
		for (const edge of Object.values(cy.edges())) {
			if (edge.data?.()) {
				const { x: sX, y: sY } = edge.source().position()
				const { x: tX, y: tY } = edge.target().position()
				if (sX !== tX && sY !== tY) {
					const sEP = edge.sourceEndpoint()
					const tEP = edge.targetEndpoint()
					const { sourceDir } = edgeData(edge)
					const [pointX, pointY] = isArchitectureDirectionY(sourceDir) ? [sEP.x, tEP.y] : [tEP.x, sEP.y]
					const { weights, distances } = getSegmentWeights(sEP, tEP, pointX, pointY)
					edge.style('segment-distances', distances)
					edge.style('segment-weights', weights)
				}
			}
		}
		cy.endBatch()
		withSeededRandom(seed, run)
	})
	let error
	try {
		withSeededRandom(seed, run)
	} catch (e) {
		if (!(e instanceof RangeError || e instanceof TypeError)) throw e
		error = e.message
	}

	layoutLines.push(`graph\t${field(name)}\t${number(seed)}\t${db.getConfigField('randomize')}\t${number(db.getConfigField('nodeSeparation'))}\t${number(db.getConfigField('numIter'))}\t${number(iconSize)}\t${number(db.getConfigField('idealEdgeLengthMultiplier'))}\t${number(sameGroupElasticity)}`)
	for (const node of cy.nodes()) {
		const size = node.layoutDimensions({ nodeDimensionsIncludeLabels: false })
		layoutLines.push(`node\t${field(node.id())}\t${field(node.parent().length ? node.parent().id() : '')}\t${number(size.w)}\t${number(size.h)}\t${number(parseInt(node.css('padding')))}`)
	}
	for (const edge of cy.edges()) {
		const loop = edge.source().same(edge.target())
		const ideal = loop ? NaN : layout.options.idealEdgeLength(edge)
		const elasticity = loop ? NaN : layout.options.edgeElasticity(edge)
		layoutLines.push(`edge\t${field(edge.source().id())}\t${field(edge.target().id())}\t${number(ideal)}\t${number(elasticity)}`)
	}
	for (const ids of constraints.alignmentConstraint.vertical) layoutLines.push(`vertical\t${ids.map(field).join('\t')}`)
	for (const ids of constraints.alignmentConstraint.horizontal) layoutLines.push(`horizontal\t${ids.map(field).join('\t')}`)
	for (const c of constraints.relativePlacementConstraint) {
		if (c.left) layoutLines.push(`relative\tleft\t${field(c.left)}\t${field(c.right)}\t${number(c.gap)}`)
		else layoutLines.push(`relative\ttop\t${field(c.top)}\t${field(c.bottom)}\t${number(c.gap)}`)
	}
	for (const record of runs) {
		layoutLines.push(`run\t${number(record.x)}\t${number(record.y)}`)
		for (const p of record.start) layoutLines.push(`start\t${field(p.id)}\t${number(p.x)}\t${number(p.y)}`)
		if (record.after === undefined) {
			if (error === undefined || record !== runs[runs.length - 1]) throw new Error(`a run of ${name} ended without layoutstop`)
			layoutLines.push(`error\t${error}`)
			layoutErrors++
			continue
		}
		layoutLines.push(`result\t${record.calls}`)
		for (const p of record.after) if (!p.parent) layoutLines.push(`at\t${field(p.id)}\t${number(p.x)}\t${number(p.y)}`)
	}
	cy.destroy()
	laidOut++
}

fs.mkdirSync(path.dirname(layoutsFile), { recursive: true })
fs.writeFileSync(layoutsFile, `${layoutLines.join('\n')}\n`)
console.log(`${laidOut} graphs laid out to ${layoutsFile}, ${layoutErrors} of them with the error fcose throws`)
