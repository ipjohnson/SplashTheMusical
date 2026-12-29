// Builds the pairs of a pick round from the facts of the working part of the corpus.
import { boxDist, grow, inBox, lineDist, sample, seeded } from './geometry.mjs'
import { inkOf } from './facts.mjs'
import { GraphTypes, manifest } from './paths.mjs'
import { check, metrics, perturbations, valueOf, values } from './registry.mjs'
import { Sizes } from './perturb.mjs'
import { Floor, Window, shownAt, sizeOf } from './shown.mjs'
import { factsOf, keep } from './store.mjs'

// A drawing with more edges than this cannot be compared at a glance.
const MaxEdges = 25
// The flaws in the order a round fills them, so that jogs and label placement come first when bases are few.
const Order = ['jog', 'labelSlide', 'labelOff', 'offCentre', 'swapSiblings']

const side = (f, origin) => ({ hash: f.hash, origin, flaws: f.flaws ?? [], faults: check(f).length, values: values(f) })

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

// A flaw at a size is in the round only with `perCell` pairs, so that the round can settle that size. `dropped` names
// the flaws and sizes that the bases could not fill.
export function buildRound({ seed, entrants, split = 'work', perCell = 8, trades = 0, naturals = 12, repeatShare = 0.1, window = Window }) {
	const rng = seeded(seed)
	const cases = manifest().filter(c => c.split === split && GraphTypes.includes(c.type))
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
	for (const c of cases) {
		for (const e of entrants) {
			const f = factsOf(e, c.case)
			if (!f || !f.graph || f.edges.length < 3 || f.edges.length > MaxEdges || seen.has(f.hash)) continue
			if (shown(f, f).scale < Floor.controlled || check(f).length) continue
			seen.add(f.hash)
			bases.push(f)
		}
	}
	const pairs = []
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
				pairs.push(pair)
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
		pairs.push({ kind: 'trade', case: base.case, perturbation: `${p.name}|${q.name}`, size: 'medium', shown: shown(a, b), clean: side(a, `flawed:${base.entrant}`), other: side(b, `flawed:${base.entrant}`) })
		made++
	}
	// Natural pairs: two entrants' drawings of one case that differ, first those where the first-round metrics
	// disagree about which is better.
	const first = metrics.filter(m => m.firstRound).map(m => m.name)
	const found = []
	for (const c of rng.shuffle(cases)) {
		const mine = entrants.map(e => factsOf(e, c.case)).filter(f => f && f.graph && f.edges.length >= 3 && f.edges.length <= MaxEdges)
		const options = []
		for (let i = 0; i < mine.length; i++) {
			for (let j = i + 1; j < mine.length; j++) {
				if (mine[i].hash === mine[j].hash || shown(mine[i], mine[j]).scale < Floor.natural) continue
				const va = values(mine[i]), vb = values(mine[j])
				const signs = first.map(m => va[m] === null || vb[m] === null ? 0 : Math.sign(vb[m] - va[m])).filter(s => s !== 0)
				options.push({ a: mine[i], b: mine[j], disagree: signs.includes(1) && signs.includes(-1), differ: signs.length })
			}
		}
		if (options.length) found.push(rng.shuffle(options).sort((x, y) => (y.disagree - x.disagree) || (y.differ - x.differ))[0])
	}
	found.sort((x, y) => (y.disagree - x.disagree) || (y.differ - x.differ))
	for (const n of found.slice(0, naturals)) {
		add(n.a)
		add(n.b)
		pairs.push({ kind: 'natural', case: n.a.case, perturbation: '', size: '', shown: shown(n.a, n.b), clean: side(n.a, `entrant:${n.a.entrant}`), other: side(n.b, `entrant:${n.b.entrant}`) })
	}
	// Sides by the seed, then the order, then one repeat in ten with the sides swapped, in the last third.
	const trials = rng.shuffle(pairs).map((p, i) => {
		const flip = rng() < 0.5
		const { clean, other, ...rest } = p
		return { id: `p${String(i + 1).padStart(3, '0')}`, ...rest, repeatOf: null, a: flip ? other : clean, b: flip ? clean : other }
	})
	const repeats = rng.shuffle(trials).slice(0, Math.round(trials.length * repeatShare)).map(t => ({ ...t, id: t.id + 'r', kind: t.kind, repeatOf: t.id, a: t.b, b: t.a }))
	const cut = Math.floor(trials.length * 2 / 3)
	const tail = rng.shuffle([...trials.slice(cut), ...repeats])
	return { trials: [...trials.slice(0, cut), ...tail], drawings, dropped, bases: bases.length }
}
