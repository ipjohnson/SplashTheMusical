// Moves a label off its own line, square to the line, until the gap between its box and the line is 0.1, 0.2 or 0.36
// units: 5, 10 or 18 px, under the 20 px from which the label is a fault.
import { derive } from '../lib/facts.mjs'
import { boxDist, boxOverlap, centre, grow, lineDist, pointAt, sample } from '../lib/geometry.mjs'
import { clone, moveLabel, seal } from '../lib/perturb.mjs'

const Units = { small: 0.1, medium: 0.2, large: 0.36 }

export default {
	name: 'labelOff',
	metric: 'labelOffLine',
	amount: size => Units[size],
	apply(f, size, rng) {
		const d = derive(f)
		const places = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e || e.self) return
			const c = centre(l.box)
			const near = lineDist(c, e.pts)
			if (near.d > 3) return
			const dir = pointAt(e.pts, near.s).dir
			for (const way of rng.shuffle([-1, 1])) {
				const normal = [-dir[1] * way, dir[0] * way]
				// Half the box's reach along the normal clears the line, then the gap is added.
				const reach = Math.abs(normal[0]) * l.box.w / 2 + Math.abs(normal[1]) * l.box.h / 2 + Units[size] * d.unit
				const moved = { x: l.box.x + normal[0] * reach, y: l.box.y + normal[1] * reach, w: l.box.w, h: l.box.h }
				const hits = f.nodes.some(n => boxOverlap(grow(n.box, 3), moved) > 0) || f.labels.some((o, k) => k !== index && boxOverlap(grow(o.box, 3), moved) > 0)
					|| d.edges.some(o => o !== e && sample(o.pts, 3).some(p => boxDist(p, moved) < 2))
				if (!hits) {
					places.push({ index, dx: normal[0] * reach, dy: normal[1] * reach, at: c })
					break
				}
			}
		})
		if (!places.length) return null
		const p = rng.pick(places)
		const out = clone(f)
		moveLabel(out, p.index, p.dx, p.dy)
		return seal(out, { perturbation: 'labelOff', size, amount: Units[size], label: p.index, at: [p.at[0] + p.dx, p.at[1] + p.dy] })
	},
}
