// Two nodes, two labels, or a label and a node whose boxes reach more than 1 px into each other.
import { boxOverlap, centre } from '../lib/geometry.mjs'

export default {
	name: 'overlap',
	graphOnly: true,
	check(f) {
		const parts = [...f.nodes.map((n, index) => ({ kind: 'node', index, box: n.box, name: n.id })), ...f.labels.map((l, index) => ({ kind: 'label', index, box: l.box, name: l.texts[0]?.text.split('\n')[0] ?? '' }))]
		const found = []
		for (let i = 0; i < parts.length; i++) {
			for (let j = i + 1; j < parts.length; j++) {
				const a = parts[i], b = parts[j], reach = boxOverlap(a.box, b.box)
				if (reach <= 1) continue
				const c = centre(b.box)
				found.push({ kind: b.kind, index: b.index, at: [Math.max(a.box.x, Math.min(a.box.x + a.box.w, c[0])), Math.max(a.box.y, Math.min(a.box.y + a.box.h, c[1]))], detail: `${a.kind} '${a.name}' / ${b.kind} '${b.name}' by ${reach.toFixed(1)}` })
			}
		}
		return found
	},
}
