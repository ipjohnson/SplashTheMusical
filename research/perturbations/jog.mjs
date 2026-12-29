// Adds one jog to a line: the last straight run of an edge steps sideways by 3, 7 or 12 px halfway along, and its end
// slides along the node's side with it. Engines leave jogs of 1 to 15 px where two ranks do not line up.
import { derive } from '../lib/facts.mjs'
import { dist } from '../lib/geometry.mjs'
import { clone, seal } from '../lib/perturb.mjs'

const Px = { small: 3, medium: 7, large: 12 }

export default {
	name: 'jog',
	metric: 'jogs',
	amount: size => Px[size],
	apply(f, size, rng) {
		const d = derive(f)
		const places = []
		for (const e of d.edges) {
			// A labelled line is left alone, because its label would no longer sit on it.
			if (e.to === null || e.self || e.label !== null || e.pts.length < 2) continue
			const a = e.pts[e.pts.length - 2], b = e.pts[e.pts.length - 1]
			const run = dist(a, b)
			const upright = Math.abs(a[0] - b[0]) < 0.5, level = Math.abs(a[1] - b[1]) < 0.5
			if (run < 1.2 * d.unit || !(upright || level)) continue
			// The end must stay on the flat side it arrives at.
			const box = f.nodes[e.to].box
			const room = upright ? Math.min(b[0] - box.x, box.x + box.w - b[0]) : Math.min(b[1] - box.y, box.y + box.h - b[1])
			if (room < Px[size] + 6) continue
			places.push({ e, a, b, run, upright })
		}
		if (!places.length) return null
		const { e, a, b, run, upright } = rng.pick(places)
		const out = clone(f)
		const u = [(b[0] - a[0]) / run, (b[1] - a[1]) / run]
		const side = (rng() < 0.5 ? -1 : 1) * Px[size]
		const off = upright ? [side, 0] : [0, side]
		const mid = [(a[0] + b[0]) / 2, (a[1] + b[1]) / 2]
		const pts = out.edges[e.index].pts
		pts.splice(pts.length - 1, 1, [mid[0] - u[0] * 4, mid[1] - u[1] * 4], [mid[0] + u[0] * 4 + off[0], mid[1] + u[1] * 4 + off[1]], [b[0] + off[0], b[1] + off[1]])
		return seal(out, { perturbation: 'jog', size, amount: Px[size], edge: e.index, at: mid })
	},
}
