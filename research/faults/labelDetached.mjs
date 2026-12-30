// A label more than 20 px from its own line: the Detached of the C# fault check.
import { boxDist, centre, sample } from '../lib/geometry.mjs'

export default {
	name: 'labelDetached',
	graphOnly: true,
	check(f, d) {
		const found = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e) return
			const gap = Math.min(...sample(e.pts, 2).map(p => boxDist(p, l.box)))
			if (gap > 20) found.push({ kind: 'label', index, at: centre(l.box), detail: `'${l.texts[0]?.text.split('\n')[0] ?? ''}' by ${gap.toFixed(1)}` })
		})
		return found
	},
}
