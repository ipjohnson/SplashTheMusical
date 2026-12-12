// Writes ELK's progress log on recorded ELK calls at randomSeed 2 to 9, one file per seed, with the lines of
// elk-probe.mjs --log and without the four layouts alone. Seed 1 is the seed of the recordings, whose log elk-logs.mjs
// writes. The calls are those of the named cases, or of the cases the files hold already.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import ELK from 'elkjs/lib/elk.bundled.js'
import { buildGraph, logLines, message, readLayouts } from './elk-probe.mjs'
import { checkPinned } from './pinned.mjs'

const here = path.dirname(fileURLToPath(import.meta.url))

export const seeds = [2, 3, 4, 5, 6, 7, 8, 9]

const elkVersion = () => JSON.parse(fs.readFileSync(path.join(here, 'package-lock.json'), 'utf8')).packages['node_modules/elkjs'].version

// The cases a file of the folder names, in its order.
const casesIn = file => fs.existsSync(file)
	? fs.readFileSync(file, 'utf8').split('\n').filter(line => line.startsWith('case\t')).map(line => line.slice('case\t'.length))
	: []

// The lines of one seed's file, and the problems of the calls whose log could not be read.
export async function seedLines(corpus, cases, seed) {
	const elk = new ELK()
	const lines = [
		`# ELK's progress log at randomSeed ${seed} on the calls of the cases below. Refresh with: mise run elk-seeds`,
		`# elkjs ${elkVersion()}`,
	]
	const problems = []
	for (const name of cases) {
		lines.push(`case\t${name}`)
		for (const layout of readLayouts(fs.readFileSync(path.join(corpus, name + '.elk.txt'), 'utf8'))) {
			lines.push(`layout\t${layout.number}`)
			try {
				const { root } = buildGraph(layout.input, true)
				root.layoutOptions = { ...root.layoutOptions, randomSeed: String(seed) }
				lines.push(...await logLines(elk, root, undefined, false))
			} catch (e) {
				problems.push(`${name} layout ${layout.number} at seed ${seed}: ${message(e)}`)
			}
		}
	}
	return { lines, problems }
}

async function main() {
	const [corpus, out, ...named] = process.argv.slice(2)
	if (!corpus || !out) {
		console.error('Usage: node tools/oracle/elk-seeds.mjs <corpus> <output folder> [cases]')
		process.exit(2)
	}
	const problems = checkPinned(here)
	if (problems.length) {
		console.error(`elk-seeds: ${problems.join('; ')}. Run npm ci in tools/oracle.`)
		process.exit(2)
	}
	const cases = [...new Set([...casesIn(path.join(out, `${seeds[0]}.txt`)), ...named])]
		.sort((a, b) => a < b ? -1 : a > b ? 1 : 0)
	if (!cases.length) {
		console.error('elk-seeds: no cases named and none in the folder')
		process.exit(2)
	}
	fs.mkdirSync(out, { recursive: true })
	const failed = []
	for (const seed of seeds) {
		const result = await seedLines(corpus, cases, seed)
		fs.writeFileSync(path.join(out, `${seed}.txt`), result.lines.join('\n') + '\n')
		failed.push(...result.problems)
		console.log(`seed ${seed}: ${result.lines.filter(l => l.startsWith('layout\t')).length} calls, ${result.problems.length} unread`)
	}
	if (failed.length) {
		console.error(failed.join('\n'))
		process.exit(1)
	}
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main()
