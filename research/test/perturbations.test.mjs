import test from 'node:test'
import assert from 'node:assert/strict'
import { seeded } from '../lib/geometry.mjs'
import { Sizes } from '../lib/perturb.mjs'
import { check, metrics, perturbations, values } from '../lib/registry.mjs'
import { plain } from '../lib/plain.mjs'
import { lineProblems, ortho, rounding } from '../lib/route.mjs'
import { bent, hand } from './hand.mjs'

// A root over four leaves in declared order, a labelled line p to q and a bare line r to s. Its lines are right-angled
// with rounded corners, as most engines draw them.
const base = () => hand({
	nodes: [['root', 400, 60], ['a', 100, 260], ['b', 300, 260], ['c', 500, 260], ['d', 700, 260], ['p', 900, 60], ['q', 900, 360], ['r', 1100, 60], ['s', 1100, 360]],
	edges: [['root', 'a', bent(370, 80, 100, 240, 120)], ['root', 'b', bent(390, 80, 300, 240, 140)], ['root', 'c', bent(410, 80, 500, 240, 140)], ['root', 'd', bent(430, 80, 700, 240, 120)], ['p', 'q', null, true], ['r', 's']],
	canvas: { x: 0, y: 0, w: 1200, h: 420 },
})
// The same with straight slanted lines from the root, as an engine without right angles draws them.
const slantedBase = () => hand({
	nodes: [['root', 400, 60], ['a', 100, 260], ['b', 300, 260], ['c', 500, 260], ['d', 700, 260], ['p', 900, 60], ['q', 900, 360], ['r', 1100, 60], ['s', 1100, 360]],
	edges: [['root', 'a', [[370, 80], [100, 240]]], ['root', 'b', [[390, 80], [300, 240]]], ['root', 'c', [[410, 80], [500, 240]]], ['root', 'd', [[430, 80], [700, 240]]], ['p', 'q', null, true], ['r', 's']],
	canvas: { x: 0, y: 0, w: 1200, h: 420 },
})
// The other metrics a perturbation may move, because the flaw itself is made of them.
const Allowed = {
	jog: ['turning', 'edgeLength', 'labelNearOther'],
	labelSlide: ['labelNearOther'],
	labelOff: ['labelNearOther', 'labelOffMiddle'],
	offCentre: ['edgeLength', 'mirrorOff', 'turning'],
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

// A right-angled line stays right-angled, and its corners stay as round as the drawing's own.
for (const p of perturbations) {
	for (const size of Sizes) {
		test(`${p.name} ${size} leaves no slanted line and no square corner in a right-angled drawing`, () => {
			const f = base()
			const copy = p.apply(f, size, seeded(`${p.name}-${size}`))
			const round = rounding(f)
			f.edges.forEach((e, i) => assert.deepEqual(lineProblems(e.pts, copy.edges[i].pts, round), [], `edge ${i}`))
		})
	}
}

test('a line that leans, and a corner drawn square, are found', () => {
	const f = base()
	const round = rounding(f)
	const line = f.edges[0].pts
	assert.match(lineProblems(line, line.map((p, i) => [p[0] + 40 * i / (line.length - 1), p[1]]), round).join(), /no longer right-angled|slanted/)
	const sk = ortho(line)
	assert.match(lineProblems(line, sk.verts, round).join(), /corner of 0\.0 px/)
	assert.deepEqual(lineProblems([[0, 0], [50, 80]], [[0, 0], [90, 80]], round), [])
})

test('a node moved in a drawing of slanted lines leans its lines, and adds no corner', () => {
	for (const name of ['offCentre', 'swapSiblings']) {
		const f = slantedBase()
		const copy = perturbations.find(p => p.name === name).apply(f, 'medium', seeded(name))
		assert.ok(copy, name)
		assert.deepEqual(copy.edges.map(e => e.pts.length), f.edges.map(e => e.pts.length))
	}
})

test('a jog has no place in a drawing without a right-angled corner', () => {
	assert.equal(perturbations.find(p => p.name === 'jog').apply(slantedBase(), 'medium', seeded('z')), null)
})

test('a jog is a step at right angles with two rounded corners', () => {
	const f = base()
	const copy = perturbations.find(p => p.name === 'jog').apply(f, 'large', seeded('jog'))
	const changed = f.edges.findIndex((e, i) => JSON.stringify(e.pts) !== JSON.stringify(copy.edges[i].pts))
	const before = ortho(f.edges[changed].pts), after = ortho(copy.edges[changed].pts)
	assert.equal(after.verts.length, before.verts.length + 2)
	const [one, two] = after.verts.slice(-3, -1)
	assert.ok(Math.abs(one[1] - two[1]) < 0.01, 'the step runs across the line')
	assert.ok(Math.abs(Math.abs(one[0] - two[0]) - 12) < 0.3, 'by 12 px')
	for (const shape of after.shapes.slice(-3, -1)) assert.ok(shape.pts.length >= 2 && Math.max(shape.ra, shape.rb) > 3, 'each corner is rounded')
})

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
