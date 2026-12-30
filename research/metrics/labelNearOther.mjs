// Whether a label could be read as another line's: own / (own + other), where own is the distance from the label's
// centre to its own line and other the distance to the nearest other line, each with one px added. 0 is a label on
// its line with no other line near, 0.5 a label as near another line as its own. A mean over the labels of a drawing
// with two edges or more.
import { centre, lineDist } from '../lib/geometry.mjs'

export default {
	name: 'labelNearOther',
	question: 'Which line is this label on?',
	unit: 'share',
	measure(f, d) {
		const blame = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e || d.edges.length < 2) return
			const c = centre(l.box)
			const own = lineDist(c, e.pts).d + 1
			const other = Math.min(...d.edges.filter(x => x !== e).map(x => lineDist(c, x.pts).d)) + 1
			blame.push({ kind: 'label', index, at: c, amount: own / (own + other) })
		})
		if (!blame.length) return { value: null, blame: [] }
		return { value: blame.reduce((s, b) => s + b.amount, 0) / blame.length, blame: blame.filter(b => b.amount > 0.3).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
