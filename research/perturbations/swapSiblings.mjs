// Puts siblings out of the order the source declares. The siblings are leaves of one parent drawn in declared order:
// small swaps two neighbours, medium swaps two with one between them, and large swaps the first and the last of four
// or more. A swapped node takes the other's place across the flow, and the two lines exchange their routes and their
// labels' places, so every line is one the engine drew and no crossing is added. A line's end then moves along the
// flow to its new node's side, where the two nodes differ in size.
import { derive } from '../lib/facts.mjs'
import { boxGap } from '../lib/geometry.mjs'
import { centre } from '../lib/geometry.mjs'
import { clone, moveEnd, moveLabel, placeNode, seal } from '../lib/perturb.mjs'

const Apart = { small: 1, medium: 2, large: 3 }
const Even = 1

export default {
	name: 'swapSiblings',
	metric: 'siblingOrder',
	amount: size => Apart[size],
	apply(f, size, rng) {
		if (!f.declared) return null
		const d = derive(f)
		const rank = new Map(f.declared.nodes.map((id, i) => [id, i]))
		const degree = new Map()
		for (const e of d.edges) for (const k of [e.from, e.to]) if (k !== null) degree.set(k, (degree.get(k) ?? 0) + 1)
		const places = []
		for (const [, kids] of d.children) {
			const leaves = [...kids].filter(k => degree.get(k) === 1 && rank.has(f.nodes[k].id)).sort((a, b) => d.centres[a][d.cross] - d.centres[b][d.cross])
			const inOrder = leaves.every((k, i) => i === 0 || rank.get(f.nodes[leaves[i - 1]].id) < rank.get(f.nodes[k].id))
			if (!inOrder) continue
			const apart = size === 'large' ? Math.max(3, leaves.length - 1) : Apart[size]
			for (let i = 0; i + apart < leaves.length; i++) {
				if (size === 'large' && i > 0) break
				places.push([leaves[i], leaves[i + apart]])
			}
		}
		for (const [a, b] of rng.shuffle(places)) {
			// Two nodes of one size exchange places and nothing else moves: unequal ones would leave uneven gaps.
			if (Math.abs(f.nodes[a].box.w - f.nodes[b].box.w) > Even || Math.abs(f.nodes[a].box.h - f.nodes[b].box.h) > Even) continue
			const out = clone(f)
			const gap = d.centres[b][d.cross] - d.centres[a][d.cross]
			const ea = out.edges.find(e => e.from === a || e.to === a), eb = out.edges.find(e => e.from === b || e.to === b)
			// A label goes with its line, so the two lines carry a label each or none.
			if ((ea.label === null) !== (eb.label === null)) continue
			const sides = [a, b].map(k => [out.nodes[k].box[d.axis ? 'y' : 'x'], out.nodes[k].box[d.axis ? 'y' : 'x'] + out.nodes[k].box[d.axis ? 'h' : 'w']])
			placeNode(out, a, d.cross === 0 ? gap : 0, d.cross === 0 ? 0 : gap)
			placeNode(out, b, d.cross === 0 ? -gap : 0, d.cross === 0 ? 0 : -gap)
			const sameWay = (ea.to === a) === (eb.to === b)
			const [pa, pb] = [ea.pts, eb.pts]
			ea.pts = sameWay ? pb : [...pb].reverse()
			eb.pts = sameWay ? pa : [...pa].reverse()
			if (ea.label !== null) {
				const ca = centre(out.labels[ea.label].box), cb = centre(out.labels[eb.label].box)
				moveLabel(out, ea.label, cb[0] - ca[0], cb[1] - ca[1])
				moveLabel(out, eb.label, ca[0] - cb[0], ca[1] - cb[1])
			}
			// Each line now ends where the other node's side was, and goes on or stops short to reach its own node's side.
			let reached = true
			for (const [e, leaf, mine, other] of [[ea, a, sides[0], sides[1]], [eb, b, sides[1], sides[0]]]) {
				const which = e.to === leaf ? 1 : 0
				const end = e.pts[which ? e.pts.length - 1 : 0][d.axis]
				const by = Math.abs(end - other[0]) <= Math.abs(end - other[1]) ? mine[0] - other[0] : mine[1] - other[1]
				if (Math.abs(by) > 0.01) reached = moveEnd(out, e, which, d.axis ? [0, by] : [by, 0]) && reached
			}
			if (!reached) continue
			const clear = [a, b].every(k => out.nodes.every((n, i) => i === k || boxGap(n.box, out.nodes[k].box) >= 8))
			if (clear) return seal(out, { perturbation: 'swapSiblings', size, amount: Apart[size], px: Math.abs(gap), node: a, other: b, at: d.centres[a] })
		}
		return null
	},
}
