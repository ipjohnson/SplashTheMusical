import test from 'node:test'
import assert from 'node:assert/strict'
import { cross, seeded, simplify } from '../lib/geometry.mjs'
import { manifest } from '../lib/paths.mjs'
import { glyphs } from '../lib/plain.mjs'
import { moved } from '../lib/round.mjs'
import { free, lineStyle, offAxes, ortho } from '../lib/route.mjs'
import { signTest, wilson } from '../lib/stats.mjs'
import { refuseHeldOut } from '../lib/store.mjs'
import { hand, tree } from './hand.mjs'

test('facts: a line that stops short of a node is carried to its border and ends at it', () => {
	const f = hand({ nodes: [['p', 100, 60], ['q', 100, 300]], edges: [['p', 'q', [[100, 80], [100, 268]]]] })
	assert.deepEqual([f.edges[0].from, f.edges[0].to], [0, 1])
	assert.deepEqual(f.edges[0].pts.at(-1), [100, 280])
	assert.equal(f.edges[0].arrowEnd, true)
})

test('facts: a label belongs to the edge with its id, and the hash ignores who drew it and where the canvas starts', () => {
	const f = tree()
	assert.equal(f.labels[0].edge, 1)
	assert.equal(f.edges[1].label, 0)
	const moved = structuredClone(f)
	moved.entrant = 'another'
	assert.equal(tree().hash, f.hash)
	assert.equal(typeof f.hash, 'string')
})

test('geometry: simplify drops points on a line, cross finds a crossing, a seed repeats', () => {
	assert.deepEqual(simplify([[0, 0], [5, 0.1], [10, 0]], 0.5), [[0, 0], [10, 0]])
	assert.deepEqual(cross([0, 0], [10, 10], [0, 10], [10, 0]), [5, 5])
	assert.equal(seeded('s')(), seeded('s')())
})

test('stats: the interval of 15 of 20 and the sign test of 9 of 10', () => {
	const [lo, hi] = wilson(15, 20)
	assert.ok(Math.abs(lo - 0.531) < 0.005 && Math.abs(hi - 0.888) < 0.005)
	assert.ok(Math.abs(signTest(9, 10) - 0.0215) < 0.0005)
	assert.equal(signTest(5, 10), 1)
})

test('the corpus: every case has its file and licence, and the held-out part refuses tuning', async () => {
	const fs = await import('node:fs')
	const path = await import('node:path')
	const { corpusDir } = await import('../lib/paths.mjs')
	const cases = manifest()
	assert.ok(cases.length > 150)
	for (const c of cases) {
		assert.ok(fs.existsSync(path.join(corpusDir, 'cases', c.case + '.mmd')), c.case)
		assert.ok(fs.existsSync(path.join(corpusDir, c.licence_file)), `${c.case} has ${c.licence_file}`)
		assert.ok(['work', 'held-out'].includes(c.split))
	}
	const held = cases.find(c => c.split === 'held-out').case
	assert.throws(() => refuseHeldOut([held], 'A fit'), /held-out/)
	refuseHeldOut([cases.find(c => c.split === 'work').case], 'A fit')
})

test('plain: the glyphs of a text of one line are narrower than a wider font\'s box and centred in it', () => {
	// "Three" is 2.612 em in Helvetica, and the page draws a text of size 14 at 12.6 px.
	const g = glyphs({ text: 'Three', box: { x: 100, y: 50, w: 42, h: 16 }, size: 14 })
	assert.ok(Math.abs(g.w - 32.9) < 0.1 && Math.abs(g.x + g.w / 2 - 121) < 0.01, JSON.stringify(g))
	assert.ok(g.y > 50 && g.y + g.h < 66, JSON.stringify(g))
	assert.equal(glyphs({ text: 'não', box: { x: 0, y: 0, w: 30, h: 16 }, size: 14 }), null)
	assert.equal(glyphs({ text: 'one\ntwo', box: { x: 0, y: 0, w: 30, h: 32 }, size: 14 }), null)
})

test('round: moved is the mean distance of the nodes from their places in the other drawing, middles aligned', () => {
	const a = hand({ nodes: [['p', 100, 100], ['q', 300, 100], ['r', 200, 300]], edges: [['p', 'r'], ['q', 'r']] })
	// The same drawing 500 px to the right has moved nothing.
	const shifted = hand({ nodes: [['p', 600, 100], ['q', 800, 100], ['r', 700, 300]], edges: [['p', 'r'], ['q', 'r']] })
	assert.ok(moved(a, shifted) < 1e-9)
	// p and q change places: each is 200 px from its place, and r stays.
	const swapped = hand({ nodes: [['p', 300, 100], ['q', 100, 100], ['r', 200, 300]], edges: [['p', 'r'], ['q', 'r']] })
	assert.ok(Math.abs(moved(a, swapped) - 400 / 3) < 1e-9, String(moved(a, swapped)))
	// Other ids and the same texts are matched by text, and other texts too are not matched at all.
	const renamed = structuredClone(swapped)
	renamed.nodes.forEach((n, i) => { n.id = `flowchart-${i}` })
	assert.ok(Math.abs(moved(a, renamed) - 400 / 3) < 1e-9)
	renamed.nodes.forEach(n => { n.texts[0].text += '!' })
	assert.equal(moved(a, renamed), null)
})

const lineDrawing = lines => hand({ nodes: [['p', 100, 60], ['q', 100, 300], ['r', 300, 300]], edges: lines.map(pts => ['p', pts.at(-1)[0] === 100 ? 'q' : 'r', pts]) })
const cornered = [[100, 80], [100, 180], [300, 180], [300, 280]]
const bowed = [[100, 80], [130, 180], [100, 280]]
const run = [[100, 80], [100, 280]]

test('route: a drawing\'s lines read as right-angled, mixed or curved by the share of its turning lines that are free of the axes', () => {
	const drawing = (free, of) => lineDrawing(Array.from({ length: of }, (_, i) => i < free ? bowed : cornered))
	assert.deepEqual([[0, 4], [1, 5], [1, 4], [1, 3], [2, 4], [4, 4]].map(([free, of]) => lineStyle(drawing(free, of))), ['right-angled', 'right-angled', 'mixed', 'curved', 'curved', 'curved'])
})

test('route: a straight run along an axis says nothing of the style', () => {
	assert.equal(lineStyle(lineDrawing([bowed, run, run, run, run, run])), 'curved')
	assert.equal(lineStyle(lineDrawing([run, run])), 'right-angled')
})

test('route: a right-angled line that ortho cannot read is still right-angled', () => {
	const hop = [[100, 80], [100, 174], ...[1, 2, 3, 4, 5].map(i => [100 + 6 * Math.sin(i * Math.PI / 6), 180 - 6 * Math.cos(i * Math.PI / 6)]), [100, 186], [100, 240], [300, 240], [300, 280]]
	const slantedEnd = [[100, 80], [120, 110], [120, 200], [300, 200], [300, 280]]
	for (const pts of [hop, slantedEnd]) {
		assert.equal(ortho(pts), null)
		assert.equal(free(pts), false)
	}
	assert.equal(lineStyle(lineDrawing([hop, slantedEnd])), 'right-angled')
})

test('route: a rounded corner is not free of the axes, and a long step on a short line is', () => {
	const corner = [1, 2, 3, 4, 5].map(i => [120 + 20 * Math.cos(Math.PI - i * Math.PI / 12), 160 + 20 * Math.sin(Math.PI - i * Math.PI / 12)])
	const rounded = [[100, 80], [100, 160], ...corner, [120, 180], [300, 180], [300, 280]]
	assert.ok(offAxes(rounded).longest > 20 && offAxes(rounded).longest < 38)
	assert.equal(free(rounded), false)
	assert.equal(free([[100, 80], [100, 120], [300, 240], [300, 280]]), true)
})
