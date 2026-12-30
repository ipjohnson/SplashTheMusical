// Writes the pick page: one HTML file with every pair of a round inside it, which needs no server.
//
//   node research/cli/pick-page.mjs [--round name] [--seed text] [--entrants names] [--pairs stm:mermaid13,stm:stm-dagre]
//       [--window 1440x900] [--naturals n] [--moved px] [--repeats n] [--controlled] [--per-cell n] [--trades n]
//       [--out file] [--held-out]
//
// A round is natural pairs: two entrants' drawings of one case, 30 unless --naturals says otherwise, one pair for a
// case, and 4 of them shown twice. A pair is used when its nodes are --moved px or more, 30 unless given, from each
// other's places as the window shows them, with the two drawings' middles aligned, when the window shows it at half
// size or more, and when neither side shows markup as text. --pairs names the entrant pairs to set against each
// other, every two of the entrants when left out, and they take turns.
//
// --controlled adds pairs of one drawing against a copy with one flaw: --per-cell of each flaw at each size, 8 unless
// given, shown at 0.9 of full size or more, with 12 natural pairs and one pair in ten shown twice. A flaw at a size
// that the bases cannot fill is left out and named. Every drawing on the page is drawn from facts by lib/plain.mjs.
// --held-out builds the round from the held-out part, to test metrics that were settled on the working part. The
// round's pairs also go to rounds/<round>.json.
import fs from 'node:fs'
import path from 'node:path'
import { entrants, options, out, repo, research } from '../lib/paths.mjs'
import { plain } from '../lib/plain.mjs'
import { LeastMoved, buildRound } from '../lib/round.mjs'
import { Window, shownAt, sizeOf } from '../lib/shown.mjs'

const opt = options(process.argv.slice(2), ['held-out', 'controlled'])
const round = opt.round ?? `round-${new Date().toISOString().slice(0, 10)}`
const names = (await entrants(opt.entrants)).map(e => e.name)
const [w, h] = (opt.window ?? '').split('x').map(Number)
const window = w > 0 && h > 0 ? { w, h } : Window
const pairs = opt.pairs ? opt.pairs.split(',').map(p => p.split(':')) : null
for (const p of pairs ?? []) {
	if (p.length !== 2 || p.some(e => !names.includes(e))) throw new Error(`--pairs takes two entrants joined by a colon, of ${names.join(', ')}: ${p.join(':')}`)
}
const controlled = opt.controlled || opt['per-cell'] != null
const { trials, drawings, dropped, bases, shares } = buildRound({
	seed: opt.seed ?? round, entrants: names, pairs, split: opt['held-out'] ? 'held-out' : 'work', window,
	perCell: controlled ? Number(opt['per-cell'] ?? 8) : 0, trades: Number(opt.trades ?? 0), naturals: Number(opt.naturals ?? (controlled ? 12 : 30)),
	repeats: opt.repeats != null ? Number(opt.repeats) : null, least: Number(opt.moved ?? LeastMoved),
})
const svgs = Object.fromEntries([...drawings].map(([hash, f]) => [hash, plain(f)]))
const used = new Set(trials.flatMap(t => [t.a.hash, t.b.hash]))
for (const hash of Object.keys(svgs)) if (!used.has(hash)) delete svgs[hash]
const sizes = Object.fromEntries(Object.keys(svgs).map(hash => [hash, Object.values(sizeOf(drawings.get(hash)))]))
const data = { page: 'stm-research-picks', version: 2, round, split: opt['held-out'] ? 'held-out' : 'work', built: new Date().toISOString(), window, dropped, trials, svgs, sizes }
const html = fs.readFileSync(path.join(research, 'lib/pick-page.html'), 'utf8').replace('/*SHOWN*/', () => shownAt.toString()).replace('/*DATA*/null', () => JSON.stringify(data).replaceAll('</', '<\\/'))
const file = path.resolve(opt.out ?? path.join(out, 'pick-page', `${round}.html`))
fs.mkdirSync(path.dirname(file), { recursive: true })
fs.writeFileSync(file, html)
const roundFile = path.join(out, 'rounds', `${round}.json`)
fs.mkdirSync(path.dirname(roundFile), { recursive: true })
fs.writeFileSync(roundFile, JSON.stringify({ ...data, svgs: undefined, sizes: undefined }, null, 1))
const count = k => trials.filter(t => t.kind === k && !t.repeatOf).length
console.log(`${trials.length} trials: ${count('controlled')} controlled, ${count('trade')} trade, ${count('natural')} natural, ${trials.filter(t => t.repeatOf).length} repeats, of ${new Set(trials.map(t => t.case)).size} cases`)
console.log(`Natural pairs by entrants, used of those the corpus gives: ${shares.map(s => `${s.pair.join(' against ')} ${s.used} of ${s.could}`).join(', ')}.`)
const far = trials.filter(t => t.kind === 'natural' && !t.repeatOf).map(t => t.moved).sort((a, b) => a - b)
if (far.length) console.log(`Their nodes are ${far[0]} to ${far.at(-1)} px from each other's places as shown, ${far[Math.floor(far.length / 2)]} in the middle.`)
const cells = Map.groupBy(trials.filter(t => t.kind === 'controlled' && !t.repeatOf), t => `${t.perturbation} ${t.size}`)
if (cells.size) console.log([...cells].map(([k, v]) => `${k} ${v.length}`).join(', '))
if (controlled) console.log(`${bases} bases show at 0.9 or more in a window of ${window.w} by ${window.h}.`)
for (const d of dropped) console.log(`Left out ${d.perturbation} ${d.size}: the bases give ${d.why}.`)
const scales = trials.filter(t => !t.repeatOf).map(t => t.shown.scale).sort((a, b) => a - b)
console.log(`Shown scale: least ${scales[0]}, middle ${scales[Math.floor(scales.length / 2)]}. ${trials.filter(t => t.shown.layout === 'stack').length} trials have one side above the other.`)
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
