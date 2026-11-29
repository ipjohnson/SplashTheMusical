import { test } from 'node:test'
import assert from 'node:assert/strict'
import fs from 'node:fs'

const read = file => JSON.parse(fs.readFileSync(new URL(file, import.meta.url), 'utf8'))

// The playground page draws each source with STM and with the site's mermaid.js, so that mermaid.js is the one STM is
// compared against. tools/upstream/bump.sh moves both.
test("the site's mermaid is the oracle's", () => {
	assert.equal(read('../../site/package.json').devDependencies.mermaid, read('../../tools/oracle/package.json').devDependencies.mermaid)
	assert.equal(
		read('../../site/package-lock.json').packages['node_modules/mermaid'].version,
		read('../../tools/oracle/package-lock.json').packages['node_modules/mermaid'].version,
	)
})
