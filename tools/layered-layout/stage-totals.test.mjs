import assert from 'node:assert/strict'
import test from 'node:test'
import { header, readStages, stageTotals } from './stage-totals.mjs'

const file = (type, cases, nested, rows) =>
	`# Layered layout stages: ${type}\n\nEach stage of [the design](../design.md) scored alone on the ${cases} ${type} cases with an \`.elk.txt\` recording of\nmermaid.js 12.3.0, ${nested} of them nested.\n\n${header}\n|---|---|---|---|---:|---:|---:|\n${rows.join('\n')}\n\n## Rules read from the recordings\n`

test('adds up the shares of each entry over the types', () => {
	const a = readStages(file('flowchart', '1,000', 10, ['| S1 | Cycle breaking | Same reversed edges | dfs | 50.0% (1 of 2) | 100.0% (1 of 1) | 0.0% (0 of 1) |']), 'a')
	const b = readStages(file('state', 5, 2, ['| S1 | Cycle breaking | Same reversed edges | dfs | 100.0% (2 of 2) | n/a | 100.0% (2 of 2) |']), 'b')
	assert.equal(a.cases, 1000)
	assert.equal(b.nested, 2)
	assert.equal(
		stageTotals([a, b]),
		`1,005 cases with a recording, 12 of them nested.\n\n${header}\n|---|---|---|---|---:|---:|---:|\n| S1 | Cycle breaking | Same reversed edges | dfs | 75.0% (3 of 4) | 100.0% (1 of 1) | 66.7% (2 of 3) |\n`,
	)
})

test('refuses a file without the stage table', () => {
	assert.throws(() => readStages('# nothing\n', 'x.md'), /x.md has no stage table/)
})
