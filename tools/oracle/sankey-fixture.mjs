// Writes d3-sankey's layout of every case SankeyLayoutTests checks, with the case's input, from the d3-sankey that the
// pinned mermaid depends on.
//
//   node sankey-fixture.mjs <layouts.txt>
//
// A case is a "case" line with its name, a "nodes" line with the node count, a "settings" line with the node width, the
// node padding, the alignment and the extent's x0, y0, x1 and y1 when the case sets them, and an "input" line per link
// with its source index, target index and value. Then a "node" line per node with its index, layer, value, x0, y0, x1
// and y1, and a "link" line per link with its index, width, y0 and y1, or an "error" line with the message d3-sankey
// throws. Numbers are written as JavaScript's String writes them.
import fs from 'node:fs'
import { createRequire } from 'node:module'
import { sankey, sankeyCenter, sankeyJustify, sankeyLeft, sankeyRight } from 'd3-sankey'

const [, , outFile] = process.argv
if (!outFile) {
	console.error('usage: node sankey-fixture.mjs <layouts.txt>')
	process.exit(2)
}

const require = createRequire(import.meta.url)
const version = require('d3-sankey/package.json').version
const aligns = { justify: sankeyJustify, left: sankeyLeft, right: sankeyRight, center: sankeyCenter }
const lines = [`# d3-sankey ${version} layouts. Refresh with: mise run sankey-fixture`]

function run(name, nodeCount, links, settings) {
	lines.push(`case ${name}`, `nodes ${nodeCount}`)
	const graph = {
		nodes: Array.from({ length: nodeCount }, (_, i) => ({ id: i })),
		links: links.map(([source, target, value]) => ({ source, target, value })),
	}
	let generator = sankey().nodeId(d => d.id)
	if (settings) {
		const { nodeWidth, nodePadding, align, x0, y0, x1, y1 } = settings
		lines.push(`settings ${nodeWidth} ${nodePadding} ${align} ${x0} ${y0} ${x1} ${y1}`)
		generator = generator.nodeWidth(nodeWidth).nodePadding(nodePadding).nodeAlign(aligns[align]).extent([[x0, y0], [x1, y1]])
	}
	for (const [source, target, value] of links) lines.push(`input ${source} ${target} ${value}`)
	try {
		generator(graph)
	} catch (e) {
		lines.push(`error ${e.message}`)
		return
	}
	for (const n of graph.nodes) lines.push(`node ${n.index} ${n.layer} ${n.value} ${n.x0} ${n.y0} ${n.x1} ${n.y1}`)
	for (const l of graph.links) lines.push(`link ${l.index} ${l.width} ${l.y0} ${l.y1}`)
}

const wide = { nodeWidth: 10, nodePadding: 12, x0: 5, y0: 3, x1: 605, y1: 403 }
const chain = [[0, 1, 10], [1, 2, 10], [2, 3, 10], [3, 4, 10], [5, 2, 4], [2, 6, 4]]
for (const align of ['justify', 'left', 'right', 'center']) run(`chain-${align}`, 7, chain, { ...wide, align })
run('defaults', 4, [[0, 2, 3], [1, 2, 1], [2, 3, 2]])
run('parallel-and-zero', 4, [[0, 1, 5], [0, 1, 2], [0, 2, 0], [1, 3, 7], [2, 3, 0.5]], { ...wide, align: 'justify' })
run('isolated-node', 3, [[0, 1, 5]], { ...wide, align: 'justify' })
const fan = []
for (let i = 0; i < 70; i++) fan.push([0, i + 1, 1 + ((i * 37) % 11)])
for (let i = 0; i < 70; i++) fan.push([i + 1, 71, 1 + ((i * 17) % 7)])
run('fan-of-70', 72, fan, { ...wide, align: 'justify' })
run('skips-columns', 5, [[0, 1, 8], [1, 2, 8], [0, 3, 6], [3, 4, 2], [2, 4, 8], [0, 4, 3]], { ...wide, align: 'center' })
run('circular', 2, [[0, 1, 1], [1, 0, 1]], { ...wide, align: 'justify' })
run('self-link', 1, [[0, 0, 1]], { ...wide, align: 'justify' })
run('empty', 0, [], { ...wide, align: 'justify' })

fs.writeFileSync(outFile, lines.join('\n') + '\n')
