// Checks the fenced TypeScript and Dart blocks of the site's Markdown against the packages tools/packages/transpiled.sh
// writes: tsc type-checks each `ts` block against the tarball of splash-the-musical in .artifacts/transpiled/npm, and
// dart analyze checks each `dart` block against the package in .artifacts/transpiled/pub. A fence word `continues`
// appends a block to the sample of the block of its language before it on the page, and `no-compile` skips it, as
// SiteSampleTests does for C#. A problem names the page, the line and the compiler's message, and the script then
// exits 1.
//
//   node tools/site/samples.mjs [--site <folder>] [--npm <folder>] [--pub <folder>] [--work <folder>]

import { spawnSync } from 'node:child_process'
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs'
import { dirname, join, relative, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'

export const Continues = 'continues'
export const NoCompile = 'no-compile'

export const TypeScriptVersion = '7.0.2'
export const NodeTypesVersion = '22.20.8'

// What a sample may use without declaring it, as SiteSamples.Prelude gives the C# samples.
export const Source = 'flowchart LR\n  a --> b'

export const Languages = {
	ts: { names: ['ts', 'typescript'], label: 'TypeScript' },
	dart: { names: ['dart'], label: 'Dart' },
}

const repo = resolve(dirname(fileURLToPath(import.meta.url)), '../..')

// The fenced blocks of one page by language, each sample a block with the blocks that continue it.
export function readSamples(page, markdown) {
	const samples = { ts: [], dart: [] }
	const lines = markdown.split('\n')
	for (let i = 0; i < lines.length; i++) {
		const line = lines[i].replace(/\r$/, '')
		const indent = line.length - line.trimStart().length
		const fence = line.slice(indent)
		if (!fence.startsWith('```') && !fence.startsWith('~~~')) {
			continue
		}

		const fenceChar = fence[0]
		let fenceLength = 0
		while (fence[fenceLength] === fenceChar) fenceLength++
		const info = fence.slice(fenceLength).trim()
		const body = []
		let j = i + 1
		for (; j < lines.length; j++) {
			const content = lines[j].replace(/\r$/, '')
			const closing = content.trim()
			if (closing.length >= fenceLength && [...closing].every(c => c === fenceChar)) {
				break
			}

			const own = content.length - content.trimStart().length
			body.push(content.slice(Math.min(indent, own)))
		}

		const fenceLine = i + 1
		i = j
		const { language, words, problem } = readInfo(info)
		if (!language || (!problem && words.includes(NoCompile))) {
			continue
		}

		const block = { page, line: fenceLine, text: body.join('\n') + '\n' }
		const list = samples[language]
		if (problem) {
			list.push({ page, line: fenceLine, blocks: [block], problem: `${page}:${fenceLine}: ${problem}` })
		} else if (!words.includes(Continues)) {
			list.push({ page, line: fenceLine, blocks: [block] })
		} else if (list.length === 0) {
			list.push({ page, line: fenceLine, blocks: [block], problem: `${page}:${fenceLine}: the block continues no ${Languages[language].label} block before it on the page.` })
		} else {
			list.at(-1).blocks.push(block)
		}
	}

	return samples
}

function readInfo(info) {
	const end = info.search(/[\s{[:]/)
	const name = (end < 0 ? info : info.slice(0, end)).toLowerCase()
	const language = Object.keys(Languages).find(key => Languages[key].names.includes(name))
	if (!language) {
		return { language: null, words: [] }
	}

	const words = []
	let word = ''
	let closer = ''
	for (const c of (end < 0 ? '' : info.slice(end)) + ' ') {
		if (closer) {
			closer = c === closer ? '' : closer
		} else if (c === '{' || c === '[') {
			closer = c === '{' ? '}' : ']'
		} else if (/\s/.test(c)) {
			if (word) words.push(word)
			word = ''
		} else {
			word += c
		}
	}

	const label = Languages[language].label
	const unknown = words.find(w => ![Continues, NoCompile, ':line-numbers', ':no-line-numbers'].includes(w))
	if (unknown) {
		return { language, words, problem: `the fence '${info}' has the word '${unknown}', and a ${label} fence knows only '${Continues}' and '${NoCompile}' after a space.` }
	}

	if (words.includes(Continues) && words.includes(NoCompile)) {
		return { language, words, problem: `the fence '${info}' is both '${Continues}' and '${NoCompile}'.` }
	}

	return { language, words }
}

// One file of a sample: its text and, per line of it, the page and line it came from. Dart wants its directives before
// any declaration, so a continued Dart block's leading imports join those of the blocks before it.
export function assemble(sample, language, header = []) {
	const directives = []
	const rest = []
	for (const block of sample.blocks) {
		const lines = block.text.replace(/\n$/, '').split('\n')
		let split = 0
		if (language === 'dart') {
			while (split < lines.length && /^\s*(import|export|library|part)\b|^\s*(\/\/.*)?$/.test(lines[split])) split++
			while (split > 0 && lines[split - 1].trim() === '') split--
		}

		lines.forEach((text, k) => (k < split ? directives : rest).push({ text, page: block.page, line: block.line + 1 + k }))
	}

	const all = [...header.map(text => ({ text, page: null, line: null })), ...directives, ...rest]
	return { text: all.map(l => l.text).join('\n') + '\n', origins: all.map(l => (l.page ? { page: l.page, line: l.line } : null)) }
}

// The errors of tsc's output, each with its file, line and message. tsc writes a message over several lines with the
// later ones indented.
export function parseTsc(output) {
	const errors = []
	for (const line of output.split('\n')) {
		const match = line.match(/^(.+?)\((\d+),\d+\): error (TS\d+): (.*)$/) ?? line.match(/^(.+?):(\d+):\d+ - error (TS\d+): (.*)$/)
		if (match) {
			errors.push({ file: match[1].replace(/\\/g, '/'), line: Number(match[2]), code: match[3], message: match[4] })
		} else if (/^\s+\S/.test(line) && errors.length > 0) {
			errors.at(-1).message += ' ' + line.trim()
		}
	}

	return errors
}

// The errors and warnings of dart analyze --format=machine: SEVERITY|TYPE|CODE|FILE|LINE|COLUMN|LENGTH|MESSAGE.
export function parseDart(output) {
	const errors = []
	for (const line of output.split('\n')) {
		const fields = line.split('|')
		if (fields.length < 8 || !['ERROR', 'WARNING'].includes(fields[0])) {
			continue
		}

		errors.push({
			file: fields[3].replace(/\\/g, '/'),
			line: Number(fields[4]),
			code: fields[2].toLowerCase(),
			message: fields.slice(7).join('|').replace(/\\(.)/g, '$1'),
		})
	}

	return errors
}

// A compiler error as the page and line of the sample it fell in.
export function describe(error, files) {
	const file = files.find(f => error.file === f.path || error.file.endsWith('/' + f.name))
	const origin = file?.origins[error.line - 1]
	if (origin) {
		return `${origin.page}:${origin.line}: ${error.code}: ${error.message}`
	}

	const at = file ? `${file.sample.page}:${file.sample.line}` : error.file
	return `${at}: ${error.code}: ${error.message}`
}

export function readSite(site) {
	const samples = { ts: [], dart: [] }
	for (const file of pages(site).sort()) {
		const page = relative(repo, file).replace(/\\/g, '/')
		const found = readSamples(page, readFileSync(file, 'utf8'))
		samples.ts.push(...found.ts)
		samples.dart.push(...found.dart)
	}

	return samples
}

function pages(folder) {
	return readdirSync(folder, { withFileTypes: true }).flatMap(entry => {
		const path = join(folder, entry.name)
		if (entry.isDirectory()) {
			return entry.name === 'node_modules' || entry.name.startsWith('.') ? [] : pages(path)
		}

		return entry.name.endsWith('.md') ? [path] : []
	})
}

function run(command, args, cwd) {
	const result = spawnSync(command, args, { cwd, encoding: 'utf8', shell: process.platform === 'win32', maxBuffer: 64 * 1024 * 1024 })
	if (result.error) {
		throw result.error
	}

	return { status: result.status, output: `${result.stdout}${result.stderr}` }
}

function must(command, args, cwd, what) {
	const { status, output } = run(command, args, cwd)
	if (status !== 0) {
		throw new Error(`${what} failed:\n${output}`)
	}
}

export function checkTypeScript(samples, npm, work) {
	if (samples.length === 0) {
		return []
	}

	const tarball = readdirSync(npm).find(name => /^splash-the-musical-\d.*\.tgz$/.test(name))
	if (!tarball) {
		throw new Error(`${npm} holds no tarball of splash-the-musical. Run mise run transpiled first.`)
	}

	mkdirSync(work, { recursive: true })
	const manifest = {
		name: 'site-samples',
		private: true,
		type: 'module',
		dependencies: { 'splash-the-musical': `file:${join(npm, tarball)}` },
		devDependencies: { '@types/node': NodeTypesVersion, typescript: TypeScriptVersion },
	}
	const manifestText = JSON.stringify(manifest, null, 2) + '\n'
	const manifestPath = join(work, 'package.json')
	if (!existsSync(manifestPath) || readFileSync(manifestPath, 'utf8') !== manifestText || !existsSync(join(work, 'node_modules'))) {
		rmSync(join(work, 'node_modules'), { recursive: true, force: true })
		rmSync(join(work, 'package-lock.json'), { force: true })
		writeFileSync(manifestPath, manifestText)
	}

	// The tarball changes with each run of transpiled.sh under the same name, so it is installed each time.
	must('npm', ['install', '--no-audit', '--no-fund', '--loglevel=error'], work, 'npm install in ' + work)
	writeFileSync(join(work, 'givens.d.ts'), `declare const source: string;\n`)
	writeFileSync(join(work, 'tsconfig.json'), JSON.stringify({
		compilerOptions: {
			target: 'es2022',
			lib: ['es2022', 'dom'],
			types: ['node'],
			module: 'nodenext',
			strict: true,
			noEmit: true,
			skipLibCheck: true,
		},
		include: ['givens.d.ts', 'samples'],
	}, null, 2) + '\n')

	const files = samples.map((sample, n) => {
		const name = `sample-${n}.ts`
		const { text, origins } = assemble(sample, 'ts')
		// Each file is a module, so two samples may declare the same name.
		return { name, path: `samples/${name}`, sample, text: text + 'export {};\n', origins }
	})
	return compile(work, 'samples', files, () => {
		const { output } = run(process.execPath, [join(work, 'node_modules/typescript/bin/tsc'), '-p', '.', '--pretty', 'false'], work)
		return parseTsc(output)
	})
}

export function checkDart(samples, pub, work) {
	if (samples.length === 0) {
		return []
	}

	if (!existsSync(join(pub, 'pubspec.yaml'))) {
		throw new Error(`${pub} holds no pubspec.yaml. Run mise run transpiled first.`)
	}

	mkdirSync(join(work, 'lib'), { recursive: true })
	writeFileSync(join(work, 'pubspec.yaml'), [
		'name: site_samples',
		'publish_to: none',
		'environment:',
		'  sdk: ^3.0.0',
		'dependencies:',
		'  splash_the_musical:',
		`    path: ${JSON.stringify(pub)}`,
		'',
	].join('\n'))
	writeFileSync(join(work, 'lib/givens.dart'), `const source = ${JSON.stringify(Source)};\n`)
	must('dart', ['pub', 'get'], work, 'dart pub get in ' + work)

	const header = ["import 'package:site_samples/givens.dart'; // ignore: unused_import"]
	const files = samples.map((sample, n) => {
		const name = `sample_${n}.dart`
		const { text, origins } = assemble(sample, 'dart', header)
		return { name, path: `bin/${name}`, sample, text, origins }
	})
	return compile(work, 'bin', files, () => {
		const { output } = run('dart', ['analyze', '--format=machine', 'bin'], work)
		return parseDart(output)
	})
}

function compile(work, folder, files, check) {
	rmSync(join(work, folder), { recursive: true, force: true })
	mkdirSync(join(work, folder), { recursive: true })
	const problems = files.filter(f => f.sample.problem).map(f => f.sample.problem)
	const checked = files.filter(f => !f.sample.problem)
	for (const file of checked) {
		writeFileSync(join(work, file.path), file.text)
	}

	return checked.length === 0 ? problems : [...problems, ...check().map(error => describe(error, checked))]
}

function argument(args, name, fallback) {
	const i = args.indexOf(name)
	return resolve(i >= 0 ? args[i + 1] : fallback)
}

function main(args) {
	const site = argument(args, '--site', join(repo, 'site'))
	const npm = argument(args, '--npm', join(repo, '.artifacts/transpiled/npm'))
	const pub = argument(args, '--pub', join(repo, '.artifacts/transpiled/pub'))
	const work = argument(args, '--work', join(repo, '.artifacts/site-samples'))
	const samples = readSite(site)
	const started = Date.now()
	const problems = [
		...checkTypeScript(samples.ts, npm, join(work, 'ts')),
		...checkDart(samples.dart, pub, join(work, 'dart')),
	]
	const seconds = ((Date.now() - started) / 1000).toFixed(1)
	if (problems.length > 0) {
		for (const problem of problems) {
			console.error(problem)
			if (process.env.GITHUB_ACTIONS) {
				const [, file, line, message] = problem.match(/^(.+?):(\d+): (.*)$/) ?? []
				if (file) console.log(`::error file=${file},line=${line}::${message.replace(/%/g, '%25').replace(/\r?\n/g, '%0A')}`)
			}
		}
		console.error(`${problems.length} problems in the site's TypeScript and Dart samples.`)
		process.exit(1)
	}

	console.log(`${samples.ts.length} TypeScript and ${samples.dart.length} Dart samples check, in ${seconds} s.`)
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
	try {
		main(process.argv.slice(2))
	} catch (error) {
		console.error(error.message)
		process.exit(1)
	}
}
