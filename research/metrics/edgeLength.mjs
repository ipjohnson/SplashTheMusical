// The mean length of an edge in units. The chosen drawing had the lower mean on 88 of 115 picks.
import { pointAt } from '../lib/geometry.mjs'

export default {
	name: 'edgeLength',
	question: 'Is it compact?',
	unit: 'units per edge',
	measure(f, d) {
		if (!d.edges.length) return { value: null, blame: [] }
		const longest = [...d.edges].sort((a, b) => b.length - a.length).slice(0, 3)
		return { value: d.edges.reduce((s, e) => s + e.length, 0) / d.edges.length / d.unit, blame: longest.map(e => ({ kind: 'edge', index: e.index, at: pointAt(e.pts, e.length / 2).at, amount: e.length / d.unit })) }
	},
}
