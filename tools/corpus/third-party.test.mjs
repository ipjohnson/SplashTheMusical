import assert from 'node:assert/strict'
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { test } from 'node:test'
import { fileURLToPath } from 'node:url'
import { caseFiles } from './corpus.mjs'
import { columns, importThirdParty, isThirdParty, permissive, rawUrl, readManifest, sha256 } from './third-party.mjs'

const repo = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..')

const markdown = [
	'# Notes',
	'',
	'```mermaid',
	'pie',
	'  "a" : 1',
	'```',
	'',
	'  ~~~mermaid',
	'    flowchart LR',
	'      A --> B   ',
	'  ~~~',
	'',
].join('\r\n')
const flowchart = 'flowchart LR\n  A --> B\n'
const indented = '\n    sequenceDiagram\n      A->>B: hi\n\n'
const sequence = 'sequenceDiagram\n  A->>B: hi\n'

function setUp(rows, files) {
	const corpus = fs.mkdtempSync(path.join(os.tmpdir(), 'stm-third-party-'))
	fs.mkdirSync(path.join(corpus, 'pie'))
	fs.writeFileSync(path.join(corpus, 'pie', 'docs-pie-001.mmd'), '\n  pie\n    "a" : 1\n')
	fs.mkdirSync(path.join(corpus, 'flowchart'))
	fs.writeFileSync(path.join(corpus, 'flowchart', 'gh-old-repo-1.mmd'), 'flowchart TD\n  X\n')
	fs.mkdirSync(path.join(corpus, 'third-party', 'old', 'repo'), { recursive: true })
	fs.writeFileSync(path.join(corpus, 'third-party', 'old', 'repo', 'LICENSE'), 'old')
	const manifest = path.join(corpus, 'third-party.tsv')
	fs.writeFileSync(manifest, [columns.join('\t'), ...rows.map(r => columns.map(c => r[c] ?? '').join('\t'))].join('\n') + '\n')
	const fetched = []
	const fetch = async url => {
		fetched.push(url)
		return url in files ? Buffer.from(files[url]) : null
	}
	return { corpus, manifest, fetch, fetched }
}

const row = (name, repoName, file, fence, text, license = 'MIT') => ({
	case: name,
	type: name.split('/')[0],
	repo: repoName,
	commit: 'c0ffee',
	path: file,
	fence,
	sha256: sha256(text),
	license,
	license_file: 'LICENSE',
	url: `https://github.com/${repoName}/blob/c0ffee/${file}`,
})

test('writes the pinned fences and files, leaves out duplicates and text without a header, and writes the licences', async () => {
	const rows = [
		row('flowchart/gh-a-docs-1', 'a/docs', 'docs/read me.md', '1', flowchart, 'Apache-2.0'),
		row('pie/gh-a-docs-1', 'a/docs', 'docs/read me.md', '0', 'pie\n  "a" : 1\n', 'Apache-2.0'),
		row('sequence/ms-b-app-1', 'b/app', 'seq.mmd', '', sequence),
		row('sequence/ms-b-app-2', 'b/app', 'copy.mmd', '', sequence),
		row('sequence/gh-c-x-1', 'c/x', 'none.mmd', '', 'hello\n'),
	]
	const { corpus, manifest, fetch } = setUp(rows, {
		[rawUrl('a/docs', 'c0ffee', 'docs/read me.md')]: markdown,
		[rawUrl('a/docs', 'c0ffee', 'LICENSE')]: 'Apache License',
		[rawUrl('a/docs', 'c0ffee', 'NOTICE')]: 'Copyright A',
		[rawUrl('b/app', 'c0ffee', 'seq.mmd')]: indented,
		[rawUrl('b/app', 'c0ffee', 'copy.mmd')]: sequence,
		[rawUrl('b/app', 'c0ffee', 'LICENSE')]: 'MIT License',
		[rawUrl('b/app', 'c0ffee', 'NOTICE')]: 'not fetched for MIT',
		[rawUrl('c/x', 'c0ffee', 'none.mmd')]: 'hello\n',
		[rawUrl('c/x', 'c0ffee', 'LICENSE')]: 'MIT License',
	})

	const counts = await importThirdParty({ manifest, corpus, fetch })

	assert.deepEqual(counts, { written: 2, duplicate: 2, header: 1, licenses: 2, notices: 1 })
	assert.equal(rawUrl('a/docs', 'c0ffee', 'docs/read me.md'), 'https://raw.githubusercontent.com/a/docs/c0ffee/docs/read%20me.md')
	assert.equal(fs.readFileSync(path.join(corpus, 'flowchart', 'gh-a-docs-1.mmd'), 'utf8'), flowchart)
	assert.equal(fs.readFileSync(path.join(corpus, 'sequence', 'ms-b-app-1.mmd'), 'utf8'), sequence)
	assert.ok(!fs.existsSync(path.join(corpus, 'pie', 'gh-a-docs-1.mmd')), 'the text of docs-pie-001')
	assert.ok(!fs.existsSync(path.join(corpus, 'sequence', 'ms-b-app-2.mmd')), 'the text of ms-b-app-1')
	assert.ok(!fs.existsSync(path.join(corpus, 'flowchart', 'gh-old-repo-1.mmd')), 'a case the manifest no longer names')
	assert.ok(fs.existsSync(path.join(corpus, 'pie', 'docs-pie-001.mmd')))
	const dir = path.join(corpus, 'third-party')
	const licenses = fs.readdirSync(dir, { recursive: true, withFileTypes: true })
		.filter(e => e.isFile())
		.map(e => path.relative(dir, path.join(e.parentPath, e.name)).split(path.sep).join('/'))
		.sort()
	assert.deepEqual(licenses, ['a/docs/LICENSE', 'a/docs/NOTICE', 'b/app/LICENSE'])
	assert.equal(fs.readFileSync(path.join(dir, 'a', 'docs', 'NOTICE'), 'utf8'), 'Copyright A')
})

test('a text whose hash differs, a missing file and a licence that is not permissive fail with the case named and write nothing', async () => {
	const rows = [
		row('sequence/gh-a-b-1', 'a/b', 'seq.mmd', '', sequence),
		row('sequence/gh-a-b-2', 'a/b', 'gone.mmd', '', sequence),
		row('flowchart/gh-g-p-1', 'g/p', 'f.mmd', '', flowchart, 'GPL-3.0-only'),
		row('flowchart/gh-a-b-3', 'a/b', 'f.mmd', '', 'flowchart TD\n  A\n'),
	]
	const { corpus, manifest, fetch } = setUp(rows, {
		[rawUrl('a/b', 'c0ffee', 'seq.mmd')]: 'sequenceDiagram\n  A->>B: changed\n',
		[rawUrl('a/b', 'c0ffee', 'f.mmd')]: 'flowchart TD\n  A\n',
		[rawUrl('a/b', 'c0ffee', 'LICENSE')]: 'MIT License',
		[rawUrl('g/p', 'c0ffee', 'f.mmd')]: flowchart,
	})

	await assert.rejects(importThirdParty({ manifest, corpus, fetch }), e => {
		const lines = e.message.split('\n')
		assert.equal(lines.length, 3)
		assert.match(lines[0], /^flowchart\/gh-g-p-1: the licence GPL-3.0-only is not one of /)
		assert.match(lines[1], /^sequence\/gh-a-b-1: the text of .* has the SHA-256 /)
		assert.equal(lines[2], 'sequence/gh-a-b-2: a/b@c0ffee has no gone.mmd')
		return true
	})
	assert.ok(fs.existsSync(path.join(corpus, 'flowchart', 'gh-old-repo-1.mmd')))
	assert.ok(!fs.existsSync(path.join(corpus, 'flowchart', 'gh-a-b-3.mmd')))
	assert.equal(fs.readFileSync(path.join(corpus, 'third-party', 'old', 'repo', 'LICENSE'), 'utf8'), 'old')
})

test('a missing licence file fails with the repo named', async () => {
	const { corpus, manifest, fetch } = setUp([row('sequence/gh-a-b-1', 'a/b', 'seq.mmd', '', sequence)], {
		[rawUrl('a/b', 'c0ffee', 'seq.mmd')]: sequence,
	})
	await assert.rejects(importThirdParty({ manifest, corpus, fetch }), { message: 'a/b: c0ffee has no LICENSE' })
	assert.ok(fs.existsSync(path.join(corpus, 'flowchart', 'gh-old-repo-1.mmd')))
})

test('each gh and ms case of the corpus is a row of corpus/third-party.tsv with its text, licence and licence file', () => {
	const corpus = path.join(repo, 'corpus')
	const rows = new Map(readManifest(path.join(corpus, 'third-party.tsv')).map(r => [r.case, r]))
	const problems = []
	for (const [type, file] of caseFiles(corpus).filter(([, f]) => isThirdParty(f))) {
		const name = `${type}/${file.slice(0, -4)}`
		const r = rows.get(name)
		if (!r) {
			problems.push(`${name}: not in corpus/third-party.tsv`)
			continue
		}
		if (sha256(fs.readFileSync(path.join(corpus, type, file), 'utf8')) !== r.sha256) problems.push(`${name}: its text is not the pinned text`)
		if (!permissive.has(r.license)) problems.push(`${name}: ${r.license}`)
		const license = path.join(corpus, 'third-party', ...r.repo.split('/'), path.posix.basename(r.license_file))
		if (!fs.existsSync(license)) problems.push(`${name}: no ${path.relative(repo, license)}`)
	}
	assert.deepEqual(problems, [])
})
