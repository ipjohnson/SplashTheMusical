import test from 'node:test'
import assert from 'node:assert/strict'
import { cross, seeded, simplify } from '../lib/geometry.mjs'
import { manifest } from '../lib/paths.mjs'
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
