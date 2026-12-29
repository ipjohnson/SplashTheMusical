// closeParallel for the pairs of lines that share a node, counted only 0.6 units or more from that node.
import { closeRuns } from './closeParallel.mjs'

export default {
	name: 'closeParallelShared',
	question: 'Which line goes where?',
	unit: 'pairs per edge',
	measure(f, d) {
		if (d.edges.length < 2) return { value: null, blame: [] }
		const found = closeRuns(f, d, true)
		return { value: found.length / d.edges.length, blame: found.slice(0, 20) }
	},
}
