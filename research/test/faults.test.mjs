import test from 'node:test'
import assert from 'node:assert/strict'
import { check, faults } from '../lib/registry.mjs'
import { hand, tree } from './hand.mjs'

const names = f => [...new Set(check(f).map(x => x.fault))].sort()

test('every fault has a test here', () => {
	assert.deepEqual(faults.map(f => f.name).sort(), ['endOffBorder', 'labelDetached', 'lineThroughNode', 'lineThroughText', 'offCanvas', 'overlap', 'textClipped', 'textOffCanvas', 'textOverlap'])
})

test('the plain tree has no fault', () => {
	assert.deepEqual(check(tree()), [])
})

test('lineThroughNode: a line through a node that is not its end', () => {
	const f = hand({ nodes: [['p', 100, 60], ['m', 100, 180], ['q', 100, 300]], edges: [['p', 'q', [[100, 80], [100, 280]]]] })
	assert.deepEqual(names(f), ['lineThroughNode'])
	assert.deepEqual(check(f)[0].at, [100, 180])
})

test('overlap: two nodes that cross, and a label over a node', () => {
	assert.deepEqual(names(hand({ nodes: [['p', 100, 60], ['q', 150, 70]], edges: [] })), ['overlap'])
	assert.ok(names(tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, [300, 250]], ['root', 'c', [[320, 80], [450, 240]]]] })).includes('overlap'))
})

test('labelDetached: a label 60 px from its line', () => {
	const f = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, [380, 30]], ['root', 'c', [[320, 80], [450, 240]]]] })
	assert.ok(names(f).includes('labelDetached'))
})

test('lineThroughText: a line through the label of another edge', () => {
	const f = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, [385, 160]], ['root', 'c', [[320, 80], [450, 240]]]] })
	assert.ok(names(f).includes('lineThroughText'))
})

test('endOffBorder: a line that ends on nothing', () => {
	const f = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', [[300, 80], [300, 150]]], ['root', 'c', [[320, 80], [450, 240]]]] })
	assert.deepEqual(names(f), ['endOffBorder'])
})

test('offCanvas and textOffCanvas: a node past the canvas', () => {
	assert.deepEqual(names(tree({ canvas: { x: 0, y: 0, w: 460, h: 500 } })), ['offCanvas', 'textOffCanvas'])
})

test('textClipped: a text wider than its node', () => {
	const f = tree()
	f.nodes[0].texts[0].box.w = 120
	assert.deepEqual(names(structuredClone(f)), ['textClipped'])
})

test('textOverlap: two texts on one spot, in a drawing that is not a graph', () => {
	const f = { graph: false, canvas: { x: 0, y: 0, w: 200, h: 100 }, nodes: [], groups: [], edges: [], labels: [], texts: [{ text: 'one', box: { x: 10, y: 10, w: 60, h: 16 } }, { text: 'two', box: { x: 30, y: 12, w: 60, h: 16 } }] }
	assert.deepEqual(names(f), ['textOverlap'])
})
