// Builds the pairs of a pick round from the facts of the working part of the corpus.
import { seeded } from './geometry.mjs'
import { GraphTypes, manifest } from './paths.mjs'
import { check, metrics, perturbations, valueOf, values } from './registry.mjs'
import { Sizes } from './perturb.mjs'
import { factsOf, keep } from './store.mjs'

// A drawing larger than this on a side, or with more edges, cannot be read at the size of half a screen.
const MaxSide = 1600, MaxEdges = 25

const side = (f, origin) => ({ hash: f.hash, origin, flaws: f.flaws ?? [], faults: check(f).length, values: values(f) })

// A perturbed copy is kept when it adds no fault and its own metric got worse.
function flawed(base, p, size, rng) {
	const copy = p.apply(base, size, rng)
	if (!copy || copy.hash === base.hash) return null
	const before = valueOf(base, p.metric) ?? 0, after = valueOf(copy, p.metric)
	if (after === null || after <= before + 1e-6) return null
	return check(copy).length > check(base).length ? null : copy
}

export function buildRound({ seed, entrants, split = 'work', perCell = 4, trades = 8, naturals = 20, repeatShare = 0.1 }) {
	const rng = seeded(seed)
	const cases = manifest().filter(c => c.split === split && GraphTypes.includes(c.type))
	const drawings = new Map()
	const add = f => {
		drawings.set(f.hash, f)
		keep(f)
	}
	// Bases: every drawing of a case with no fault that is small enough to read.
	const bases = []
	for (const c of cases) {
		for (const e of entrants) {
			const f = factsOf(e, c.case)
			if (f && f.graph && f.edges.length >= 3 && f.edges.length <= MaxEdges && f.canvas.w <= MaxSide && f.canvas.h <= MaxSide && check(f).length === 0) bases.push(f)
		}
	}
	const pairs = []
	const usedCase = new Map()
	const fresh = list => rng.shuffle(list).sort((a, b) => (usedCase.get(a.case) ?? 0) - (usedCase.get(b.case) ?? 0))
	const use = f => usedCase.set(f.case, (usedCase.get(f.case) ?? 0) + 1)
	for (const p of perturbations) {
		for (const size of Sizes) {
			let made = 0
			for (const base of fresh(bases).slice(0, 150)) {
				if (made >= perCell) break
				const copy = flawed(base, p, size, rng)
				if (!copy) continue
				add(base)
				add(copy)
				use(base)
				pairs.push({ kind: 'controlled', case: base.case, perturbation: p.name, size, clean: side(base, `base:${base.entrant}`), other: side(copy, `flawed:${base.entrant}`) })
				made++
			}
		}
	}
	// Trade pairs: one base, a different medium flaw on each side.
	let made = 0
	for (const base of fresh(bases).slice(0, 150)) {
		if (made >= trades) break
		const [p, q] = rng.shuffle(perturbations)
		const a = flawed(base, p, 'medium', rng), b = flawed(base, q, 'medium', rng)
		if (!a || !b) continue
		add(a)
		add(b)
		use(base)
		pairs.push({ kind: 'trade', case: base.case, perturbation: `${p.name}|${q.name}`, size: 'medium', clean: side(a, `flawed:${base.entrant}`), other: side(b, `flawed:${base.entrant}`) })
		made++
	}
	// Natural pairs: two entrants' drawings of one case that differ, first those where the first-round metrics
	// disagree about which is better.
	const first = metrics.filter(m => m.firstRound).map(m => m.name)
	const found = []
	for (const c of rng.shuffle(cases)) {
		const mine = entrants.map(e => factsOf(e, c.case)).filter(f => f && f.graph && f.edges.length >= 3 && f.edges.length <= MaxEdges && f.canvas.w <= MaxSide && f.canvas.h <= MaxSide)
		const options = []
		for (let i = 0; i < mine.length; i++) {
			for (let j = i + 1; j < mine.length; j++) {
				if (mine[i].hash === mine[j].hash) continue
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
		pairs.push({ kind: 'natural', case: n.a.case, perturbation: '', size: '', clean: side(n.a, `entrant:${n.a.entrant}`), other: side(n.b, `entrant:${n.b.entrant}`) })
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
	return { trials: [...trials.slice(0, cut), ...tail], drawings }
}
