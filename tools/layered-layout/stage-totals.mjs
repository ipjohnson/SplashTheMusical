// Adds up the stage tables of .artifacts/layered-layout/stages, which `mise run stages` writes, one file per type and
// no totals.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

export const header = '| # | Stage | Measure | Entry | All | Flat | Nested |'
const separator = '|---|---|---|---|---:|---:|---:|'

const number = text => {
	const value = Number(text.replaceAll(',', ''))
	if (!Number.isInteger(value)) throw new Error(`${text} is not a count`)
	return value
}

const count = value => value.toLocaleString('en-US')

// A cell: "95.7% (89 of 93)", or "n/a" when no case applies.
function readCell(cell) {
	if (cell === 'n/a') return { passed: 0, applies: 0 }
	const match = /^\d+\.\d% \(([\d,]+) of ([\d,]+)\)$/.exec(cell)
	if (!match) throw new Error(`${cell} is not a share`)
	return { passed: number(match[1]), applies: number(match[2]) }
}

const cell = ({ passed, applies }) => (applies === 0 ? 'n/a' : `${(100 * passed / applies).toFixed(1)}% (${count(passed)} of ${count(applies)})`)

/** The cases, nested cases and rows of one type's file. */
export function readStages(text, name) {
	const lines = text.split('\n')
	const at = lines.indexOf(header)
	if (at < 0 || lines[at + 1] !== separator) throw new Error(`${name} has no stage table`)
	const rows = []
	for (const line of lines.slice(at + 2)) {
		if (!line.startsWith('|')) break
		const cells = line.slice(1, -1).split('|').map(c => c.trim())
		if (cells.length !== 7) throw new Error(`${name}: ${line} does not have 7 cells`)
		rows.push({ key: cells.slice(0, 4), shares: cells.slice(4).map(readCell) })
	}
	const cases = /scored alone on the ([\d,]+) \S+ cases /.exec(text)
	const nested = /, ([\d,]+) of them nested\./.exec(text)
	if (!cases || !nested) throw new Error(`${name} gives no case counts`)
	return { cases: number(cases[1]), nested: number(nested[1]), rows }
}

/** The totals of every type's file: the case counts and one row per entry, in the order of the first file. */
export function stageTotals(files) {
	const totals = new Map()
	let cases = 0
	let nested = 0
	for (const file of files) {
		cases += file.cases
		nested += file.nested
		for (const row of file.rows) {
			const key = row.key.join('|')
			const total = totals.get(key) ?? { key: row.key, shares: [0, 1, 2].map(() => ({ passed: 0, applies: 0 })) }
			row.shares.forEach((s, i) => {
				total.shares[i].passed += s.passed
				total.shares[i].applies += s.applies
			})
			totals.set(key, total)
		}
	}
	const lines = [`${count(cases)} cases with a recording, ${count(nested)} of them nested.`, '', header, separator]
	for (const { key, shares } of totals.values()) lines.push(`| ${[...key, ...shares.map(cell)].join(' | ')} |`)
	return lines.join('\n') + '\n'
}

/** The totals of the type files of a folder, all its `.md` files but the README. */
export function folderTotals(folder) {
	if (!fs.existsSync(folder)) throw new Error(`${folder} does not exist. Run mise run stages first`)
	const names = fs.readdirSync(folder).filter(f => f.endsWith('.md') && f !== 'README.md').sort()
	if (names.length === 0) throw new Error(`${folder} has no stage files`)
	return stageTotals(names.map(n => readStages(fs.readFileSync(path.join(folder, n), 'utf8'), n)))
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
	process.stdout.write(folderTotals(process.argv[2] ?? '.artifacts/layered-layout/stages'))
}
