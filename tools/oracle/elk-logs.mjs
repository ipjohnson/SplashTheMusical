// Writes ELK's progress log on every recorded ELK call of the corpus, one file per diagram type, with the lines of
// elk-probe.mjs --log. tools/oracle/README.md describes the files. Each call is laid out as it was recorded, and the
// run with the log must give the recorded result.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import ELK from 'elkjs/lib/elk.bundled.js'
import { buildGraph, logLines, message, readLayouts } from './elk-probe.mjs'
import { checkPinned } from './pinned.mjs'

const here = path.dirname(fileURLToPath(import.meta.url))

const elkVersion = () => JSON.parse(fs.readFileSync(path.join(here, 'package-lock.json'), 'utf8')).packages['node_modules/elkjs'].version

// The recorded cases of a type, as <type>/<name> in ordinal order.
const cases = (corpus, type) => fs.readdirSync(path.join(corpus, type))
	.filter(file => file.endsWith('.elk.txt'))
	.map(file => `${type}/${file.slice(0, -'.elk.txt'.length)}`)
	.sort((a, b) => a < b ? -1 : a > b ? 1 : 0)

// The lines of one type's file, and the problems of the calls whose log could not be read.
export async function typeLines(corpus, type) {
	const elk = new ELK()
	const lines = [
		'# ELK\'s progress log on the recorded ELK calls. Refresh with: mise run elk-logs',
		`# elkjs ${elkVersion()}`,
	]
	const problems = []
	for (const name of cases(corpus, type)) {
		lines.push(`case\t${name}`)
		for (const layout of readLayouts(fs.readFileSync(path.join(corpus, name + '.elk.txt'), 'utf8'))) {
			lines.push(`layout\t${layout.number}`)
			try {
				lines.push(...await logLines(elk, buildGraph(layout.input, true).root, layout.recorded))
			} catch (e) {
				problems.push(`${name} layout ${layout.number}: ${message(e)}`)
			}
		}
	}
	return { lines, problems }
}

async function main() {
	const [corpus, out, ...only] = process.argv.slice(2)
	if (!corpus || !out) {
		console.error('Usage: node tools/oracle/elk-logs.mjs <corpus> <output folder> [types]')
		process.exit(2)
	}
	const problems = checkPinned(here)
	if (problems.length) {
		console.error(`elk-logs: ${problems.join('; ')}. Run npm ci in tools/oracle.`)
		process.exit(2)
	}
	const types = only.length ? only : fs.readdirSync(corpus, { withFileTypes: true })
		.filter(entry => entry.isDirectory() && cases(corpus, entry.name).length)
		.map(entry => entry.name)
		.sort()
	fs.mkdirSync(out, { recursive: true })
	const failed = []
	for (const type of types) {
		const result = await typeLines(corpus, type)
		fs.writeFileSync(path.join(out, `${type}.txt`), result.lines.join('\n') + '\n')
		failed.push(...result.problems)
		console.log(`${type}: ${result.lines.filter(l => l.startsWith('layout\t')).length} calls, ${result.problems.length} unread`)
	}
	// A type whose recordings are all gone keeps no file.
	if (!only.length)
		for (const file of fs.readdirSync(out))
			if (file.endsWith('.txt') && !types.includes(file.slice(0, -'.txt'.length))) fs.rmSync(path.join(out, file))
	if (failed.length) {
		console.error(failed.join('\n'))
		process.exit(1)
	}
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main()
