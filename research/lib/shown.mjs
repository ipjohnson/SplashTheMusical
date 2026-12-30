// How the pick page lays a pair out, and at what scale it shows it: 1 is one px of the window for one px of the
// drawing, and a pair is never shown larger. The page calls shownAt with its own window, and the round builder with
// the window a round is built for, so pick-page.mjs writes this function into the page as it stands here.
import { bounds } from './facts.mjs'

// The window a round is built for.
export const Window = { w: 1440, h: 900 }
// The least scale a pair may be shown at in that window. A flaw of 3 px must stay about 3 px. Two whole drawings
// that visibly differ are told apart at half size: round 2 was built at 0.5 and each of its 33 picks chose a side.
export const Floor = { controlled: 0.9, trade: 0.9, natural: 0.5 }
// plain.mjs draws this much white around a drawing.
export const Pad = 14

// The page's own parts: a header of 40 px, the "no preference" bar of 28 px, 10 px around the pair and between its
// sides, 18 px of border and padding on each side, and 26 px for a side's letter, above the drawing when the sides
// are beside each other and left of it when one is above the other.
export function shownAt(a, b, window) {
	const w = window.w - 20, h = window.h - 40 - 28 - 20
	const fit = (bw, bh) => Math.min(1, bw / a.w, bw / b.w, bh / a.h, bh / b.h)
	const side = fit((w - 10) / 2 - 18, h - 18 - 26)
	const stack = fit(w - 18 - 26, (h - 10) / 2 - 18)
	return stack > side + 1e-9 ? { layout: 'stack', scale: stack } : { layout: 'side', scale: side }
}

export function sizeOf(f) {
	const b = f.graph ? bounds(f) : f.canvas
	return { w: b.w + 2 * Pad, h: b.h + 2 * Pad }
}
