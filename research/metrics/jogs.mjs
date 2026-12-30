// A jog: two straight runs of 0.2 units or more that are parallel, 1 px to 0.3 units apart sideways, and within one
// unit of each other along the line. The measures spike of 2026-12-23, where the chosen drawing had fewer on 42 of
// 52 picks, took the two runs from neighbours in the list of long segments, so it missed a jog whose joining piece is
// itself 0.2 units long. This takes the next parallel run instead.
import { dist } from '../lib/geometry.mjs'

export function jogsOf(pts, unit) {
	const found = []
	const run = [0]
	for (let i = 1; i < pts.length; i++) run.push(run[i - 1] + dist(pts[i - 1], pts[i]))
	const long = i => dist(pts[i], pts[i + 1]) >= 0.2 * unit
	for (let a = 0; a + 2 < pts.length; a++) {
		if (!long(a)) continue
		const la = dist(pts[a], pts[a + 1])
		const ua = [(pts[a + 1][0] - pts[a][0]) / la, (pts[a + 1][1] - pts[a][1]) / la]
		// The next run that is parallel to this one, past whatever joins them.
		for (let b = a + 2; b + 1 < pts.length && run[b] - run[a + 1] <= unit; b++) {
			if (!long(b)) continue
			const lb = dist(pts[b], pts[b + 1])
			const ub = [(pts[b + 1][0] - pts[b][0]) / lb, (pts[b + 1][1] - pts[b][1]) / lb]
			if (ua[0] * ub[0] + ua[1] * ub[1] < 0.996) continue
			const w = [pts[b][0] - pts[a + 1][0], pts[b][1] - pts[a + 1][1]]
			const sideways = Math.abs(w[0] * ua[1] - w[1] * ua[0])
			if (sideways > 1 && sideways <= 0.3 * unit) found.push({ at: [(pts[a + 1][0] + pts[b][0]) / 2, (pts[a + 1][1] + pts[b][1]) / 2], amount: sideways })
			break
		}
	}
	return found
}

export default {
	name: 'jogs',
	question: 'Can my eye follow the line?',
	unit: 'jogs per edge',
	firstRound: true,
	measure(f, d) {
		if (!d.edges.length) return { value: null, blame: [] }
		const blame = []
		for (const e of d.edges) for (const j of jogsOf(e.pts, d.unit)) blame.push({ kind: 'edge', index: e.index, ...j })
		return { value: blame.length / d.edges.length, blame }
	},
}
