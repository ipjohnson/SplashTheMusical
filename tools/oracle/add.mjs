// Adds minimized finds of the differential fuzzer to the corpus with their oracle files.
//
//   node add.mjs <find.mmd or folder>... [--corpus <dir>]
//
// A find is <type>/<name>.mmd, where <type> is the corpus folder of its diagram type, as the fuzzer writes it. Each
// becomes <corpus>/<type>/fuzz-<name>.mmd with the facts, boxes, dagre and ELK files facts.mjs would write for it. A
// find whose text is already a case of its type is left out, as is one mermaid.js takes longer than ORACLE_CASE_TIMEOUT
// on. A folder adds every find in it and its subfolders.
import fs from 'node:fs'
import path from 'node:path'
import { exitUnlessPinned, filesUnder, openOracle, root } from './oracle.mjs'

const args = process.argv.slice(2)
const at = args.indexOf('--corpus')
const corpus = path.resolve(at >= 0 ? args[at + 1] : path.join(root, '..', '..', 'corpus'))
const inputs = at >= 0 ? [...args.slice(0, at), ...args.slice(at + 2)] : args
if (!inputs.length) {
	console.error('usage: node add.mjs <find.mmd or folder>... [--corpus <dir>]')
	process.exit(2)
}

const finds = inputs.flatMap(input => fs.statSync(input).isDirectory()
	? filesUnder(input).filter(f => f.endsWith('.mmd')).map(f => path.join(input, f))
	: [input])
const normalize = text => text.replace(/\r\n/g, '\n').trim()

exitUnlessPinned()
let oracle = await openOracle()
const added = []
for (const find of finds) {
	const type = path.basename(path.dirname(path.resolve(find)))
	const folder = path.join(corpus, type)
	if (!fs.existsSync(folder)) {
		console.error(`${find}: ${type} is not a folder of ${corpus}`)
		process.exitCode = 1
		continue
	}
	const source = fs.readFileSync(find, 'utf8')
	const name = 'fuzz-' + path.basename(find, '.mmd')
	const same = fs.readdirSync(folder).find(f => f.endsWith('.mmd') && normalize(fs.readFileSync(path.join(folder, f), 'utf8')) === normalize(source))
	if (same) {
		console.log(`skip ${find}: the same text as ${type}/${same}`)
		continue
	}
	let result
	try {
		result = await oracle.run(source, name)
	} catch (e) {
		console.error(`${find}: ${e.message}`)
		process.exitCode = 1
		if (!e.timedOut) break
		oracle = await openOracle()
		continue
	}
	if (result.unknownType) {
		console.error(`${find}: no extractor for mermaid diagram type '${result.unknownType}'`)
		process.exitCode = 1
		continue
	}
	const base = path.join(folder, name)
	fs.writeFileSync(base + '.mmd', source)
	fs.writeFileSync(base + '.facts.txt', result.facts)
	if (result.boxes) fs.writeFileSync(base + '.boxes.txt', result.boxes)
	if (result.dagre) fs.writeFileSync(base + '.dagre.txt', result.dagre)
	if (result.elk) fs.writeFileSync(base + '.elk.txt', result.elk)
	if (result.swimlane) fs.writeFileSync(base + '.swimlane.txt', result.swimlane)
	if (result.cose) fs.writeFileSync(base + '.cose.txt', result.cose)
	added.push(`${type}/${name}`)
	console.log(`add  ${type}/${name}${result.error === undefined ? '' : ': ' + result.error.split('\n')[0]}`)
}
await oracle.close()

if (added.length) {
	console.log('Fix the difference or list it in the type\'s ledger under corpus/ledger, then run mise run raster for corpus/l4.')
}
