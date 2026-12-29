// Moves a label off its own line, square to the line, until the gap between its text and the line is 0.1, 0.2 or 0.36
// units: 5, 10 or 18 px, under the 20 px from which the label is a fault. The gap is from the text's box and not the
// label's, which an engine may pad or leave wide around a wrapped text.
import { derive, inkOf } from '../lib/facts.mjs'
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
			const { dir, at } = pointAt(e.pts, near.s)
			for (const way of rng.shuffle([-1, 1])) {
				const normal = [-dir[1] * way, dir[0] * way]
				// The text's far side along the normal clears the line, then the gap is added.
				const ink = inkOf(l)
				const far = Math.max(...[[ink.x, ink.y], [ink.x + ink.w, ink.y], [ink.x, ink.y + ink.h], [ink.x + ink.w, ink.y + ink.h]].map(p => -((p[0] - at[0]) * normal[0] + (p[1] - at[1]) * normal[1])))
				const reach = far + Units[size] * d.unit
				const moved = { x: l.box.x + normal[0] * reach, y: l.box.y + normal[1] * reach, w: l.box.w, h: l.box.h }
				const hits = f.nodes.some(n => boxOverlap(grow(n.box, 3), moved) > 0) || f.labels.some((o, k) => k !== index && boxOverlap(grow(o.box, 3), moved) > 0)
					|| d.edges.some(o => o !== e && sample(o.pts, 3).some(p => boxDist(p, moved) < 2))
				// The label stays whole inside or whole outside every group, or it would cut the group's border.
				const at2 = grow({ x: ink.x + normal[0] * reach, y: ink.y + normal[1] * reach, w: ink.w, h: ink.h }, 4)
				const cut = f.groups.some(g => boxOverlap(g.box, at2) > 0 && !(at2.x >= g.box.x && at2.y >= g.box.y && at2.x + at2.w <= g.box.x + g.box.w && at2.y + at2.h <= g.box.y + g.box.h))
				if (!hits && !cut) {
					places.push({ index, dx: normal[0] * reach, dy: normal[1] * reach, at: c })
					break
				}
			}
		})
		if (!places.length) return null
		const p = rng.pick(places)
		const out = clone(f)
		moveLabel(out, p.index, p.dx, p.dy)
		return seal(out, { perturbation: 'labelOff', size, amount: Units[size], px: Units[size] * d.unit, label: p.index, at: [p.at[0] + p.dx, p.at[1] + p.dy] })
	},
}
