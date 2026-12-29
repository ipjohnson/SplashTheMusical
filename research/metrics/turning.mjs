// The total turn of an edge in degrees, as a mean over the edges. The chosen drawing had less on 68 of 105 picks.
import { turns } from '../lib/geometry.mjs'

export default {
	name: 'turning',
	question: 'Can my eye follow the line?',
	unit: 'degrees per edge',
	measure(f, d) {
		if (!d.edges.length) return { value: null, blame: [] }
		const per = d.edges.map(e => ({ kind: 'edge', index: e.index, at: e.pts[Math.floor(e.pts.length / 2)], amount: turns(e.pts).reduce((s, t) => s + Math.abs(t.degrees), 0) }))
		return { value: per.reduce((s, p) => s + p.amount, 0) / per.length, blame: per.filter(p => p.amount >= 90).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
