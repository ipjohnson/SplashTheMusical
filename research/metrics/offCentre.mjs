// How far a node with two children or more is from the middle of its children across the flow, in units, and the same
// for a node with two parents or more. A mean over those nodes. The first working definition of "balanced".
export function families(d) {
	const out = []
	for (const [p, kids] of d.children) if (kids.size >= 2) out.push({ node: p, others: [...kids], role: 'parent' })
	for (const [c, ps] of d.parents) if (ps.size >= 2) out.push({ node: c, others: [...ps], role: 'child' })
	return out
}

export default {
	name: 'offCentre',
	question: 'Is it balanced?',
	unit: 'units',
	firstRound: true,
	measure(f, d) {
		const blame = families(d).map(fam => {
			const cs = fam.others.map(k => d.centres[k][d.cross])
			return { kind: 'node', index: fam.node, at: d.centres[fam.node], amount: Math.abs(d.centres[fam.node][d.cross] - (Math.min(...cs) + Math.max(...cs)) / 2) / d.unit }
		})
		if (!blame.length) return { value: null, blame: [] }
		return { value: blame.reduce((s, b) => s + b.amount, 0) / blame.length, blame: blame.filter(b => b.amount > 0.1).sort((a, b) => b.amount - a.amount).slice(0, 5) }
	},
}
