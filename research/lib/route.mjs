// Right-angled lines: runs along x or y joined by rounded corners. A perturbation that moves such a line reads its
// skeleton, moves the skeleton's vertices and draws the line again with the corners the engine drew, so the changed
// line is one the engine could have drawn.
import { dist } from './geometry.mjs'

// A segment this long along x or y starts a run. A shorter one may be a piece of a corner.
const Long = 8
// The longest corner, and the widest sideways step drawn as two corners with no straight run between them.
const CornerLength = 45, StepWidth = 30

// 0 for a segment along x, 1 for one along y, and -1 for a slanted one. A run may be off its axis by 1 px, or by one
// part in 20 up to 3 px: engines smooth their corners into the runs.
export function along(a, b) {
	const dx = Math.abs(b[0] - a[0]), dy = Math.abs(b[1] - a[1])
	if (dx > dy && dy <= Math.min(3, Math.max(1, 0.05 * dx))) return 0
	if (dy > dx && dx <= Math.min(3, Math.max(1, 0.05 * dy))) return 1
	return -1
}

// The length of a line that is on neither axis. Rounded corners are part of it.
export function slanted(pts) {
	let sum = 0
	for (let i = 1; i < pts.length; i++) if (along(pts[i - 1], pts[i]) < 0) sum += dist(pts[i - 1], pts[i])
	return sum
}

const pathLength = (pts, from, to) => {
	let sum = 0
	for (let i = from; i < to; i++) sum += dist(pts[i], pts[i + 1])
	return sum
}

// A corner's points, each as how far it is before the corner's vertex along the run in and past it along the run out.
// `clean` is the same corner with its first point on the run in and its last on the run out: an engine that smooths
// its lines lets a run drift by a px over its length, and a corner drawn again on a short run must not carry that.
function shapeOf(points, vertex, before, after, step) {
	const la = dist(before, vertex), lb = dist(vertex, after)
	if (la < 1e-6 || lb < 1e-6) return null
	const d1 = [(vertex[0] - before[0]) / la, (vertex[1] - before[1]) / la], d2 = [(after[0] - vertex[0]) / lb, (after[1] - vertex[1]) / lb]
	const pts = points.map(p => [-((p[0] - vertex[0]) * d1[0] + (p[1] - vertex[1]) * d1[1]), (p[0] - vertex[0]) * d2[0] + (p[1] - vertex[1]) * d2[1]])
	// Half of a narrow step ends between its two vertices, on neither run, so it is kept as it is.
	const off = step ? [0, 0] : [pts[pts.length - 1][0], pts[0][1]]
	const clean = pts.map(([a, b]) => [Math.max(0, a - off[0]), Math.max(0, b - off[1])])
	return { pts, clean, ra: Math.max(...clean.map(p => p[0])), rb: Math.max(...clean.map(p => p[1])), la, lb, step }
}

const turned = list => list.map(([a, b]) => [b, a]).reverse()
const flip = s => s && { pts: turned(s.pts), clean: turned(s.clean), ra: s.rb, rb: s.ra, la: s.lb, lb: s.la, step: s.step }

// The skeleton of a right-angled line, or null for a curved or slanted one: `verts` are its two ends with the vertex
// of each corner between them, and `shapes` holds each corner's points at its vertex's index.
export function ortho(pts) {
	const n = pts.length
	if (n < 2) return null
	const runs = []
	for (let i = 0; i + 1 < n; i++) {
		const o = along(pts[i], pts[i + 1])
		if (o < 0) continue
		const len = dist(pts[i], pts[i + 1])
		if (len < Long && !((i === 0 || i === n - 2) && len >= 2.5)) continue
		const last = runs[runs.length - 1]
		if (last && last.o === o && last.to === i) last.to = i + 1
		else runs.push({ o, from: i, to: i + 1 })
	}
	if (!runs.length) return null
	// A short piece that lies on a run's line belongs to the run.
	runs.forEach((r, k) => {
		const low = k ? runs[k - 1].to : 0, high = k + 1 < runs.length ? runs[k + 1].from : n - 1
		const on = (i, j) => along(pts[i], pts[j]) === r.o && Math.abs(pts[i][1 - r.o] - pts[j][1 - r.o]) <= 0.3
		while (r.from > low && on(r.from - 1, r.from)) r.from--
		while (r.to < high && on(r.to, r.to + 1)) r.to++
	})
	if (pathLength(pts, 0, runs[0].from) > 2 || pathLength(pts, runs[runs.length - 1].to, n - 1) > 2) return null
	runs[0].from = 0
	runs[runs.length - 1].to = n - 1
	// Each run's place across its own direction.
	const lines = []
	runs.forEach((r, k) => {
		const c = k === 0 ? pts[0][1 - r.o] : k === runs.length - 1 ? pts[n - 1][1 - r.o] : (pts[r.from][1 - r.o] + pts[r.to][1 - r.o]) / 2
		if (k > 0) {
			const prev = runs[k - 1]
			const between = pathLength(pts, prev.to, r.from)
			if (between > CornerLength) return lines.push(null)
			if (prev.o === r.o) {
				// Two runs one way with corners between them: a sideways step too narrow to have a straight run of its own.
				const width = Math.abs(c - lines[lines.length - 1]?.c)
				if (!(width >= 0.75 && width <= StepWidth)) return lines.push(null)
				lines.push({ o: 1 - r.o, c: (pts[prev.to][r.o] + pts[r.from][r.o]) / 2, step: true })
			}
		}
		lines.push({ o: r.o, c, from: r.from, to: r.to })
	})
	if (lines.includes(null)) return null
	const verts = [pts[0]]
	for (let j = 0; j + 1 < lines.length; j++) {
		const v = []
		v[1 - lines[j].o] = lines[j].c
		v[lines[j].o] = lines[j + 1].c
		verts.push(v)
	}
	verts.push(pts[n - 1])
	const shapes = verts.map(() => null)
	for (let j = 0; j + 1 < lines.length; j++) {
		const a = lines[j], b = lines[j + 1], vertex = verts[j + 1]
		let points
		if (!a.step && !b.step) points = pts.slice(a.to, b.from + 1)
		else {
			// The points of a narrow step go to the nearer of its two vertices.
			const first = a.step ? lines[j - 1] : a, second = a.step ? b : lines[j + 2]
			const all = pts.slice(first.to, second.from + 1)
			const one = a.step ? verts[j] : vertex, two = a.step ? vertex : verts[j + 2]
			let cut = all.findIndex(p => dist(p, two) < dist(p, one))
			if (cut < 1) cut = all.length - 1
			points = a.step ? all.slice(cut) : all.slice(0, cut)
		}
		shapes[j + 1] = shapeOf(points, vertex, verts[j], verts[j + 2], a.step || b.step)
		if (!shapes[j + 1]) return null
	}
	// A run that goes against its own points is no run.
	let j = 0
	for (const l of lines) {
		if (!l.step && Math.sign(pts[l.to][l.o] - pts[l.from][l.o]) !== Math.sign(verts[j + 1][l.o] - verts[j][l.o])) return null
		j++
	}
	return { verts, shapes }
}

export const reverse = sk => ({ verts: [...sk.verts].reverse(), shapes: [...sk.shapes].reverse().map(flip) })

// The corner a new corner is drawn with, or null when the drawing's right-angled lines have no corner: a quarter
// circle of the drawing's middle radius. A corner's radius is the shorter of its two reaches, because an engine that
// smooths its lines lets one side of a corner tail off along its run. The narrow steps that mermaid 12 and 13 draw
// are about as long as they are wide, which is a circle's radius cut to half the step.
export function templateOf(f) {
	const radii = []
	for (const e of f.edges) {
		if (e.invisible || e.from === e.to) continue
		for (const s of ortho(e.pts)?.shapes ?? []) if (s && !s.step && s.pts.length >= 2 && Math.min(s.ra, s.rb) >= 1) radii.push(Math.min(s.ra, s.rb))
	}
	if (!radii.length) return null
	radii.sort((a, b) => a - b)
	const r = radii[Math.floor(radii.length / 2)]
	const clean = Array.from({ length: 7 }, (_, i) => [r * (1 - Math.sin(i * Math.PI / 12)), r * (1 - Math.cos(i * Math.PI / 12))])
	return { pts: clean, clean, ra: r, rb: r, la: 0, lb: 0, step: false }
}

// The line of a skeleton. A corner keeps its own points while it has the room it had, and is otherwise drawn with the
// template, made smaller where a run is too short for it, as an engine makes its radius smaller.
export function draw(verts, shapes, template) {
	const m = verts.length - 1
	const out = [[...verts[0]]]
	for (let i = 1; i < m; i++) {
		const v = verts[i]
		const la = dist(verts[i - 1], v), lb = dist(v, verts[i + 1])
		if (la < 1e-6 || lb < 1e-6) return null
		const d1 = [(v[0] - verts[i - 1][0]) / la, (v[1] - verts[i - 1][1]) / la], d2 = [(verts[i + 1][0] - v[0]) / lb, (verts[i + 1][1] - v[1]) / lb]
		const roomA = i === 1 ? la : la / 2, roomB = i === m - 1 ? lb : lb / 2
		const own = shapes[i]
		let points, scale = 1
		if (own && Math.abs(own.la - la) < 0.01 && Math.abs(own.lb - lb) < 0.01) points = own.pts
		else if (own && !own.step && roomA >= own.ra && roomB >= own.rb) points = own.clean
		else {
			if (!template) return null
			points = template.clean
			scale = Math.min(1, roomA / template.ra, roomB / template.rb)
		}
		for (const [a, b] of points) out.push([v[0] - a * scale * d1[0] + b * scale * d2[0], v[1] - a * scale * d1[1] + b * scale * d2[1]])
	}
	out.push([...verts[m]])
	return out.filter((p, i) => i === 0 || dist(p, out[i - 1]) > 1e-3)
}

// The skeleton with its last run cut at `at` from the run's start, and the part after the cut moved sideways by `by`.
export function stepAt(sk, at, by) {
	const verts = sk.verts.map(p => [...p]), shapes = [...sk.shapes]
	const m = verts.length - 1
	const a = verts[m - 1], b = verts[m]
	const l = dist(a, b)
	const cut = [a[0] + (b[0] - a[0]) * at / l, a[1] + (b[1] - a[1]) * at / l]
	verts.splice(m, 1, cut, [cut[0] + by[0], cut[1] + by[1]], [b[0] + by[0], b[1] + by[1]])
	shapes.splice(m, 0, null, null)
	return { verts, shapes }
}

// The radius of each corner of a right-angled line, with the room its two runs leave it.
export function corners(pts) {
	const sk = ortho(pts)
	if (!sk) return null
	const m = sk.verts.length - 1
	const out = []
	for (let i = 1; i < m; i++) {
		const s = sk.shapes[i]
		out.push({ at: sk.verts[i], radius: Math.max(s.ra, s.rb), tight: Math.min(s.ra, s.rb), room: Math.min(i === 1 ? s.la : s.la / 2, i === m - 1 ? s.lb : s.lb / 2), step: s.step })
	}
	return out
}

// How much of a line's length lies along x or y.
export function axisShare(pts) {
	let total = 0
	for (let i = 1; i < pts.length; i++) total += dist(pts[i - 1], pts[i])
	return total > 0 ? 1 - slanted(pts) / total : 1
}

// A line that lies mostly along the axes but that ortho cannot read, such as one with a hop over another line. It is
// neither moved as a right-angled line nor leant: a perturbation leaves it alone.
export const unread = pts => !ortho(pts) && axisShare(pts) >= 0.5

// The least and the greatest radius among the corners of a drawing's right-angled lines, steps aside, or null. The
// least is of the corners' shorter reaches and the greatest of their longer ones.
export function rounding(f) {
	const found = f.edges.filter(e => !e.invisible && e.from !== e.to).flatMap(e => corners(e.pts) ?? []).filter(c => !c.step)
	return found.length ? { least: Math.min(...found.map(c => c.tight)), greatest: Math.max(...found.map(c => c.radius)) } : null
}

// What is wrong with a changed line against the line it was, for a drawing with the given rounding: a right-angled
// line must stay right-angled, with no more slanted length than its corners account for, no corner rounder than the
// drawing's and none square. A line mostly along the axes that could not be read must not change at all. Only a line
// that was curved or slanted may lean.
export function lineProblems(before, after, round) {
	if (unread(before)) return ['lay mostly along the axes, could not be read as right-angled, and was changed']
	if (!ortho(before)) return []
	const found = corners(after)
	if (!found) return ['is no longer right-angled']
	const out = []
	const greatest = round?.greatest ?? 0
	if (slanted(after) > found.length * 1.7 * greatest + 1) out.push(`has ${slanted(after).toFixed(1)} px of slanted line with ${found.length} corners of ${greatest.toFixed(1)} px`)
	for (const c of found) {
		if (c.radius > greatest + 0.5) out.push(`has a corner of ${c.radius.toFixed(1)} px, and the drawing's greatest is ${greatest.toFixed(1)}`)
		if (c.room >= 3 && c.radius < 0.5 * Math.min(round.least, c.room)) out.push(`has a corner of ${c.radius.toFixed(1)} px with room for ${c.room.toFixed(1)}, and the drawing's least is ${round.least.toFixed(1)}`)
	}
	return out
}

// A piece of a line is off the axes when its slope is over 1 in 10. `longest` is the longest stretch of such pieces
// in px, `share` is their part of the line's length, and `straight` says the line is one run along x or y.
export function offAxes(pts) {
	let longest = 0, now = 0, off = 0, total = 0, axis = -1, straight = true
	for (let i = 1; i < pts.length; i++) {
		const dx = Math.abs(pts[i][0] - pts[i - 1][0]), dy = Math.abs(pts[i][1] - pts[i - 1][1]), length = Math.hypot(dx, dy)
		if (length === 0) continue
		total += length
		if (Math.min(dx, dy) > 0.1 * Math.max(dx, dy)) {
			now += length
			off += length
			straight = false
		} else {
			now = 0
			if (axis >= 0 && axis !== (dx > dy ? 0 : 1)) straight = false
			axis = dx > dy ? 0 : 1
		}
		longest = Math.max(longest, now)
	}
	return { longest, share: total > 0 ? off / total : 0, straight }
}

// A line is free of the axes when it leaves them for a stretch longer than a corner and for more than a fifth of
// its length. A rounded corner and a step of two corners leave them too: STM's default draws steps of up to 100 px,
// on lines several times as long. Measured on the 939 drawings of the working part with a line that turns: of the
// lines of mermaid 12, mermaid 13 and STM's default, at most 14% of a drawing's are free, and of `layout: dagre`'s
// 40% or more. The two exceptions are a `layout: dagre` drawing of two lines 50 px long, and a case that mermaid 13
// draws with slanted straight lines. The 135 such drawings of the held-out part have at most 8% and at least 50%.
export const LongestCorner = 38, MostOffAxes = 0.2
export const free = pts => {
	const o = offAxes(pts)
	return o.longest > LongestCorner && o.share > MostOffAxes
}

// How a drawing's lines read, among the lines that turn or leave the axes: 'right-angled' when at most a fifth of
// them are free of the axes, 'curved' when a third or more are, and 'mixed' between. A line from a node to itself,
// a line that is not drawn and a straight run along an axis, which every style draws alike, are left out, and a
// drawing with no other line is 'right-angled'. It does not ask whether `ortho` can read a line: a right-angled line
// with a hop or a short end is still right-angled.
export function lineStyle(f) {
	const lines = f.edges.filter(e => !e.invisible && e.from !== e.to && !offAxes(e.pts).straight)
	const count = lines.filter(e => free(e.pts)).length
	return count * 5 <= lines.length ? 'right-angled' : count * 3 >= lines.length ? 'curved' : 'mixed'
}
