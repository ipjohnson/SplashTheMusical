// Two texts whose boxes cross. Each box is drawn in toward its centre by a fifth first, for the strip of a line box
// that holds no ink, as rule 2 of the C# fault check does.
import { boxOverlap, centre } from '../lib/geometry.mjs'

const ink = b => ({ x: b.x + b.w * 0.1, y: b.y + b.h * 0.1, w: b.w * 0.8, h: b.h * 0.8 })

export default {
	name: 'textOverlap',
	check(f) {
		const found = []
		for (let i = 0; i < f.texts.length; i++) {
			for (let j = i + 1; j < f.texts.length; j++) {
				const a = f.texts[i], b = f.texts[j]
				if (boxOverlap(ink(a.box), ink(b.box)) > 1) found.push({ kind: 'text', index: i, at: centre(b.box), detail: `'${a.text.split('\n')[0]}' / '${b.text.split('\n')[0]}'` })
			}
		}
		return found
	},
}
