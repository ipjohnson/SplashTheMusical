// Draws every case of research/corpus with every entrant and writes each drawing's SVG and facts.
//
//   node research/cli/draw.mjs [--cases words] [--entrants names] [--jobs n] [--fresh]
//
// Output, under .artifacts/research: svg/<entrant>/<case>.svg, facts/<entrant>/<case>.json, draw.tsv with one row
// per drawing, and extract-check.md, which lists the cases whose element counts differ between entrants.
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { createRequire } from 'node:module'
import { openPage } from '../lib/extract.mjs'
import { declaredOf, finish } from '../lib/facts.mjs'
import { cases, corpusDir, entrants, options, out, repo } from '../lib/paths.mjs'

const opt = options(process.argv.slice(2), ['fresh'])
const puppeteer = createRequire(path.join(repo, 'tools/oracle/package.json'))('puppeteer')
const list = cases(opt.cases)
const drawn = await entrants(opt.entrants)
const jobs = Math.max(1, Number(opt.jobs ?? Math.min(8, os.availableParallelism() - 1)))
const Timeout = Number(process.env.STM_RESEARCH_TIMEOUT ?? 60000)

const versions = new Map()
for (const e of drawn) versions.set(e.name, await e.version())
const browser = await puppeteer.launch({ headless: true })
const queue = list.flatMap(c => drawn.map(e => ({ c, e })))
const rows = []
const timed = (promise, what) => {
	let timer
	const late = new Promise((_, no) => { timer = setTimeout(() => no(new Error(`${what} took over ${Timeout} ms`)), Timeout) })
	return Promise.race([promise, late]).finally(() => clearTimeout(timer))
}

async function worker() {
	const pages = new Map()
	const pageOf = async bundle => {
		if (!pages.has(bundle)) pages.set(bundle, await openPage(browser, bundle))
		return pages.get(bundle)
	}
	for (let job = queue.shift(); job; job = queue.shift()) {
		const { c, e } = job
		const svgFile = path.join(out, 'svg', e.name, c.case + '.svg')
		const factsFile = path.join(out, 'facts', e.name, c.case + '.json')
		const source = path.join(corpusDir, 'cases', c.case + '.mmd')
		const row = { case: c.case, entrant: e.name, status: 'ok', nodes: '', edges: '', groups: '', labels: '', texts: '', detail: '' }
		rows.push(row)
		try {
			fs.mkdirSync(path.dirname(svgFile), { recursive: true })
			fs.mkdirSync(path.dirname(factsFile), { recursive: true })
			let svg
			if (!opt.fresh && fs.existsSync(svgFile)) svg = fs.readFileSync(svgFile, 'utf8')
			else {
				svg = e.bundle ? await timed((await pageOf(e.bundle)).draw(fs.readFileSync(source, 'utf8')), 'the drawing') : await e.svg(source)
				fs.writeFileSync(svgFile, svg)
			}
			const raw = await timed((await pageOf(e.bundle ?? '')).read(svg), 'the reading')
			if (raw.error) throw new Error(raw.error)
			const facts = finish(raw, { caseId: c.case, type: c.type, entrant: e.name, entrantVersion: versions.get(e.name), declared: declaredOf(c.case) })
			fs.writeFileSync(factsFile, JSON.stringify(facts))
			Object.assign(row, { nodes: facts.nodes.length, edges: facts.edges.filter(x => !x.invisible).length, groups: facts.groups.length, labels: facts.labels.length, texts: facts.texts.length })
		} catch (error) {
			row.status = 'failed'
			row.detail = String(error?.message ?? error).split('\n')[0].slice(0, 200)
			fs.rmSync(factsFile, { force: true })
			// A page that timed out may still be busy, so the next case gets a new one.
			for (const p of pages.values()) await p.page.close().catch(() => {})
			pages.clear()
		}
	}
}
await Promise.all(Array.from({ length: jobs }, worker))
await browser.close()

rows.sort((a, b) => a.case < b.case ? -1 : a.case > b.case ? 1 : a.entrant < b.entrant ? -1 : 1)
const head = Object.keys(rows[0])
fs.writeFileSync(path.join(out, 'draw.tsv'), [head, ...rows.map(r => head.map(h => r[h]))].map(r => r.join('\t')).join('\n') + '\n')

// The extractor's check: each entrant drew the same source, so each must show the same count of every element.
const lines = ['# Extractor check', '', `Entrants: ${drawn.map(e => `${e.name} ${versions.get(e.name)}`).join(', ')}.`, '']
const differing = [], failed = rows.filter(r => r.status !== 'ok')
for (const c of list) {
	const mine = rows.filter(r => r.case === c.case && r.status === 'ok')
	if (c.nodes === '' || mine.length < 2) continue
	const kinds = ['nodes', 'edges', 'groups', 'labels'].filter(k => new Set(mine.map(r => r[k])).size > 1)
	if (kinds.length) differing.push(`| ${c.case} | ${kinds.map(k => `${k}: ${mine.map(r => `${r.entrant} ${r[k]}`).join(', ')}`).join('<br>')} | declared ${c.nodes} nodes, ${c.edges} edges, ${c.groups} groups |`)
}
const graphs = list.filter(c => c.nodes !== '').length
lines.push(`${rows.length} drawings of ${list.length} cases, ${failed.length} failed. ${graphs - differing.length} of ${graphs} graph cases have the same counts of nodes, edges, groups and labels from every entrant that drew them.`, '')
if (differing.length) lines.push('## Cases whose counts differ', '', '| Case | Counts | Source |', '|---|---|---|', ...differing, '')
if (failed.length) lines.push('## Drawings that failed', '', '| Case | Entrant | Why |', '|---|---|---|', ...failed.map(r => `| ${r.case} | ${r.entrant} | ${r.detail.replaceAll('|', '/')} |`), '')
fs.writeFileSync(path.join(out, 'extract-check.md'), lines.join('\n'))
console.log(lines[4])
console.log(`Wrote ${path.relative(repo, path.join(out, 'draw.tsv'))} and ${path.relative(repo, path.join(out, 'extract-check.md'))}`)
