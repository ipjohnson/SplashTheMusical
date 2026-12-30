// Slides a label along its own line, away from the middle by about 8%, 16% or 24% of the line's length. Its text keeps to
// one straight piece of its line, clear of the corners, the arrowheads, every other line and every group's border, and
// past a quarter of the line too few labels have that room.
import { derive, inkOf } from '../lib/facts.mjs'
import { boxOverlap, centre, grow, inBox, lineDist, pointAt, sample } from '../lib/geometry.mjs'
import { clone, moveLabel, seal } from '../lib/perturb.mjs'

// Each size tries its own share first, then its neighbours, because a label's box must find one straight piece of line.
const Share = { small: [0.08, 0.07, 0.09], medium: [0.16, 0.15, 0.17], large: [0.24, 0.23, 0.25, 0.22, 0.26] }
// An arrowhead's length and a little more, which a label's box stays clear of at each end of its line.
const Head = 13

export default {
	name: 'labelSlide',
	metric: 'labelOffMiddle',
	amount: size => Share[size][0],
	apply(f, size, rng) {
		const d = derive(f)
		const places = []
		f.labels.forEach((l, index) => {
			const e = d.edges.find(x => x.index === l.edge)
			if (!e || e.self || e.length < 2.5 * d.unit) return
			const c = centre(l.box)
			const near = lineDist(c, e.pts)
			// The label starts near the middle, within 6% of the line, and slides away from it by the whole share.
			const off = near.s - e.length / 2
			if (Math.abs(off) > 0.06 * e.length) return
			const tries = Share[size].flatMap(share => rng.shuffle([-1, 1]).filter(way => Math.abs(off) < 0.01 * e.length || way === Math.sign(off)).map(way => ({ share, way })))
			for (const { share, way } of tries) {
				const to = pointAt(e.pts, near.s + way * share * e.length).at
				const from = pointAt(e.pts, near.s).at
				const moved = { x: l.box.x + to[0] - from[0], y: l.box.y + to[1] - from[1], w: l.box.w, h: l.box.h }
				const hits = f.nodes.some(n => boxOverlap(grow(n.box, 3), moved) > 0) || f.labels.some((o, k) => k !== index && boxOverlap(grow(o.box, 3), moved) > 0)
				// plain.mjs draws a label on a white box. The box may cover one straight piece of its own line and nothing else:
				// no corner, no arrowhead and no other line, or the line would look broken.
				const ink = inkOf(l)
				const cover = grow({ x: ink.x + to[0] - from[0], y: ink.y + to[1] - from[1], w: ink.w, h: ink.h }, 4)
				// 10 px of straight line show past each end of the white box, so a corner does not look cut.
				const wide = grow(cover, 8)
				const around = []
				for (let at = 0; at <= e.length; at += 2) {
					const p = pointAt(e.pts, at).at
					if (inBox(p, wide)) around.push(p)
				}
				// The label stays whole inside or whole outside every group, or it would cut the group's border.
				const cut = f.groups.some(g => boxOverlap(g.box, cover) > 0 && !(cover.x >= g.box.x && cover.y >= g.box.y && cover.x + cover.w <= g.box.x + g.box.w && cover.y + cover.h <= g.box.y + g.box.h))
				const under = []
				for (let at = 0; at <= e.length; at += 2) {
					const p = pointAt(e.pts, at).at
					if (inBox(p, cover)) under.push({ p, at })
				}
				const straight = under.length > 0 && (Math.max(...around.map(p => p[0])) - Math.min(...around.map(p => p[0])) <= 1 || Math.max(...around.map(p => p[1])) - Math.min(...around.map(p => p[1])) <= 1)
				const ends = under.some(u => u.at < Head || u.at > e.length - Head)
				const others = d.edges.some(o => o.index !== e.index && sample(o.pts, 3).some(p => inBox(p, cover)))
				if (!straight || ends || others || cut) continue
				if (!hits) {
					places.push({ index, dx: to[0] - from[0], dy: to[1] - from[1], at: c, share, along: share * e.length })
					break
				}
			}
		})
		if (!places.length) return null
		const p = rng.pick(places)
		const out = clone(f)
		moveLabel(out, p.index, p.dx, p.dy)
		return seal(out, { perturbation: 'labelSlide', size, amount: p.share, px: p.along, label: p.index, at: [p.at[0] + p.dx, p.at[1] + p.dy] })
	},
}
