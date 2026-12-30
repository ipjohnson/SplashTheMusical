// Says what picks files tell about each metric.
//
//   node research/cli/analyse.mjs <picks.json>... [--out file.md]
//
// With no file it reads the owner's committed picks in research/picks. A picks file is one the pick page downloads, one
// of research/picks, or one simulate.mjs wrote. Simulated picks are never mixed with a person's.
import fs from 'node:fs'
import path from 'node:path'
import { options, out, repo, research } from '../lib/paths.mjs'
import { metrics, perturbations, values } from '../lib/registry.mjs'
import { Sizes } from '../lib/perturb.mjs'
import { lineStyle } from '../lib/route.mjs'
import { Enough, pct, range, signTest } from '../lib/stats.mjs'
import { kept, splitOf } from '../lib/store.mjs'

const opt = options(process.argv.slice(2))
const files = opt._.length ? opt._ : fs.readdirSync(path.join(research, 'picks')).filter(f => f.endsWith('.json')).map(f => path.join(research, 'picks', f))
const sets = files.map(f => ({ file: path.relative(repo, path.resolve(f)), ...JSON.parse(fs.readFileSync(f, 'utf8')) }))
const simulated = sets.filter(s => s.simulated).length
if (simulated && simulated < sets.length) {
	console.error('Some of these files are simulated and some are not. Analyse them apart.')
	process.exit(2)
}

// A side's values: measured again from the kept drawing when this checkout has it, else as the file recorded them.
const valuesOf = side => {
	const f = side.hash ? kept(side.hash) : null
	return f ? values(f) : (side.values ?? {})
}
// How a side's lines read: as the pick recorded it, else from the kept drawing, else not known.
const linesOf = side => side.lines ?? (side.hash && kept(side.hash) ? lineStyle(kept(side.hash)) : null)
const picks = []
for (const s of sets) {
	for (const p of s.picks) {
		if (p.void) continue
		picks.push({ ...p, file: s.file, va: valuesOf(p.a), vb: valuesOf(p.b), la: linesOf(p.a), lb: linesOf(p.b), blind: p.blindOnStyle ?? true, split: splitOf(p.case), oneStyle: p.kind === 'controlled' || p.kind === 'trade' || p.blindOnStyle === true || Boolean(p.a.origin && p.a.origin === p.b.origin) })
	}
}
const decided = picks.filter(p => p.pick === 'a' || p.pick === 'b')
const bare = picks.filter(p => Object.keys(p.va).length === 0 || Object.keys(p.vb).length === 0)
const L = []
const say = (...lines) => L.push(...lines)
say(simulated ? '# SIMULATED picks: what the analysis says of a made-up judge' : '# What the picks say', '')
if (simulated) say('**No person made these picks.** A simulated judge with known preferences made them, to test the analysis. Nothing here is evidence about drawings.', '', ...sets.map(s => `- ${s.file}: judge ${s.judge}`), '')
say(`${picks.length} picks from ${sets.length} file${sets.length > 1 ? 's' : ''}: ${decided.length} chose a side and ${picks.length - decided.length} chose neither, which the page calls no preference and called no difference before round 2. ${picks.filter(p => !p.blind).length} were not blind on style, because one side was recognisably mermaid 13's own rendering.`, '')

if (bare.length) say(`${bare.length} picks have a drawing with no facts and no recorded values, so no metric can be read against them: ${[...new Set(bare.map(p => p.kind))].join(', ')}.`, '')
// Self-agreement: a repeat shows the same pair with the sides swapped, so the same drawing must be chosen again.
const repeats = picks.filter(p => p.repeatOf)
if (repeats.length) {
	let same = 0, n = 0
	for (const r of repeats) {
		const first = picks.find(p => p.pair === r.repeatOf && p.file === r.file)
		if (!first) continue
		n++
		const chose = p => p.pick === 'same' ? 'same' : p[p.pick].hash
		if (chose(first) === chose(r)) same++
	}
	say(`Self-agreement: ${same} of ${n} repeated pairs got the same answer (${pct(same, n)}, ${range(same, n)}).${n < Enough ? ' Not enough picks to rely on.' : ''} No metric can be right more often than the judge agrees with themselves.`, '')
}
for (const s of sets) if (s.selfAgreement) say(`${s.file} records its own self-agreement: ${s.selfAgreement.agreed} of ${s.selfAgreement.repeats}.`, '')

// For one metric and a set of picks: on how many the sides differ, and on how many of those the lower side was chosen.
function tally(metric, set) {
	let n = 0, k = 0
	const wrong = []
	for (const p of set) {
		const a = p.va[metric], b = p.vb[metric]
		if (a == null || b == null || Math.abs(a - b) < 1e-9) continue
		n++
		const lower = a < b ? 'a' : 'b'
		if (p.pick === lower) k++
		else wrong.push({ p, gap: Math.abs(a - b), a, b })
	}
	return { n, k, wrong }
}
const cell = t => t.n === 0 ? 'no picks' : `${t.k} of ${t.n} (${pct(t.k, t.n)}, ${range(t.k, t.n)})${t.n < Enough ? ' not enough picks' : ''}`

say('## Each metric against the picks', '', 'For each metric: the picks where the two drawings differ on it, and on how many of those the drawing with the lower value was chosen. The range is the 95% interval. A share near 50% means the metric says nothing about the choice. "p" is the chance of a split this uneven if it said nothing.', '')
say('| Metric | Question | All picks | p | Blind on style | One style on both sides | Held-out cases |', '|---|---|---|---|---|---|---|')
const tallies = new Map()
for (const m of metrics) {
	const all = tally(m.name, decided)
	tallies.set(m.name, all)
	say(`| ${m.name} | ${m.question} | ${cell(all)} | ${all.n ? signTest(all.k, all.n).toPrecision(2) : '-'} | ${cell(tally(m.name, decided.filter(p => p.blind)))} | ${cell(tally(m.name, decided.filter(p => p.oneStyle)))} | ${cell(tally(m.name, decided.filter(p => p.split === 'held-out')))} |`)
}
say('')

say('## The four tests of a metric', '', 'A metric earns its place when it (1) predicts picks on cases it was not built from, (2) can mark its spot on the drawing, (3) still holds when both sides have one style, and (4) when improving it gives drawings the owner prefers.', '', '| Metric | 1 held-out cases | 2 marks its spot | 3 one style | 4 improving it is preferred |', '|---|---|---|---|---|')
const verdict = t => t.n < Enough ? `not enough picks (${t.n})` : signTest(t.k, t.n) < 0.05 ? (t.k > t.n / 2 ? `holds, ${t.k} of ${t.n}` : `the other way, ${t.k} of ${t.n}`) : `no side, ${t.k} of ${t.n}`
for (const m of metrics) {
	// Test 4 reads the controlled pairs of the metric's own perturbation: the clean drawing is the improved one.
	const mine = perturbations.filter(p => p.metric === m.name).map(p => p.name)
	const own = decided.filter(p => p.kind === 'controlled' && [p.a, p.b].some(s => (s.flaws ?? []).some(f => mine.includes(f.perturbation))))
	say(`| ${m.name} | ${verdict(tally(m.name, decided.filter(p => p.split === 'held-out')))} | yes | ${verdict(tally(m.name, decided.filter(p => p.oneStyle)))} | ${mine.length ? verdict(tally(m.name, own)) : 'no perturbation changes it yet'} |`)
}
say('')

// Whole drawings against each other. A repeat is the same pair again, so these counts leave repeats out.
const whole = picks.filter(p => !p.repeatOf && p.a.origin?.startsWith('entrant:') && p.b.origin?.startsWith('entrant:') && p.a.origin !== p.b.origin)
if (whole.length) {
	const name = side => side.origin.slice('entrant:'.length)
	say('## Entrant against entrant', '', 'The picks between two entrants\' drawings of one case, repeats left out. The range is the 95% interval of the share of the more chosen entrant among the picks that chose a side.', '', '| Entrant | Against | Picks | First chosen | Second chosen | Neither | More chosen |', '|---|---|---|---|---|---|---|')
	const groups = Map.groupBy(whole, p => [name(p.a), name(p.b)].sort().join('\t'))
	for (const [key, set] of [...groups].sort((x, y) => y[1].length - x[1].length)) {
		const [x, y] = key.split('\t')
		const won = e => set.filter(p => p.pick !== 'same' && name(p[p.pick]) === e).length
		const [kx, ky] = [won(x), won(y)], n = kx + ky
		say(`| ${x} | ${y} | ${set.length} | ${kx} | ${ky} | ${set.length - n} | ${n ? `${kx >= ky ? x : y}, ${Math.max(kx, ky)} of ${n} (${range(Math.max(kx, ky), n)})${n < Enough ? ' not enough picks' : ''}` : 'no pick chose a side'} |`)
	}
	say('')

	// Line style. A drawing with curved lines against one with right-angled lines differs in more than a metric of
	// length or turning measures, so those picks are read apart from the picks between two right-angled drawings.
	const styled = whole.filter(p => p.la && p.lb)
	const kinds = [['Both right-angled', p => p.la === 'right-angled' && p.lb === 'right-angled'], ['One curved, one right-angled', p => [p.la, p.lb].sort().join() === 'curved,right-angled'], ['Another mix', p => !(p.la === 'right-angled' && p.lb === 'right-angled') && [p.la, p.lb].sort().join() !== 'curved,right-angled']]
	say('## Line style', '', `A drawing's lines are right-angled when at most a fifth of its turning lines are free of the axes, curved when a third or more are, and mixed between. A line is free when it leaves the axes for longer than a corner does and for over a fifth of its length, and a straight run along an axis is left out. ${styled.length} of the ${whole.length} picks between entrants record it for both sides. A pair of a curved and a right-angled drawing differs in its lines' shape as well as in what a metric measures, so each metric is read apart for it.`, '')
	const mixed = styled.filter(kinds[1][1])
	if (mixed.length) {
		const curved = mixed.filter(p => p.pick !== 'same' && (p.pick === 'a' ? p.la : p.lb) === 'curved').length, sided = mixed.filter(p => p.pick !== 'same').length
		say(`Of the ${mixed.length} picks with one curved and one right-angled drawing, ${sided} chose a side, and ${sided - curved} of those chose the right-angled drawing (${range(sided - curved, sided)}).`, '')
	}
	say(`| Metric | ${kinds.map(([label, test]) => `${label} (${styled.filter(test).length} picks)`).join(' | ')} |`, `|---|${kinds.map(() => '---').join('|')}|`)
	for (const m of metrics) say(`| ${m.name} | ${kinds.map(([, test]) => cell(tally(m.name, styled.filter(p => test(p) && p.pick !== 'same')))).join(' | ')} |`)
	say('')
}

// Faults: a drawing with fewer faults than the other. Repeats are left out.
{
	const differ = picks.filter(p => !p.repeatOf && p.a.faults != null && p.b.faults != null && p.a.faults !== p.b.faults)
	if (differ.length) {
		const fewer = p => p.a.faults < p.b.faults ? 'a' : 'b'
		const row = (label, set) => {
			const sided = set.filter(p => p.pick !== 'same'), k = sided.filter(p => p.pick === fewer(p)).length
			return `| ${label} | ${set.length} | ${k} | ${sided.length - k} | ${set.length - sided.length} | ${sided.length ? `${range(k, sided.length)}${sided.length < Enough ? ' not enough picks' : ''}` : '-'} |`
		}
		say('## Faults against the picks', '', 'The picks whose two drawings have different numbers of faults, repeats left out, and how often the drawing with fewer was chosen. The range is the 95% interval among the picks that chose a side.', '', '| Picks | Pairs | Fewer faults chosen | More faults chosen | Neither | Interval |', '|---|---|---|---|---|---|', row('All', differ), ...[...Map.groupBy(differ, p => p.file)].map(([file, set]) => row(file, set)), '')
	}
}

// Controlled pairs: from what size the clean drawing is chosen. The size that counts is the size as shown: the flaw's
// px in the drawing times the scale the page showed the pair at, which each pick records.
const controlled = picks.filter(p => p.kind === 'controlled')
if (controlled.length) {
	const Least = 0.9
	const flawOf = p => p.a.flaws?.[0] ?? p.b.flaws?.[0]
	const scaleOf = p => p.shown?.scale ?? null
	const px = v => Math.round(v * 10) / 10
	const span = list => list.length ? (px(Math.min(...list)) === px(Math.max(...list)) ? `${px(list[0])}` : `${px(Math.min(...list))} to ${px(Math.max(...list))}`) : 'not recorded'
	say('## At what size a flaw starts to matter', '', 'A controlled pair is one drawing against a copy with one flaw added. "Clean chosen" counts the picks of the drawing without the flaw, "flawed chosen" the picks of the copy, and the rest saw no difference. "In the drawing" is the flaw\'s size in the drawing\'s px, and "as shown" is that size times the scale the page showed the pair at, so it is what was on the screen. A flaw matters from the smallest size where the clean drawing is chosen on more than half of the pairs with the whole interval above 50%.', '')
	const unscaled = controlled.filter(p => scaleOf(p) === null).length, small = controlled.filter(p => scaleOf(p) !== null && scaleOf(p) < Least).length
	if (unscaled) say(`${unscaled} of these picks record no shown scale, so their size as shown is not known.`, '')
	if (small) say(`${small} of these picks were shown under ${Least} of full size, in a window smaller than the round was built for. Their flaws were smaller on the screen than their size says.`, '')
	say('| Flaw | Size | Amount | In the drawing, px | As shown, px | Pairs | Clean chosen | Flawed chosen | No difference | Interval of clean |', '|---|---|---|---|---|---|---|---|---|---|')
	const names = [...new Set(controlled.map(p => p.perturbation))].sort()
	const from = []
	for (const name of names) {
		let starts = null
		for (const size of Sizes) {
			const set = controlled.filter(p => p.perturbation === name && p.size === size)
			if (!set.length) continue
			const flawedSide = p => (p.a.flaws ?? []).length ? 'a' : 'b'
			const clean = set.filter(p => p.pick !== 'same' && p.pick !== flawedSide(p)).length
			const flawed = set.filter(p => p.pick === flawedSide(p)).length
			const drawn = set.map(p => flawOf(p)?.px).filter(v => v != null)
			const shown = set.filter(p => flawOf(p)?.px != null && scaleOf(p) !== null).map(p => flawOf(p).px * scaleOf(p))
			say(`| ${name} | ${size} | ${flawOf(set[0])?.amount} | ${span(drawn)} | ${span(shown)} | ${set.length} | ${clean} | ${flawed} | ${set.length - clean - flawed} | ${range(clean, set.length)}${set.length < 8 ? ' not enough picks' : ''} |`)
			const lo = Number(range(clean, set.length).split('-')[0])
			if (starts === null && lo > 50 && set.length >= 8) starts = `${size}, ${shown.length ? `${span(shown)} px as shown` : 'shown size not recorded'}`
		}
		from.push(`${name}: ${starts ? `matters from ${starts}` : 'no size is settled yet'}`)
	}
	say('', from.join('. ') + '.', '')
}
const trades = picks.filter(p => p.kind === 'trade')
if (trades.length) {
	say('## Trade pairs', '', 'Each side has a different flaw of medium size, so a pick says which flaw is worse.', '', '| Flaw on A | Flaw on B | Pick |', '|---|---|---|', ...trades.map(p => `| ${p.a.flaws?.[0]?.perturbation} | ${p.b.flaws?.[0]?.perturbation} | ${p.pick} |`), '')
}

say('## Picks the metrics get wrong', '')
const first = metrics.filter(m => m.firstRound).map(m => m.name)
const lost = decided.filter(p => !bare.includes(p)).map(p => {
	const votes = metrics.map(m => {
		const a = p.va[m.name], b = p.vb[m.name]
		return a == null || b == null || Math.abs(a - b) < 1e-9 ? null : { metric: m.name, right: (a < b ? 'a' : 'b') === p.pick }
	}).filter(Boolean)
	return { p, votes, right: votes.filter(v => v.right).length, wrong: votes.filter(v => !v.right).length }
})
const allWrong = lost.filter(l => l.votes.length > 0 && l.right === 0)
const noVote = lost.filter(l => l.votes.length === 0)
say(`${allWrong.length} picks chose the drawing that every differing metric calls worse, and ${noVote.length} chose a side though no metric differs. These picks are where a metric is missing.`, '')
if (allWrong.length + noVote.length) {
	say('| Case | Pair | Chosen | Metrics that differ, all for the other side |', '|---|---|---|---|')
	for (const l of [...allWrong, ...noVote].slice(0, 40)) say(`| ${l.p.case} | ${l.p.a.origin ?? l.p.a.hash?.slice(0, 8)} / ${l.p.b.origin ?? l.p.b.hash?.slice(0, 8)} | ${l.p[l.p.pick].origin ?? l.p.pick} | ${l.votes.map(v => v.metric).join(', ') || 'none differs'} |`)
	say('')
}
say('Per first-round metric, the picks it got wrong by the widest gap:', '')
for (const name of first) {
	const t = tallies.get(name)
	if (!t.wrong.length) continue
	say(`- ${name}: ${t.wrong.sort((x, y) => y.gap - x.gap).slice(0, 5).map(w => `${w.p.case} (${w.a} against ${w.b}, chose ${w.p.pick})`).join('; ')}`)
}
say('')
const reasons = new Map()
for (const p of picks) for (const r of p.reasons ?? []) reasons.set(r, (reasons.get(r) ?? 0) + 1)
if (reasons.size) say('## Reasons given', '', [...reasons].sort((a, b) => b[1] - a[1]).map(([r, n]) => `${r} ${n}`).join(', ') + '.', '')

const text = L.join('\n')
const file = path.resolve(opt.out ?? path.join(out, simulated ? 'simulated' : 'analysis', `analysis${simulated ? '-simulated' : ''}.md`))
fs.mkdirSync(path.dirname(file), { recursive: true })
fs.writeFileSync(file, text)
console.log(text)
console.error(`\nWrote ${path.relative(repo, file)}`)
