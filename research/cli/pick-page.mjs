// Writes the pick page: one HTML file with every pair of a round inside it, which needs no server.
//
//   node research/cli/pick-page.mjs [--round name] [--seed text] [--entrants names] [--out file]
//       [--per-cell n] [--trades n] [--naturals n] [--held-out]
//
// Every drawing on the page is drawn from facts by lib/plain.mjs. --held-out builds the round from the held-out part,
// to test metrics that were settled on the working part. The round's pairs also go to rounds/<round>.json.
import fs from 'node:fs'
import path from 'node:path'
import { entrants, options, out, repo, research } from '../lib/paths.mjs'
import { plain } from '../lib/plain.mjs'
import { buildRound } from '../lib/round.mjs'

const opt = options(process.argv.slice(2), ['held-out'])
const round = opt.round ?? `round-${new Date().toISOString().slice(0, 10)}`
const names = (await entrants(opt.entrants)).map(e => e.name)
const { trials, drawings } = buildRound({
	seed: opt.seed ?? round, entrants: names, split: opt['held-out'] ? 'held-out' : 'work',
	perCell: Number(opt['per-cell'] ?? 4), trades: Number(opt.trades ?? 8), naturals: Number(opt.naturals ?? 20),
})
const svgs = Object.fromEntries([...drawings].map(([hash, f]) => [hash, plain(f)]))
const used = new Set(trials.flatMap(t => [t.a.hash, t.b.hash]))
for (const hash of Object.keys(svgs)) if (!used.has(hash)) delete svgs[hash]
const data = { page: 'stm-research-picks', version: 1, round, split: opt['held-out'] ? 'held-out' : 'work', built: new Date().toISOString(), trials, svgs }
const html = fs.readFileSync(path.join(research, 'lib/pick-page.html'), 'utf8').replace('/*DATA*/null', () => JSON.stringify(data).replaceAll('</', '<\\/'))
const file = path.resolve(opt.out ?? path.join(out, 'pick-page', `${round}.html`))
fs.mkdirSync(path.dirname(file), { recursive: true })
fs.writeFileSync(file, html)
const roundFile = path.join(out, 'rounds', `${round}.json`)
fs.mkdirSync(path.dirname(roundFile), { recursive: true })
fs.writeFileSync(roundFile, JSON.stringify({ ...data, svgs: undefined }, null, 1))
const count = k => trials.filter(t => t.kind === k && !t.repeatOf).length
console.log(`${trials.length} trials: ${count('controlled')} controlled, ${count('trade')} trade, ${count('natural')} natural, ${trials.filter(t => t.repeatOf).length} repeats, of ${new Set(trials.map(t => t.case)).size} cases`)
const cells = Map.groupBy(trials.filter(t => t.kind === 'controlled' && !t.repeatOf), t => `${t.perturbation} ${t.size}`)
console.log([...cells].map(([k, v]) => `${k} ${v.length}`).join(', '))
// What each flaw moved besides its own metric, over the round's controlled pairs.
const effects = new Map()
for (const t of trials.filter(x => x.kind === 'controlled' && !x.repeatOf)) {
	const [clean, flawed] = t.a.flaws.length ? [t.b, t.a] : [t.a, t.b]
	const row = effects.get(t.perturbation) ?? effects.set(t.perturbation, { pairs: 0, moved: {} }).get(t.perturbation)
	row.pairs++
	for (const [name, v] of Object.entries(flawed.values)) if (Math.abs((v ?? 0) - (clean.values[name] ?? 0)) > 1e-6) row.moved[name] = (row.moved[name] ?? 0) + 1
}
for (const [name, row] of effects) console.log(`${name}: of ${row.pairs} pairs, moved ${Object.entries(row.moved).sort((a, b) => b[1] - a[1]).map(([m, n]) => `${m} ${n}`).join(', ')}`)
console.log(`Wrote ${path.relative(repo, file)} (${(html.length / 1e6).toFixed(1)} MB) and ${path.relative(repo, roundFile)}`)
