// Renders every .mmd in a folder and its subfolders with the mermaid.js that package-lock.json pins, in one headless
// page, and writes <name>.facts.txt per case, <name>.boxes.txt per accepted case, <name>.dagre.txt per accepted
// flowchart, state, class and ER case, <name>.elk.txt per accepted case mermaid.js lays out with ELK and
// <name>.swimlane.txt per accepted case it lays out with the swimlane layout, in the case's subfolder. It also writes
// themes.txt, config.txt and shapes.txt to the top of the facts folder. tools/oracle/README.md describes the formats. extract.mjs says which facts come from mermaid's parsed model and which from its rendered DOM.
//
//   node facts.mjs <cases-dir> <facts-dir> [svg-dir]
//
// The run fails when node_modules does not match package-lock.json and when a case has a diagram type extract.mjs has
// no extractor for. Facts and boxes files whose case is no longer in the folder are deleted. With svg-dir, each
// accepted case's SVG is written there too. The cases run on one page per core, or on ORACLE_PAGES pages.
import fs from 'node:fs'
import path from 'node:path'
import { configDumps, styleCases, styleDumps } from './dumps.mjs'
import { caseCache, oracleKey, pageCount, pool, sha256 } from './case-cache.mjs'
import { exitUnlessPinned, filesUnder, fontFamily, init, openOracle } from './oracle.mjs'

const [, , casesDir, factsDir, svgDir] = process.argv
if (!casesDir || !factsDir) {
	console.error('usage: node facts.mjs <cases-dir> <facts-dir> [svg-dir]')
	process.exit(2)
}

exitUnlessPinned()
const oracle = await openOracle()
const { version, page, shapeTable, themeNames } = oracle

fs.mkdirSync(factsDir, { recursive: true })
if (svgDir) fs.mkdirSync(svgDir, { recursive: true })

const dumpHeader = what => [`# mermaid.js ${what}. Refresh with: mise run oracle`, `# mermaid ${version}`]
const dumps = await page.evaluate(configDumps, themeNames, init)
fs.writeFileSync(path.join(factsDir, 'themes.txt'), [...dumpHeader('theme variables'), ...dumps.themes.sort()].join('\n') + '\n')
fs.writeFileSync(path.join(factsDir, 'config.txt'), [...dumpHeader('default config'), ...dumps.config.sort()].join('\n') + '\n')
const styles = await page.evaluate(styleDumps, styleCases(themeNames), init)
fs.writeFileSync(path.join(factsDir, 'styles.txt'), [...dumpHeader('stylesheets'), ...styles.sort()].join('\n') + '\n')
const shapeLines = [
	...shapeTable.defs.flatMap(d => [
		['shape', d.shortName, d.name, d.semanticName, d.description, d.handler],
		...d.aliases.map(a => ['alias', a, d.shortName]),
		...d.internalAliases.map(a => ['internal-alias', a, d.shortName]),
	]),
	...shapeTable.undocumented.map(s => ['undocumented', s.key, s.handler]),
	...[...shapeTable.keys].map(([k, h]) => ['key', k, h]),
].map(f => f.join('\t').replace(/\t+$/, '')).sort()
fs.writeFileSync(path.join(factsDir, 'shapes.txt'), [...dumpHeader('shape table'), ...shapeLines].join('\n') + '\n')

// A case in a subfolder, such as flowchart/e2e-basic, writes its files to the same subfolder of the facts folder. Its
// seed and SVG id come from its file name, so moving a case to another folder does not change its output.
// With ORACLE_CASE_CACHE, a case whose source, file name and oracleKey are unchanged takes its result from that folder.
const names = filesUnder(casesDir).filter(f => f.endsWith('.mmd')).map(f => f.slice(0, -4))
const cache = caseCache(process.env.ORACLE_CASE_CACHE)
const key = oracleKey()
const oracles = [oracle, ...await Promise.all(Array.from({ length: Math.min(pageCount(), names.length) - 1 }, () => openOracle()))]
const closeAll = () => Promise.all(oracles.map(o => o.close()))
// With ORACLE_KEEP_FALLBACK_CASES=1, a case whose boxes file in the facts folder names a font other than the bundled one
// keeps the files it has there: none is rewritten or deleted, and its SVG is still written. Those cases drew text in a
// system font Chromium fell back to for CJK or emoji, so their committed files are macOS's and another OS writes others.
const keepFallback = process.env.ORACLE_KEEP_FALLBACK_CASES === '1'
const drawsInFallback = file =>
	fs.existsSync(file) && fs.readFileSync(file, 'utf8').split('\n').some(line => line.startsWith('font\t') && line.split('\t')[1] !== fontFamily)
let keptCases = 0
let accepted = 0
const dagreNames = new Set()
const elkNames = new Set()
const swimlaneNames = new Set()
let unknownType
const lines = await pool(names, oracles, async (name, worker) => {
	if (unknownType) return []
	const source = fs.readFileSync(path.join(casesDir, name + '.mmd'), 'utf8')
	fs.mkdirSync(path.dirname(path.join(factsDir, name)), { recursive: true })
	const caseKey = sha256(key, source, path.posix.basename(name))
	let result = cache.get(name, caseKey)
	if (!result) {
		result = await worker.run(source, path.posix.basename(name))
		if (result.unknownType) {
			unknownType ??= `${name}: no extractor for mermaid diagram type '${result.unknownType}'; add one to tools/oracle/extract.mjs`
			return []
		}
		cache.set(name, caseKey, result)
	}
	const out = []
	const boxesFile = path.join(factsDir, name + '.boxes.txt')
	if (result.dagreError) out.push(`dagre-err  ${name}: ${result.dagreError}`)
	if (keepFallback && drawsInFallback(boxesFile)) {
		keptCases++
		for (const [end, written] of [['.dagre.txt', dagreNames], ['.elk.txt', elkNames], ['.swimlane.txt', swimlaneNames]]) {
			if (fs.existsSync(path.join(factsDir, name + end))) written.add(name + end)
		}
		out.push(`kept ${name}: its boxes file names a fallback font`)
	} else {
		fs.writeFileSync(path.join(factsDir, name + '.facts.txt'), result.facts)
		if (result.boxes) fs.writeFileSync(boxesFile, result.boxes)
		else if (fs.existsSync(boxesFile)) fs.unlinkSync(boxesFile)
		const dagreFile = path.join(factsDir, name + '.dagre.txt')
		if (result.dagre) {
			fs.writeFileSync(dagreFile, result.dagre)
			dagreNames.add(name + '.dagre.txt')
		} else if (fs.existsSync(dagreFile)) fs.unlinkSync(dagreFile)
		const elkFile = path.join(factsDir, name + '.elk.txt')
		if (result.elk) {
			fs.writeFileSync(elkFile, result.elk)
			elkNames.add(name + '.elk.txt')
		} else if (fs.existsSync(elkFile)) fs.unlinkSync(elkFile)
		const swimlaneFile = path.join(factsDir, name + '.swimlane.txt')
		if (result.swimlane) {
			fs.writeFileSync(swimlaneFile, result.swimlane)
			swimlaneNames.add(name + '.swimlane.txt')
		} else if (fs.existsSync(swimlaneFile)) fs.unlinkSync(swimlaneFile)
	}
	if (svgDir && result.svg) {
		fs.mkdirSync(path.dirname(path.join(svgDir, name)), { recursive: true })
		fs.writeFileSync(path.join(svgDir, name + '.svg'), result.svg)
	}
	if (result.error === undefined) accepted++
	out.push(`${result.error === undefined ? 'ok ' : 'err'}  ${name}${result.error === undefined ? '' : ': ' + result.error.split('\n')[0]}`)
	return out
})
if (unknownType) {
	console.error(unknownType)
	await closeAll()
	process.exit(1)
}
for (const line of lines.flat()) console.log(line)

const keep = new Set([...names.flatMap(n => [n + '.facts.txt', n + '.boxes.txt']), ...dagreNames, ...elkNames, ...swimlaneNames])
const perCase = f => ['.facts.txt', '.boxes.txt', '.dagre.txt', '.elk.txt', '.swimlane.txt'].some(end => f.endsWith(end))
for (const f of filesUnder(factsDir).filter(f => perCase(f) && !keep.has(f))) {
	fs.unlinkSync(path.join(factsDir, f))
	console.log(`del  ${f}`)
}

await closeAll()
const pruned = cache.prune()
if (process.env.ORACLE_CASE_CACHE) console.log(`case cache: ${cache.hits} reused, ${cache.misses} run, ${pruned} deleted`)
if (keepFallback) console.log(`${keptCases} cases draw in a fallback font and kept their files`)
console.log(`mermaid ${version}: ${names.length} cases, ${accepted} accepted, ${dagreNames.size} dagre dumps, ${elkNames.size} ELK dumps, ${swimlaneNames.size} swimlane dumps, ${themeNames.length} themes`)
