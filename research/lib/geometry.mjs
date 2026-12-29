// Plane geometry over points [x, y], polylines [[x, y], ...] and boxes { x, y, w, h }.

export const dist = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1])
export const centre = b => [b.x + b.w / 2, b.y + b.h / 2]
export const round2 = v => Math.round(v * 100) / 100
export const grow = (b, by) => ({ x: b.x - by, y: b.y - by, w: b.w + 2 * by, h: b.h + 2 * by })
export const boxOf = pts => {
	let x0 = Infinity, y0 = Infinity, x1 = -Infinity, y1 = -Infinity
	for (const [x, y] of pts) {
		x0 = Math.min(x0, x)
		y0 = Math.min(y0, y)
		x1 = Math.max(x1, x)
		y1 = Math.max(y1, y)
	}
	return { x: x0, y: y0, w: x1 - x0, h: y1 - y0 }
}

// The distance from a point to a box, 0 inside it.
export function boxDist(p, b) {
	const dx = Math.max(b.x - p[0], 0, p[0] - (b.x + b.w))
	const dy = Math.max(b.y - p[1], 0, p[1] - (b.y + b.h))
	return Math.hypot(dx, dy)
}

// The gap between two boxes, 0 when they touch or cross.
export function boxGap(a, b) {
	const dx = Math.max(b.x - (a.x + a.w), a.x - (b.x + b.w), 0)
	const dy = Math.max(b.y - (a.y + a.h), a.y - (b.y + b.h), 0)
	return Math.hypot(dx, dy)
}

// How far two boxes reach into each other: the lesser of the shared width and height, 0 when they do not cross.
export function boxOverlap(a, b) {
	const w = Math.min(a.x + a.w, b.x + b.w) - Math.max(a.x, b.x)
	const h = Math.min(a.y + a.h, b.y + b.h) - Math.max(a.y, b.y)
	return w > 0 && h > 0 ? Math.min(w, h) : 0
}

export const inBox = (p, b, shrink = 0) => p[0] > b.x + shrink && p[0] < b.x + b.w - shrink && p[1] > b.y + shrink && p[1] < b.y + b.h - shrink
export const contains = (outer, inner, slack = 0) => inner.x >= outer.x - slack && inner.y >= outer.y - slack && inner.x + inner.w <= outer.x + outer.w + slack && inner.y + inner.h <= outer.y + outer.h + slack

export function length(pts) {
	let sum = 0
	for (let i = 1; i < pts.length; i++) sum += dist(pts[i - 1], pts[i])
	return sum
}

// The point at arc length s of a polyline, and the unit direction there.
export function pointAt(pts, s) {
	for (let i = 1; i < pts.length; i++) {
		const d = dist(pts[i - 1], pts[i])
		if (s <= d || i === pts.length - 1) {
			const t = d > 0 ? Math.min(1, Math.max(0, s / d)) : 0
			const a = pts[i - 1], b = pts[i]
			return { at: [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t], dir: d > 0 ? [(b[0] - a[0]) / d, (b[1] - a[1]) / d] : [1, 0], segment: i - 1 }
		}
		s -= d
	}
	return { at: pts[0], dir: [1, 0], segment: 0 }
}

// Points every `step` along a polyline, the ends included, and at most 2,000 of them: a drawing some engine made
// 100,000 px wide is sampled more coarsely.
export function sample(pts, step) {
	const total = length(pts)
	const n = Math.min(2000, Math.max(1, Math.ceil(total / step)))
	const out = []
	for (let i = 0; i <= n; i++) out.push(pointAt(pts, total * i / n).at)
	return out
}

export function segDist(p, a, b) {
	const vx = b[0] - a[0], vy = b[1] - a[1]
	const l2 = vx * vx + vy * vy
	const t = l2 > 0 ? Math.min(1, Math.max(0, ((p[0] - a[0]) * vx + (p[1] - a[1]) * vy) / l2)) : 0
	return Math.hypot(p[0] - a[0] - t * vx, p[1] - a[1] - t * vy)
}

// The distance from a point to a polyline, and the arc length of the nearest point.
export function lineDist(p, pts) {
	let best = Infinity, at = 0, run = 0
	for (let i = 1; i < pts.length; i++) {
		const a = pts[i - 1], b = pts[i]
		const vx = b[0] - a[0], vy = b[1] - a[1]
		const l2 = vx * vx + vy * vy
		const t = l2 > 0 ? Math.min(1, Math.max(0, ((p[0] - a[0]) * vx + (p[1] - a[1]) * vy) / l2)) : 0
		const d = Math.hypot(p[0] - a[0] - t * vx, p[1] - a[1] - t * vy)
		if (d < best) {
			best = d
			at = run + t * Math.sqrt(l2)
		}
		run += Math.sqrt(l2)
	}
	return { d: best, s: at }
}

// Ramer-Douglas-Peucker: the polyline without the points nearer than eps to the line through their neighbours.
export function simplify(pts, eps) {
	if (pts.length < 3) return pts.slice()
	const keep = new Array(pts.length).fill(false)
	keep[0] = keep[pts.length - 1] = true
	const stack = [[0, pts.length - 1]]
	while (stack.length) {
		const [a, b] = stack.pop()
		let worst = 0, at = -1
		for (let i = a + 1; i < b; i++) {
			const d = dist(pts[a], pts[b]) > 1e-9 ? lineThroughDist(pts[i], pts[a], pts[b]) : dist(pts[i], pts[a])
			if (d > worst) {
				worst = d
				at = i
			}
		}
		if (worst > eps) {
			keep[at] = true
			stack.push([a, at], [at, b])
		}
	}
	return pts.filter((_, i) => keep[i])
}

const lineThroughDist = (p, a, b) => Math.abs((p[0] - a[0]) * (b[1] - a[1]) - (p[1] - a[1]) * (b[0] - a[0])) / dist(a, b)

// Where segments a-b and c-d cross strictly inside both, or null.
export function cross(a, b, c, d) {
	const rx = b[0] - a[0], ry = b[1] - a[1], sx = d[0] - c[0], sy = d[1] - c[1]
	const den = rx * sy - ry * sx
	if (Math.abs(den) < 1e-9) return null
	const t = ((c[0] - a[0]) * sy - (c[1] - a[1]) * sx) / den
	const u = ((c[0] - a[0]) * ry - (c[1] - a[1]) * rx) / den
	if (t <= 1e-6 || t >= 1 - 1e-6 || u <= 1e-6 || u >= 1 - 1e-6) return null
	return [a[0] + t * rx, a[1] + t * ry]
}

// The signed turn in degrees at each inner vertex of a polyline, with the vertex.
export function turns(pts) {
	const out = []
	for (let i = 1; i < pts.length - 1; i++) {
		const ax = pts[i][0] - pts[i - 1][0], ay = pts[i][1] - pts[i - 1][1]
		const bx = pts[i + 1][0] - pts[i][0], by = pts[i + 1][1] - pts[i][1]
		if (Math.hypot(ax, ay) < 1e-6 || Math.hypot(bx, by) < 1e-6) continue
		out.push({ at: pts[i], index: i, degrees: Math.atan2(ax * by - ay * bx, ax * bx + ay * by) * 180 / Math.PI })
	}
	return out
}

// Where a ray from p along unit direction d first meets a closed outline, as the distance along the ray, or null.
export function rayToOutline(p, d, outline) {
	let best = null
	for (let i = 0; i < outline.length; i++) {
		const a = outline[i], b = outline[(i + 1) % outline.length]
		const sx = b[0] - a[0], sy = b[1] - a[1]
		const den = d[0] * sy - d[1] * sx
		if (Math.abs(den) < 1e-9) continue
		const t = ((a[0] - p[0]) * sy - (a[1] - p[1]) * sx) / den
		const u = ((a[0] - p[0]) * d[1] - (a[1] - p[1]) * d[0]) / den
		if (t >= 0 && u >= -1e-6 && u <= 1 + 1e-6 && (best === null || t < best)) best = t
	}
	return best
}

export const mean = xs => xs.length ? xs.reduce((a, b) => a + b, 0) / xs.length : NaN
export const median = xs => {
	if (!xs.length) return NaN
	const s = [...xs].sort((a, b) => a - b)
	return s.length % 2 ? s[(s.length - 1) / 2] : (s[s.length / 2 - 1] + s[s.length / 2]) / 2
}

// A seeded generator, mulberry32 over a hash of the seed text, so a run with the same seed makes the same choices.
export function seeded(seed) {
	let h = 1779033703 ^ seed.length
	for (let i = 0; i < seed.length; i++) {
		h = Math.imul(h ^ seed.charCodeAt(i), 3432918353)
		h = (h << 13) | (h >>> 19)
	}
	let a = h >>> 0
	const next = () => {
		a = (a + 0x6D2B79F5) | 0
		let t = Math.imul(a ^ (a >>> 15), 1 | a)
		t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
		return ((t ^ (t >>> 14)) >>> 0) / 4294967296
	}
	next.pick = list => list[Math.floor(next() * list.length)]
	next.shuffle = list => {
		const out = [...list]
		for (let i = out.length - 1; i > 0; i--) {
			const j = Math.floor(next() * (i + 1));
			[out[i], out[j]] = [out[j], out[i]]
		}
		return out
	}
	return next
}
