import { test } from 'node:test'
import assert from 'node:assert/strict'
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { spawnSync } from 'node:child_process'
import { fileURLToPath } from 'node:url'
import { fixedDigits, generatedCommits, sameGeneratedIds } from './generated-ids.mjs'
import { startThreshold } from './tolerances.mjs'

const root = path.dirname(fileURLToPath(import.meta.url))

const svg = body => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 200 100">${body}</svg>`
const boxes = svg('<rect x="10" y="10" width="80" height="80" fill="#336"/><rect x="110" y="10" width="80" height="80" fill="#633"/>')
const text = svg('<text x="20" y="60" font-size="30">Hello</text>')
const facts = accepted => `# mermaid.js facts\n# mermaid 12.3.0\n# source 0\naccept\t${accepted ? 'yes' : 'no'}\n`

// A corpus of one type with a threshold and one that is report-only, with the oracle's and STM's SVGs.
function fixture({ dropOracleSvg } = {}) {
	const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'stm-raster-'))
	const cases = {
		'pie/same': { accepted: true, oracle: boxes, stm: boxes },
		'pie/differ': { accepted: true, oracle: boxes, stm: text },
		'pie/no-stm': { accepted: true, oracle: boxes },
		'pie/refused': { accepted: false },
		'pie/stm-only': { accepted: false, stm: boxes },
		'mindmap/differ': { accepted: true, oracle: boxes, stm: text },
	}
	for (const [name, c] of Object.entries(cases)) {
		for (const sub of ['corpus', 'oracle', 'stm']) fs.mkdirSync(path.join(dir, sub, path.dirname(name)), { recursive: true })
		fs.writeFileSync(path.join(dir, 'corpus', name + '.mmd'), 'pie\n')
		fs.writeFileSync(path.join(dir, 'corpus', name + '.facts.txt'), facts(c.accepted))
		if (c.oracle && name !== dropOracleSvg) fs.writeFileSync(path.join(dir, 'oracle', name + '.svg'), c.oracle)
		if (c.stm) fs.writeFileSync(path.join(dir, 'stm', name + '.svg'), c.stm)
	}
	fs.mkdirSync(path.join(dir, 'corpus', 'tolerances'))
	fs.writeFileSync(path.join(dir, 'corpus', 'tolerances', 'pie.json'), '{ "canvas": 0.05, "overlap": 0.8, "raster": 0.9 }')
	fs.writeFileSync(path.join(dir, 'corpus', 'tolerances', 'mindmap.json'), '{ "canvas": 0.05, "overlap": 0.8, "raster": 0.9, "rasterReportOnly": true }')
	return dir
}

const run = (dir, { cache, cases, stmRasters, stmCache } = {}) =>
	spawnSync(
		process.execPath,
		[path.join(root, 'raster.mjs'), ...['corpus', 'oracle', 'stm', 'l4', 'images', ...(cache ? ['cache'] : [])].map(f => path.join(dir, f))],
		{
			encoding: 'utf8',
			env: {
				...process.env,
				STM_RASTER_CASES: cases ?? '',
				STM_RASTER_DIR: stmRasters ? path.join(dir, 'stm-raster') : '',
				STM_RASTER_CACHE: stmCache ? path.join(dir, 'stm-cache') : '',
			},
		},
	)

// The outcome files, by file name.
const readOutcomes = dir =>
	Object.fromEntries(fs.readdirSync(path.join(dir, 'l4')).sort().map(f => [f, fs.readFileSync(path.join(dir, 'l4', f), 'utf8')]))
const readScores = dir => fs.readFileSync(path.join(dir, 'images', 'scores.txt'), 'utf8')
const cacheFiles = dir => fs.readdirSync(path.join(dir, 'cache'), { recursive: true })
	.filter(f => f.endsWith('.png') || f.endsWith('.key'))
	.map(f => f.split(path.sep).join('/'))
	.sort()

const isPng = file => fs.readFileSync(file).subarray(0, 8).equals(Buffer.from([0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a]))

test('scores each case, writes the outcomes of each type and draws the failing cases side by side', () => {
	const dir = fixture()
	fs.mkdirSync(path.join(dir, 'l4'))
	fs.writeFileSync(path.join(dir, 'l4', 'gone.txt'), '# L4 outcomes of a type that left the corpus\n')
	const result = run(dir)
	assert.equal(result.status, 0, result.stderr)

	assert.deepEqual(readOutcomes(dir), {
		'mindmap.txt': ['# L4 outcomes of mindmap. Refresh with: mise run raster', 'mindmap/differ\treport', ''].join('\n'),
		'pie.txt': [
			'# L4 outcomes of pie. Refresh with: mise run raster',
			'pie/differ\tfail',
			'pie/no-stm\tfail',
			'pie/refused\tn/a',
			'pie/same\tpass',
			'pie/stm-only\tfail',
			'',
		].join('\n'),
	})

	const scores = Object.fromEntries(
		fs.readFileSync(path.join(dir, 'images', 'scores.txt'), 'utf8').trim().split('\n').slice(1).map(l => [l.split('\t')[0], l.split('\t')[2]]),
	)
	assert.equal(scores['pie/same'], '1.0000')
	assert.ok(Number(scores['pie/differ']) < 0.9, scores['pie/differ'])
	assert.equal(scores['pie/no-stm'], undefined)

	const images = fs.readdirSync(path.join(dir, 'images'), { recursive: true }).filter(f => f.endsWith('.png')).sort()
	assert.deepEqual(images, ['mindmap/differ.png', 'pie/differ.png', 'pie/no-stm.png', 'pie/stm-only.png'].map(f => f.split('/').join(path.sep)))
	for (const image of images) assert.ok(isPng(path.join(dir, 'images', image)), image)
})

test('a run that reads mermaid.js rasters from the cache scores as a run without one', () => {
	const dir = fixture()
	const cold = run(dir)
	assert.equal(cold.status, 0, cold.stderr)
	const coldScores = readScores(dir)
	const coldOutcomes = readOutcomes(dir)

	const filling = run(dir, { cache: true })
	assert.equal(filling.status, 0, filling.stderr)
	assert.match(filling.stdout, /0 read from .*, 4 drawn, 0 files deleted/)
	assert.deepEqual(cacheFiles(dir), ['mindmap/differ', 'pie/differ', 'pie/no-stm', 'pie/same'].flatMap(n => [n + '.key', n + '.png']))

	const hit = run(dir, { cache: true })
	assert.equal(hit.status, 0, hit.stderr)
	assert.match(hit.stdout, /4 read from .*, 0 drawn, 0 files deleted/)
	assert.equal(readScores(dir), coldScores)
	assert.deepEqual(readOutcomes(dir), coldOutcomes)
})

test('the cache drops removed cases and redraws added and changed ones', () => {
	const dir = fixture()
	assert.equal(run(dir, { cache: true }).status, 0)

	for (const ext of ['.mmd', '.facts.txt']) fs.rmSync(path.join(dir, 'corpus', 'pie', 'differ' + ext))
	fs.writeFileSync(path.join(dir, 'corpus', 'pie', 'new.mmd'), 'pie\n')
	fs.writeFileSync(path.join(dir, 'corpus', 'pie', 'new.facts.txt'), facts(true))
	fs.writeFileSync(path.join(dir, 'oracle', 'pie', 'new.svg'), boxes)
	fs.writeFileSync(path.join(dir, 'stm', 'pie', 'new.svg'), boxes)
	fs.writeFileSync(path.join(dir, 'oracle', 'pie', 'same.svg'), text)

	const result = run(dir, { cache: true })
	assert.equal(result.status, 0, result.stderr)
	assert.match(result.stdout, /2 read from .*, 2 drawn, 2 files deleted/)
	assert.deepEqual(cacheFiles(dir), ['mindmap/differ', 'pie/new', 'pie/no-stm', 'pie/same'].flatMap(n => [n + '.key', n + '.png']))

	const scores = Object.fromEntries(readScores(dir).trim().split('\n').slice(1).map(l => [l.split('\t')[0], l.split('\t')[2]]))
	assert.equal(scores['pie/new'], '1.0000')
	assert.ok(Number(scores['pie/same']) < 0.9, scores['pie/same'])
})

test('with STM_RASTER_CACHE, reuses STM\'s rasters and scores, redraws a changed case and drops a removed one', () => {
	const dir = fixture()
	const cold = run(dir, { cache: true })
	assert.equal(cold.status, 0, cold.stderr)
	const scores = readScores(dir)
	const outcomes = readOutcomes(dir)

	const filling = run(dir, { cache: true, stmCache: true, stmRasters: true })
	assert.equal(filling.status, 0, filling.stderr)
	assert.match(filling.stdout, /STM rasters and scores: 0 reused, 4 drawn, 0 deleted/)
	assert.equal(readScores(dir), scores)

	const hit = run(dir, { cache: true, stmCache: true, stmRasters: true })
	assert.equal(hit.status, 0, hit.stderr)
	assert.match(hit.stdout, /STM rasters and scores: 4 reused, 0 drawn, 0 deleted/)
	assert.equal(readScores(dir), scores)
	assert.deepEqual(readOutcomes(dir), outcomes)
	const kept = fs.readdirSync(path.join(dir, 'stm-raster'), { recursive: true }).filter(f => f.endsWith('.png')).map(f => f.split(path.sep).join('/')).sort()
	assert.deepEqual(kept, ['mindmap/differ.png', 'pie/differ.png', 'pie/same.png', 'pie/stm-only.png'])

	fs.writeFileSync(path.join(dir, 'stm', 'pie', 'differ.svg'), boxes)
	for (const ext of ['.mmd', '.facts.txt']) fs.rmSync(path.join(dir, 'corpus', 'mindmap', 'differ' + ext))
	const changed = run(dir, { cache: true, stmCache: true })
	assert.equal(changed.status, 0, changed.stderr)
	assert.match(changed.stdout, /STM rasters and scores: 1 reused, 1 drawn, 1 deleted/)
	const after = Object.fromEntries(readScores(dir).trim().split('\n').slice(1).map(l => [l.split('\t')[0], l.split('\t')[2]]))
	assert.equal(after['pie/differ'], '1.0000')
})

test('fails when mermaid.js accepts a case and its SVG is missing, even with its raster in the cache', () => {
	const dir = fixture()
	assert.equal(run(dir, { cache: true }).status, 0)
	fs.rmSync(path.join(dir, 'oracle', 'pie', 'same.svg'))
	const result = run(dir, { cache: true })
	assert.equal(result.status, 1)
	assert.match(result.stderr, /pie\/same: mermaid.js accepts it/)
})

test('fails when mermaid.js accepts a case and its SVG is missing', () => {
	const dir = fixture({ dropOracleSvg: 'pie/same' })
	const result = run(dir)
	assert.equal(result.status, 1)
	assert.match(result.stderr, /pie\/same: mermaid.js accepts it/)
})

test('with named cases, draws only those side by side, passing ones too, and keeps the rest of the cache', () => {
	const dir = fixture()
	assert.equal(run(dir, { cache: true }).status, 0)

	const result = run(dir, { cache: true, cases: 'pie/same, pie/differ' })
	assert.equal(result.status, 0, result.stderr)
	assert.match(result.stdout, /2 read from .*, 0 drawn, 0 files deleted/)
	// Only the named cases' type is written, and the other type's file stays.
	assert.deepEqual(Object.keys(readOutcomes(dir)), ['mindmap.txt', 'pie.txt'])
	assert.equal(
		readOutcomes(dir)['pie.txt'],
		['# L4 outcomes of pie. Refresh with: mise run raster', 'pie/differ\tfail', 'pie/same\tpass', ''].join('\n'),
	)
	const images = fs.readdirSync(path.join(dir, 'images'), { recursive: true }).filter(f => f.endsWith('.png')).sort()
	assert.deepEqual(images, ['pie/differ.png', 'pie/same.png'].map(f => f.split('/').join(path.sep)))
	assert.deepEqual(cacheFiles(dir), ['mindmap/differ', 'pie/differ', 'pie/no-stm', 'pie/same'].flatMap(n => [n + '.key', n + '.png']))
})

test('with STM_RASTER_DIR, keeps STM\'s raster of every case STM draws and scores as a run without it', () => {
	const dir = fixture()
	assert.equal(run(dir).status, 0)
	const scores = readScores(dir)
	fs.mkdirSync(path.join(dir, 'stm-raster', 'stale'), { recursive: true })
	fs.writeFileSync(path.join(dir, 'stm-raster', 'stale', 'case.png'), '')

	const result = run(dir, { stmRasters: true })
	assert.equal(result.status, 0, result.stderr)
	assert.equal(readScores(dir), scores)
	const kept = fs.readdirSync(path.join(dir, 'stm-raster'), { recursive: true }).filter(f => f.endsWith('.png')).map(f => f.split(path.sep).join('/')).sort()
	assert.deepEqual(kept, ['mindmap/differ.png', 'pie/differ.png', 'pie/same.png', 'pie/stm-only.png'])
	for (const image of kept) assert.ok(isPng(path.join(dir, 'stm-raster', image)), image)
})

test('fails on a named case that is not in the corpus', () => {
	const dir = fixture()
	const result = run(dir, { cases: 'pie/same,pie/missing' })
	assert.equal(result.status, 1)
	assert.match(result.stderr, /not corpus cases: pie\/missing/)
})

// A corpus of cases given as { source, accepted, oracle, stm }, with the tolerance files given by type.
function corpus(cases, tolerances) {
	const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'stm-raster-'))
	for (const [name, c] of Object.entries(cases)) {
		for (const sub of ['corpus', 'oracle', 'stm']) fs.mkdirSync(path.join(dir, sub, path.dirname(name)), { recursive: true })
		fs.writeFileSync(path.join(dir, 'corpus', name + '.mmd'), c.source)
		fs.writeFileSync(path.join(dir, 'corpus', name + '.facts.txt'), facts(true))
		fs.writeFileSync(path.join(dir, 'oracle', name + '.svg'), c.oracle)
		if (c.stm !== undefined) fs.writeFileSync(path.join(dir, 'stm', name + '.svg'), c.stm)
	}
	fs.mkdirSync(path.join(dir, 'corpus', 'tolerances'))
	for (const [type, json] of Object.entries(tolerances)) fs.writeFileSync(path.join(dir, 'corpus', 'tolerances', type + '.json'), JSON.stringify(json))
	return dir
}

// Each case's outcome, mean, worst region and the worst region's block from scores.txt.
const readRows = dir => Object.fromEntries(readScores(dir).trim().split('\n').slice(1).map(l => {
	const [name, outcome, mean, worst, x, y, side] = l.split('\t')
	return [name, { outcome, mean: Number(mean), worst: Number(worst), region: { x: Number(x), y: Number(y), side: Number(side) } }]
}))

// What a one-word change in a label drawn at its own size scores at most in its block. The planted changes of the
// measurement in tools/oracle/README.md's L4 section scored about 0.42 to 0.6.
const changedBlock = 0.6

const unchanged = { mean: 1, worst: 1 }

// Flowcharts at the size mermaid.js draws them: boxes with 16px labels joined by arrows.
const flowchart = labels => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${labels.length * 160} 110">${labels.map((label, i) =>
	`<rect x="${i * 160 + 10}" y="30" width="130" height="50" rx="5" fill="#ECECFF" stroke="#9370DB"/>`
	+ `<text x="${i * 160 + 75}" y="61" font-size="16" text-anchor="middle" fill="#333">${label}</text>`
	+ (i ? `<path d="M${i * 160 - 20} 55 H${i * 160 + 6}" stroke="#333" stroke-width="2"/>` : '')).join('')}</svg>`

test('reports the block of a label with one word changed, and passes or fails the drawing by its mean', () => {
	const labels = ['Start', 'Check order', 'Ship parcel', 'Done']
	// Each changed drawing with the index of its changed label.
	const planted = {
		'flowchart/start': [0, ['Begin', 'Check order', 'Ship parcel', 'Done']],
		'flowchart/check': [1, ['Start', 'Pack order', 'Ship parcel', 'Done']],
		'flowchart/ship': [2, ['Start', 'Check order', 'Send parcel', 'Done']],
		'flowchart/done': [3, ['Start', 'Check order', 'Ship parcel', 'Stop']],
	}
	const cases = { 'flowchart/same': { source: 'flowchart LR\n', oracle: flowchart(labels), stm: flowchart(labels) } }
	for (const [name, [, stm]] of Object.entries(planted)) cases[name] = { source: 'flowchart LR\n', oracle: flowchart(labels), stm: flowchart(stm) }
	const dir = corpus(cases, { flowchart: { canvas: 0.05, overlap: 0.8, raster: startThreshold } })
	const result = run(dir, { cases: Object.keys(cases).join(',') })
	assert.equal(result.status, 0, result.stderr)

	const rows = readRows(dir)
	assert.deepEqual({ ...rows['flowchart/same'], region: undefined }, { outcome: 'pass', ...unchanged, region: undefined })
	for (const [name, [changed]] of Object.entries(planted)) {
		const { outcome, mean, worst, region } = rows[name]
		assert.ok(mean >= startThreshold, `${name}: the mean ${mean}`)
		assert.equal(outcome, 'pass', `${name}: the outcome follows the mean`)
		assert.ok(worst < changedBlock, `${name}: worst region ${worst}`)
		assert.equal(region.side, 32, name)
		// The block overlaps the changed label's box, which spans x from changed * 160 + 10 to changed * 160 + 140.
		assert.ok(region.x + region.side > changed * 160 + 10 && region.x < changed * 160 + 140, `${name}: block at ${region.x}, ${region.y}`)
		assert.ok(region.y + region.side > 30 && region.y < 80, `${name}: block at ${region.x}, ${region.y}`)
		assert.ok(isPng(path.join(dir, 'images', name + '.png')), name)
	}
})

// A gitGraph drawn as mermaid.js draws its commits, each label under its bullet. A label of null draws no text.
const gitGraph = labels => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${labels.length * 100} 80">${labels.map((label, i) =>
	`<circle cx="${i * 100 + 50}" cy="25" r="10" fill="#0000ff"/>`
	+ `<rect class="commit-label-bkg" x="${i * 100 + 15}" y="45" width="70" height="17" fill="#ffffde"/>`
	+ (label === null ? '' : `<text x="${i * 100 + 50}" y="58" font-size="12" text-anchor="middle" class="commit-label">${label}</text>`)).join('')}</svg>`

test('passes a gitGraph whose only difference is its generated commit ids, and still compares their labels', () => {
	const source = 'gitGraph\n  commit\n  commit id: "1-abcdef0"\n  commit\n'
	const oracle = gitGraph(['0-7c3f9a1', '1-abcdef0', '2-fc0e8d2'])
	const dir = corpus({
		'git/generated': { source, oracle, stm: gitGraph(['0-3149be7', '1-abcdef0', '2-b4a31b2']) },
		'git/no-label': { source, oracle, stm: gitGraph([null, '1-abcdef0', '2-b4a31b2']) },
		'git/other-sequence': { source, oracle, stm: gitGraph(['5-3149be7', '1-abcdef0', '2-b4a31b2']) },
	}, { git: { canvas: 0.05, overlap: 0.8, raster: startThreshold } })
	const result = run(dir, { cases: 'git/generated,git/no-label,git/other-sequence' })
	assert.equal(result.status, 0, result.stderr)

	const rows = readRows(dir)
	assert.deepEqual({ ...rows['git/generated'], region: undefined }, { outcome: 'pass', ...unchanged, region: undefined })
	const noLabel = rows['git/no-label']
	assert.equal(noLabel.outcome, noLabel.mean >= startThreshold ? 'pass' : 'fail', 'the outcome follows the mean')
	assert.ok(noLabel.worst < changedBlock, `${noLabel.worst}`)
	// The missing label is the first commit's, under the bullet at x 50.
	assert.ok(noLabel.region.x < 85 && noLabel.region.y + noLabel.region.side > 45, `block at ${noLabel.region.x}, ${noLabel.region.y}`)
	// A label whose sequence number differs keeps its digits, and its text is compared.
	assert.ok(rows['git/other-sequence'].worst < 0.9, `${rows['git/other-sequence'].worst}`)
})

test('takes the commits with generated ids from the source', () => {
	const source = [
		'---',
		'title: commit',
		'---',
		'gitGraph LR:',
		'  accDescr {',
		'    commit',
		'  }',
		'  %% commit',
		'  commit',
		'  commit id: "1-abcdef0" tag: "v1"',
		'  branch develop',
		'  commit msg: "id: kept" type: HIGHLIGHT',
		'  commit id: ""',
		'  checkout main',
		'  merge develop',
		'  merge develop id: "m"',
		"  cherry-pick id: '1-abcdef0'",
		'  commit id:"x"',
		'  commit',
	].join('\r\n')
	const { seqs, given } = generatedCommits(source)
	assert.deepEqual([...seqs], [0, 2, 3, 8])
	assert.deepEqual([...given].sort(), ['1-abcdef0', 'm', 'x'])
})

test('rewrites the digits of generated ids only, in a gitGraph only', () => {
	const source = 'gitGraph\n  commit\n  commit id: "0-abcdef0"\n  commit id: "2-abcdef0"\n'
	const svg = [
		'<text x="1" class="commit-label">0-7c3f9a1</text>',
		'<text class="commit-label" transform="rotate(-45)">\n0-abcdef0\n</text>',
		'<text class="commit-label">2-abcdef0</text>',
		'<text class="tag-label">0-7c3f9a1</text>',
		'<text class="commit-label">0-7c3f9a1x</text>',
	].join('')
	assert.equal(sameGeneratedIds('git', source, svg), [
		`<text x="1" class="commit-label">0-${fixedDigits}</text>`,
		'<text class="commit-label" transform="rotate(-45)">\n0-abcdef0\n</text>',
		'<text class="commit-label">2-abcdef0</text>',
		'<text class="tag-label">0-7c3f9a1</text>',
		'<text class="commit-label">0-7c3f9a1x</text>',
	].join(''))
	assert.equal(sameGeneratedIds('flowchart', source, svg), svg)
	assert.equal(sameGeneratedIds('git', source, undefined), undefined)
})
