// Writes Node's Math.sin and Math.cos of arguments from 2^19 to the largest double, where V8's fdlibm reduces the
// argument with __kernel_rem_pio2, for JsMathLargeTrigTests. tools/oracle/README.md describes the file.
//
//   node trig-fixture.mjs <trig-file>
//
// The arguments are powers of two and the neighbours of some, products of integers and Math.PI / 2 and their neighbours,
// the double nearest to a multiple of pi/2 of all doubles and its neighbours, a few round numbers and a seeded sample
// of every exponent.
import fs from 'node:fs'
import os from 'node:os'

const [, , trigFile] = process.argv
if (!trigFile) {
	console.error('usage: node trig-fixture.mjs <trig-file>')
	process.exit(2)
}

const mulberry32 = start => {
	let seed = start | 0
	return () => {
		seed = (seed + 0x6d2b79f5) | 0
		let t = Math.imul(seed ^ (seed >>> 15), 1 | seed)
		t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
		return (t ^ (t >>> 14)) >>> 0
	}
}

const random = mulberry32(0x7219f1b)
const view = new DataView(new ArrayBuffer(8))
const fromWords = (high, low) => {
	view.setUint32(0, high >>> 0)
	view.setUint32(4, low >>> 0)
	return view.getFloat64(0)
}
const bits = x => {
	view.setFloat64(0, x)
	return view.getBigUint64(0).toString(16).padStart(16, '0')
}
const nudge = (x, steps) => {
	view.setFloat64(0, x)
	view.setBigUint64(0, view.getBigUint64(0) + BigInt(steps))
	return view.getFloat64(0)
}

const args = []
const add = x => {
	if (Number.isFinite(x) && Math.abs(x) >= 2 ** 19) args.push(x, -x)
}
const addAround = (x, reach) => {
	for (let s = -reach; s <= reach; s++) add(nudge(x, s))
}

for (let e = 19; e <= 1023; e++) addAround(2 ** e, e % 8 === 0 ? 1 : 0)
add(Number.MAX_VALUE)
add(nudge(Number.MAX_VALUE, -1))
for (const x of [1e6, 1e7, 1e9, 1e10, 1e15, 1e16, 1e20, 1e22, 1e50, 1e100, 1e200, 1e300, 2 ** 53 - 1, 2 ** 31 - 1]) add(x)

// 2^19 times pi/2 and 2^30 times pi/2, where fdlibm's medium reduction and the exact reduction of ChromiumSin end.
addAround(fromWords(0x413921fb, 0x54442d18), 3)
addAround(1073741824 * (Math.PI / 2), 3)

// The double nearest to a multiple of pi/2 of all doubles, 6381956970095103 times 2^797.
addAround(6381956970095103 * 2 ** 797, 2)

for (let k = 0; k < 250; k++) {
	const n = (random() % 2 ** 21) * 2 ** (random() % 1002)
	addAround(n * (Math.PI / 2), 1)
}

for (let e = 1043; e <= 2046; e++) add(fromWords((e << 20) | (random() & 0xfffff), random()))

const lines = [
	"# Node's Math.sin and Math.cos of large arguments, the result as the bits of the double. Refresh with: mise run trig-fixture",
	`# node ${process.versions.node}, V8 ${process.versions.v8}, ${os.platform()} ${os.arch()}`,
]
for (const x of args) {
	lines.push(`sin\t${String(x)}\t${bits(Math.sin(x))}`)
	lines.push(`cos\t${String(x)}\t${bits(Math.cos(x))}`)
}
fs.writeFileSync(trigFile, lines.join('\n') + '\n')
