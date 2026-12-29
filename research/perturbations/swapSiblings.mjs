// Puts siblings out of the order the source declares. The siblings are leaves of one parent drawn in declared order:
// small swaps two neighbours, medium swaps two with one between them, and large swaps the first and the last of four
// or more. A swapped node takes the other's place across the flow, and its line follows it. The two lines also
// swap their ends at the parent, so that they do not cross each other, and a swap that changes the count of
// crossings is not used: the pair is to show order alone.
import { derive } from '../lib/facts.mjs'
import { boxGap } from '../lib/geometry.mjs'
import { crossingsOf } from '../metrics/crossings.mjs'
import { clone, moveEnd, moveNode, seal } from '../lib/perturb.mjs'

const Apart = { small: 1, medium: 2, large: 3 }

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
			const out = clone(f)
			const gap = d.centres[b][d.cross] - d.centres[a][d.cross]
			moveNode(out, a, d.cross === 0 ? gap : 0, d.cross === 0 ? 0 : gap)
			moveNode(out, b, d.cross === 0 ? -gap : 0, d.cross === 0 ? 0 : -gap)
			const ea = out.edges.find(e => e.from === a || e.to === a), eb = out.edges.find(e => e.from === b || e.to === b)
			const far = (e, leaf) => e.from === leaf ? e.pts.length - 1 : 0
			const pa = ea.pts[far(ea, a)], pb = eb.pts[far(eb, b)]
			moveEnd(out, ea, far(ea, a) === 0 ? 0 : 1, [pb[0] - pa[0], pb[1] - pa[1]], d.axis)
			moveEnd(out, eb, far(eb, b) === 0 ? 0 : 1, [pa[0] - pb[0], pa[1] - pb[1]], d.axis)
			const clear = [a, b].every(k => out.nodes.every((n, i) => i === k || boxGap(n.box, out.nodes[k].box) >= 8))
			if (clear && crossingsOf(out, derive(out)).length === crossingsOf(f, d).length) return seal(out, { perturbation: 'swapSiblings', size, amount: Apart[size], node: a, other: b, at: d.centres[a] })
		}
		return null
	},
}
