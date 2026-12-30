import test from 'node:test'
import assert from 'node:assert/strict'
import { metrics, values } from '../lib/registry.mjs'
import { hand, tree } from './hand.mjs'

const near = (actual, expected, slack = 1e-3) => assert.ok(Math.abs(actual - expected) <= slack, `${actual} is not ${expected}`)

test('every metric has a test here', () => {
	const tested = ['backwardEdges', 'chainOff', 'closeParallel', 'closeParallelShared', 'crossings', 'edgeLength', 'jogs', 'labelNearOther', 'labelOffLine', 'labelOffMiddle', 'mirrorOff', 'offCentre', 'runDrift', 'siblingOrder', 'turning']
	assert.deepEqual(metrics.map(m => m.name).sort(), tested)
})

test('the plain tree is clean on every metric that counts a flaw', () => {
	const v = values(tree())
	for (const name of ['backwardEdges', 'closeParallel', 'closeParallelShared', 'crossings', 'jogs', 'labelOffLine', 'labelOffMiddle', 'mirrorOff', 'offCentre', 'siblingOrder']) near(v[name], 0)
	assert.equal(v.chainOff, null)
})

test('jogs counts a sideways step of 7 px between two parallel runs, and not a step of 20 px', () => {
	const stepped = by => tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', [[300, 80], [300, 156], [300 + by, 164], [300 + by, 240]]], ['root', 'c', [[320, 80], [450, 240]]]] })
	near(values(stepped(7)).jogs, 1 / 3)
	near(values(stepped(20)).jogs, 0)
})

test('runDrift is the share of runs of 40 px or more that end 0.5 px or more to the side', () => {
	const drawing = (...by) => hand({ nodes: [['p', 100, 60], ['q', 100, 300]], edges: by.map(d => ['p', 'q', [[100, 80], [100, 180], [200, 180 + d], [200, 210], [100, 210], [100, 280]]]) })
	near(values(drawing(0)).runDrift, 0)
	// Each line has four runs: two upright ones of 100 and 70 px, and two level ones of 100 px. The piece of 30 px is no run.
	near(values(drawing(1.4)).runDrift, 1 / 4)
	near(values(drawing(1.4, 0.4, 0)).runDrift, 1 / 12)
	assert.equal(values(hand({ nodes: [['p', 100, 60], ['q', 100, 300]], edges: [['p', 'q', [[100, 80], [130, 180], [100, 280]]]] })).runDrift, null)
})

test('turning adds the turns of an edge, and edgeLength is the mean length in units', () => {
	const f = hand({ nodes: [['p', 100, 60], ['q', 100, 300]], edges: [['p', 'q', [[100, 80], [100, 180], [200, 180], [200, 230], [100, 230], [100, 280]]]] })
	near(values(f).turning, 360)
	near(values(f).edgeLength, 400 / 50)
})

test('labelOffMiddle is the distance along the line and labelOffLine the gap from the label\'s text to it', () => {
	const slid = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, [300, 110]], ['root', 'c', [[320, 80], [450, 240]]]] })
	near(values(slid).labelOffMiddle, 1)
	near(values(slid).labelOffLine, 0)
	const beside = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, [340, 160]], ['root', 'c', [[320, 80], [450, 240]]]] })
	// The text is 30 wide in a label of 40, so its left side is 25 px from the line at x 300.
	near(values(beside).labelOffLine, 0.5)
})

test('labelNearOther rises when the label sits between its own line and another', () => {
	const between = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b', null, [335, 160]], ['root', 'c', [[320, 80], [450, 240]]]] })
	assert.ok(values(between).labelNearOther > values(tree()).labelNearOther + 0.2)
})

test('offCentre is how far the root is from the middle of its children', () => {
	const f = tree({ nodes: [['root', 350, 60], ['a', 150, 260], ['b', 300, 260], ['c', 450, 260]], edges: [['root', 'a', [[330, 80], [150, 240]]], ['root', 'b', [[350, 80], [300, 240]]], ['root', 'c', [[370, 80], [450, 240]]]] })
	near(values(f).offCentre, 1)
})

test('chainOff is the sideways offset of an only child', () => {
	const f = hand({ nodes: [['p', 100, 60], ['q', 125, 300]], edges: [['p', 'q', [[100, 80], [125, 280]]]] })
	near(values(f).chainOff, 0.5)
})

test('siblingOrder is the share of sibling pairs drawn against the declared order', () => {
	const f = tree({ declared: { direction: 'TB', nodes: ['root', 'b', 'a', 'c'], groups: [], parents: {}, edges: [] } })
	near(values(f).siblingOrder, 1 / 3)
})

test('backwardEdges counts an arrow that points against the flow', () => {
	const f = tree({ edges: [['root', 'a', [[280, 80], [150, 240]]], ['b', 'root', [[300, 240], [300, 80]]], ['root', 'c', [[320, 80], [450, 240]]]] })
	near(values(f).backwardEdges, 1 / 3)
})

test('crossings counts two lines that cross away from a shared node', () => {
	const f = hand({ nodes: [['p', 100, 60], ['q', 300, 60], ['r', 100, 300], ['s', 300, 300]], edges: [['p', 's', [[100, 80], [300, 280]]], ['q', 'r', [[300, 80], [100, 280]]]] })
	near(values(f).crossings, 0.5)
	near(values(tree()).crossings, 0)
})

test('closeParallel counts lines 5 px apart that share no node, and closeParallelShared those that share one', () => {
	const apart = hand({ nodes: [['p', 100, 60], ['q', 190, 60], ['r', 100, 300], ['s', 190, 300]], edges: [['p', 'r', [[138, 80], [138, 280]]], ['q', 's', [[152, 80], [143, 100], [143, 260], [152, 280]]]] })
	near(values(apart).closeParallel, 0.5)
	near(values(apart).closeParallelShared, 0)
	const shared = hand({ nodes: [['p', 100, 60], ['r', 60, 400], ['s', 150, 400]], edges: [['p', 'r', [[98, 80], [98, 300], [60, 380]]], ['p', 's', [[103, 80], [103, 300], [150, 380]]]] })
	near(values(shared).closeParallelShared, 0.5)
	near(values(shared).closeParallel, 0)
})

test('mirrorOff is 0 for a mirrored tree and above 0 when a leaf moves', () => {
	const f = tree({ nodes: [['root', 300, 60], ['a', 150, 260], ['b', 300, 260], ['c', 500, 260]], edges: [['root', 'a', [[280, 80], [150, 240]]], ['root', 'b'], ['root', 'c', [[320, 80], [500, 240]]]] })
	assert.ok(values(f).mirrorOff > 0.2)
})
