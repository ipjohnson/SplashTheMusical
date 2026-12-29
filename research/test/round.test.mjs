// Tests over the pairs of a built round, not hand-made drawings. They need the facts that draw.mjs writes, and are
// skipped with that reason where the corpus has not been drawn.
import test from 'node:test'
import assert from 'node:assert/strict'
import fs from 'node:fs'
import path from 'node:path'
import { boxDist, sample } from '../lib/geometry.mjs'
import { entrants, out } from '../lib/paths.mjs'
import { Sizes } from '../lib/perturb.mjs'
import { glyphs } from '../lib/plain.mjs'
import { buildRound } from '../lib/round.mjs'
import { lineProblems, ortho, rounding } from '../lib/route.mjs'
import { Floor, Window, shownAt, sizeOf } from '../lib/shown.mjs'

const drawn = fs.existsSync(path.join(out, 'draw.tsv'))
const skip = drawn ? false : 'the corpus is not drawn: run research-draw first'
// The round that `pick-page.mjs --round round-1` builds.
const round = drawn ? buildRound({ seed: 'round-1', entrants: (await entrants()).map(e => e.name) }) : null
const pairs = kind => round.trials.filter(t => t.kind === kind && !t.repeatOf).map(t => {
	const [clean, flawed] = t.a.flaws.length ? [t.b, t.a] : [t.a, t.b]
	return { t, base: round.drawings.get(clean.hash), copy: round.drawings.get(flawed.hash) }
})

test('a round has 8 pairs of each flaw and size it holds, names what it left out, and repeats one pair in ten', { skip }, () => {
	const cells = Map.groupBy(pairs('controlled'), p => `${p.t.perturbation} ${p.t.size}`)
	assert.ok(cells.size >= 9, `${cells.size} cells`)
	for (const [cell, list] of cells) assert.equal(list.length, 8, cell)
	for (const d of round.dropped) assert.ok(!cells.has(`${d.perturbation} ${d.size}`) && Sizes.includes(d.size), JSON.stringify(d))
	for (const name of ['jog', 'labelSlide', 'labelOff']) for (const size of Sizes) assert.ok(cells.has(`${name} ${size}`), `${name} ${size}`)
	const first = round.trials.filter(t => !t.repeatOf)
	assert.equal(round.trials.length - first.length, Math.round(first.length / 10))
	assert.equal(new Set(first.map(t => [t.a.hash, t.b.hash].sort().join())).size, first.length, 'no pair is in the round twice')
	assert.equal(first.filter(t => t.kind === 'trade').length, 0)
})

test('every pair of a round is shown at its kind\'s least scale or more in a window of 1440 by 900', { skip }, () => {
	for (const t of round.trials) {
		const shown = shownAt(sizeOf(round.drawings.get(t.a.hash)), sizeOf(round.drawings.get(t.b.hash)), Window)
		assert.ok(shown.scale >= Floor[t.kind], `${t.id} ${t.kind} is shown at ${shown.scale}`)
		assert.ok(Math.abs(shown.scale - t.shown.scale) < 0.001 && shown.layout === t.shown.layout, `${t.id} records ${JSON.stringify(t.shown)}`)
	}
})

test('no flawed line of a round is slanted where the unflawed one is right-angled, and its corners are the drawing\'s', { skip }, () => {
	const problems = []
	let lines = 0
	for (const { t, base, copy } of pairs('controlled')) {
		const round = rounding(base)
		// A sibling swap exchanges two lines whole, so each is held against the line it took its route from.
		const flaw = copy.flaws[0]
		const lineOf = k => base.edges.findIndex(e => e.from === k || e.to === k)
		const from = new Map(t.perturbation === 'swapSiblings' ? [[lineOf(flaw.node), lineOf(flaw.other)], [lineOf(flaw.other), lineOf(flaw.node)]] : [])
		copy.edges.forEach((e, i) => {
			const was = base.edges[from.get(i) ?? i].pts, same = pts => JSON.stringify(pts) === JSON.stringify(e.pts) || JSON.stringify([...pts].reverse()) === JSON.stringify(e.pts)
			if (same(was)) return
			if (ortho(was)) lines++
			for (const problem of lineProblems(was, e.pts, round)) problems.push(`${t.id} ${t.perturbation} ${t.size} ${t.case}: edge ${i} ${problem}`)
		})
	}
	assert.deepEqual(problems, [])
	assert.ok(lines > 50, `${lines} right-angled lines were changed`)
})

test('a flawed drawing of a round differs from its base only where its flaw says', { skip }, () => {
	for (const { t, base, copy } of pairs('controlled')) {
		assert.equal(copy.flaws.length, 1, t.id)
		assert.deepEqual(copy.nodes.map(n => n.id), base.nodes.map(n => n.id))
		const moved = base.nodes.filter((n, i) => n.box.x !== copy.nodes[i].box.x || n.box.y !== copy.nodes[i].box.y).length
		assert.equal(moved, { offCentre: 1, swapSiblings: 2 }[t.perturbation] ?? 0, `${t.id} moved ${moved} nodes`)
		const lines = base.edges.filter((e, i) => JSON.stringify(e.pts) !== JSON.stringify(copy.edges[i].pts)).length
		if (t.perturbation === 'jog') assert.equal(lines, 1, `${t.id} changed ${lines} lines`)
		if (t.perturbation.startsWith('label')) assert.equal(lines, 0, `${t.id} changed ${lines} lines`)
	}
})

test('a moved label of a round is its size from its own line as the page draws it, and farther from every other line', { skip }, () => {
	let seen = 0
	for (const { t, copy } of pairs('controlled')) {
		if (t.perturbation !== 'labelOff') continue
		const flaw = copy.flaws[0], label = copy.labels[flaw.label], text = glyphs(label.texts[0])
		assert.ok(text && label.texts.length === 1, `${t.id} moves a label whose glyphs are not known`)
		const gap = e => Math.min(...sample(e.pts, 1).map(p => boxDist(p, text)))
		assert.ok(Math.abs(gap(copy.edges[label.edge]) - flaw.px) < 0.5, `${t.id} is ${gap(copy.edges[label.edge])} px from its line, not ${flaw.px}`)
		const own = copy.edges[label.edge]
		// Two lines between the same two nodes can share a route, and the label is then on both.
		for (const e of copy.edges) if (e !== own && !(e.from === own.from && e.to === own.to)) assert.ok(gap(e) >= Math.max(2 * flaw.px, flaw.px + 10) - 3, `${t.id} is ${gap(e)} px from another line`)
		seen++
	}
	assert.ok(seen >= 8, `${seen} moved labels`)
})
