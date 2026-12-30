// Pushes a node that sits centred over its children, or under its parents, across the flow by 0.25, 0.6 or 1.2 units.
// Its lines keep their far ends.
import { derive } from '../lib/facts.mjs'
import { boxGap } from '../lib/geometry.mjs'
import { families } from '../metrics/offCentre.mjs'
import { clone, moveNode, seal } from '../lib/perturb.mjs'

const Units = { small: 0.25, medium: 0.6, large: 1.2 }

export default {
	name: 'offCentre',
	metric: 'offCentre',
	amount: size => Units[size],
	apply(f, size, rng) {
		const d = derive(f)
		const places = []
		for (const fam of families(d)) {
			const cs = fam.others.map(k => d.centres[k][d.cross])
			if (Math.abs(d.centres[fam.node][d.cross] - (Math.min(...cs) + Math.max(...cs)) / 2) > 0.1 * d.unit) continue
			for (const way of rng.shuffle([-1, 1])) {
				const by = way * Units[size] * d.unit
				const b = f.nodes[fam.node].box
				const moved = d.cross === 0 ? { ...b, x: b.x + by } : { ...b, y: b.y + by }
				const inGroup = f.groups.every(g => !(b.x >= g.box.x && b.x + b.w <= g.box.x + g.box.w && b.y >= g.box.y && b.y + b.h <= g.box.y + g.box.h) || (moved.x >= g.box.x + 4 && moved.x + moved.w <= g.box.x + g.box.w - 4 && moved.y >= g.box.y + 4 && moved.y + moved.h <= g.box.y + g.box.h - 4))
				if (inGroup && f.nodes.every((n, k) => k === fam.node || boxGap(n.box, moved) >= 10)) {
					places.push({ node: fam.node, by })
					break
				}
			}
		}
		for (const p of rng.shuffle(places)) {
			const out = clone(f)
			if (moveNode(out, p.node, d.cross === 0 ? p.by : 0, d.cross === 0 ? 0 : p.by)) return seal(out, { perturbation: 'offCentre', size, amount: Units[size], px: Math.abs(p.by), node: p.node, at: d.centres[p.node] })
		}
		return null
	},
}
