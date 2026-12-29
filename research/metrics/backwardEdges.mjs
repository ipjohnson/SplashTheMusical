// The share of edges whose arrow points against the flow of the drawing.
import { pointAt } from '../lib/geometry.mjs'

export default {
	name: 'backwardEdges',
	question: 'Is it in the order I wrote it?',
	unit: 'share of edges',
	measure(f, d) {
		const joined = d.edges.filter(e => e.from !== null && e.to !== null && !e.self)
		if (!joined.length) return { value: null, blame: [] }
		const back = joined.filter(e => d.sign * (d.centres[e.to][d.axis] - d.centres[e.from][d.axis]) < -1)
		return { value: back.length / joined.length, blame: back.map(e => ({ kind: 'edge', index: e.index, at: pointAt(e.pts, e.length / 2).at, amount: 1 })) }
	},
}
