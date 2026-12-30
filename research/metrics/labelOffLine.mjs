// How far a label's text is from its own line, in units, as a mean over the labels. 0 when the line passes through it.
// The text's box and not the label's, which an engine may pad.
import { inkOf } from '../lib/facts.mjs'
import { centre, sample, boxDist } from '../lib/geometry.mjs'

export default {
	name: 'labelOffLine',
	question: 'Which line is this label on?',
	unit: 'units',
	firstRound: true,
	measure(f, d) {
		const blame = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e) return
			const ink = inkOf(l)
			blame.push({ kind: 'label', index, at: centre(l.box), amount: Math.min(...sample(e.pts, 2).map(p => boxDist(p, ink))) / d.unit })
		})
		if (!blame.length) return { value: null, blame: [] }
		return { value: blame.reduce((s, b) => s + b.amount, 0) / blame.length, blame: blame.filter(b => b.amount > 0.1).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
