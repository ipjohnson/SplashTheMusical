// Writes the comparisons GWT's merge sort asks on a set of lists, and the order it leaves, from the GWT emulation of
// java.util.Arrays that the pinned elkjs is compiled with. StableSortTests holds StableSort to it, as
// docs/layered-layout/elk-port-design.md asks of the new engine's one sort.
//
//   node stable-sort-fixture.mjs <comparisons.txt>
//
// It takes the compiled functions insertionSort, merge_1 and mergeSort_0 out of elkjs's lib/elk-worker.js by name and
// runs them as mergeSort does, on a copy of the list as its temp. A list is the ids 0 to n - 1 with a key each. Each
// line holds the comparer, the keys, every comparison asked as "left,right" in order, and the sorted ids. The comparer
// "keys" subtracts the keys. "cycle" orders the keys modulo 3 as a cycle, 0 before 1 before 2 before 0, so it is not a
// total order and its result depends on which comparisons are asked.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const [, , outFile] = process.argv
if (!outFile) {
	console.error('usage: node stable-sort-fixture.mjs <comparisons.txt>')
	process.exit(2)
}

const root = path.dirname(fileURLToPath(import.meta.url))
const elkjs = path.join(root, 'node_modules', 'elkjs')
const version = JSON.parse(fs.readFileSync(path.join(elkjs, 'package.json'), 'utf8')).version
const worker = fs.readFileSync(path.join(elkjs, 'lib', 'elk-worker.js'), 'utf8')

function compiled(name) {
	const start = worker.indexOf(`\nfunction ${name}(`)
	if (start < 0 || worker.indexOf(`\nfunction ${name}(`, start + 1) >= 0)
		throw new Error(`elk-worker.js of elkjs ${version} does not hold one function ${name}; the GWT build changed`)
	const end = worker.indexOf('\n}\n', start)
	return worker.slice(start + 1, end + 2)
}

const sources = ['insertionSort', 'merge_1', 'mergeSort_0'].map(compiled)
if (!sources[2].includes('insertionSort(') || !sources[2].includes('merge_1(') || !sources[2].includes('length_0 < 7'))
	throw new Error(`mergeSort_0 of elkjs ${version} is not the merge sort this script expects`)
const mergeSort = new Function(
	'setCheck',
	`${sources.join('\n')}\nreturn function (array, comp) { mergeSort_0(array.slice(0, array.length), array, 0, array.length, 0, comp) }`,
)((array, index, value) => {
	array[index] = value
})

const comparers = {
	keys: keys => (left, right) => keys[left] - keys[right],
	cycle: keys => (left, right) => {
		const a = keys[left] % 3
		const b = keys[right] % 3
		return a === b ? 0 : (a + 1) % 3 === b ? -1 : 1
	},
}

// Lists of every length up to past the insertion limit of 7 and past a few merges, with many ties, and the shapes
// that take the merge's other branches: sorted, reversed, all equal and two sorted halves.
let state = 2026
function next(bound) {
	state = (Math.imul(state, 1103515245) + 12345) | 0
	return ((state >>> 16) & 0x7fff) % bound
}
const lists = []
for (const n of [0, 1, 2, 3, 5, 6, 7, 8, 9, 12, 13, 14, 15, 16, 20, 27, 31, 32, 33, 48, 64, 65, 100, 127, 200])
	lists.push(Array.from({ length: n }, () => next(Math.max(1, n >> 1))))
lists.push(Array.from({ length: 50 }, (_, i) => i))
lists.push(Array.from({ length: 50 }, (_, i) => 50 - i))
lists.push(Array.from({ length: 40 }, () => 4))
lists.push([...Array.from({ length: 30 }, (_, i) => i * 2), ...Array.from({ length: 30 }, (_, i) => i * 2 + 1)])

const lines = [`# GWT's mergeSort of java.util.Arrays as elkjs ${version} runs it. Refresh with: mise run stable-sort-fixture`]
for (const keys of lists) {
	for (const [name, make] of Object.entries(comparers)) {
		const compare = make(keys)
		const asked = []
		const ids = keys.map((_, i) => i)
		mergeSort(ids, {
			compare_1(left, right) {
				asked.push(`${left},${right}`)
				return compare(left, right)
			},
		})
		lines.push([name, keys.join(' '), asked.join(' '), ids.join(' ')].join('\t'))
	}
}
fs.mkdirSync(path.dirname(outFile), { recursive: true })
fs.writeFileSync(outFile, lines.join('\n') + '\n')
