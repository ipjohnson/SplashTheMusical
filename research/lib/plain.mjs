// Draws facts in one neutral style, so that a pair of drawings shows where things are and not who drew them:
// one stroke, one fill, one font, one arrowhead. Looks are left out on purpose.
import { bounds, inkOf } from './facts.mjs'
import { grow } from './geometry.mjs'
import { Pad } from './shown.mjs'

const esc = s => s.replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('>', '&gt;').replaceAll('"', '&quot;')
const n = v => Math.round(v * 10) / 10
const Font = 'Helvetica, Arial, sans-serif'
const Ink = '#222', Faint = '#8a8a8a'

// A text's lines, wrapped again where a line is wider than its box in this font.
function lines(t, size) {
	const out = []
	for (const line of t.text.split('\n')) {
		const fits = Math.max(4, Math.floor(t.box.w / (size * 0.5)))
		if (line.length <= fits || !line.includes(' ')) {
			out.push(line)
			continue
		}
		let run = ''
		for (const word of line.split(' ')) {
			if (run && (run + ' ' + word).length > fits) {
				out.push(run)
				run = word
			} else run = run ? run + ' ' + word : word
		}
		if (run) out.push(run)
	}
	return out
}

// Helvetica's advance widths in thousandths of an em, from the space to the tilde.
const Widths = [278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278, 556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
	1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778, 667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
	333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556, 556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584]
const sized = t => Math.min(16, Math.max(9, t.size || 14)) * 0.9

function text(t, fill = Ink) {
	const size = sized(t)
	const ls = lines(t, size)
	const cx = t.box.x + t.box.w / 2, cy = t.box.y + t.box.h / 2
	const top = cy - (ls.length - 1) * size * 0.6
	return ls.map((l, i) => `<text x="${n(cx)}" y="${n(top + i * size * 1.2)}" font-size="${n(size)}" fill="${fill}" text-anchor="middle" dominant-baseline="central">${esc(l)}</text>`).join('')
}

// The box that the glyphs of a text fill on the page, which is narrower than the text's box in the facts wherever the
// engine's font is wider than this one. Null for a text of more than one line or with a character outside `Widths`.
// The heights are this font's around a line's centre: capitals reach 0.37 em above it, the baseline is 0.36 em below
// and a descender reaches 0.57 em below.
export function glyphs(t) {
	const size = sized(t), ls = lines(t, size)
	if (ls.length !== 1) return null
	let ems = 0
	for (const ch of ls[0]) {
		const code = ch.codePointAt(0)
		if (code < 32 || code > 126) return null
		ems += Widths[code - 32] / 1000
	}
	const cx = t.box.x + t.box.w / 2, cy = t.box.y + t.box.h / 2
	const below = [...'gjpqy,;()[]{}|_'].some(ch => ls[0].includes(ch)) ? 0.57 : 0.36
	return { x: cx - ems * size / 2, y: cy - 0.37 * size, w: ems * size, h: (0.37 + below) * size }
}

// A label's text as the page shows it: its glyphs where they are known, and the facts' box of a text where not.
export function shownInk(l) {
	const boxes = l.texts.map(t => glyphs(t) ?? t.box)
	if (!boxes.length) return inkOf(l)
	const x = Math.min(...boxes.map(b => b.x)), y = Math.min(...boxes.map(b => b.y))
	return { x, y, w: Math.max(...boxes.map(b => b.x + b.w)) - x, h: Math.max(...boxes.map(b => b.y + b.h)) - y }
}

function head(tip, from) {
	const d = Math.hypot(tip[0] - from[0], tip[1] - from[1]) || 1
	const u = [(tip[0] - from[0]) / d, (tip[1] - from[1]) / d]
	const back = [tip[0] - u[0] * 9, tip[1] - u[1] * 9]
	return `<polygon points="${n(tip[0])},${n(tip[1])} ${n(back[0] - u[1] * 4)},${n(back[1] + u[0] * 4)} ${n(back[0] + u[1] * 4)},${n(back[1] - u[0] * 4)}" fill="${Ink}"/>`
}

// The SVG text of facts. `marks` are { at, label, colour } spots drawn over the drawing, for the report.
export function plain(f, { marks = [], id = '' } = {}) {
	const b = f.graph ? bounds(f) : f.canvas
	const pad = Pad
	const view = `${n(b.x - pad)} ${n(b.y - pad)} ${n(b.w + 2 * pad)} ${n(b.h + 2 * pad)}`
	const out = [`<svg xmlns="http://www.w3.org/2000/svg" viewBox="${view}" width="${n(b.w + 2 * pad)}" height="${n(b.h + 2 * pad)}" font-family="${Font}"${id ? ` data-drawing="${id}"` : ''}>`, `<rect x="${n(b.x - pad)}" y="${n(b.y - pad)}" width="${n(b.w + 2 * pad)}" height="${n(b.h + 2 * pad)}" fill="#fff"/>`]
	// Larger groups first, so a group inside another is drawn over it.
	for (const g of [...f.groups].sort((a, c) => c.box.w * c.box.h - a.box.w * a.box.h)) {
		out.push(`<rect x="${n(g.box.x)}" y="${n(g.box.y)}" width="${n(g.box.w)}" height="${n(g.box.h)}" fill="#000" fill-opacity="0.035" stroke="${Faint}" stroke-width="1"/>`)
	}
	for (const g of f.groups) if (g.title) out.push(text(g.title, '#555'))
	for (const e of f.edges) {
		if (e.invisible) continue
		out.push(`<path d="M${e.pts.map(p => `${n(p[0])},${n(p[1])}`).join('L')}" fill="none" stroke="${Ink}" stroke-width="1.3" stroke-linejoin="round"/>`)
		if (e.arrowEnd) out.push(head(e.pts[e.pts.length - 1], e.pts[e.pts.length - 2]))
		if (e.arrowStart) out.push(head(e.pts[0], e.pts[1]))
	}
	for (const node of f.nodes) {
		out.push(`<polygon points="${node.outline.map(p => `${n(p[0])},${n(p[1])}`).join(' ')}" fill="#fff" stroke="${Ink}" stroke-width="1.3" stroke-linejoin="round"/>`)
		for (const t of node.texts) out.push(text(t))
	}
	for (const l of f.labels) {
		const b = grow(shownInk(l), 2)
		out.push(`<rect x="${n(b.x)}" y="${n(b.y)}" width="${n(b.w)}" height="${n(b.h)}" fill="#fff" fill-opacity="0.85"/>`)
		for (const t of l.texts) out.push(text(t, '#444'))
	}
	if (!f.graph) for (const t of f.texts) out.push(text(t))
	for (const m of marks) {
		const colour = m.colour ?? '#d00'
		out.push(`<g><title>${esc(m.label ?? '')}</title><circle cx="${n(m.at[0])}" cy="${n(m.at[1])}" r="11" fill="${colour}" fill-opacity="0.12" stroke="${colour}" stroke-width="2"/></g>`)
	}
	out.push('</svg>')
	return out.join('')
}
