// Writes the text d3.format gives each specifier and value D3FormatTests checks, from the d3-format the pinned mermaid
// bundles, and the message of each specifier it refuses.
//
//   node d3-format-fixture.mjs <formats.txt>
//
// A "format" line holds the specifier as JSON, the value as JavaScript's String writes it, and the formatted text as
// JSON. A "refuse" line holds the specifier as JSON and the message d3.format throws, or "ok" when it takes it.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'

const [, , outFile] = process.argv
if (!outFile) {
	console.error('usage: node d3-format-fixture.mjs <formats.txt>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const mermaid = JSON.parse(fs.readFileSync(path.join(root, 'node_modules', 'mermaid', 'package.json'), 'utf8')).version
const chunks = path.join(root, 'node_modules', 'mermaid', 'dist', 'chunks', 'mermaid.esm')
const holders = fs.readdirSync(chunks).filter(f => f.endsWith('.mjs') && fs.readFileSync(path.join(chunks, f), 'utf8').includes('/d3-format/src/locale.js'))
if (holders.length !== 1) throw new Error(`${holders.length} mermaid.esm chunks hold d3-format; the bundle changed`)
const bundle = fs.readFileSync(path.join(chunks, holders[0]), 'utf8')
const version = /d3-format@([\d.]+)/.exec(bundle)[1]
const { format } = await import(pathToFileURL(path.join(chunks, holders[0])).href)

const specifiers = [
	',', ',.2f', '.1%', '.2f', '$,.2f', ',.2', '.2e', 'e', '.3s', 's', 'd', ',d', 'b', 'o', 'x', 'X', '#x', 'c', 'r', '.3r', 'p',
	'.2p', '.4g', 'g', '', '.12~g', '~f', '08,d', '>10', '<10', '^11', '*^9', '+,', '(,', ' d', '010,.1f', 'n', '.0f', '.0%', '.20f',
	'.3~e', 'a', 'E', '$.1%', '$',
]
const values = [
	0, 1, 0.5, 1.5, 2.5, 0.125, 1.005, 1234.5, 1234567.891, 0.000123, 1e21, 2 ** 70, 123456789012, 7, 99.995, 0.1, 1e-7, 3.14159, 1e300,
	42, 5e-324, 0.0005, 999.9995,
]
const refused = ['abc', '.', '$', '10.', 'zz', '\n<', '<<', '=5', '0', '00', ',.', '.2fx', 'ſ', '0,0', '$0,0']

const lines = [`# d3-format ${version} of mermaid ${mermaid}. Refresh with: mise run d3-format-fixture`]
for (const s of specifiers) {
	const f = format(s)
	for (const v of values) lines.push(['format', JSON.stringify(s), String(v), JSON.stringify(f(v))].join('\t'))
}
for (const s of refused) {
	let message = 'ok'
	try {
		format(s)
	} catch (e) {
		message = e.message
	}
	lines.push(['refuse', JSON.stringify(s), JSON.stringify(message)].join('\t'))
}
fs.mkdirSync(path.dirname(outFile), { recursive: true })
fs.writeFileSync(outFile, lines.join('\n') + '\n')
