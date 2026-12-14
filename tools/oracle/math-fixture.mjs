// Writes V8's Math.asin, Math.tan and Math.log2 of arguments that reach each branch of fdlibm's code, and of a seeded
// sample, for JsMathAsinTanLog2Tests. Chromium's V8 computes these three with fdlibm too, as Node's does.
// tools/oracle/README.md describes the file.
//
//   node math-fixture.mjs <math-file>
import fs from 'node:fs'
import path from 'node:path'

const [, , mathFile] = process.argv
if (!mathFile) {
	console.error('usage: node math-fixture.mjs <math-file>')
	process.exit(2)
}

const mulberry32 = start => {
	let seed = start | 0
	return () => {
		seed = (seed + 0x6d2b79f5) | 0
		let t = Math.imul(seed ^ (seed >>> 15), 1 | seed)
		t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
		return ((t ^ (t >>> 14)) >>> 0) / 4294967296
	}
}

const bits = x => {
	const view = new DataView(new ArrayBuffer(8))
	view.setFloat64(0, x)
	return view.getBigUint64(0).toString(16).padStart(16, '0')
}
const text = x => (Object.is(x, -0) ? '-0' : String(x))
const signed = xs => xs.flatMap(x => [x, -x])

const asinArguments = signed([
	0, 1e-300, 5e-324, 2 ** -28, 2 ** -27, 1e-8, 0.1, 0.25, 0.4999999999999999, 0.5, 0.7, 0.9, 0.975, 0.97500001, 0.99,
	0.999999999, 1 - 2 ** -53, 1, 1 + 2 ** -52, 2, Infinity,
])
asinArguments.push(NaN)
const tanArguments = signed([
	0, 1e-300, 5e-324, 2 ** -29, 2 ** -28, 1e-8, 0.1, 0.5, 0.6744, 0.67439, 0.6745, Math.PI / 4, 0.7853981633974484, 1,
	Math.PI / 2, 1.5707963267948966, 2, Math.PI, 3 * Math.PI / 4, 4, 10, 100, 1000, 12345.678, 823549, Infinity,
])
tanArguments.push(NaN)
const log2Arguments = [
	0, -0, -1, 5e-324, 2.2250738585072014e-308, 1e-300, 0.5, 0.7071067811865476, 0.7071067811865475, 1, 1 + 2 ** -52,
	1 - 2 ** -53, 1.4142135623730951, 1.414213562373095, 2, 3, 10, 1e300, Number.MAX_VALUE, Infinity, -Infinity, NaN,
]
for (let i = 1; i <= 2048; i++) log2Arguments.push(i)
for (let k = -1074; k <= 1023; k += 7) log2Arguments.push(2 ** k)

const sample = mulberry32(0x2a51)
for (let i = 0; i < 1500; i++) {
	asinArguments.push([(sample() - 0.5) * 2, (sample() - 0.5) * 1e-3, 0.5 + sample() * 0.475, 0.975 + sample() * 0.025,
		Number(((sample() - 0.5) * 2).toFixed(9))][i % 5])
	tanArguments.push([(sample() - 0.5) * Math.PI / 2, (sample() - 0.5) * 2 * Math.PI / 3 / 4, (sample() - 0.5) * 20,
		(sample() - 0.5) * 2000, (sample() - 0.5) * 1.6e6][i % 5])
	log2Arguments.push([sample() * 4, sample() * 1e6, Math.exp((sample() - 0.5) * 1400), 1 + (sample() - 0.5) * 1e-6,
		Math.floor(sample() * 1e9) + 1][i % 5])
}

const lines = [
	"# V8's Math.asin, Math.tan and Math.log2, the result as the bits of the double. Refresh with: mise run math-fixture",
	`# node ${process.versions.node}, V8 ${process.versions.v8}, ${process.platform} ${process.arch}`,
]
for (const x of asinArguments) lines.push(`asin\t${text(x)}\t${bits(Math.asin(x))}`)
for (const x of tanArguments) lines.push(`tan\t${text(x)}\t${bits(Math.tan(x))}`)
for (const x of log2Arguments) lines.push(`log2\t${text(x)}\t${bits(Math.log2(x))}`)
fs.mkdirSync(path.dirname(mathFile), { recursive: true })
fs.writeFileSync(mathFile, `${lines.join('\n')}\n`)
console.log(`${lines.length - 2} results written to ${mathFile}`)
