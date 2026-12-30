// Writes a picks file the pick page downloaded to research/picks/<round>-<date>.json, in the form the committed
// picks have, to keep it as evidence.
//
//   node research/cli/keep-picks.mjs <picks.json>... [--note text]
//
// It keeps the fields the page writes and no others, so nothing a person typed or a path goes with them. It adds
// `evidence`, the note, how often the repeats agreed, and each side's `lines` from the drawing kept under
// .artifacts/research/drawings, which pick-page.mjs writes. A side whose drawing is not kept keeps the `lines` it
// has. Run on a committed file, it writes that file again, so a change to lineStyle reaches the recorded `lines`.
// It refuses simulated picks.
import fs from 'node:fs'
import path from 'node:path'
import { options, repo, research } from '../lib/paths.mjs'
import { lineStyle } from '../lib/route.mjs'
import { kept } from '../lib/store.mjs'

const opt = options(process.argv.slice(2))
if (!opt._.length) throw new Error('Give the picks files to keep.')
for (const file of opt._) {
	const d = JSON.parse(fs.readFileSync(file, 'utf8'))
	if (d.simulated || d.judge !== 'person') throw new Error(`${file} holds simulated picks, which are never kept in research/picks.`)
	let unkept = 0
	const side = s => {
		const f = kept(s.hash)
		if (!f) unkept++
		const lines = f ? lineStyle(f) : s.lines
		return { hash: s.hash, origin: s.origin, flaws: s.flaws, faults: s.faults, ...(lines ? { lines } : {}), values: s.values }
	}
	const picks = d.picks.map(p => ({ trial: p.trial, pair: p.pair, kind: p.kind, case: p.case, perturbation: p.perturbation, size: p.size, repeatOf: p.repeatOf, a: side(p.a), b: side(p.b), pick: p.pick, shown: p.shown, ms: p.ms, at: p.at }))
	const chose = p => p.pick === 'same' ? 'same' : p[p.pick].hash
	const repeats = picks.filter(p => p.repeatOf && picks.some(q => q.pair === p.repeatOf))
	const agreed = repeats.filter(p => chose(p) === chose(picks.find(q => q.pair === p.repeatOf))).length
	const note = opt.note ?? d.note
	const body = {
		page: d.page, version: d.version, round: d.round, split: d.split, built: d.built, evidence: 'round', judge: d.judge, exported: d.exported,
		...(note ? { note } : {}),
		...(repeats.length ? { selfAgreement: { repeats: repeats.length, agreed, rate: agreed / repeats.length } } : {}),
		trials: d.trials, picks,
	}
	const to = path.join(research, 'picks', `${d.round}-${d.exported.slice(0, 10)}.json`)
	fs.writeFileSync(to, JSON.stringify(body, null, 1) + '\n')
	console.log(`Wrote ${path.relative(repo, to)}: ${picks.length} picks of ${d.trials} pairs${repeats.length ? `, ${agreed} of ${repeats.length} repeats agreed` : ''}.${unkept ? ` ${unkept} sides have no kept drawing and keep the lines they had.` : ''}`)
}
