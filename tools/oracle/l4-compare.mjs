// Compares the committed L4 outcomes with the ones a raster.mjs run wrote, as CI's l4 job does on each pull request.
// tools/oracle/README.md describes the check.
//
//   node l4-compare.mjs <committed-dir> <written-dir>
//
// Both folders hold raster.mjs's <type>.txt files. The run fails when a case is worse in written-dir than in
// committed-dir, or when a line is not a case, a tab and an outcome. It prints each case whose outcome differs, each
// case with a line in only one of the folders, and a total. A better, new, removed or otherwise changed case does not
// fail the run.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

// A higher rank is a better outcome. pass and n/a both agree with mermaid.js: n/a is a case that both refuse.
export const outcomeRank = { fail: 0, report: 1, pass: 2, 'n/a': 2 }

// Each outcome by case name, from the lines of one or more <type>.txt files. A bad line is added to problems.
export function parseOutcomes(lines, source, outcomes = new Map(), problems = []) {
	lines.forEach((line, i) => {
		if (line === '' || line.startsWith('#')) return
		const fields = line.split('\t')
		if (fields.length !== 2 || fields[0] === '' || !Object.hasOwn(outcomeRank, fields[1])) {
			problems.push(`${source}:${i + 1}: ${line} is not a case, a tab and pass, fail, n/a or report`)
		} else if (outcomes.has(fields[0])) {
			problems.push(`${source}:${i + 1}: ${fields[0]} is listed twice`)
		} else {
			outcomes.set(fields[0], fields[1])
		}
	})
	return outcomes
}

// The outcomes of every <type>.txt file of a folder. A folder that does not exist has none.
export function readOutcomes(dir, problems = []) {
	const outcomes = new Map()
	if (!fs.existsSync(dir)) return outcomes
	for (const file of fs.readdirSync(dir).filter(f => f.endsWith('.txt')).sort()) {
		const text = fs.readFileSync(path.join(dir, file), 'utf8')
		parseOutcomes(text.split('\n'), path.join(dir, file), outcomes, problems)
	}
	return outcomes
}

// Each case whose outcome differs or that has a line in only one map, in case name order. kind is worse, better,
// changed, new or removed.
export function compareOutcomes(committed, written) {
	const names = [...new Set([...committed.keys(), ...written.keys()])].sort()
	const changes = []
	for (const name of names) {
		const before = committed.get(name)
		const after = written.get(name)
		if (before === after) continue
		const kind = before === undefined ? 'new'
			: after === undefined ? 'removed'
				: outcomeRank[after] < outcomeRank[before] ? 'worse'
					: outcomeRank[after] > outcomeRank[before] ? 'better'
						: 'changed'
		changes.push({ kind, name, before, after })
	}
	return changes
}

export function formatChange({ kind, name, before, after }) {
	if (kind === 'new') return `new\t${name}\t${after}`
	if (kind === 'removed') return `removed\t${name}\t${before}`
	return `${kind}\t${name}\t${before} -> ${after}`
}

export const kinds = ['worse', 'better', 'changed', 'new', 'removed']

export function summary(changes) {
	const count = kind => changes.filter(c => c.kind === kind).length
	return `L4 outcomes against the committed ones: ${kinds.map(k => `${count(k)} ${k}`).join(', ')}`
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
	const [, , committedDir, writtenDir] = process.argv
	if (!committedDir || !writtenDir) {
		console.error('usage: node l4-compare.mjs <committed-dir> <written-dir>')
		process.exit(2)
	}
	const problems = []
	const changes = compareOutcomes(readOutcomes(committedDir, problems), readOutcomes(writtenDir, problems))
	for (const kind of kinds) {
		for (const change of changes.filter(c => c.kind === kind)) console.log(formatChange(change))
	}
	console.log(summary(changes))
	for (const problem of problems) console.error(problem)
	const worse = changes.filter(c => c.kind === 'worse').length
	if (worse) console.error(`${worse === 1 ? '1 case is' : `${worse} cases are`} worse than ${committedDir} records. Each worse line names the committed outcome and this run's`)
	process.exit(worse || problems.length ? 1 : 0)
}
