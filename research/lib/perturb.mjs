// What the perturbations share. A perturbation takes facts and a size and returns changed facts, or null when the
// drawing has no place for it. It changes facts, never an SVG, so both sides of a controlled pair are drawn by plain.mjs.
import { hashOf } from './facts.mjs'
import { centre, length } from './geometry.mjs'

export const Sizes = ['small', 'medium', 'large']

export function clone(f) {
	return structuredClone(f)
}

const shiftBox = (b, dx, dy) => {
	b.x += dx
	b.y += dy
}

// How much of a move of one end each point of a line takes, from 1 at the moved end. A right-angled route keeps its
// shape: the run that enters the node along the flow moves whole, with its rounded corner, and the run across the flow
// before it grows or shrinks. Any other line leans: the share falls evenly to none at the far end.
function shares(pts, which, by, axis) {
	const n = pts.length
	const at = i => which === 1 ? pts[i] : pts[n - 1 - i]
	const lean = () => {
		const total = length(pts) || 1
		let run = 0
		const w = pts.map((p, i) => {
			if (i > 0) run += Math.hypot(p[0] - pts[i - 1][0], p[1] - pts[i - 1][1])
			return run / total
		})
		return which === 1 ? w : w.map(x => 1 - x)
	}
	if (Math.abs(by[axis]) > 1e-9 || n < 3) return lean()
	const cross = 1 - axis
	// A run may be off its axis by 1 px or by one part in 16: engines smooth their corners into the runs.
	const along = (a, b) => Math.abs(a[cross] - b[cross]) <= Math.max(1, 0.06 * Math.abs(a[axis] - b[axis]))
	const across = (a, b) => Math.abs(a[cross] - b[cross]) >= 8 && Math.abs(a[axis] - b[axis]) <= Math.max(1, 0.06 * Math.abs(a[cross] - b[cross]))
	let k = n - 1
	while (k > 0 && along(at(k - 1), at(k))) k--
	if (k === 0 || k === n - 1) return lean()
	// Past the corner, at most 30 px of it, the run across the flow.
	const pastCorner = from => {
		let j = from, corner = 0
		while (j > 0 && !across(at(j - 1), at(j)) && corner <= 30) {
			corner += Math.hypot(at(j)[0] - at(j - 1)[0], at(j)[1] - at(j - 1)[1])
			j--
		}
		return j > 0 && across(at(j - 1), at(j)) ? j : 0
	}
	const j = pastCorner(k)
	if (j === 0) return lean()
	const before = at(j)[cross] - at(j - 1)[cross], after = before + by[cross]
	const w = pts.map((_, i) => (which === 1 ? i : n - 1 - i) >= j ? 1 : 0)
	if (Math.sign(after) === Math.sign(before) && Math.abs(after) >= 8) return w
	// The run across the flow turns round, so both of its corners are drawn square: a rounded corner would bulge the wrong way.
	if (Math.abs(after) < 8) return lean()
	let m = j - 1, corner = 0
	while (m > 0 && !along(at(m - 1), at(m)) && corner <= 30) {
		corner += Math.hypot(at(m)[0] - at(m - 1)[0], at(m)[1] - at(m - 1)[1])
		m--
	}
	if (m === 0 && !(n > 1 && along(at(0), at(1)))) return lean()
	const level = at(j)[axis]
	const corner1 = [], corner2 = []
	corner1[axis] = level
	corner1[cross] = at(m)[cross]
	corner2[axis] = level
	corner2[cross] = at(k)[cross] + by[cross]
	const far = Array.from({ length: m + 1 }, (_, i) => at(i))
	const near = Array.from({ length: n - k }, (_, i) => [at(k + i)[0] + by[0], at(k + i)[1] + by[1]])
	const route = [...far, corner1, corner2, ...near]
	w.route = which === 1 ? route : route.reverse()
	return w
}

// Moves one end of a line, and its label by the share of the point of the line nearest to it.
export function moveEnd(f, e, which, by, axis) {
	const w = shares(e.pts, which, by, axis)
	const label = e.label !== null && e.label !== undefined ? f.labels[e.label] : null
	if (label) {
		const c = centre(label.box)
		let best = Infinity, share = 0
		for (let i = 1; i < e.pts.length; i++) {
			const a = e.pts[i - 1], b = e.pts[i]
			const l2 = (b[0] - a[0]) ** 2 + (b[1] - a[1]) ** 2
			const t = l2 > 0 ? Math.min(1, Math.max(0, ((c[0] - a[0]) * (b[0] - a[0]) + (c[1] - a[1]) * (b[1] - a[1])) / l2)) : 0
			const d = Math.hypot(c[0] - a[0] - t * (b[0] - a[0]), c[1] - a[1] - t * (b[1] - a[1]))
			if (d < best) {
				best = d
				share = w[i - 1] + t * (w[i] - w[i - 1])
			}
		}
		moveLabel(f, e.label, by[0] * share, by[1] * share)
	}
	e.pts = w.route ?? e.pts.map((p, i) => [p[0] + by[0] * w[i], p[1] + by[1] * w[i]])
}

// Moves a node with its texts, and the end of each line that ends at it. The lines keep their other ends.
export function moveNode(f, index, dx, dy) {
	const node = f.nodes[index]
	shiftBox(node.box, dx, dy)
	node.outline = node.outline.map(p => [p[0] + dx, p[1] + dy])
	for (const t of node.texts) shiftBox(t.box, dx, dy)
	const axis = f.direction === 'LR' || f.direction === 'RL' ? 0 : 1
	for (const e of f.edges) {
		if (e.from === index && e.to === index) {
			e.pts = e.pts.map(p => [p[0] + dx, p[1] + dy])
			if (e.label !== null) moveLabel(f, e.label, dx, dy)
		} else if (e.from === index) moveEnd(f, e, 0, [dx, dy], axis)
		else if (e.to === index) moveEnd(f, e, 1, [dx, dy], axis)
	}
}

export function moveLabel(f, index, dx, dy) {
	const l = f.labels[index]
	shiftBox(l.box, dx, dy)
	for (const t of l.texts) shiftBox(t.box, dx, dy)
}

// The texts list again from the nodes, groups and labels, and the hash, after a change.
export function seal(f, flaw) {
	const moved = []
	f.nodes.forEach((n, i) => n.texts.forEach(t => moved.push({ ...t, owner: 'node', index: i })))
	f.groups.forEach((g, i) => g.title && moved.push({ ...g.title, owner: 'group', index: i }))
	f.labels.forEach((l, i) => l.texts.forEach(t => moved.push({ ...t, owner: 'label', index: i })))
	f.texts = [...moved, ...f.texts.filter(t => t.owner === 'other')]
	f.flaws = [...(f.flaws ?? []), flaw]
	f.hash = hashOf(f)
	return f
}
