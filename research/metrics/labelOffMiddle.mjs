// How far a label's centre is from the middle of its own line, in units, as a mean over the labels. The chosen
// drawing had the lower mean on 54 of 74 picks.
import { centre, dist, pointAt } from '../lib/geometry.mjs'

export default {
	name: 'labelOffMiddle',
	question: 'Which line is this label on?',
	unit: 'units',
	firstRound: true,
	measure(f, d) {
		const blame = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e) return
			blame.push({ kind: 'label', index, at: centre(l.box), amount: dist(centre(l.box), pointAt(e.pts, e.length / 2).at) / d.unit })
		})
		if (!blame.length) return { value: null, blame: [] }
		return { value: blame.reduce((s, b) => s + b.amount, 0) / blame.length, blame: blame.filter(b => b.amount > 0.3).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
