import { test } from 'node:test'
import assert from 'node:assert/strict'
import fs from 'node:fs'
import { isStmSource } from '../../site/.vitepress/theme/playground-source.js'
import { versionedPlaygroundAssets } from '../../site/scripts/playground-assets.mjs'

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

test('an edited mockup uses the STM preview even when its body has an error', () => {
	assert.equal(isStmSource('mockup'), true)
	assert.equal(isStmSource('mockup # comment\nbody: ['), true)
	assert.equal(isStmSource('---\r\ntitle: Account settings\r\n---\r\n%% Notes\r\nmockup\r\nbody: []'), true)
	assert.equal(isStmSource('%%{init: {\n"theme": "dark"\n}}%% mockup\nbody: []'), true)
})

test('Mermaid source that mentions mockup still uses the comparison', () => {
	assert.equal(isStmSource('---\ntitle: mockup\n---\nflowchart LR\n  mockup --> diagram'), false)
	assert.equal(isStmSource('mockupExample\nbody: []'), false)
	assert.equal(isStmSource('%% mockup'), false)
})

test('an AsyncAPI document and an OpenAPI spec use the STM preview', () => {
	assert.equal(isStmSource('asyncapi: 3.0.0\nchannels: {}'), true)
	assert.equal(isStmSource('---\ntitle: Shop\n---\n# The events\n\n# of a shop\nasyncapi: 2.6.0'), true)
	assert.equal(isStmSource("'openapi': 3.1.0"), true)
	assert.equal(isStmSource('{\n  "info": {},\n  "asyncapi": "3.0.0"\n}'), true)
	assert.equal(isStmSource('asyncapi:3.0.0'), false)
	assert.equal(isStmSource('flowchart LR\n  asyncapi: --> b'), false)
	assert.equal(isStmSource('architecture-beta\n  group api(cloud)[API]'), false)
})

test('a source of a type of STM that starts with its keyword uses the STM preview', () => {
	assert.equal(isStmSource('graphql\ntype Query { version: String }'), true)
	assert.equal(isStmSource('---\ntitle: Shop\n---\n%% Notes\ngraphql\r\nscalar Day'), true)
	assert.equal(isStmSource('avro\n"int"'), true)
	assert.equal(isStmSource('protobuf\nmessage Order {}'), true)
	assert.equal(isStmSource('---\n# A walk\nanimation: auto\n---\nprotobuf\r\nmessage Order {}'), true)
	assert.equal(isStmSource('protobuffer\n'), false)
	assert.equal(isStmSource('xsd\n<?xml version="1.0"?>'), true)
	assert.equal(isStmSource('xsds\n'), false)
	assert.equal(isStmSource('wsdl\n<?xml version="1.0"?>'), true)
	assert.equal(isStmSource('sql\nCREATE TABLE a (id int);'), true)
	assert.equal(isStmSource('sqlite\nCREATE TABLE a (id int);'), false)
	assert.equal(isStmSource('jsonschema\n{}'), true)
	assert.equal(isStmSource('graph LR\n  graphql --> b'), false)
	assert.equal(isStmSource('graph\n  a --> b'), false)
	assert.equal(isStmSource('graphqls\ntype Query { version: String }'), false)
})

test('the playground worker and loader URLs change with either asset', () => {
	const worker = fs.readFileSync(new URL('../../site/public/playground/worker.js', import.meta.url), 'utf8')
	const loader = Buffer.from('boot configuration for build one')
	const first = versionedPlaygroundAssets(worker, loader)
	assert.deepEqual(versionedPlaygroundAssets(worker, loader), first)
	assert.ok(first.workerSource.includes(`import { dotnet } from './${first.loaderName}'`))

	for (const changed of [
		versionedPlaygroundAssets(worker + '\n// changed', loader),
		versionedPlaygroundAssets(worker, Buffer.from('boot configuration for build two')),
	]) {
		assert.notEqual(changed.workerName, first.workerName)
		assert.notEqual(changed.loaderName, first.loaderName)
	}
})
