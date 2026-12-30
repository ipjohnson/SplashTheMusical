// Crossings per edge. Two edges that share a node do not cross within 0.3 units of it. The owner was offered
// crossings as a reason on the picks of 2026-12-23 and never chose it.
import { boxDist, cross, dist } from '../lib/geometry.mjs'

export function crossingsOf(f, d) {
	const found = []
	for (let i = 0; i < d.edges.length; i++) {
		for (let j = i + 1; j < d.edges.length; j++) {
			const a = d.edges[i], b = d.edges[j]
			const shared = [a.from, a.to].filter(k => k !== null && (k === b.from || k === b.to))
			const here = []
			for (let s = 1; s < a.pts.length; s++) {
				for (let t = 1; t < b.pts.length; t++) {
					const p = cross(a.pts[s - 1], a.pts[s], b.pts[t - 1], b.pts[t])
					if (!p || shared.some(k => boxDist(p, f.nodes[k].box) < 0.3 * d.unit) || here.some(o => dist(o, p) < 2)) continue
					here.push(p)
					found.push({ kind: 'point', index: a.index, other: b.index, at: p, amount: 1 })
				}
			}
		}
	}
	return found
}

export default {
	name: 'crossings',
	question: 'Which line goes where?',
	unit: 'crossings per edge',
	measure(f, d) {
		if (!d.edges.length) return { value: null, blame: [] }
		const found = crossingsOf(f, d)
		return { value: found.length / d.edges.length, blame: found.slice(0, 20) }
	},
}
