// Writes the README's figures to docs/readme and those of docs/figure.md to docs/figure: each is the SVG that stm render draws of a source, set into an outer
// svg that paints the look's StmLook.Background behind it, as a host does. A README has no player, so the animated
// figure's stylesheet, which plays its cycle once, is set to repeat.
//
// usage: node tools/readme/figures.mjs <stm command...>
import { execFileSync } from 'node:child_process'
import fs from 'node:fs'
import { fileURLToPath } from 'node:url'
import { lookBackground } from '../../site/.vitepress/theme/looks.js'

const root = fileURLToPath(new URL('../../', import.meta.url))
const out = `${root}docs/readme/`
const [command, ...leading] = process.argv.slice(2)
if (!command) {
	console.error('usage: node tools/readme/figures.mjs <stm command...>')
	process.exit(2)
}

const diagrams = 'site/.vitepress/theme/diagrams/'
const examples = 'site/.vitepress/theme/examples/'
const sources = 'docs/readme/sources/'
// The frame of a drawing of levels, smaller than its default so that two figures fit side by side.
const levels = `${root}${sources}levels.json`
const figures = [
	{ name: 'checkout', source: `${sources}checkout.mmd`, look: 'neon', repeat: true },
	{ name: 'look-calm', source: `${sources}looks.mmd`, look: 'calm' },
	{ name: 'look-paper', source: `${sources}looks.mmd`, look: 'paper' },
	{ name: 'look-studio', source: `${sources}looks.mmd`, look: 'studio' },
	{ name: 'look-neon', source: `${sources}looks.mmd`, look: 'neon' },
	{ name: 'mockup', source: `${sources}team.mockup`, look: 'calm' },
	{ name: 'openapi', source: `${diagrams}plans-api.yaml`, look: 'calm', args: ['--focus', '/plans/{id}/steps > POST', '--config', levels] },
	{ name: 'data', source: `${sources}package.toml`, look: 'calm', args: ['--config', levels] },
	{ name: 'type-sequence', source: `${examples}sequence.mmd`, look: 'midnight' },
	{ name: 'type-xychart', source: `${examples}build-xychart.mmd`, look: 'midnight', still: true },
	{ name: 'type-class', source: `${sources}class.mmd`, look: 'midnight' },
	{ name: 'type-er', source: `${sources}er.mmd`, look: 'midnight' },
	{ name: 'type-state', source: `${sources}state.mmd`, look: 'midnight' },
	{ name: 'type-gitgraph', source: `${examples}walk-gitgraph.mmd`, look: 'midnight', still: true },
	...['pull-request', 'online-order', 'book-donation', 'parcel-ways', 'late-ferry', 'web-shop', 'weather-warning', 'bike-repair', 'tenant-project', 'street-market', 'photo-sorter', 'allotment-shed'].flatMap(name =>
		['calm', 'midnight'].map(look => ({ name: `${name}-${look}`, source: `corpus/figure/${name}.figure`, look, folder: 'docs/figure/' })),
	),
]

const padding = 24
const number = value => String(Math.round(value * 1000) / 1000)

fs.mkdirSync(out, { recursive: true })
for (const figure of figures) {
	// A still figure of an example that animates is drawn from its source without the front matter.
	const input = figure.still ? fs.readFileSync(root + figure.source, 'utf8').replace(/^---\n[\s\S]*?\n---\n/, '') : undefined
	const args = [...leading, 'render', input === undefined ? root + figure.source : '-', '--look', figure.look, ...(figure.args ?? [])]
	let svg = execFileSync(command, args, { encoding: 'utf8', input, maxBuffer: 1 << 26 })
	const viewBox = /^<svg [^>]*viewBox="([^"]*)"/.exec(svg)
	if (!viewBox) throw new Error(`${figure.source} drew an svg without a viewBox`)
	const [, , width, height] = viewBox[1].split(/\s+/).map(Number)
	if (figure.repeat) {
		if (!svg.includes('animation-iteration-count:1')) throw new Error(`${figure.source} does not animate`)
		svg = svg.replaceAll('animation-iteration-count:1', 'animation-iteration-count:infinite')
		// Reduced motion and print pause at the end of the cycle, which is the final state only of a single pass.
		svg = svg.replace(/animation-delay:-[\d.]+s!important;/g, '$&animation-iteration-count:1!important;')
	}

	const fullWidth = number(width + 2 * padding)
	const fullHeight = number(height + 2 * padding)
	const sized = ` x="${padding}" y="${padding}" width="${number(width)}" height="${number(height)}"`
	const inner = svg.replace(/^<svg [^>]*/, tag => tag.replace(/ (width|height)="[^"]*"/g, '') + sized)
	fs.writeFileSync(
		`${figure.folder ? root + figure.folder : out}${figure.name}.svg`,
		`<svg xmlns="http://www.w3.org/2000/svg" width="${fullWidth}" height="${fullHeight}" viewBox="0 0 ${fullWidth} ${fullHeight}">` +
			`<rect width="${fullWidth}" height="${fullHeight}" rx="12" fill="${lookBackground(figure.look)}"/>${inner}</svg>\n`,
	)
	console.log(`${figure.name}.svg ${fullWidth} x ${fullHeight}`)
}
