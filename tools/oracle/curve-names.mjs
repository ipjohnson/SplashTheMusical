// Reads the curve values of mermaid's config schema from the config types mermaid generates from it.
//
//   node curve-names.mjs <config.type.d.ts>
//
// prints one name per line. The names are those of FlowchartDiagramConfig's `curve`, which the edge code and STM's
// CurveNames follow. Another interface may declare a `curve` too, as GridLayoutConfig does from mermaid 12.4.1, and the
// read fails unless it lists the same names in the same order.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const owner = 'FlowchartDiagramConfig'

// Each `curve?:` declaration of the file with the interface it belongs to and its names, in the file's order.
export function curveDeclarations(types) {
	const interfaces = [...types.matchAll(/^(?:export )?interface (\w+)\b/gm)].map(m => ({ name: m[1], index: m.index }))
	const declarations = []
	for (const m of types.matchAll(/^[ \t]*curve\?:(.*)$/gm)) {
		const line = types.slice(0, m.index).split('\n').length
		const union = /^ ((?:'\w+'(?: \| )?)+);$/.exec(m[1])
		if (!union) throw new Error(`config.type.d.ts line ${line} declares curve as${m[1]}, not a union of names; the file changed`)
		const holder = interfaces.findLast(i => i.index < m.index)?.name
		declarations.push({ interface: holder ?? '(none)', line, names: [...union[1].matchAll(/'(\w+)'/g)].map(n => n[1]) })
	}
	return declarations
}

// The curve names of FlowchartDiagramConfig. Throws when it has no `curve` or more than one, or when another
// declaration lists other names.
export function curveNames(types) {
	const declarations = curveDeclarations(types)
	const own = declarations.filter(d => d.interface === owner)
	if (own.length !== 1) {
		const found = declarations.map(d => `${d.interface} (line ${d.line})`).join(', ') || 'none'
		throw new Error(`config.type.d.ts has ${own.length} curve types in ${owner}; expected 1. Declarations: ${found}`)
	}
	const names = own[0].names
	for (const d of declarations) {
		if (d.names.join(' ') !== names.join(' '))
			throw new Error(`config.type.d.ts: ${d.interface}'s curve (line ${d.line}) lists ${d.names.join(' ')}, ${owner}'s lists ${names.join(' ')}`)
	}
	return names
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
	const [, , file] = process.argv
	if (!file) {
		console.error('usage: node curve-names.mjs <config.type.d.ts>')
		process.exit(2)
	}
	const types = fs.readFileSync(file, 'utf8')
	for (const d of curveDeclarations(types)) console.error(`# ${d.interface} line ${d.line}: ${d.names.join(' ')}`)
	for (const name of curveNames(types)) console.log(name)
}
