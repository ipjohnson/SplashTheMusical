// Writes research/corpus from corpus/: the cases, each case's declared graph, the licence files and manifest.tsv.
// The rules are in research/README.md under "The corpus". The seed is fixed, so a run on the same corpus/ writes the same set.
//
//   node research/cli/select-corpus.mjs [corpus] [research/corpus]
import fs from 'node:fs'
import path from 'node:path'
import crypto from 'node:crypto'
import { fileURLToPath } from 'node:url'

const here = path.dirname(fileURLToPath(import.meta.url))
const root = path.resolve(here, '../..')
const from = path.resolve(process.argv[2] ?? path.join(root, 'corpus'))
const to = path.resolve(process.argv[3] ?? path.join(root, 'research/corpus'))

export const Seed = 'stm-research-2026-12-29'
const GraphTypes = { flowchart: 66, state: 28, class: 28, er: 24 }
// Share of a graph type's cases per size, by drawn edges.
const Sizes = [['2-4', 2, 4, 0.06], ['5-9', 5, 9, 0.26], ['10-19', 10, 19, 0.38], ['20-40', 20, 40, 0.24], ['41-90', 41, 90, 0.06]]
const NotGraphPerType = 2
const NotGraphSkip = new Set(['mockup', 'data', 'openapi', 'asyncapi', 'jsonschema', 'avro', 'graphql', 'protobuf', 'sql', 'xsd', 'wsdl', 'benchmarks', 'l4', 'ledger', 'third-party', 'tolerances'])
const HeldOutShare = 0.3
const Features = ['groups', 'labels', 'cycle', 'fan', 'tree']

const rank = name => crypto.createHash('sha256').update(Seed + '|' + name).digest('hex')
const lines = file => fs.readFileSync(file, 'utf8').split('\n')

// The declared graph of a case, from the oracle's dagre file: mermaid's own parse, before any layout.
function declared(dagreFile) {
	const nodes = [], parents = {}, edges = []
	let direction = 'TB'
	const seen = new Set(), seenEdge = new Set()
	for (const line of lines(dagreFile)) {
		const f = line.split('\t')
		if (f[0] === 'graph' && nodes.length === 0) direction = f[1]
		else if (f[0] === 'node' && !seen.has(f[1])) {
			seen.add(f[1])
			nodes.push(f[1])
			if (f[2]) parents[f[1]] = f[2]
		} else if (f[0] === 'edge' && !seenEdge.has(f[3])) {
			seenEdge.add(f[3])
			edges.push({ from: f[1], to: f[2], id: f[3], labelled: Number(f[6]) > 0 })
		}
	}
	const groups = [...new Set(Object.values(parents))]
	return { direction, nodes: nodes.filter(n => !groups.includes(n)), groups, parents, edges }
}

function features(d) {
	const out = new Map(), inn = new Map(), adj = new Map()
	for (const e of d.edges) {
		out.set(e.from, (out.get(e.from) ?? 0) + 1)
		inn.set(e.to, (inn.get(e.to) ?? 0) + 1)
		if (!adj.has(e.from)) adj.set(e.from, [])
		adj.get(e.from).push(e.to)
	}
	// A cycle, by a depth-first search with the nodes of the current path marked.
	const state = new Map()
	let cycle = false
	const visit = n => {
		state.set(n, 1)
		for (const m of adj.get(n) ?? []) {
			if (state.get(m) === 1) cycle = true
			else if (!state.has(m)) visit(m)
		}
		state.set(n, 2)
	}
	for (const n of adj.keys()) if (!state.has(n)) visit(n)
	const fan = Math.max(0, ...out.values(), ...inn.values()) >= 4
	const tree = !cycle && d.edges.length >= 3 && Math.max(0, ...inn.values()) <= 1
	return { groups: d.groups.length > 0, labels: d.edges.some(e => e.labelled), cycle, fan, tree }
}

function candidates(type) {
	const dir = path.join(from, type)
	const found = []
	for (const file of fs.readdirSync(dir).sort()) {
		if (!file.endsWith('.mmd')) continue
		const name = file.slice(0, -4)
		const facts = fs.readFileSync(path.join(dir, name + '.facts.txt'), 'utf8')
		if (!facts.includes('\naccept\tyes') || !facts.includes('\ndrawn\tyes')) continue
		// One style of drawing per case: no hand-drawn look, and no layout the source picks itself.
		const source = fs.readFileSync(path.join(dir, file), 'utf8')
		if (facts.includes('handDrawn') || facts.includes('\nconfig\tlayout') || source.includes('elk') || source.includes('layout:')) continue
		const c = { type, name, id: `${type}/${name}`, origin: name.split('-')[0], file: path.join(dir, file) }
		if (type in GraphTypes) {
			const dagre = path.join(dir, name + '.dagre.txt')
			if (!fs.existsSync(dagre)) continue
			c.declared = declared(dagre)
			c.features = features(c.declared)
			c.edges = c.declared.edges.length
			c.nodes = c.declared.nodes.length
		}
		c.bytes = fs.statSync(c.file).size
		found.push(c)
	}
	return found
}

const thirdParty = new Map()
{
	const rows = lines(path.join(from, 'third-party.tsv'))
	const head = rows[0].split('\t')
	for (const row of rows.slice(1)) {
		if (!row) continue
		const f = row.split('\t')
		thirdParty.set(f[0], Object.fromEntries(head.map((h, i) => [h, f[i]])))
	}
}
const owner = c => (thirdParty.get(c.id)?.repo ?? c.origin).toLowerCase()

const judged = fs.existsSync(path.join(to, 'judged.txt')) ? lines(path.join(to, 'judged.txt')).filter(Boolean) : []
const chosen = []
const why = new Map()
for (const [type, want] of Object.entries(GraphTypes)) {
	const all = candidates(type)
	const picked = all.filter(c => judged.includes(c.id))
	for (const c of picked) why.set(c.id, 'the owner judged it in the picks of 2026-12-23')
	const perOwner = new Map()
	for (const c of picked) perOwner.set(owner(c), (perOwner.get(owner(c)) ?? 0) + 1)
	const have = Object.fromEntries(Features.map(f => [f, picked.filter(c => c.features[f]).length]))
	for (const [label, lo, hi, share] of Sizes) {
		const pool = all.filter(c => c.edges >= lo && c.edges <= hi && !picked.includes(c)).sort((a, b) => rank(a.id) < rank(b.id) ? -1 : 1)
		let need = Math.round(want * share) - picked.filter(c => c.edges >= lo && c.edges <= hi && why.get(c.id)?.startsWith('the owner')).length
		while (need > 0 && pool.length > 0) {
			// The feature the type has least of so far, then the first case in seeded order that has it.
			const feature = [...Features].sort((a, b) => have[a] - have[b])[0]
			const ok = c => (perOwner.get(owner(c)) ?? 0) < (c.origin === 'gh' || c.origin === 'ms' ? 1 : 12)
			let i = pool.findIndex(c => c.features[feature] && ok(c))
			let reason = `${label} edges, chosen for ${feature}`
			if (i < 0) {
				i = pool.findIndex(ok)
				reason = `${label} edges`
			}
			if (i < 0) break
			const [c] = pool.splice(i, 1)
			picked.push(c)
			why.set(c.id, reason)
			perOwner.set(owner(c), (perOwner.get(owner(c)) ?? 0) + 1)
			for (const f of Features) if (c.features[f]) have[f]++
			need--
		}
	}
	chosen.push(...picked)
}
for (const type of fs.readdirSync(from).sort()) {
	if (type in GraphTypes || NotGraphSkip.has(type) || !fs.statSync(path.join(from, type)).isDirectory()) continue
	// The two cases nearest the type's median size, of different origins when the type has them.
	const all = candidates(type).sort((a, b) => a.bytes - b.bytes)
	const mid = all.slice(Math.floor(all.length / 4), Math.ceil(all.length * 3 / 4)).sort((a, b) => rank(a.id) < rank(b.id) ? -1 : 1)
	const picked = []
	for (const c of mid) {
		if (picked.length >= NotGraphPerType) break
		if (picked.some(p => p.origin === c.origin) && mid.some(m => !picked.includes(m) && !picked.some(p => p.origin === m.origin))) continue
		picked.push(c)
		why.set(c.id, 'not a graph: a case of middle size for the fault rules')
	}
	chosen.push(...picked)
}

// The held-out part: the seeded last 30% of each type, never a case the owner has judged.
const byType = Map.groupBy(chosen, c => c.type in GraphTypes ? c.type : 'not a graph')
for (const cases of byType.values()) {
	const free = cases.filter(c => !judged.includes(c.id)).sort((a, b) => rank('split|' + a.id) < rank('split|' + b.id) ? -1 : 1)
	const held = new Set(free.slice(0, Math.round(cases.length * HeldOutShare)))
	for (const c of cases) c.split = held.has(c) ? 'held-out' : 'work'
}

// The pool for natural pairs: more small cases from GitHub and Microsoft repositories, in the working part. A round of
// whole drawings needs cases that a window shows at half size or more, and the selection above gives too few of
// them. Round 2 of 2026-12-30 drew its pairs from this pool, so its order keeps that round's key.
const Pool = { flowchart: 110, state: 35, class: 30, er: 30 }
const PoolEdges = [6, 18]
const poolRank = name => crypto.createHash('sha256').update('round-2|' + name).digest('hex')
for (const [type, want] of Object.entries(Pool)) {
	const have = new Set(chosen.map(c => c.id))
	const more = candidates(type).filter(c => (c.origin === 'gh' || c.origin === 'ms') && !have.has(c.id) && c.edges >= PoolEdges[0] && c.edges <= PoolEdges[1])
		.sort((a, b) => poolRank(a.name) < poolRank(b.name) ? -1 : 1).slice(0, want)
	for (const c of more) {
		c.split = 'work'
		c.pool = true
		why.set(c.id, `pool for natural pairs: ${PoolEdges[0]} to ${PoolEdges[1]} edges`)
		chosen.push(c)
	}
}

fs.rmSync(path.join(to, 'cases'), { recursive: true, force: true })
fs.rmSync(path.join(to, 'third-party'), { recursive: true, force: true })
const licenceOf = c => {
	const row = thirdParty.get(c.id)
	if (row) return { licence: row.license, licenceFile: `third-party/${row.repo}/${row.license_file}`, source: row.url }
	if (['docs', 'e2e', 'parser'].includes(c.origin)) return { licence: 'MIT', licenceFile: 'SOURCE.txt', source: 'mermaid-js/mermaid' }
	if (c.origin === 'mermaider') return { licence: 'MIT', licenceFile: '../../THIRD-PARTY-NOTICES.md', source: 'nullean/mermaider' }
	return { licence: 'MIT', licenceFile: '../../LICENSE', source: 'ipjohnson/SplashTheMusical' }
}
const rows = [['case', 'type', 'origin', 'split', 'nodes', 'edges', 'groups', 'features', 'why', 'licence', 'licence_file', 'source', 'sha256']]
for (const c of chosen.sort((a, b) => a.id < b.id ? -1 : 1)) {
	const text = fs.readFileSync(c.file)
	const out = path.join(to, 'cases', c.type, c.name + '.mmd')
	fs.mkdirSync(path.dirname(out), { recursive: true })
	fs.writeFileSync(out, text)
	if (c.declared) fs.writeFileSync(path.join(to, 'cases', c.type, c.name + '.declared.json'), JSON.stringify(c.declared) + '\n')
	const l = licenceOf(c)
	const row = thirdParty.get(c.id)
	if (row) {
		const dir = path.join(from, 'third-party', row.repo)
		const found = fs.existsSync(dir) ? dir : path.join(from, 'third-party', ...row.repo.split('/').map(s => fs.readdirSync(path.join(from, 'third-party')).find(d => d.toLowerCase() === s.toLowerCase()) ?? s))
		fs.cpSync(found, path.join(to, 'third-party', row.repo), { recursive: true })
	}
	rows.push([c.id, c.type, c.origin, c.split, c.nodes ?? '', c.edges ?? '', c.declared?.groups.length ?? '', c.features ? Features.filter(f => c.features[f]).join(' ') : '', why.get(c.id), l.licence, l.licenceFile, l.source, crypto.createHash('sha256').update(text).digest('hex')])
}
fs.copyFileSync(path.join(from, 'SOURCE.txt'), path.join(to, 'SOURCE.txt'))
fs.writeFileSync(path.join(to, 'manifest.tsv'), rows.map(r => r.join('\t')).join('\n') + '\n')
const count = (f) => chosen.filter(f).length
console.log(`${chosen.length} cases: ${Object.keys(GraphTypes).map(t => `${t} ${count(c => c.type === t)}`).join(', ')}, not graphs ${count(c => !(c.type in GraphTypes))}`)
console.log(`work ${count(c => c.split === 'work')}, of them ${count(c => c.pool)} of the pool for natural pairs, held-out ${count(c => c.split === 'held-out')}, judged before ${count(c => judged.includes(c.id))}`)
console.log(Features.map(f => `${f} ${count(c => c.features?.[f])}`).join(', '))
console.log(Sizes.map(([l, lo, hi]) => `${l} edges: ${count(c => c.edges >= lo && c.edges <= hi)}`).join(', '))
