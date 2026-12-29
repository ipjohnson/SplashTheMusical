// Measures every drawing draw.mjs wrote and writes the report: faults and metrics per case and entrant, with each
// fault and each metric's blamed elements marked on the drawing.
//
//   node research/cli/measure.mjs [--cases words] [--entrants names] [--held-out]
//
// Output, under .artifacts/research/report: index.html, cases/<case>.html, values.tsv, faults.tsv and report.md.
// Without --held-out it reads the working part only, so that nothing is tuned on the held-out part by looking.
import fs from 'node:fs'
import path from 'node:path'
import { median } from '../lib/geometry.mjs'
import { cases, entrants, options, out, repo } from '../lib/paths.mjs'
import { plain } from '../lib/plain.mjs'
import { check, faults, measure, metrics } from '../lib/registry.mjs'
import { factsOf } from '../lib/store.mjs'

const opt = options(process.argv.slice(2), ['held-out'])
const list = cases(opt.cases).filter(c => opt['held-out'] || c.split === 'work')
const names = (await entrants(opt.entrants)).map(e => e.name)
const dir = path.join(out, 'report')
fs.rmSync(dir, { recursive: true, force: true })
const esc = s => String(s).replaceAll('&', '&amp;').replaceAll('<', '&lt;')
const fmt = v => v === null || v === undefined ? '' : Math.abs(v) >= 100 ? v.toFixed(0) : Math.abs(v) >= 10 ? v.toFixed(1) : v.toFixed(2)
const Style = '<style>body{font-family:Helvetica,Arial,sans-serif;margin:16px;color:#222}table{border-collapse:collapse;font-size:13px}td,th{border:1px solid #ccc;padding:3px 7px;text-align:right}td:first-child,th:first-child{text-align:left}.best{background:#dff3e4}.bad{background:#fde2e2}.entrant{display:inline-block;vertical-align:top;margin:0 12px 24px 0;max-width:48%}.entrant svg{max-width:100%;height:auto;border:1px solid #ddd}h2{margin-top:28px}small{color:#666}</style>'

const rows = [], faultRows = []
for (const c of list) {
	const drawn = names.map(e => ({ entrant: e, f: factsOf(e, c.case) })).filter(d => d.f)
	if (!drawn.length) continue
	for (const d of drawn) {
		d.faults = check(d.f)
		d.measured = measure(d.f)
		rows.push({ case: c.case, entrant: d.entrant, hash: d.f.hash, faults: d.faults.length, ...Object.fromEntries(metrics.map(m => [m.name, d.measured[m.name].value])) })
		for (const x of d.faults) faultRows.push({ case: c.case, entrant: d.entrant, fault: x.fault, x: Math.round(x.at[0]), y: Math.round(x.at[1]), detail: x.detail })
	}
	// The case's page: every entrant's drawing in the plain style, faults in red and each metric's blame in blue.
	const best = Object.fromEntries(metrics.map(m => [m.name, Math.min(...drawn.map(d => d.measured[m.name].value ?? Infinity))]))
	const html = [`<!doctype html><meta charset="utf-8"><title>${esc(c.case)}</title>${Style}<p><a href="${'../'.repeat(c.case.split('/').length)}index.html">All cases</a></p><h1>${esc(c.case)}</h1><p><small>${esc(c.split)}, ${esc(c.why)}. Red marks a fault, blue the elements a metric blames. Hover a mark for its name. Green is the best value of the case.</small></p>`]
	html.push(`<table><tr><th>Entrant</th><th>Faults</th>${metrics.map(m => `<th title="${esc(m.question)} (${esc(m.unit)})">${m.name}</th>`).join('')}</tr>`)
	for (const d of drawn) html.push(`<tr><td>${d.entrant}</td><td class="${d.faults.length ? 'bad' : ''}">${d.faults.length}</td>${metrics.map(m => `<td class="${d.measured[m.name].value !== null && d.measured[m.name].value === best[m.name] ? 'best' : ''}">${fmt(d.measured[m.name].value)}</td>`).join('')}</tr>`)
	html.push('</table>')
	for (const d of drawn) {
		const marks = [...d.faults.map(x => ({ at: x.at, label: `${x.fault}: ${x.detail}`, colour: '#d00' })), ...metrics.flatMap(m => d.measured[m.name].blame.filter(b => b.at).map(b => ({ at: b.at, label: `${m.name} ${fmt(b.amount)}`, colour: '#06c' })))]
		html.push(`<div class="entrant"><h2>${d.entrant}</h2>${plain(d.f, { marks })}${d.faults.length ? `<ul>${d.faults.map(x => `<li>${esc(x.fault)}: ${esc(x.detail)}</li>`).join('')}</ul>` : ''}</div>`)
	}
	const file = path.join(dir, 'cases', c.case + '.html')
	fs.mkdirSync(path.dirname(file), { recursive: true })
	fs.writeFileSync(file, html.join('\n'))
}

const tsv = (file, list) => fs.writeFileSync(path.join(dir, file), list.length ? [Object.keys(list[0]), ...list.map(r => Object.values(r).map(v => v ?? ''))].map(r => r.join('\t')).join('\n') + '\n' : '')
tsv('values.tsv', rows)
tsv('faults.tsv', faultRows)

// Per entrant: drawings with a fault, each fault's count, and how often it has the best value of a case on a metric.
const md = ['# Measures of the research corpus', '', `${rows.length} drawings of ${new Set(rows.map(r => r.case)).size} cases${opt['held-out'] ? ', held-out part included' : ' of the working part'}. Faults have a target of zero. Metrics are reported apart and are never added up.`, '', '## Faults', '', `| Entrant | Drawings | With a fault | ${faults.map(f => f.name).join(' | ')} |`, `|---|---|---|${faults.map(() => '---').join('|')}|`]
for (const e of names) {
	const mine = rows.filter(r => r.entrant === e)
	md.push(`| ${e} | ${mine.length} | ${mine.filter(r => r.faults > 0).length} | ${faults.map(f => faultRows.filter(x => x.entrant === e && x.fault === f.name).length).join(' | ')} |`)
}
md.push('', '## Metrics', '', 'For each metric and entrant: the median over the cases every entrant drew, and on how many cases the entrant has the best value of the case, ties included. The best drawing of a case, whoever drew it, is the bar for that case.', '', `| Metric | Cases | ${names.map(e => `${e} median | ${e} best`).join(' | ')} |`, `|---|---|${names.map(() => '---|---').join('|')}|`)
const byCase = Map.groupBy(rows, r => r.case)
for (const m of metrics) {
	const full = [...byCase.values()].filter(rs => rs.length === names.length && rs.every(r => r[m.name] !== null))
	md.push(`| ${m.name} | ${full.length} | ${names.map(e => {
		const vs = full.map(rs => rs.find(r => r.entrant === e)[m.name])
		const best = full.filter(rs => rs.find(r => r.entrant === e)[m.name] <= Math.min(...rs.map(r => r[m.name])) + 1e-9).length
		return `${fmt(median(vs))} | ${best}`
	}).join(' | ')} |`)
}
md.push('')
fs.writeFileSync(path.join(dir, 'report.md'), md.join('\n'))

const index = [`<!doctype html><meta charset="utf-8"><title>Measures of the research corpus</title>${Style}<h1>Measures of the research corpus</h1><p>${rows.length} drawings. A case's page shows every entrant's drawing with its faults and blamed elements marked. <a href="report.md">report.md</a>, <a href="values.tsv">values.tsv</a>, <a href="faults.tsv">faults.tsv</a>.</p>`, `<table><tr><th>Case</th><th>Entrant</th><th>Faults</th>${metrics.map(m => `<th title="${esc(m.question)}">${m.name}</th>`).join('')}</tr>`]
for (const [c, rs] of byCase) {
	rs.forEach((r, i) => index.push(`<tr>${i === 0 ? `<td rowspan="${rs.length}"><a href="cases/${c}.html">${esc(c)}</a></td>` : ''}<td style="text-align:left">${r.entrant}</td><td class="${r.faults ? 'bad' : ''}">${r.faults}</td>${metrics.map(m => `<td class="${r[m.name] !== null && r[m.name] <= Math.min(...rs.map(x => x[m.name] ?? Infinity)) ? 'best' : ''}">${fmt(r[m.name])}</td>`).join('')}</tr>`))
}
index.push('</table>')
fs.writeFileSync(path.join(dir, 'index.html'), index.join('\n'))
console.log(md.join('\n'))
console.error(`Wrote ${path.relative(repo, dir)}/index.html, report.md, values.tsv, faults.tsv and ${new Set(rows.map(r => r.case)).size} case pages`)
