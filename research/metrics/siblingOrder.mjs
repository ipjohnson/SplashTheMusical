// The share of sibling pairs drawn in the other order than the source declares them. Siblings are the children of one
// node, and the first declared is expected first across the flow: on the left of a flow down, on top of a flow right.
export function siblingPairs(f, d) {
	const rank = new Map((f.declared?.nodes ?? []).map((id, i) => [id, i]))
	const pairs = []
	for (const [p, kids] of d.children) {
		const known = [...kids].filter(k => rank.has(f.nodes[k].id))
		for (let i = 0; i < known.length; i++) {
			for (let j = i + 1; j < known.length; j++) {
				const [a, b] = rank.get(f.nodes[known[i]].id) < rank.get(f.nodes[known[j]].id) ? [known[i], known[j]] : [known[j], known[i]]
				const gap = d.centres[b][d.cross] - d.centres[a][d.cross]
				if (Math.abs(gap) > 1) pairs.push({ parent: p, first: a, second: b, swapped: gap < 0 })
			}
		}
	}
	return pairs
}

export default {
	name: 'siblingOrder',
	question: 'Is it in the order I wrote it?',
	unit: 'share of sibling pairs',
	firstRound: true,
	measure(f, d) {
		const pairs = siblingPairs(f, d)
		if (!pairs.length) return { value: null, blame: [] }
		const swapped = pairs.filter(p => p.swapped)
		return { value: swapped.length / pairs.length, blame: swapped.slice(0, 8).map(p => ({ kind: 'node', index: p.second, at: d.centres[p.second], amount: 1 })) }
	},
}
