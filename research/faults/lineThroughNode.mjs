// A line that passes more than 1.5 px inside a node that is not one of its ends, for 3 px or more: the Depth and
// ThroughLength of the C# fault check.
import { inBox, sample } from '../lib/geometry.mjs'

export default {
	name: 'lineThroughNode',
	graphOnly: true,
	check(f, d) {
		const found = []
		for (const e of d.edges) {
			const pts = sample(e.pts, 1)
			f.nodes.forEach((n, index) => {
				if (index === e.from || index === e.to) return
				const inside = pts.filter(p => inBox(p, n.box, 1.5))
				if (inside.length >= 3) found.push({ kind: 'edge', index: e.index, at: inside[Math.floor(inside.length / 2)], detail: `edge ${e.id || e.index} / node ${n.id} for ${inside.length}` })
			})
		}
		return found
	},
}
