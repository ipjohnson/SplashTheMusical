// Builds the pairs of a pick round from the facts of the working part of the corpus: two entrants' drawings of one
// case that visibly differ, and, when asked for, one drawing against a copy with one flaw.
import { boxDist, centre, grow, inBox, lineDist, sample, seeded } from './geometry.mjs'
import { inkOf } from './facts.mjs'
import { GraphTypes, manifest } from './paths.mjs'
import { check, perturbations, valueOf, values } from './registry.mjs'
import { Sizes } from './perturb.mjs'
import { lineStyle } from './route.mjs'
import { Floor, Window, shownAt, sizeOf } from './shown.mjs'
import { factsOf, keep } from './store.mjs'

// A drawing with more edges than this cannot be compared at a glance, flaw against no flaw.
const MaxEdges = 25
// Two whole drawings of one case are compared with 4 to 80 edges: fewer leaves little to differ, and the window's
// least scale bounds the rest.
const NaturalEdges = [4, 80]
// A natural pair is used when its nodes are this far from each other's places on the screen, in px. Round 1's pairs
// differed by one flaw of 3 to 60 px and 8 of its 15 picks saw no difference. Round 2's pairs passed this rule and all
// of its 33 picks chose a side.
export const LeastMoved = 30
// The flaws in the order a round fills them, so that jogs and label placement come first when bases are few.
const Order = ['jog', 'labelSlide', 'labelOff', 'offCentre', 'swapSiblings']

const side = (f, origin) => ({ hash: f.hash, origin, flaws: f.flaws ?? [], faults: check(f).length, lines: lineStyle(f), values: values(f) })

// How many times a line passes under a text that is not its own: an edge's label, a group's title or a loose text.
// plain.mjs draws a label on a white box, so a line under one looks broken.
function covered(f) {
	const boxes = [...f.labels.map((l, i) => ({ box: inkOf(l), label: i })), ...f.groups.filter(g => g.title).map(g => ({ box: g.title.box })), ...f.texts.filter(t => t.owner === 'other').map(t => ({ box: t.box }))]
	let n = 0
	for (const e of f.edges) {
		if (e.invisible) continue
		const pts = sample(e.pts, 3)
		for (const b of boxes) if (b.label !== e.label && pts.some(p => inBox(p, grow(b.box, 4)))) n++
	}
	return n
}

// How much of the lines of `changed` lies on top of another line, in px: two lines within 1.5 px of each other read
// as one line with a branch.
function onTop(f, changed) {
	let sum = 0
	for (const i of changed) {
		if (f.edges[i].invisible) continue
		const pts = sample(f.edges[i].pts, 2)
		f.edges.forEach((o, j) => {
			if (j === i || o.invisible) return
			sum += 2 * pts.filter(p => lineDist(p, o.pts).d < 1.5).length
		})
	}
	return sum
}

// How near the lines of `changed` come to a node that is not their end, in px.
function nodeGap(f, changed) {
	let least = Infinity
	for (const i of changed) {
		const e = f.edges[i]
		if (e.invisible) continue
		const pts = sample(e.pts, 3)
		f.nodes.forEach((n, k) => {
			if (k !== e.from && k !== e.to) for (const p of pts) least = Math.min(least, boxDist(p, n.box))
		})
	}
	return least
}

// The metrics a flaw must not make worse unless it is their own, so that a pair shows one flaw.
const Held = ['crossings', 'closeParallel', 'closeParallelShared', 'jogs']

// A perturbed copy is kept when its own metric got worse, and it adds no fault, no crossing, no jog, no line close
// beside another, on top of another or hard by a node, and no line under a text.
function flawed(base, p, size, rng) {
	const copy = p.apply(base, size, rng)
	if (!copy || copy.hash === base.hash) return null
	const before = valueOf(base, p.metric) ?? 0, after = valueOf(copy, p.metric)
	if (after === null || after <= before + 1e-6) return null
	if (Held.some(m => m !== p.metric && (valueOf(copy, m) ?? 0) > (valueOf(base, m) ?? 0) + 1e-9)) return null
	if (covered(copy) > covered(base)) return null
	const changed = base.edges.map((e, i) => i).filter(i => JSON.stringify(base.edges[i].pts) !== JSON.stringify(copy.edges[i].pts))
	if (changed.length && onTop(copy, changed) > onTop(base, changed) + 4) return null
	// A changed line keeps 12 px from every node that is not its end, or the gap it had where that was less.
	if (changed.length && nodeGap(copy, changed) < Math.min(12, nodeGap(base, changed)) - 0.5) return null
	return check(copy).length > check(base).length ? null : copy
}

// How far the nodes of one drawing are from their places in the other, as a mean in px of the drawings, once the two
// drawings' middles are aligned. Nodes are matched by id, and by their text where the ids match under four fifths of
// them. A node whose id or text another node of its drawing shares is left out. Null when too few nodes match to say.
export function moved(a, b) {
	const text = n => n.texts.map(t => t.text).join('\n')
	const match = key => {
		const ka = a.nodes.map(key), kb = b.nodes.map(key)
		const once = (keys, k) => k !== '' && keys.indexOf(k) === keys.lastIndexOf(k)
		const found = []
		ka.forEach((k, i) => {
			const j = kb.indexOf(k)
			if (j >= 0 && once(ka, k) && once(kb, k)) found.push([centre(a.nodes[i].box), centre(b.nodes[j].box)])
		})
		return found
	}
	let found = match(n => n.id ?? '')
	if (found.length < a.nodes.length * 0.8) found = match(text)
	if (found.length < 2 || found.length < Math.max(a.nodes.length, b.nodes.length) * 0.8) return null
	const mid = k => [0, 1].map(i => found.reduce((sum, p) => sum + p[k][i], 0) / found.length)
	const [ma, mb] = [mid(0), mid(1)]
	return found.reduce((sum, [p, q]) => sum + Math.hypot(p[0] - ma[0] - q[0] + mb[0], p[1] - ma[1] - q[1] + mb[1]), 0) / found.length
}

// An engine that does not read a label's markup draws it as text, such as <p>, and the pair then shows whose it is.
const markup = f => [...f.nodes.flatMap(n => n.texts), ...f.labels.flatMap(l => l.texts), ...f.groups.flatMap(g => g.title ? [g.title] : [])].some(t => /<\/?[a-z][a-z0-9]*[ >\/]/i.test(t.text))

// Natural pairs: two entrants' drawings of one case that visibly differ. Each case gives one pair. The entrant pairs
// take turns, each giving a pair of a case not yet used in the seed's order, so each has its share of the round
// while its cases last. The pairs with the most movement are not preferred: they are the largest drawings at the
// least scale.
function naturalPairs({ cases, pairs, count, window, least, rng, shown }) {
	const lists = pairs.map(([x, y]) => {
		const list = []
		for (const c of cases) {
			const a = factsOf(x, c.case), b = factsOf(y, c.case)
			if (!a?.graph || !b?.graph || a.hash === b.hash) continue
			if ([a, b].some(f => f.edges.length < NaturalEdges[0] || f.edges.length > NaturalEdges[1] || markup(f))) continue
			const s = shown(a, b)
			if (s.scale < Floor.natural) continue
			const d = moved(a, b)
			if (d === null || d * s.scale < least) continue
			list.push({ a, b, shown: s, moved: Math.round(d * s.scale * 10) / 10 })
		}
		return rng.shuffle(list)
	})
	const could = lists.map(l => l.length)
	const used = new Set()
	const found = []
	for (let turn = 0; found.length < count && lists.some(l => l.length); turn++) {
		const list = lists[turn % lists.length]
		while (list.length && used.has(list[0].a.case)) list.shift()
		const next = list.shift()
		if (!next) continue
		used.add(next.a.case)
		found.push(next)
	}
	return { found, shares: pairs.map((pair, i) => ({ pair, could: could[i], used: found.filter(n => n.a.entrant === pair[0] && n.b.entrant === pair[1]).length })) }
}

// A round is natural pairs unless `perCell` asks for controlled ones. `pairs` names the entrant pairs to set against
// each other, every two of `entrants` when left out. A flaw at a size is in the round only with `perCell` pairs, so
// that the round can settle that size, and `dropped` names the flaws and sizes that the bases could not fill.
// `repeats` pairs are shown twice, 4 of a round of natural pairs and one in ten of a round with controlled ones.
export function buildRound({ seed, entrants, pairs = null, split = 'work', perCell = 0, trades = 0, naturals = 30, repeats = null, window = Window, least = LeastMoved }) {
	const rng = seeded(seed)
	const cases = manifest().filter(c => c.split === split && GraphTypes.includes(c.type))
	pairs ??= entrants.flatMap((x, i) => entrants.slice(i + 1).map(y => [x, y]))
	const drawings = new Map()
	const add = f => {
		drawings.set(f.hash, f)
		keep(f)
	}
	const shown = (a, b) => {
		const s = shownAt(sizeOf(a), sizeOf(b), window)
		return { layout: s.layout, scale: Math.round(s.scale * 1000) / 1000 }
	}
	// Bases: every drawing of a case with no fault that the window shows near full size. Two entrants' equal drawings
	// are one base.
	const bases = []
	const seen = new Set()
	for (const c of perCell || trades ? cases : []) {
		for (const e of entrants) {
			const f = factsOf(e, c.case)
			if (!f || !f.graph || f.edges.length < 3 || f.edges.length > MaxEdges || seen.has(f.hash)) continue
			if (shown(f, f).scale < Floor.controlled || check(f).length) continue
			seen.add(f.hash)
			bases.push(f)
		}
	}
	const pairs_ = []
	const dropped = []
	const ordered = [...perturbations].sort((a, b) => (Order.indexOf(a.name) + 1 || 99) - (Order.indexOf(b.name) + 1 || 99))
	for (const p of ordered) {
		for (const size of Sizes) {
			const mine = []
			const made = new Set()
			// Each flaw and size has a generator of its own, so a change to one perturbation leaves the other cells' pairs
			// as they were. Each base gives one pair. Where that leaves the cell short, a base gives another with the flaw
			// at another place.
			const own = seeded(`${seed}:${p.name}:${size}`)
			for (let pass = 0; pass < 8 && mine.length < perCell; pass++) {
				for (const base of own.shuffle(bases)) {
					if (mine.length >= perCell) break
					const copy = flawed(base, p, size, own)
					if (!copy || made.has(copy.hash) || shown(base, copy).scale < Floor.controlled) continue
					made.add(copy.hash)
					mine.push({ kind: 'controlled', case: base.case, perturbation: p.name, size, shown: shown(base, copy), clean: side(base, `base:${base.entrant}`), other: side(copy, `flawed:${base.entrant}`), facts: [base, copy] })
				}
			}
			if (mine.length < perCell) {
				dropped.push({ perturbation: p.name, size, why: `${mine.length} of ${perCell} pairs` })
				continue
			}
			for (const { facts, ...pair } of mine) {
				facts.forEach(add)
				pairs_.push(pair)
			}
		}
	}
	// Trade pairs: one base, a different medium flaw on each side.
	let made = 0
	for (const base of rng.shuffle(bases).slice(0, 150)) {
		if (made >= trades) break
		const [p, q] = rng.shuffle(perturbations)
		const a = flawed(base, p, 'medium', rng), b = flawed(base, q, 'medium', rng)
		if (!a || !b || shown(a, b).scale < Floor.trade) continue
		add(a)
		add(b)
		pairs_.push({ kind: 'trade', case: base.case, perturbation: `${p.name}|${q.name}`, size: 'medium', shown: shown(a, b), clean: side(a, `flawed:${base.entrant}`), other: side(b, `flawed:${base.entrant}`) })
		made++
	}
	const natural = naturalPairs({ cases, pairs, count: naturals, window, least, rng, shown })
	for (const n of natural.found) {
		add(n.a)
		add(n.b)
		pairs_.push({ kind: 'natural', case: n.a.case, perturbation: '', size: '', shown: n.shown, moved: n.moved, clean: side(n.a, `entrant:${n.a.entrant}`), other: side(n.b, `entrant:${n.b.entrant}`) })
	}
	// Sides by the seed, then the order, then the repeats with the sides swapped: pairs of the first two thirds, shown
	// again in the last third.
	const trials = rng.shuffle(pairs_).map((p, i) => {
		const flip = rng() < 0.5
		const { clean, other, ...rest } = p
		return { id: `p${String(i + 1).padStart(3, '0')}`, ...rest, repeatOf: null, a: flip ? other : clean, b: flip ? clean : other }
	})
	const cut = Math.floor(trials.length * 2 / 3)
	const again = rng.shuffle(trials.slice(0, cut)).slice(0, repeats ?? (perCell ? Math.round(trials.length / 10) : 4)).map(t => ({ ...t, id: t.id + 'r', repeatOf: t.id, a: t.b, b: t.a }))
	const tail = rng.shuffle([...trials.slice(cut), ...again])
	return { trials: [...trials.slice(0, cut), ...tail], drawings, dropped, bases: bases.length, shares: natural.shares }
}
