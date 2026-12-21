// Scores the PNGs of the npm stm command against .NET's stm, for tools/packages/cli-compare.sh.
//
//   node tools/packages/cli-compare.mjs <dir>
//
// <dir> holds <case>.dotnet.png and <case>.node.png pairs, with names of the form <type>__<case>. The oracle's L4 page
// scores each pair by its structural similarity and writes the two side by side as <dir>/sheets/<case>.png. It prints
// each case's score and worst region, or the two sizes when they differ, as lines of `case, similarity, worst region`.
// It fails no case.
import fs from 'node:fs'
import path from 'node:path'
import { openPage } from '../oracle/l4-page.mjs'

const [, , dir] = process.argv
if (!dir) {
	console.error('usage: node tools/packages/cli-compare.mjs <dir>')
	process.exit(2)
}

const names = fs.readdirSync(dir).filter(f => f.endsWith('.dotnet.png')).map(f => f.slice(0, -'.dotnet.png'.length)).sort()
const pngSize = bytes => ({ width: bytes.readUInt32BE(16), height: bytes.readUInt32BE(20) })
const sheets = path.join(dir, 'sheets')
fs.mkdirSync(sheets, { recursive: true })
const page = await openPage({ fullSize: true })
for (const name of names) {
	const nodeFile = path.join(dir, name + '.node.png')
	if (!fs.existsSync(nodeFile)) {
		console.log(`${name}\tno PNG of node`)
		continue
	}
	const dotnet = fs.readFileSync(path.join(dir, name + '.dotnet.png'))
	const node = fs.readFileSync(nodeFile)
	const a = pngSize(dotnet)
	const b = pngSize(node)
	if (a.width !== b.width || a.height !== b.height) {
		console.log(`${name}\tsizes differ: .NET ${a.width}x${a.height}, node ${b.width}x${b.height}`)
		continue
	}
	const { mean, worst, region } = await page.similarity(dotnet.toString('base64'), node.toString('base64'))
	await page.sideBySide(sheets, name, [['.NET stm (SkiaSharp)', dotnet.toString('base64')], ['npm stm (resvg)', node.toString('base64')]],
		a.width, a.height, `${name.replace('__', '/')}: similarity ${mean.toFixed(4)}, worst region ${worst.toFixed(4)}`, region)
	console.log(`${name}\t${mean.toFixed(4)}\t${worst.toFixed(4)}`)
}
await page.browser.close()
