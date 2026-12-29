// How far a node's only child, whose only parent it is, sits from it across the flow, in units. A mean over those links.
export default {
	name: 'chainOff',
	question: 'Is it balanced?',
	unit: 'units',
	measure(f, d) {
		const blame = []
		for (const [p, kids] of d.children) {
			if (kids.size !== 1) continue
			const [c] = kids
			if (d.parents.get(c).size !== 1) continue
			blame.push({ kind: 'node', index: c, at: d.centres[c], amount: Math.abs(d.centres[p][d.cross] - d.centres[c][d.cross]) / d.unit })
		}
		if (!blame.length) return { value: null, blame: [] }
		return { value: blame.reduce((s, b) => s + b.amount, 0) / blame.length, blame: blame.filter(b => b.amount > 0.05).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
