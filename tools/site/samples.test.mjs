import assert from 'node:assert/strict'
import { spawnSync } from 'node:child_process'
import { existsSync, mkdtempSync, rmSync } from 'node:fs'
import { tmpdir } from 'node:os'
import { dirname, join, resolve } from 'node:path'
import { test } from 'node:test'
import { fileURLToPath } from 'node:url'
import { assemble, checkDart, checkTypeScript, describe, parseDart, parseTsc, readSamples } from './samples.mjs'

const page = 'site/guide/sample.md'
const repo = resolve(dirname(fileURLToPath(import.meta.url)), '../..')
const npm = join(repo, '.artifacts/transpiled/npm')
const pub = join(repo, '.artifacts/transpiled/pub')

test('reads ts and dart blocks of a code group by their language and line', () => {
	const markdown = [
		'::: code-group',
		'```csharp [C#]',
		'var a = 1;',
		'```',
		'```ts [TypeScript]',
		'const a = 1',
		'```',
		'```dart [Dart]',
		'void main() {}',
		'```',
		':::',
	].join('\n')

	const samples = readSamples(page, markdown)

	assert.deepEqual(samples.ts.map(s => s.line), [5])
	assert.equal(samples.ts[0].blocks[0].text, 'const a = 1\n')
	assert.deepEqual(samples.dart.map(s => s.line), [8])
	assert.equal(samples.ts[0].problem, undefined)
})

test('a continued block joins the sample of its own language before it, and a no-compile block is skipped', () => {
	const markdown = [
		'```typescript', 'const a = 1', '```',
		'```dart', 'void main() {}', '```',
		'```ts no-compile', 'not TypeScript', '```',
		'```ts continues', 'const b = a + 1', '```',
	].join('\n')

	const samples = readSamples(page, markdown)

	assert.equal(samples.ts.length, 1)
	assert.deepEqual(samples.ts[0].blocks.map(b => b.line), [1, 10])
	assert.equal(samples.dart.length, 1)
})

test('a fence in a list item and a longer fence are read', () => {
	const samples = readSamples(page, '1. Render it:\n\n   ```ts\n   const a = 1\n   ```\n\n````dart\nconst s = """\n```\n""";\n````\n')

	assert.equal(samples.ts[0].blocks[0].text, 'const a = 1\n')
	assert.equal(samples.dart[0].line, 7)
	assert.equal(samples.dart[0].blocks[0].text, 'const s = """\n```\n""";\n')
})

for (const [markdown, problem] of [
	['```ts continue\nconst a = 1\n```\n', "the word 'continue'"],
	['```dart:no-compile\nvoid main() {}\n```\n', "the word ':no-compile'"],
	['```ts continues no-compile\nconst a = 1\n```\n', 'both'],
	['```dart continues\nvoid main() {}\n```\n', 'continues no Dart block'],
]) {
	test(`a fence the reader cannot follow is a problem: ${problem}`, () => {
		const samples = readSamples(page, markdown)
		const sample = [...samples.ts, ...samples.dart][0]

		assert.ok(sample.problem.startsWith(`${page}:1: `), sample.problem)
		assert.ok(sample.problem.includes(problem), sample.problem)
	})
}

test('titles, highlights and line numbers are no markers', () => {
	const samples = readSamples(page, '```ts [index.ts] {1}\nconst a = 1\n```\n\n```dart:line-numbers\nvoid main() {}\n```\n')

	assert.equal(samples.ts[0].problem, undefined)
	assert.equal(samples.dart[0].problem, undefined)
})

test('a continued Dart block puts its imports before the declarations and keeps each line its origin', () => {
	const sample = readSamples(page, "```dart\nvoid main() {}\n```\n\n```dart continues\nimport 'dart:io';\n\nvoid run() {}\n```\n").dart[0]

	const { text, origins } = assemble(sample, 'dart', ['// header'])

	assert.equal(text, "// header\nimport 'dart:io';\nvoid main() {}\n\nvoid run() {}\n")
	assert.deepEqual(origins, [null, { page, line: 6 }, { page, line: 2 }, { page, line: 7 }, { page, line: 8 }])
})

test('reads tsc errors with their continued messages', () => {
	const output = "samples/sample-0.ts(3,5): error TS2339: Property 'x' does not exist on type 'Y'.\n  Did you mean 'z'?\nsamples/sample-1.ts:2:1 - error TS2304: Cannot find name 'q'.\n"

	assert.deepEqual(parseTsc(output), [
		{ file: 'samples/sample-0.ts', line: 3, code: 'TS2339', message: "Property 'x' does not exist on type 'Y'. Did you mean 'z'?" },
		{ file: 'samples/sample-1.ts', line: 2, code: 'TS2304', message: "Cannot find name 'q'." },
	])
})

test('reads the errors and warnings of dart analyze and leaves out its infos', () => {
	const output = [
		'ERROR|COMPILE_TIME_ERROR|UNDEFINED_FUNCTION|/w/bin/sample_0.dart|4|3|5|The function \'renderSvgg\' isn\'t defined.',
		'INFO|LINT|AVOID_PRINT|/w/bin/sample_0.dart|5|3|5|Don\'t print.',
		'WARNING|STATIC_WARNING|UNUSED_LOCAL_VARIABLE|/w/bin/sample_1.dart|2|9|1|The value of the local variable \'a\' isn\'t used.',
	].join('\n')

	assert.deepEqual(parseDart(output).map(e => [e.file, e.line, e.code]), [
		['/w/bin/sample_0.dart', 4, 'undefined_function'],
		['/w/bin/sample_1.dart', 2, 'unused_local_variable'],
	])
})

test('an error names the page and line of the sample it fell in', () => {
	const sample = readSamples(page, 'Text.\n\n```ts\nconst a = 1\nconst b = a.x\n```\n').ts[0]
	const { origins } = assemble(sample, 'ts')

	const problem = describe({ file: '/w/samples/sample-0.ts', line: 2, code: 'TS2339', message: 'No x.' }, [{ name: 'sample-0.ts', path: 'samples/sample-0.ts', sample, origins }])

	assert.equal(problem, `${page}:5: TS2339: No x.`)
})

const tarballBuilt = existsSync(npm) && spawnSync('sh', ['-c', `ls "${npm}"/splash-the-musical-[0-9]*.tgz`]).status === 0

test('tsc checks a TypeScript sample against the tarball and names the page, line and message of an error', { skip: !tarballBuilt && 'mise run transpiled has not written .artifacts/transpiled/npm' }, () => {
	const work = mkdtempSync(join(tmpdir(), 'site-samples-ts-'))
	try {
		const markdown = "```ts\nimport { renderSvg } from 'splash-the-musical'\n\nconst svg: string = renderSvg(source)\n```\n\n```ts\nimport { renderSvg } from 'splash-the-musical'\n\nconst svg = renderSvgg(source)\n```\n"
		const problems = checkTypeScript(readSamples(page, markdown).ts, npm, work)

		assert.equal(problems.length, 1, problems.join('\n'))
		assert.ok(problems[0].startsWith(`${page}:10: TS2`), problems[0])
		assert.ok(problems[0].includes('renderSvgg'), problems[0])
	} finally {
		rmSync(work, { recursive: true, force: true })
	}
})

test('dart analyze checks a Dart sample against the package and names the page, line and message of an error', { skip: !existsSync(join(pub, 'pubspec.yaml')) && 'mise run transpiled has not written .artifacts/transpiled/pub' }, () => {
	const work = mkdtempSync(join(tmpdir(), 'site-samples-dart-'))
	try {
		const markdown = "```dart\nimport 'package:splash_the_musical/splash_the_musical.dart';\n\nvoid main() {\n  print(renderSvg(source));\n}\n```\n\n```dart\nimport 'package:splash_the_musical/splash_the_musical.dart';\n\nvoid main() {\n  print(renderSvgg(source));\n}\n```\n"
		const problems = checkDart(readSamples(page, markdown).dart, pub, work)

		assert.equal(problems.length, 1, problems.join('\n'))
		assert.ok(problems[0].startsWith(`${page}:13: undefined_function: `), problems[0])
		assert.ok(problems[0].includes('renderSvgg'), problems[0])
	} finally {
		rmSync(work, { recursive: true, force: true })
	}
})
