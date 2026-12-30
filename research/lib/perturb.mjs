// What the perturbations share. A perturbation takes facts and a size and returns changed facts, or null when the
// drawing has no place for it. It changes facts, never an SVG, so both sides of a controlled pair are drawn by plain.mjs.
import { hashOf } from './facts.mjs'
import { centre, dist, length } from './geometry.mjs'
import { axisShare, draw, ortho, reverse, stepAt, templateOf } from './route.mjs'

export const Sizes = ['small', 'medium', 'large']

export function clone(f) {
	return structuredClone(f)
}

const shiftBox = (b, dx, dy) => {
	b.x += dx
	b.y += dy
}

// A curved or slanted line leans when one end moves: each point takes a share of the move, from all of it at the moved
// end evenly down to none at the far end.
function lean(pts, which) {
	const total = length(pts) || 1
	let run = 0
	const w = pts.map((p, i) => {
		if (i > 0) run += dist(p, pts[i - 1])
		return run / total
	})
	return which === 1 ? w : w.map(x => 1 - x)
}

// The segment of a line nearest to a point, and how far along it.
function locate(pts, c) {
	let best = Infinity, k = 0, t = 0
	for (let i = 1; i < pts.length; i++) {
		const a = pts[i - 1], b = pts[i]
		const l2 = (b[0] - a[0]) ** 2 + (b[1] - a[1]) ** 2
		const s = l2 > 0 ? Math.min(1, Math.max(0, ((c[0] - a[0]) * (b[0] - a[0]) + (c[1] - a[1]) * (b[1] - a[1])) / l2)) : 0
		const d = Math.hypot(c[0] - a[0] - s * (b[0] - a[0]), c[1] - a[1] - s * (b[1] - a[1]))
		if (d < best) {
			best = d
			k = i - 1
			t = s
		}
	}
	return { k, t }
}

// Where the lines that share a node with a line run across it: a new step is drawn level with its neighbours' steps.
function levels(f, e, o) {
	const out = []
	for (const g of f.edges) {
		if (g === e || g.invisible || ![g.from, g.to].some(k => k !== null && (k === e.from || k === e.to))) continue
		const sk = ortho(g.pts)
		if (!sk) continue
		for (let i = 1; i + 2 < sk.verts.length; i++) if (Math.abs(sk.verts[i][o] - sk.verts[i + 1][o]) < 0.01 && !sk.shapes[i].step) out.push(sk.verts[i][o])
	}
	return out
}

// Moves the last vertex of a right-angled line's skeleton. The part of the move along the last run makes the run
// longer or shorter. The part across it moves the whole run, and the run before it grows, shrinks or turns round. A
// line of one run gets a step. The answer is null when the line has no room for it.
function shiftEnd(sk, by, { template, label, steps }) {
	let { verts, shapes } = { verts: sk.verts.map(p => [...p]), shapes: [...sk.shapes] }
	const m = verts.length - 1
	const a = verts[m - 1], b = verts[m]
	const l = dist(a, b)
	const u = [(b[0] - a[0]) / l, (b[1] - a[1]) / l]
	const o = Math.abs(u[0]) > Math.abs(u[1]) ? 0 : 1
	const par = by[0] * u[0] + by[1] * u[1]
	const q = [by[0] - par * u[0], by[1] - par * u[1]]
	const len = l + par
	if (len < 6) return null
	const at = label ? locate(verts, label.c) : null
	const labelBy = [0, 0]
	const add = (v, share = 1) => {
		labelBy[0] += v[0] * share
		labelBy[1] += v[1] * share
	}
	verts[m] = [b[0] + par * u[0], b[1] + par * u[1]]
	if (at?.k === m - 1) add([par * u[0], par * u[1]], at.t)
	if (Math.hypot(q[0], q[1]) < 0.01) return { verts, shapes, labelBy }
	if (m === 1) {
		if (!template) return null
		const radius = Math.max(template.ra, template.rb)
		const margin = Math.min(radius + 1, len / 2)
		// The step stays clear of the line's label.
		let span = null
		const s = label ? (label.c[0] - a[0]) * u[0] + (label.c[1] - a[1]) * u[1] : 0
		if (label) {
			const half = (o === 0 ? label.box.w : label.box.h) / 2 + radius + 3
			span = [s - half, s + half]
		}
		const fits = d => d >= margin - 1e-6 && d <= len - margin + 1e-6 && (!span || d <= span[0] || d >= span[1])
		const options = [...steps.map(v => (v - a[o]) * u[o]), len / 2, ...(span ?? [])].filter(fits)
		if (!options.length) return null
		;({ verts, shapes } = stepAt({ verts, shapes }, options[0], q))
		if (label && s > options[0]) add(q)
		return { verts, shapes, labelBy }
	}
	verts[m] = [verts[m][0] + q[0], verts[m][1] + q[1]]
	verts[m - 1] = [a[0] + q[0], a[1] + q[1]]
	if (at?.k === m - 1) add(q)
	else if (at?.k === m - 2) add(q, at.t)
	if (dist(verts[m - 2], verts[m - 1]) < 0.5) {
		// The run before has no length left, so its two corners go and the runs on each side of it become one.
		if (m === 2) {
			verts.splice(1, 1)
			shapes.splice(1, 1)
		} else {
			const before = [verts[m - 2][0] - verts[m - 3][0], verts[m - 2][1] - verts[m - 3][1]]
			if (before[0] * u[0] + before[1] * u[1] <= 0) return null
			verts.splice(m - 2, 2)
			shapes.splice(m - 2, 2)
		}
	}
	return { verts, shapes, labelBy }
}

// Moves one end of a line, and its label with the part of the line it sits on. A right-angled line stays right-angled
// with the corners its engine drew. A line that is neither right-angled nor mostly off the axes, such as a straight
// run that ends in a curve, is not moved. The answer is false when the line cannot follow, and the caller then leaves
// the place alone.
export function moveEnd(f, e, which, by, template = templateOf(f)) {
	const label = e.label !== null && e.label !== undefined ? f.labels[e.label] : null
	const sk = ortho(e.pts)
	if (!sk) {
		if (axisShare(e.pts) >= 0.5) return false
		// A curve leans well by a little. By more than a quarter of its length it arrives at its node at an angle no engine
		// draws, or through the node's side.
		if (Math.hypot(by[0], by[1]) > 0.25 * length(e.pts)) return false
		const w = lean(e.pts, which)
		if (label) {
			const { k, t } = locate(e.pts, centre(label.box))
			const share = w[k] + t * (w[k + 1] - w[k])
			moveLabel(f, e.label, by[0] * share, by[1] * share)
		}
		e.pts = e.pts.map((p, i) => [p[0] + by[0] * w[i], p[1] + by[1] * w[i]])
		return true
	}
	const o = Math.abs(sk.verts[which ? sk.verts.length - 1 : 0][0] - sk.verts[which ? sk.verts.length - 2 : 1][0]) > 0.01 ? 0 : 1
	const moved = shiftEnd(which === 1 ? sk : reverse(sk), by, { template, label: label && { c: centre(label.box), box: label.box }, steps: levels(f, e, o) })
	const pts = moved && draw(moved.verts, moved.shapes, template)
	if (!pts) return false
	e.pts = which === 1 ? pts : pts.reverse()
	if (label) moveLabel(f, e.label, moved.labelBy[0], moved.labelBy[1])
	return true
}

// Moves a node with its texts and leaves its lines where they are.
export function placeNode(f, index, dx, dy) {
	const node = f.nodes[index]
	shiftBox(node.box, dx, dy)
	node.outline = node.outline.map(p => [p[0] + dx, p[1] + dy])
	for (const t of node.texts) shiftBox(t.box, dx, dy)
}

// Moves a node with its texts, and the end of each line that ends at it. The lines keep their other ends. The answer
// is false when one of its lines cannot follow.
export function moveNode(f, index, dx, dy) {
	const template = templateOf(f)
	placeNode(f, index, dx, dy)
	let ok = true
	for (const e of f.edges) {
		if (e.from === index && e.to === index) {
			e.pts = e.pts.map(p => [p[0] + dx, p[1] + dy])
			if (e.label !== null) moveLabel(f, e.label, dx, dy)
		} else if (e.from === index) ok = moveEnd(f, e, 0, [dx, dy], template) && ok
		else if (e.to === index) ok = moveEnd(f, e, 1, [dx, dy], template) && ok
	}
	return ok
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
