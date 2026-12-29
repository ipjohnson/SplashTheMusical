// A text that reaches outside the canvas, by more than half a px.
import { centre } from '../lib/geometry.mjs'

export default {
	name: 'textOffCanvas',
	check(f) {
		const c = f.canvas, found = []
		f.texts.forEach((t, index) => {
			const over = Math.max(c.x - t.box.x, c.y - t.box.y, t.box.x + t.box.w - c.x - c.w, t.box.y + t.box.h - c.y - c.h)
			if (over > 0.5) found.push({ kind: 'text', index, at: centre(t.box), detail: `'${t.text.split('\n')[0]}' by ${over.toFixed(1)}` })
		})
		return found
	},
}
