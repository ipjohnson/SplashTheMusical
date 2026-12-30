// Makes picks for a round with a simulated judge, to test analyse.mjs. Its output says it is simulated in the file's
// name, its `simulated` field and its `judge` field, and it goes to .artifacts/research/simulated, never to research/picks.
//
//   node research/cli/simulate.mjs <round.json> [--judge jogs=3,labelOffLine=2] [--noise 0.3] [--seed text]
//
// The judge scores a drawing as the weighted sum of the named metrics, adds noise, picks the lower score, and says
// no preference when the scores are within 0.05.
import fs from 'node:fs'
import path from 'node:path'
import { seeded } from '../lib/geometry.mjs'
import { options, out, repo } from '../lib/paths.mjs'

const opt = options(process.argv.slice(2))
const round = JSON.parse(fs.readFileSync(opt._[0], 'utf8'))
const judge = opt.judge ?? 'jogs=4,labelOffLine=3,labelOffMiddle=0.5,offCentre=1'
const weights = Object.fromEntries(judge.split(',').map(w => w.split('=')).map(([k, v]) => [k, Number(v)]))
const noise = Number(opt.noise ?? 0.15)
const rng = seeded(opt.seed ?? 'simulated')
const gauss = () => Math.sqrt(-2 * Math.log(1 - rng())) * Math.cos(2 * Math.PI * rng())
const score = side => Object.entries(weights).reduce((s, [k, w]) => s + w * (side.values[k] ?? 0), 0)
const picks = round.trials.map((t, i) => {
	const gap = score(t.a) - score(t.b) + noise * gauss()
	return { trial: i + 1, pair: t.id, kind: t.kind, case: t.case, perturbation: t.perturbation, size: t.size, repeatOf: t.repeatOf, a: t.a, b: t.b, pick: Math.abs(gap) < 0.05 ? 'same' : gap < 0 ? 'a' : 'b', shown: t.shown ? { ...t.shown, window: round.window ? [round.window.w, round.window.h] : null } : undefined, ms: 0, at: null }
})
const file = path.join(out, 'simulated', `SIMULATED-picks-${round.round}.json`)
fs.mkdirSync(path.dirname(file), { recursive: true })
fs.writeFileSync(file, JSON.stringify({ page: round.page, version: 1, round: round.round, split: round.split, simulated: true, judge: `simulated: ${judge}, noise ${noise}`, trials: picks.length, picks }, null, 1))
console.log(`Wrote ${path.relative(repo, file)}: ${picks.length} SIMULATED picks by the judge ${judge}`)
