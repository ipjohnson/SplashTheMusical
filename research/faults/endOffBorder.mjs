// A line's end that is on no node and more than 5 px from every group's border: the EndTolerance of the C# fault check.
export default {
	name: 'endOffBorder',
	graphOnly: true,
	check(f, d) {
		const border = (p, b) => {
			const inside = p[0] >= b.x && p[0] <= b.x + b.w && p[1] >= b.y && p[1] <= b.y + b.h
			if (inside) return Math.min(p[0] - b.x, b.x + b.w - p[0], p[1] - b.y, b.y + b.h - p[1])
			return Math.hypot(Math.max(b.x - p[0], 0, p[0] - b.x - b.w), Math.max(b.y - p[1], 0, p[1] - b.y - b.h))
		}
		const found = []
		for (const e of d.edges) {
			for (const [end, p] of [[e.from, e.pts[0]], [e.to, e.pts[e.pts.length - 1]]]) {
				if (end !== null || f.groups.some(g => border(p, g.box) <= 5 + 16)) continue
				found.push({ kind: 'edge', index: e.index, at: p, detail: `edge ${e.id || e.index}` })
			}
		}
		return found
	},
}
