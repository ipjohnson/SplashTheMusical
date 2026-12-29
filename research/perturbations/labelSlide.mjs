// Slides a label along its own line, away from the middle by 15%, 30% or 42% of the line's length.
import { derive } from '../lib/facts.mjs'
import { boxOverlap, centre, grow, lineDist, pointAt } from '../lib/geometry.mjs'
import { clone, moveLabel, seal } from '../lib/perturb.mjs'

const Share = { small: 0.15, medium: 0.3, large: 0.42 }

export default {
	name: 'labelSlide',
	metric: 'labelOffMiddle',
	amount: size => Share[size],
	apply(f, size, rng) {
		const d = derive(f)
		const places = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e || e.self || e.length < 2.5 * d.unit) return
			const c = centre(l.box)
			const near = lineDist(c, e.pts)
			if (Math.abs(near.s - e.length / 2) > 0.1 * e.length) return
			for (const way of rng.shuffle([-1, 1])) {
				const to = pointAt(e.pts, e.length / 2 + way * Share[size] * e.length).at
				const from = pointAt(e.pts, near.s).at
				const moved = { x: l.box.x + to[0] - from[0], y: l.box.y + to[1] - from[1], w: l.box.w, h: l.box.h }
				const hits = f.nodes.some(n => boxOverlap(grow(n.box, 3), moved) > 0) || f.labels.some((o, k) => k !== index && boxOverlap(grow(o.box, 3), moved) > 0)
				if (!hits) {
					places.push({ index, dx: to[0] - from[0], dy: to[1] - from[1], at: c })
					break
				}
			}
		})
		if (!places.length) return null
		const p = rng.pick(places)
		const out = clone(f)
		moveLabel(out, p.index, p.dx, p.dy)
		return seal(out, { perturbation: 'labelSlide', size, amount: Share[size], label: p.index, at: [p.at[0] + p.dx, p.at[1] + p.dy] })
	},
}
