import test from 'node:test'
import assert from 'node:assert/strict'
import { corners, draw, ortho, reverse, slanted, stepAt, templateOf } from '../lib/route.mjs'
import { bent, hand } from './hand.mjs'

const near = (a, b, by = 0.01) => assert.ok(Math.abs(a - b) <= by, `${a} is not ${b}`)

test('ortho reads the skeleton of a right-angled line and draw gives the line back', () => {
	const pts = bent(100, 80, 300, 240, 130)
	const sk = ortho(pts)
	assert.deepEqual(sk.verts.map(v => v.map(Math.round)), [[100, 80], [100, 130], [300, 130], [300, 240]])
	near(Math.max(sk.shapes[1].ra, sk.shapes[1].rb), 6)
	const again = draw(sk.verts, sk.shapes, null)
	assert.equal(again.length, pts.length)
	again.forEach((p, i) => {
		near(p[0], pts[i][0])
		near(p[1], pts[i][1])
	})
	assert.deepEqual(reverse(reverse(sk)).verts, sk.verts)
})

test('ortho reads a straight line along an axis as one run, and refuses a slanted or a curved line', () => {
	assert.equal(ortho([[10, 10], [10, 200]]).verts.length, 2)
	assert.equal(ortho([[10, 10], [60, 200]]), null)
	const curve = Array.from({ length: 21 }, (_, i) => [100 + 80 * (1 - Math.cos(Math.PI * i / 20)) / 2, 50 + i * 10])
	assert.equal(ortho(curve), null)
})

test('ortho reads a narrow sideways step as two corners', () => {
	const sk = ortho(bent(100, 80, 107, 240, 160, 3.5))
	assert.equal(sk.verts.length, 4)
	near(sk.verts[2][0] - sk.verts[1][0], 7)
	assert.equal(corners(bent(100, 80, 107, 240, 160, 3.5)).length, 2)
})

test('a new corner is drawn with the drawing\'s own corner, smaller where a run is short', () => {
	const f = hand({ nodes: [['a', 100, 60], ['b', 300, 260]], edges: [['a', 'b', bent(100, 80, 300, 240, 130)]] })
	const template = templateOf(f)
	near(Math.max(template.ra, template.rb), 6, 0.3)
	const straight = ortho([[500, 80], [500, 240]])
	const wide = stepAt(straight, 80, [40, 0])
	const line = draw(wide.verts, wide.shapes, template)
	// A smooth arc's first degrees lie within a third of a px of its run, and are read as the run.
	for (const c of corners(line)) assert.ok(c.radius >= 4 && c.radius <= 6.5, `${c.radius}`)
	assert.ok(slanted(line) <= 2 * 1.7 * 6.3, `${slanted(line)} px of slanted line`)
	const narrow = stepAt(straight, 80, [3, 0])
	for (const c of corners(draw(narrow.verts, narrow.shapes, template))) assert.ok(c.radius >= 0.7 && c.radius <= 1.6, `${c.radius}`)
	assert.equal(draw(wide.verts, wide.shapes, null), null)
})

test('a drawing of straight and slanted lines has no corner to draw with', () => {
	assert.equal(templateOf(hand({ nodes: [['a', 100, 60], ['b', 300, 260]], edges: [['a', 'b', [[100, 80], [300, 240]]]] })), null)
})
