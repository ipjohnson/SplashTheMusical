// Hand-made facts for the tests: a flow down with a root over three leaves, as small as a drawing with every part gets.
import { finish } from '../lib/facts.mjs'

const box = (cx, cy, w = 80, h = 40) => ({ x: cx - w / 2, y: cy - h / 2, w, h })
const text = (t, b) => ({ text: t, box: { x: b.x + 10, y: b.y + 12, w: b.w - 20, h: b.h - 24 }, size: 14 })

// nodes: [id, cx, cy]. edges: [from, to, pts?, label?]. A missing pts is a straight line between the facing sides.
export function hand({ nodes, edges, groups = [], direction = 'TB', declared, canvas } = {}) {
	const at = Object.fromEntries(nodes.map(([id, cx, cy, w, h]) => [id, box(cx, cy, w, h)]))
	const raw = {
		svgId: '', canvas: canvas ?? { x: 0, y: 0, w: 600, h: 500 },
		nodes: nodes.map(([id]) => ({ id, dom: '', box: at[id], outline: null, texts: [text(id, at[id])] })),
		groups: groups.map(([id, b]) => ({ id, dom: '', box: b, texts: [{ text: id, box: { x: b.x + 10, y: b.y + 4, w: 40, h: 14 }, size: 14 }] })),
		edges: [], labels: [], texts: [],
	}
	edges.forEach(([from, to, pts, label], i) => {
		const a = at[from], b = at[to]
		const line = pts ?? (direction === 'TB' ? [[a.x + a.w / 2, a.y + a.h], [b.x + b.w / 2, b.y]] : [[a.x + a.w, a.y + a.h / 2], [b.x, b.y + b.h / 2]])
		raw.edges.push({ id: `e${i}`, pts: line, heads: [], markerStart: false, markerEnd: true, invisible: false })
		if (label) {
			const lb = Array.isArray(label) ? { x: label[0] - 20, y: label[1] - 8, w: 40, h: 16 } : { x: (line[0][0] + line.at(-1)[0]) / 2 - 20, y: (line[0][1] + line.at(-1)[1]) / 2 - 8, w: 40, h: 16 }
			raw.labels.push({ id: `e${i}`, box: lb, texts: [{ text: 'label', box: { x: lb.x + 5, y: lb.y, w: 30, h: 16 }, size: 12 }] })
		}
	})
	raw.texts = [...raw.nodes.flatMap(n => n.texts), ...raw.groups.flatMap(g => g.texts), ...raw.labels.flatMap(l => l.texts)]
	return finish(raw, { caseId: 'hand/made', type: 'flowchart', entrant: 'hand', entrantVersion: '0', declared: declared ?? { direction, nodes: nodes.map(n => n[0]), groups: [], parents: {}, edges: edges.map(([from, to]) => ({ from, to })) } })
}

// A right-angled line from one point down to `level`, across and down to the other, with corners of radius r drawn
// as an engine's path is read: a few points on each quarter circle.
export function bent(x1, y1, x2, y2, level, r = 6) {
	const way = Math.sign(x2 - x1)
	const arc = (cx, cy, from, to) => [0, 1, 2, 3, 4].map(i => {
		const a = (from + (to - from) * i / 4) * Math.PI / 180
		return [cx + r * Math.cos(a), cy + r * Math.sin(a)]
	})
	const first = way > 0 ? arc(x1 + r, level - r, 180, 90) : arc(x1 - r, level - r, 0, 90)
	const second = way > 0 ? arc(x2 - r, level + r, 270, 360) : arc(x2 + r, level + r, 270, 180)
	return [[x1, y1], ...first, ...second, [x2, y2]]
}

// A root centred over three leaves 150 apart, with a label on the middle of the edge to the middle leaf.
export const tree = (change = {}) => hand({
	nodes: [['root', 300, 60], ['a', 150, 260], ['b', 300, 260], ['c', 450, 260]],
	edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, true], ['root', 'c', [[320, 80], [450, 240]]]],
	...change,
})
