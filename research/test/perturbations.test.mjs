import test from 'node:test'
import assert from 'node:assert/strict'
import { seeded } from '../lib/geometry.mjs'
import { Sizes } from '../lib/perturb.mjs'
import { check, metrics, perturbations, values } from '../lib/registry.mjs'
import { plain } from '../lib/plain.mjs'
import { hand } from './hand.mjs'

// A root over four leaves in declared order, a labelled line p to q and a bare line r to s.
const base = () => hand({
	nodes: [['root', 400, 60], ['a', 100, 260], ['b', 300, 260], ['c', 500, 260], ['d', 700, 260], ['p', 900, 60], ['q', 900, 360], ['r', 1100, 60], ['s', 1100, 360]],
	edges: [['root', 'a', [[370, 80], [100, 240]]], ['root', 'b', [[390, 80], [300, 240]]], ['root', 'c', [[410, 80], [500, 240]]], ['root', 'd', [[430, 80], [700, 240]]], ['p', 'q', null, true], ['r', 's']],
	canvas: { x: 0, y: 0, w: 1200, h: 420 },
})
// The other metrics a perturbation may move, because the flaw itself is made of them.
const Allowed = {
	jog: ['turning', 'edgeLength', 'labelNearOther'],
	labelSlide: ['labelNearOther'],
	labelOff: ['labelNearOther', 'labelOffMiddle'],
	offCentre: ['edgeLength', 'mirrorOff'],
	swapSiblings: ['edgeLength'],
}

test('every perturbation has its allowed side effects listed', () => {
	assert.deepEqual(perturbations.map(p => p.name).sort(), Object.keys(Allowed).sort())
})

for (const p of perturbations) {
	for (const size of Sizes) {
		test(`${p.name} ${size} moves ${p.metric}, adds no fault and leaves the other metrics alone`, () => {
			const f = base()
			const copy = p.apply(f, size, seeded(`${p.name}-${size}`))
			assert.ok(copy, 'the hand-made drawing has a place for it')
			assert.notEqual(copy.hash, f.hash)
			assert.equal(copy.flaws.length, 1)
			const before = values(f), after = values(copy)
			assert.ok(after[p.metric] > (before[p.metric] ?? 0), `${p.metric} went from ${before[p.metric]} to ${after[p.metric]}`)
			assert.deepEqual(check(copy), [])
			const moved = metrics.map(m => m.name).filter(n => n !== p.metric && Math.abs((after[n] ?? 0) - (before[n] ?? 0)) > 1e-6)
			assert.deepEqual(moved.filter(n => !Allowed[p.name].includes(n)), [])
		})
	}
	test(`${p.name} grows its metric with its size`, () => {
		const grown = Sizes.map(size => values(p.apply(base(), size, seeded('x')))[p.metric])
		assert.ok(grown[0] <= grown[1] && grown[1] <= grown[2], grown.join(' '))
	})
}

test('a perturbation returns null where the drawing has no place for it', () => {
	const f = hand({ nodes: [['p', 100, 60], ['q', 140, 110]], edges: [['p', 'q', [[100, 80], [120, 90]]]] })
	for (const p of perturbations) assert.equal(p.apply(f, 'medium', seeded('y')), null, p.name)
})

test('the plain drawing names no entrant and draws every node, edge and label', () => {
	const f = base()
	const svg = plain(f)
	assert.ok(!svg.includes('hand'), 'the entrant is not in the picture')
	assert.equal(svg.split('<polygon').length - 1, f.nodes.length + f.edges.length)
	assert.equal(svg.split('<path').length - 1, f.edges.length)
	assert.ok(svg.includes('>label<'))
})
