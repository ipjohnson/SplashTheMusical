// Pairs of lines that run parallel within 0.16 units of each other for one unit or more and share no node, per edge.
// The old check's flag counted pairs that share a node too, 1,033 of its 1,072 pairs in flowcharts, and those are
// closeParallelShared.
import { boxGap, boxOf, dist, inBox, grow, sample } from '../lib/geometry.mjs'

const Step = 4

export function closeRuns(f, d, sharing) {
	const lines = d.edges.map(e => {
		const pts = sample(e.pts, Step)
		const dirs = pts.map((p, i) => {
			const a = pts[Math.max(0, i - 1)], b = pts[Math.min(pts.length - 1, i + 1)]
			const l = dist(a, b) || 1
			return [(b[0] - a[0]) / l, (b[1] - a[1]) / l]
		})
		return { e, pts, dirs, box: boxOf(pts) }
	})
	const found = []
	for (let i = 0; i < lines.length; i++) {
		for (let j = i + 1; j < lines.length; j++) {
			const a = lines[i], b = lines[j]
			const shared = [a.e.from, a.e.to].filter(k => k !== null && (k === b.e.from || k === b.e.to))
			if ((shared.length > 0) !== sharing || boxGap(a.box, b.box) > 0.16 * d.unit) continue
			// Lines that share a node must run together near it, so only what is 0.6 units from it counts.
			const near = shared.map(k => grow(f.nodes[k].box, 0.6 * d.unit))
			let close = 0, where = null
			for (let s = 0; s < a.pts.length; s++) {
				const p = a.pts[s]
				if (near.some(b => inBox(p, b))) continue
				for (let t = 0; t < b.pts.length; t++) {
					if (dist(p, b.pts[t]) < 0.16 * d.unit && Math.abs(a.dirs[s][0] * b.dirs[t][0] + a.dirs[s][1] * b.dirs[t][1]) > 0.94) {
						close++
						where ??= p
						break
					}
				}
			}
			if (close * Step >= d.unit) found.push({ kind: 'point', index: a.e.index, other: b.e.index, at: where, amount: close * Step / d.unit })
		}
	}
	return found
}

export default {
	name: 'closeParallel',
	question: 'Which line goes where?',
	unit: 'pairs per edge',
	measure(f, d) {
		if (d.edges.length < 2) return { value: null, blame: [] }
		const found = closeRuns(f, d, false)
		return { value: found.length / d.edges.length, blame: found.slice(0, 20) }
	},
}
