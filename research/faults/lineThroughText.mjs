// A line that passes through the label of another edge or the title of a group, for 3 px or more inside the text's box.
import { inBox, sample } from '../lib/geometry.mjs'

export default {
	name: 'lineThroughText',
	graphOnly: true,
	check(f, d) {
		const found = []
		for (const e of d.edges) {
			const pts = sample(e.pts, 1)
			f.texts.forEach(t => {
				if (t.owner === 'node' || t.owner === 'other' || (t.owner === 'label' && f.labels[t.index].edge === e.index)) return
				const inside = pts.filter(p => inBox(p, t.box, 1.5))
				if (inside.length >= 3) found.push({ kind: 'edge', index: e.index, at: inside[Math.floor(inside.length / 2)], detail: `edge ${e.id || e.index} / ${t.owner} text '${t.text.split('\n')[0]}'` })
			})
		}
		return found
	},
}
