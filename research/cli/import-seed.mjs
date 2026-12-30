// Imports the owner's picks of 2026-12-23 to 2026-12-26, made on earlier pick pages, as research/picks/seed-*.json.
//
//   node research/cli/import-seed.mjs --taste <taste-picks.json> --facts <folder> [--rules <rule-picks.json>,...]
//
// <folder> holds the measures spike's facts of the drawings those picks compared, as <source>/<case>.json. Each
// side's metric values are measured from them with this framework's metrics and written into the picks file, because
// the facts themselves are not committed. Free-text notes, marks and file paths are left out.
import fs from 'node:fs'
import path from 'node:path'
import { declaredOf, finish } from '../lib/facts.mjs'
import { options, repo, research } from '../lib/paths.mjs'
import { check, values } from '../lib/registry.mjs'

const opt = options(process.argv.slice(2))
const Folder = { mermaid13: 'm13' }

// The spike's facts as extract.mjs would have read them: no outlines and no texts.
function sideOf(source, caseId) {
	const file = path.join(opt.facts, Folder[source] ?? source, caseId + '.json')
	if (!fs.existsSync(file)) return {}
	const old = JSON.parse(fs.readFileSync(file, 'utf8'))
	if (old.error) return {}
	const pairs = flat => Array.from({ length: flat.length / 2 }, (_, i) => [flat[2 * i], flat[2 * i + 1]])
	const raw = {
		canvas: { x: old.viewBox[0], y: old.viewBox[1], w: old.viewBox[2], h: old.viewBox[3] }, svgId: '',
		nodes: old.nodes.map(n => ({ id: n.id, dom: '', box: n.shape ?? n.box, outline: null, texts: [] })),
		groups: old.groups.map(g => ({ id: g.id, dom: '', box: g.box, texts: [] })),
		labels: old.labels.map(l => ({ id: l.id ?? '', box: l.box, texts: [] })),
		edges: old.edges.map(e => ({ id: e.id ?? '', pts: pairs(e.pts), heads: e.arrows ?? [], markerStart: e.markerStart, markerEnd: e.markerEnd, invisible: e.invisible })),
		texts: [],
	}
	const f = finish(raw, { caseId, type: caseId.split('/')[0], entrant: source, entrantVersion: '2026-12-23', declared: declaredOf(caseId) })
	return { values: values(f), faults: check(f).length }
}

const written = []
if (opt.taste) {
	const old = JSON.parse(fs.readFileSync(opt.taste, 'utf8'))
	const picks = old.picks.map(p => {
		const side = s => ({ hash: s.hash, origin: `entrant:${s.source}`, ...sideOf(s.source, p.graph) })
		return { trial: p.trial, pair: p.pair, kind: 'natural', case: p.graph, repeatOf: p.repeatOf ? old.picks.find(o => o.trial === p.repeatOf)?.pair ?? null : null, a: side(p.a), b: side(p.b), pick: p.pick, blindOnStyle: p.a.source !== 'mermaid13' && p.b.source !== 'mermaid13', reasons: p.reasons ?? [], ms: p.msToPick, at: p.at, void: p.void }
	})
	const file = path.join(research, 'picks', 'seed-2026-12-23-taste.json')
	fs.writeFileSync(file, JSON.stringify({
		page: 'stm-research-picks', version: 1, round: old.set, evidence: 'seed', judge: 'person', exported: old.exported,
		note: "The owner's picks on the pick page of 2026-12-23. The drawings were the engines' own renderings, so a pick with mermaid 13 on one side was not blind on style. today5 and combo were settings of an STM engine that has since been removed. Each side's values are this framework's metrics over the measures spike's facts, which hold no outlines and no texts.",
		selfAgreement: old.selfAgreement, trials: picks.length, picks,
	}, null, 1) + '\n')
	written.push(`${path.relative(repo, file)}: ${picks.length} picks, ${picks.filter(p => p.a.values && p.b.values).length} with values on both sides, ${picks.filter(p => !p.blindOnStyle).length} not blind on style`)
}
for (const rules of (opt.rules ?? '').split(',').filter(Boolean)) {
	const old = JSON.parse(fs.readFileSync(rules, 'utf8'))
	const picks = old.picks.map((p, i) => ({
		trial: i + 1, pair: `${p.case}#${old.rule}`, kind: 'rule', case: p.case, repeatOf: null, rule: old.rule,
		a: { hash: p.a === 'on' ? p.hashOn : p.hashOff, origin: `rule:${old.rule}:${p.a}` }, b: { hash: p.b === 'on' ? p.hashOn : p.hashOff, origin: `rule:${old.rule}:${p.b}` },
		pick: p.pick, blindOnStyle: true, reasons: [], at: p.at,
	}))
	const file = path.join(research, 'picks', `seed-${old.exported.slice(0, 10)}-rule-${old.rule}.json`)
	fs.writeFileSync(file, JSON.stringify({
		page: 'stm-research-picks', version: 1, round: `rule-${old.rule}-${old.set}`, evidence: 'seed', judge: 'person', exported: old.exported,
		note: `The owner's picks between one STM drawing with the layout rule ${old.rule} on and one with it off. docs/decisions/dread-on-pele.md records what they decided. Neither drawing's facts were kept, so the sides have no values.`,
		trials: picks.length, picks,
	}, null, 1) + '\n')
	written.push(`${path.relative(repo, file)}: ${picks.length} picks, none with values`)
}
console.log(written.join('\n'))
