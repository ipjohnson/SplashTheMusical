// Every node centre mirrored across the middle of the drawing, and how far the mirror image is from the nearest node
// centre, in units, as a mean. The measures spike's reading of symmetry, which showed no side on the picks of 2026-12-23.
import { dist } from '../lib/geometry.mjs'

export default {
	name: 'mirrorOff',
	question: 'Is it balanced?',
	unit: 'units',
	measure(f, d) {
		if (f.nodes.length < 2) return { value: null, blame: [] }
		const k = d.cross, size = k === 0 ? 'w' : 'h', lead = k === 0 ? 'x' : 'y'
		const lo = Math.min(...f.nodes.map(n => n.box[lead])), hi = Math.max(...f.nodes.map(n => n.box[lead] + n.box[size]))
		const blame = d.centres.map((c, index) => {
			const m = [...c]
			m[k] = lo + hi - c[k]
			return { kind: 'node', index, at: c, amount: Math.min(...d.centres.map(o => dist(m, o))) / d.unit }
		})
		return { value: blame.reduce((s, b) => s + b.amount, 0) / blame.length, blame: blame.filter(b => b.amount > 0.5).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
