// A run that should be level or upright and is not: a straight piece of a line of 40 px or more that lies along x
// or y by `along` and ends 0.5 px or more to the side of where it starts. The value is the share of a drawing's
// pieces of that length that drift. It is a measurement: no pick has been read against it.
import { dist } from '../lib/geometry.mjs'
import { along } from '../lib/route.mjs'

const Long = 40, Drift = 0.5

export function driftsOf(pts) {
	const runs = []
	for (let i = 1; i < pts.length; i++) {
		const axis = along(pts[i - 1], pts[i])
		if (axis < 0 || dist(pts[i - 1], pts[i]) < Long) continue
		runs.push({ at: [(pts[i - 1][0] + pts[i][0]) / 2, (pts[i - 1][1] + pts[i][1]) / 2], amount: Math.abs(pts[i][1 - axis] - pts[i - 1][1 - axis]) })
	}
	return runs
}

export default {
	name: 'runDrift',
	question: 'Is a level or upright line true?',
	unit: 'share of runs of 40 px or more',
	measure(f, d) {
		const runs = d.edges.flatMap(e => driftsOf(e.pts).map(r => ({ kind: 'edge', index: e.index, ...r })))
		if (!runs.length) return { value: null, blame: [] }
		const blame = runs.filter(r => r.amount >= Drift)
		return { value: blame.length / runs.length, blame }
	},
}
