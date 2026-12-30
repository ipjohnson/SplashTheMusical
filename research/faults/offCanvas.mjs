// A node, a label or a line that reaches outside the canvas by more than 1 px.
import { boxOf, centre } from '../lib/geometry.mjs'

export default {
	name: 'offCanvas',
	graphOnly: true,
	check(f, d) {
		const c = f.canvas
		const over = b => Math.max(c.x - b.x, c.y - b.y, b.x + b.w - c.x - c.w, b.y + b.h - c.y - c.h)
		const found = []
		f.nodes.forEach((n, index) => over(n.box) > 1 && found.push({ kind: 'node', index, at: centre(n.box), detail: `node ${n.id} by ${over(n.box).toFixed(1)}` }))
		f.labels.forEach((l, index) => over(l.box) > 1 && found.push({ kind: 'label', index, at: centre(l.box), detail: `label by ${over(l.box).toFixed(1)}` }))
		for (const e of d.edges) {
			const b = boxOf(e.pts)
			if (over(b) > 1) found.push({ kind: 'edge', index: e.index, at: centre(b), detail: `edge ${e.id || e.index} by ${over(b).toFixed(1)}` })
		}
		return found
	},
}
