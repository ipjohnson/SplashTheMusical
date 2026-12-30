// Reads the facts draw.mjs wrote, and guards the held-out part of the corpus.
import fs from 'node:fs'
import path from 'node:path'
import { manifest, out } from './paths.mjs'

export function factsOf(entrant, caseId) {
	const file = path.join(out, 'facts', entrant, caseId + '.json')
	return fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : null
}

const splits = new Map(manifest().map(c => [c.case, c.split]))
export const splitOf = caseId => splits.get(caseId) ?? 'work'

// Anything that chooses a metric, a threshold or a weight calls this with the cases it reads.
export function refuseHeldOut(caseIds, purpose) {
	const held = [...new Set(caseIds)].filter(c => splitOf(c) === 'held-out')
	if (held.length) throw new Error(`${purpose} reads ${held.length} held-out case${held.length > 1 ? 's' : ''}, such as ${held[0]}. The held-out part of research/corpus only tests what was settled on the working part`)
}

// A drawing kept by its hash, so a later run can measure a picked drawing again with a new metric.
export function keep(f) {
	const file = path.join(out, 'drawings', f.hash + '.json')
	fs.mkdirSync(path.dirname(file), { recursive: true })
	if (!fs.existsSync(file)) fs.writeFileSync(file, JSON.stringify(f))
}

export function kept(hash) {
	const file = path.join(out, 'drawings', hash + '.json')
	return fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : null
}
