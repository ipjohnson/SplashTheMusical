// The facts of one drawing: what the metrics, the faults, the perturbations and the plain renderer read.
// README.md gives the format under "Facts".
import crypto from 'node:crypto'
import fs from 'node:fs'
import path from 'node:path'
import { boxDist, boxOf, centre, dist, length, lineDist, rayToOutline, round2, simplify } from './geometry.mjs'
import { MeasuredTypes, corpusDir } from './paths.mjs'

export const Unit = 50
// How far a line's end may stop short of a node and still end at it: an arrowhead's length and a little more.
export const EndReach = 16
// The same for an end that carries a marker. A class diagram's line stops 16 to 20 px short of the class, and its
// marker of 18 px, a diamond or a triangle, fills the gap.
export const MarkerReach = 24

const nodeId = (n, svgId) => {
	if (n.id) return n.id
	let id = n.dom ?? ''
	if (svgId && id.startsWith(svgId + '-')) id = id.slice(svgId.length + 1)
	const m = /^(?:flowchart|state|classId|entity)-(.+)-\d+$/.exec(id)
	return m ? m[1] : id
}

const rectOutline = b => [[b.x, b.y], [b.x + b.w, b.y], [b.x + b.w, b.y + b.h], [b.x, b.y + b.h]]

export function declaredOf(caseId) {
	const file = path.join(corpusDir, 'cases', caseId + '.declared.json')
	return fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : null
}

// Facts from what extract.mjs read of a drawing.
export function finish(raw, { caseId, type, entrant, entrantVersion, declared = null }) {
	const nodes = raw.nodes.map(n => ({
		id: nodeId(n, raw.svgId), box: n.box,
		outline: n.outline && n.outline.length >= 3 ? simplify(n.outline, 0.4) : rectOutline(n.box),
		texts: n.texts,
	}))
	const groups = raw.groups.map(g => ({ id: nodeId(g, raw.svgId), box: g.box, title: g.texts[0] ?? null }))
	const edges = []
	for (const e of raw.edges) {
		if (e.pts.length < 2) continue
		let pts = simplify(e.pts, 0.5)
		const ends = [null, null]
		for (const which of [0, 1]) {
			const p = which ? pts[pts.length - 1] : pts[0]
			const q = which ? pts[pts.length - 2] : pts[1]
			const d = dist(p, q)
			const dir = d < 1e-6 ? null : [(p[0] - q[0]) / d, (p[1] - q[1]) / d]
			const marked = (which ? e.markerEnd : e.markerStart) || e.heads.length > 0
			let best = marked ? MarkerReach : EndReach, at = null, reach = null
			nodes.forEach((n, i) => {
				const gap = boxDist(p, n.box)
				if (gap > best) return
				best = gap
				at = i
				reach = dir ? rayToOutline(p, dir, n.outline) : null
			})
			ends[which] = at
			if (at === null) continue
			// An engine that stops its line an arrowhead short of the border has the line carried on to the border: along
			// the line where that meets the node, and otherwise straight to the node's box.
			const limit = (best > EndReach ? MarkerReach : EndReach) + 4
			if (reach !== null && reach > 0.5 && reach <= limit) {
				const hit = [round2(p[0] + dir[0] * reach), round2(p[1] + dir[1] * reach)]
				pts = which ? [...pts, hit] : [hit, ...pts]
			} else if (best > EndReach) {
				const b = nodes[at].box
				const hit = [round2(Math.min(b.x + b.w, Math.max(b.x, p[0]))), round2(Math.min(b.y + b.h, Math.max(b.y, p[1])))]
				pts = which ? [...pts, hit] : [hit, ...pts]
			}
		}
		pts = simplify(pts, 0.5)
		const first = pts[0], last = pts[pts.length - 1]
		const nearEnd = h => dist(centre(h), last) <= dist(centre(h), first)
		edges.push({
			id: e.id, from: ends[0], to: ends[1], pts,
			arrowStart: e.markerStart || e.heads.some(h => !nearEnd(h)), arrowEnd: e.markerEnd || e.heads.some(nearEnd),
			invisible: e.invisible, label: null,
		})
	}
	const labels = raw.labels.map(l => {
		const c = centre(l.box)
		let edge = edges.findIndex(e => l.id && e.id === l.id && e.label === null)
		if (edge < 0) {
			let best = Infinity
			edges.forEach((e, i) => {
				const d = lineDist(c, e.pts).d
				if (e.label === null && !e.invisible && d < best) {
					best = d
					edge = i
				}
			})
		}
		const index = edge >= 0 ? edge : null
		return { edge: index, box: l.box, texts: l.texts }
	})
	labels.forEach((l, i) => {
		if (l.edge !== null) edges[l.edge].label = i
	})
	const key = t => `${t.text}|${t.box.x}|${t.box.y}`
	const owned = new Map()
	nodes.forEach((n, i) => n.texts.forEach(t => owned.set(key(t), { owner: 'node', index: i })))
	groups.forEach((g, i) => g.title && owned.set(key(g.title), { owner: 'group', index: i }))
	labels.forEach((l, i) => l.texts.forEach(t => owned.set(key(t), { owner: 'label', index: i })))
	const texts = raw.texts.map(t => ({ ...t, ...(owned.get(key(t)) ?? { owner: 'other', index: null }) }))
	const graph = MeasuredTypes.includes(type) && nodes.length > 0
	const facts = {
		version: 1, case: caseId, type, entrant, entrantVersion, graph, unit: Unit,
		direction: direction(declared, nodes, edges), canvas: raw.canvas, nodes, groups, edges, labels, texts, declared,
	}
	facts.hash = hashOf(facts)
	return facts
}

// The flow direction: the source's, or the side most edges point to when the source gives none.
function direction(declared, nodes, edges) {
	const named = { TB: 'TB', TD: 'TB', LR: 'LR', RL: 'RL', BT: 'BT' }[declared?.direction]
	if (named) return named
	let dx = 0, dy = 0
	for (const e of edges) {
		if (e.from === null || e.to === null || e.from === e.to) continue
		const a = centre(nodes[e.from].box), b = centre(nodes[e.to].box)
		if (Math.abs(b[0] - a[0]) > Math.abs(b[1] - a[1])) dx += Math.sign(b[0] - a[0])
		else dy += Math.sign(b[1] - a[1])
	}
	return Math.abs(dx) > Math.abs(dy) ? (dx >= 0 ? 'LR' : 'RL') : (dy >= 0 ? 'TB' : 'BT')
}

// A drawing's identity: its geometry and its texts to a tenth of a unit, relative to the canvas, and nothing of who drew it.
export function hashOf(f) {
	const r = v => Math.round(v * 10) / 10
	const b = x => [r(x.x - f.canvas.x), r(x.y - f.canvas.y), r(x.w), r(x.h)]
	const shape = {
		canvas: [r(f.canvas.w), r(f.canvas.h)],
		nodes: f.nodes.map(n => [n.id, b(n.box)]),
		groups: f.groups.map(g => b(g.box)),
		edges: f.edges.map(e => e.pts.map(p => [r(p[0] - f.canvas.x), r(p[1] - f.canvas.y)])),
		labels: f.labels.map(l => b(l.box)),
		texts: f.texts.map(t => [t.text, b(t.box)]),
	}
	return crypto.createHash('sha256').update(JSON.stringify(shape)).digest('hex')
}

// What a metric needs of a graph's facts more than once: the flow axis, each edge's length and each node's children.
export function derive(f) {
	const axis = f.direction === 'LR' || f.direction === 'RL' ? 0 : 1
	const sign = f.direction === 'RL' || f.direction === 'BT' ? -1 : 1
	const centres = f.nodes.map(n => centre(n.box))
	const edges = f.edges.map((e, index) => ({ ...e, index, length: length(e.pts), self: e.from !== null && e.from === e.to })).filter(e => !e.invisible)
	const children = new Map(), parents = new Map()
	for (const e of edges) {
		if (e.from === null || e.to === null || e.self) continue
		// A child is drawn after its parent along the flow, whichever way the arrow points.
		const along = sign * (centres[e.to][axis] - centres[e.from][axis])
		if (Math.abs(along) <= 1) continue
		const [p, c] = along > 0 ? [e.from, e.to] : [e.to, e.from]
		if (!children.has(p)) children.set(p, new Set())
		if (!parents.has(c)) parents.set(c, new Set())
		children.get(p).add(c)
		parents.get(c).add(p)
	}
	return { axis, cross: 1 - axis, sign, centres, edges, children, parents, unit: f.unit }
}

export const bounds = f => boxOf([...f.nodes.flatMap(n => n.outline), ...f.edges.flatMap(e => e.pts), ...f.groups.flatMap(g => [[g.box.x, g.box.y], [g.box.x + g.box.w, g.box.y + g.box.h]]), ...f.labels.flatMap(l => [[l.box.x, l.box.y], [l.box.x + l.box.w, l.box.y + l.box.h]])])

// The box of a label's text, which is narrower than the label's own box where an engine pads it or wraps its text.
// plain.mjs draws the white behind a label over this box, so it is what hides a line.
export function inkOf(l) {
	if (!l.texts.length) return l.box
	const x = Math.min(...l.texts.map(t => t.box.x)), y = Math.min(...l.texts.map(t => t.box.y))
	return { x, y, w: Math.max(...l.texts.map(t => t.box.x + t.box.w)) - x, h: Math.max(...l.texts.map(t => t.box.y + t.box.h)) - y }
}
