import path from 'node:path'
import fs from 'node:fs'
import { fileURLToPath } from 'node:url'

export const repo = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..')
export const research = path.join(repo, 'research')
export const corpusDir = path.join(research, 'corpus')
// Everything a run writes goes here, and none of it is committed.
export const out = process.env.STM_RESEARCH_OUT ? path.resolve(process.env.STM_RESEARCH_OUT) : path.join(repo, '.artifacts/research')

// The rows of corpus/manifest.tsv as objects.
export function manifest() {
	const rows = fs.readFileSync(path.join(corpusDir, 'manifest.tsv'), 'utf8').split('\n').filter(Boolean).map(r => r.split('\t'))
	return rows.slice(1).map(r => Object.fromEntries(rows[0].map((h, i) => [h, r[i]])))
}

// The types the corpus is spread over as graphs, and the types whose drawings are measured as graphs: a requirement
// diagram is drawn with the same parts, and the owner's picks of 2026-12-23 include some.
export const GraphTypes = ['flowchart', 'state', 'class', 'er']
export const MeasuredTypes = [...GraphTypes, 'requirement']

// The cases a run covers: all of them, or those whose id holds one of the comma-separated words of `only`.
export function cases(only) {
	const words = (only ?? '').split(',').map(s => s.trim()).filter(Boolean)
	return manifest().filter(c => words.length === 0 || words.some(w => c.case.includes(w)))
}

export async function entrants(only) {
	const dir = path.join(research, 'entrants')
	const words = (only ?? '').split(',').map(s => s.trim()).filter(Boolean)
	const found = []
	for (const file of fs.readdirSync(dir).sort()) {
		if (!file.endsWith('.mjs')) continue
		const e = (await import(path.join(dir, file))).default
		if (words.length === 0 || words.includes(e.name)) found.push(e)
	}
	return found
}

// Options of a command line: --name value pairs and bare flags, with the rest as positionals in `_`.
export function options(argv, flags = []) {
	const o = { _: [] }
	for (let i = 0; i < argv.length; i++) {
		const a = argv[i]
		if (a.startsWith('--')) {
			if (flags.includes(a.slice(2))) o[a.slice(2)] = true
			else o[a.slice(2)] = argv[++i]
		} else o._.push(a)
	}
	return o
}
