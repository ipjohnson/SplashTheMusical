// Adds one jog to a right-angled line: the last run of an edge steps sideways by 3, 7 or 12 px halfway along, at right
// angles and with the corners the drawing's engine draws, made smaller to fit the step. The line's end slides along
// the node's side with it. Engines leave jogs of 1 to 15 px where two ranks do not line up. A drawing with no
// right-angled corner has no place for one.
import { derive } from '../lib/facts.mjs'
import { dist, sample, segDist } from '../lib/geometry.mjs'
import { clone, seal } from '../lib/perturb.mjs'
import { draw, ortho, stepAt, templateOf } from '../lib/route.mjs'

const Px = { small: 3, medium: 7, large: 12 }
// How far every other line stays from the step.
const Clear = 14

export default {
	name: 'jog',
	metric: 'jogs',
	amount: size => Px[size],
	apply(f, size, rng) {
		const template = templateOf(f)
		if (!template) return null
		const d = derive(f)
		const places = []
		for (const e of d.edges) {
			// A labelled line is left alone, because its label would no longer sit on it.
			if (e.to === null || e.self || e.label !== null) continue
			const sk = ortho(e.pts)
			if (!sk) continue
			const a = sk.verts[sk.verts.length - 2], b = sk.verts[sk.verts.length - 1]
			const run = dist(a, b)
			if (run < 1.2 * d.unit) continue
			const upright = Math.abs(a[0] - b[0]) < Math.abs(a[1] - b[1])
			// The end must stay on the flat side it arrives at.
			const box = f.nodes[e.to].box
			const room = upright ? Math.min(b[0] - box.x, box.x + box.w - b[0]) : Math.min(b[1] - box.y, box.y + box.h - b[1])
			if (room < Px[size] + 6) continue
			places.push({ e, sk, a, b, run, upright })
		}
		for (const { e, sk, a, b, run, upright } of rng.shuffle(places)) {
			const at = [(a[0] + b[0]) / 2, (a[1] + b[1]) / 2]
			// No other line passes the step, or it would read as a branch or a hop and not as a jog.
			if (d.edges.some(o => o.index !== e.index && sample(o.pts, 3).some(p => dist(p, at) < Clear))) continue
			const side = (rng() < 0.5 ? -1 : 1) * Px[size]
			const by = upright ? [side, 0] : [0, side]
			// The end slides along a flat side: on a diamond or a circle it would leave the outline.
			const end = [b[0] + by[0], b[1] + by[1]], outline = f.nodes[e.to].outline
			if (!outline.some((p, i) => segDist(end, p, outline[(i + 1) % outline.length]) <= 1)) continue
			// No other line ends beside this one, where two arrowheads would sit a few px apart.
			if (d.edges.some(o => o.index !== e.index && [o.pts[0], o.pts[o.pts.length - 1]].some(p => dist(p, b) < Clear + Px[size] || dist(p, end) < Clear))) continue
			const stepped = stepAt(sk, run / 2, by)
			const pts = draw(stepped.verts, stepped.shapes, template)
			if (!pts) continue
			const out = clone(f)
			out.edges[e.index].pts = pts
			return seal(out, { perturbation: 'jog', size, amount: Px[size], px: Px[size], edge: e.index, at })
		}
		return null
	},
}
