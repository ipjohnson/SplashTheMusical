// A node's text that reaches outside the node's box by more than 2 px, or a group's title outside the group.
import { centre } from '../lib/geometry.mjs'

const over = (outer, inner) => Math.max(outer.x - inner.x, outer.y - inner.y, inner.x + inner.w - outer.x - outer.w, inner.y + inner.h - outer.y - outer.h)

export default {
	name: 'textClipped',
	graphOnly: true,
	check(f) {
		const found = []
		f.nodes.forEach((n, index) => {
			for (const t of n.texts) if (over(n.box, t.box) > 2) found.push({ kind: 'node', index, at: centre(t.box), detail: `'${t.text.split('\n')[0]}' by ${over(n.box, t.box).toFixed(1)}` })
		})
		f.groups.forEach((g, index) => {
			if (g.title && over(g.box, g.title.box) > 2) found.push({ kind: 'group', index, at: centre(g.title.box), detail: `title '${g.title.text.split('\n')[0]}' by ${over(g.box, g.title.box).toFixed(1)}` })
		})
		return found
	},
}
