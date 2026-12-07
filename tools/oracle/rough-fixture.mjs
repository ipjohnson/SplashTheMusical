// Writes the drawables of roughjs's generator for every case RoughTests and RoughPathTests check, from the roughjs that
// the pinned mermaid depends on, and the fills RoughFillTests checks to fills.txt in the folder of ops.txt.
//
//   node rough-fixture.mjs <ops.txt> <paths.txt>
//
// A case is a "case" line with its name and the generator method, an "options" line with maxRandomnessOffset,
// roughness, bowing, curveFitting, curveTightness, curveStepCount, seed, disableMultiStroke, preserveVertices, fill
// ("-" for none), fillStyle, stroke and simplification ("-" for none), an "args" line with the method's numbers and
// flags, and a "points" line per list of points. Then a "set" line with the type of each op set of the drawable, each
// followed by an "op" line per op with its kind and data, and a "seed" line with the seed the options' randomizer ends
// on. Each call gets its own options, which the generator merges over its defaults, and Math.random is mulberry32 from
// seed 1 again for each call, for the cases with seed 0. Numbers are written as JavaScript's String writes them.
//
// paths.txt holds the cases of the generator's path method. In place of the "args" and "points" lines, a "d" line
// holds the path's d as JSON, and a "flat" line per subpath holds the points points-on-path gives the generator with
// its tolerance and distance. A d roughjs refuses has an "error" line with the message in place of the rest.
import fs from 'node:fs'
import { createRequire } from 'node:module'
import path from 'node:path'
import { pointsOnPath } from 'points-on-path'
import rough from 'roughjs'

const [, , outFile, pathsFile] = process.argv
if (!outFile || !pathsFile) {
	console.error('usage: node rough-fixture.mjs <ops.txt> <paths.txt>')
	process.exit(2)
}

const require = createRequire(import.meta.url)
const version = require('roughjs/package.json').version
const header = kind => [`# roughjs ${version} ${kind}. Refresh with: mise run rough-fixture`, '# Math.random is mulberry32 from seed 1 for each call']

function mulberry32(seed) {
	let state = seed
	return () => {
		state = (state + 0x6d2b79f5) | 0
		let t = Math.imul(state ^ (state >>> 15), 1 | state)
		t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
		return ((t ^ (t >>> 14)) >>> 0) / 4294967296
	}
}

const jsRandom = Math.random
function withSeed(run) {
	Math.random = mulberry32(1)
	try {
		return run()
	} finally {
		Math.random = jsRandom
	}
}

const flag = b => (b ? 1 : 0)
const generator = rough.generator()

function optionsLine(o) {
	return (
		`options ${o.maxRandomnessOffset} ${o.roughness} ${o.bowing} ${o.curveFitting} ${o.curveTightness} ${o.curveStepCount} ${o.seed} ` +
		`${flag(o.disableMultiStroke)} ${flag(o.preserveVertices)} ${o.fill ?? '-'} ${o.fillStyle} ${o.stroke} ${o.simplification ?? '-'}`
	)
}

function writeDrawable(lines, drawable) {
	for (const set of drawable.sets) {
		lines.push(`set ${set.type}`)
		for (const op of set.ops) lines.push(`op ${op.op} ${op.data.join(' ')}`)
	}
	const o = drawable.options
	lines.push(`seed ${o.randomizer ? o.randomizer.seed : o.seed}`)
}

const lines = header('drawables')

function run(name, method, options, args, pointLists = []) {
	lines.push(`case ${name} ${method}`)
	const drawable = withSeed(() => {
		switch (method) {
			case 'linearPath':
			case 'polygon':
				return generator[method](pointLists[0], options)
			case 'curve':
				return generator.curve(pointLists[0] ?? [], options)
			case 'curves':
				return generator.curve(pointLists, options)
			default:
				return generator[method](...args, options)
		}
	})
	lines.push(optionsLine(drawable.options))
	lines.push(`args ${args.map(a => (typeof a === 'boolean' ? flag(a) : a)).join(' ')}`.trimEnd())
	for (const points of pointLists) lines.push(`points ${points.flat().join(' ')}`.trimEnd())
	writeDrawable(lines, drawable)
}

const solid = { fill: '#ECECFF', fillStyle: 'solid' }
const optionSets = {
	defaults: { seed: 1 },
	handDrawn: { seed: 42, roughness: 0.7 },
	unseeded: { seed: 0 },
	maxSeed: { seed: 2147483647 },
	negativeSeed: { seed: -5 },
	smooth: { seed: 7, roughness: 0 },
	single: { seed: 3, disableMultiStroke: true },
	vertices: { seed: 4, preserveVertices: true },
	straight: { seed: 5, bowing: 0 },
	wild: { seed: 6, bowing: 3, roughness: 2.5 },
	still: { seed: 8, maxRandomnessOffset: 0 },
	tight: { seed: 9, curveFitting: 0.5, curveTightness: 0.4, curveStepCount: 5 },
	// The classic look's call: roughness 0, a solid fill and mermaid's default handDrawnSeed.
	classic: { seed: 0, roughness: 0, ...solid },
	filled: { seed: 11, roughness: 0.7, ...solid },
	fillOnly: { seed: 12, stroke: 'none', ...solid },
	emptyFill: { seed: 13, fill: '', fillStyle: 'solid' },
}

const square = [[0, 0], [40, 0], [40, 40], [0, 40]]
const zigzag = [[0, 0], [30, 50], [60, 0], [90, 50], [120, 0], [150, 50]]
const inputs = [
	['line-short', 'line', [0, 0, 3, 4]],
	['line', 'line', [10, 20, 150, 90]],
	['line-long', 'line', [0, 0, 300, 200]],
	['line-very-long', 'line', [-50, 10, 600, -40]],
	['path-empty', 'linearPath', [], [[]]],
	['path-one', 'linearPath', [], [[[5, 5]]]],
	['path-two', 'linearPath', [], [[[5, 5], [80, 40]]]],
	['path', 'linearPath', [], [square]],
	['polygon-two', 'polygon', [], [[[5, 5], [80, 40]]]],
	['polygon', 'polygon', [], [[[0, 0], [100, 20], [60, 90]]]],
	['rectangle', 'rectangle', [10, 20, 120, 60]],
	['rectangle-flipped', 'rectangle', [100, 50, -80, -30]],
	['circle', 'circle', [0, 0, 14]],
	['ellipse', 'ellipse', [50, 40, 200, 80]],
	['ellipse-large', 'ellipse', [0, 0, 900, 500]],
	['ellipse-flat', 'ellipse', [10, 10, 0, 0]],
	['arc', 'arc', [0, 0, 100, 60, 0, Math.PI / 2, false]],
	['arc-closed', 'arc', [20, 30, 80, 80, -Math.PI / 4, Math.PI, true]],
	['arc-full', 'arc', [0, 0, 60, 40, 0, 7, false]],
	['arc-backwards', 'arc', [0, 0, 60, 40, 1, 0.5, true]],
	['curve-empty', 'curve', [], []],
	['curve-one', 'curve', [], [[[5, 5]]]],
	['curve-two', 'curve', [], [[[0, 0], [50, 30]]]],
	['curve-three', 'curve', [], [[[0, 0], [50, 30], [100, 0]]]],
	['curve', 'curve', [], [zigzag]],
	['curves', 'curves', [], [square, [[60, 60], [90, 80], [120, 60]], []]],
	['curves-empty-first', 'curves', [], [[], [[0, 0], [20, 10], [40, 0], [60, 10]]]],
]

for (const [optionName, options] of Object.entries(optionSets)) {
	for (const [inputName, method, args, pointLists] of inputs) run(`${inputName}/${optionName}`, method, options, args, pointLists)
}

// fills.txt, beside ops.txt, holds the fills RoughFillTests checks: each fill style on a rectangle, an ellipse, a
// polygon, a closed arc and a path, under option sets of the fill options. A case's "options" line adds hachureAngle,
// hachureGap, fillWeight, strokeWidth, dashOffset, dashGap, zigzagOffset, disableMultiStrokeFill, fillLineDash and
// strokeLineDash (comma-joined, "-" for none), fillLineDashOffset and strokeLineDashOffset. After the sets and the
// seed, an "svg" line per path RoughSVG.draw makes, each followed by an "attr" line per attribute in the order it sets
// them, with the attribute d only on rectangles, because it repeats the ops. A path case is the fill of generator.path alone: its "points" lines are the sets pointsOnPath gives, which the
// port does not compute, its "start" line the seed the outline leaves before the fill, and its one set the fill.
// generator.path fills a solid path of one set from svgPath's outline, so those cases are left out, and so are paths
// with seed 0, whose outline draws from Math.random.
const fillLines = [
	`# roughjs ${version} fills. Refresh with: mise run rough-fixture`,
	'# Math.random is mulberry32 from seed 1 for each call',
]

const list = values => (values ? values.join(',') : '-')
const svgDocument = {
	createElementNS: (namespace, name) => ({
		name,
		attributes: [],
		childNodes: [],
		setAttribute(key, value) {
			this.attributes.push([key, String(value)])
		},
		appendChild(child) {
			this.childNodes.push(child)
		},
	}),
}
const roughSvg = rough.svg({ ownerDocument: svgDocument })

function writeOptions(o) {
	fillLines.push(
		`options ${o.maxRandomnessOffset} ${o.roughness} ${o.bowing} ${o.curveFitting} ${o.curveTightness} ${o.curveStepCount} ${o.seed} ` +
			`${flag(o.disableMultiStroke)} ${flag(o.preserveVertices)} ${o.fill ?? '-'} ${o.fillStyle} ${o.stroke} ` +
			`${o.hachureAngle} ${o.hachureGap} ${o.fillWeight} ${o.strokeWidth} ${o.dashOffset} ${o.dashGap} ${o.zigzagOffset} ` +
			`${flag(o.disableMultiStrokeFill)} ${list(o.fillLineDash)} ${list(o.strokeLineDash)} ${o.fillLineDashOffset ?? 0} ${o.strokeLineDashOffset ?? 0}`,
	)
}

function writeSets(sets) {
	for (const set of sets) {
		fillLines.push(`set ${set.type}`)
		for (const op of set.ops) fillLines.push(`op ${op.op} ${op.data.join(' ')}`)
	}
}

function fillCase(name, method, options, args, pointLists = []) {
	fillLines.push(`case ${name} ${method}`)
	const drawable = withSeed(() =>
		method === 'polygon' ? generator.polygon(pointLists[0], options) : generator[method](...args, options),
	)
	writeOptions(drawable.options)
	fillLines.push(`args ${args.map(a => (typeof a === 'boolean' ? flag(a) : a)).join(' ')}`.trimEnd())
	for (const points of pointLists) fillLines.push(`points ${points.flat().join(' ')}`.trimEnd())
	writeSets(drawable.sets)
	const o = drawable.options
	fillLines.push(`seed ${o.randomizer ? o.randomizer.seed : o.seed}`)
	for (const element of roughSvg.draw(drawable).childNodes) writeSvg(element, method === 'rectangle')
}

function writeSvg(element, withPath) {
	fillLines.push('svg')
	for (const [key, value] of element.attributes) {
		if (key !== 'd' || withPath) fillLines.push(`attr ${key}${value === '' ? '' : ' ' + value}`)
	}
}

function pathFillCase(name, d, options) {
	const merged = { ...generator.defaultOptions, ...options }
	const sets = pointsOnPath(d, 1, (1 + merged.roughness) / 2)
	const outlineOnly = withSeed(() => generator.path(d, { ...options, fill: undefined }))
	const drawable = withSeed(() => generator.path(d, options))
	const outline = JSON.stringify(outlineOnly.sets.at(-1))
	if (merged.stroke !== 'none' && JSON.stringify(drawable.sets.at(-1)) !== outline) {
		throw new Error(`${name}: the outline of the filled path differs from the outline alone`)
	}

	fillLines.push(`case ${name} path`)
	writeOptions(drawable.options)
	fillLines.push(`d ${d}`)
	for (const points of sets) fillLines.push(`points ${points.flat().join(' ')}`)
	fillLines.push(`start ${outlineOnly.options.randomizer.seed}`)
	writeSets([drawable.sets[0]])
	fillLines.push(`seed ${drawable.options.randomizer.seed}`)
}

const fillStyles = ['hachure', 'solid', 'zigzag', 'cross-hatch', 'dots', 'dashed', 'zigzag-line']
const fillOptionSets = {
	defaults: { seed: 1, hachureGap: 6 },
	handDrawn: { seed: 42, roughness: 0.7, hachureGap: 6 },
	rough: { seed: 5, roughness: 1.5, hachureGap: 7, hachureAngle: 30 },
	smooth: { seed: 7, roughness: 0, hachureAngle: 0, hachureGap: 8 },
	unseeded: { seed: 0, hachureGap: 6 },
	weighted: {
		seed: 9,
		strokeWidth: 2,
		fillWeight: 3,
		fillLineDash: [4, 2],
		fillLineDashOffset: 1.5,
		strokeLineDash: [6, 1],
		strokeLineDashOffset: 2,
	},
	fine: { seed: 13, hachureGap: 0.3, dashOffset: 2, dashGap: 3, zigzagOffset: 3 },
	single: { seed: 3, disableMultiStrokeFill: true, hachureAngle: -90, hachureGap: 7 },
	dashes: { seed: 21, hachureGap: 6, hachureAngle: 90, dashOffset: 3, dashGap: 2, zigzagOffset: 3 },
	fillOnly: { seed: 23, stroke: 'none', hachureGap: 6 },
}
const fillInputs = [
	['rectangle', 'rectangle', [5, 10, 24, 18]],
	['rectangle-flipped', 'rectangle', [29, 28, -24, -18]],
	['ellipse', 'ellipse', [20, 20, 30, 18]],
	['polygon', 'polygon', [], [[[0, 0], [30, 0], [15, 12], [30, 27], [0, 27]]]],
	['polygon-two', 'polygon', [], [[[5, 5], [25, 18]]]],
	['arc', 'arc', [20, 20, 30, 24, -Math.PI / 4, Math.PI, true]],
]
const fillPaths = [
	['path', 'M6 6 L 30 6 C 39 15 39 24 30 33 L 6 33 Z'],
	['path-ring', 'M0 0 L24 0 L24 24 L0 24 Z M6 6 L18 6 L18 18 L6 18 Z'],
]

// Every input under the defaults, and the other option sets on the shapes whose fills they change most.
const otherInputs = new Set(['ellipse', 'polygon', 'path-ring'])
for (const [optionName, baseOptions] of Object.entries(fillOptionSets)) {
	const all = optionName === 'defaults'
	const styles = all ? [...fillStyles, 'sketchy'] : fillStyles
	for (const fillStyle of styles) {
		const options = { fill: '#f00', ...baseOptions, fillStyle }
		for (const [inputName, method, args, pointLists] of fillInputs) {
			if (all || otherInputs.has(inputName)) fillCase(`${inputName}/${optionName}/${fillStyle}`, method, options, args, pointLists)
		}

		for (const [pathName, d] of fillPaths) {
			const oneSet = pointsOnPath(d, 1, 1).length === 1
			if (!(all || otherInputs.has(pathName)) || baseOptions.seed === 0 || (fillStyle === 'solid' && oneSet)) continue
			pathFillCase(`${pathName}/${optionName}/${fillStyle}`, d, options)
		}
	}
}

// The d builders of mermaid 12.3.0's shapes, as its bundle writes them.
const pathFromPoints = points => [`M${points[0].x},${points[0].y}`, ...points.slice(1).map(p => `L${p.x},${p.y}`), 'Z'].join(' ')
const roundedRect = (x, y, w, h, r) =>
	['M', x + r, y, 'H', x + w - r, 'A', r, r, 0, 0, 1, x + w, y + r, 'V', y + h - r, 'A', r, r, 0, 0, 1, x + w - r, y + h,
		'H', x + r, 'A', r, r, 0, 0, 1, x, y + h - r, 'V', y + r, 'A', r, r, 0, 0, 1, x + r, y, 'Z'].join(' ')
const cylinder = (x, y, w, h, rx, ry) =>
	[`M${x},${y + ry}`, `a${rx},${ry} 0,0,0 ${w},0`, `a${rx},${ry} 0,0,0 ${-w},0`, `l0,${h}`, `a${rx},${ry} 0,0,0 ${w},0`, `l0,${-h}`].join(' ')
const outerCylinder = (x, y, w, h, rx, ry) =>
	[`M${x},${y + ry}`, `M${x + w},${y + ry}`, `a${rx},${ry} 0,0,0 ${-w},0`, `l0,${h}`, `a${rx},${ry} 0,0,0 ${w},0`, `l0,${-h}`].join(' ')
const innerCylinder = (x, y, w, h, rx, ry) => [`M${x - w / 2},${-h / 2}`, `a${rx},${ry} 0,0,0 ${w},0`].join(' ')
const tiltedCylinder = (x, y, w, h, rx, ry) => `M${x},${y}
    a${rx},${ry} 0,0,1 ${0},${-h}
    l${w},${0}
    a${rx},${ry} 0,0,1 ${0},${h}
    M${w},${-h}
    a${rx},${ry} 0,0,0 ${0},${h}
    l${-w},${0}`
const bucket = (w, totalHeight, rimRy) => {
	const topY = -totalHeight / 2 + rimRy
	const bottomY = totalHeight / 2
	const bottomW = w * 0.72
	return [`M${-w / 2},${topY}`, `L${-bottomW / 2},${bottomY}`, `A${bottomW / 2},${rimRy} 0 0 0 ${bottomW / 2},${bottomY}`,
		`L${w / 2},${topY}`, `A${w / 2},${rimRy} 0 0 0 ${-w / 2},${topY}`, 'Z'].join(' ')
}
const mindmapNode = (w, h, rd, neo) =>
	neo
		? `
    M${-w / 2} ${h / 2 - rd}
    v${-h + 2 * rd}
    q0,-${rd} ${rd},-${rd}
    h${w - 2 * rd}
    q${rd},0 ${rd},${rd}
    v${h - rd}
    H${-w / 2}
    Z
  `
		: `
    M${-w / 2} ${h / 2 - rd}
    v${-h + 2 * rd}
    q0,-${rd} ${rd},-${rd}
    h${w - 2 * rd}
    q${rd},0 ${rd},${rd}
    v${h - 2 * rd}
    q0,${rd} ${-rd},${rd}
    h${-(w - 2 * rd)}
    q${-rd},0 ${-rd},${-rd}
    Z
  `
const hexagon = [{ x: 10, y: 0 }, { x: 90.5, y: 0 }, { x: 100.5, y: -22.25 }, { x: 90.5, y: -44.5 }, { x: 10, y: -44.5 }, { x: 0, y: -22.25 }]
const brace = [{ x: 30, y: -40 }, { x: 25.2, y: -39.1 }, { x: 21.7, y: -36.6 }, { x: 20.4, y: -33 }, { x: 20, y: -5 }, { x: 10, y: 0 },
	{ x: 20, y: 5 }, { x: 20.4, y: 33 }, { x: 21.7, y: 36.6 }, { x: 25.2, y: 39.1 }, { x: 30, y: 40 }]

const pathInputs = [
	['rounded-rect', roundedRect(-60.5, -22.25, 121, 44.5, 5)],
	['rounded-rect-tiny-radius', roundedRect(-40, -20, 80, 40, 0.1)],
	['rounded-rect-square', roundedRect(-40, -20, 80, 40, 0)],
	['cylinder', cylinder(-45.3, -38.9, 90.6, 64.5, 45.3, 7.2)],
	['cylinder-outer', outerCylinder(-45.3, -38.9, 90.6, 64.5, 45.3, 7.2)],
	['cylinder-inner', innerCylinder(-45.3, -38.9, 90.6, 64.5, 45.3, 7.2)],
	['tilted-cylinder', tiltedCylinder(-50, 20, 100, 40, 6.6, 20)],
	['bucket', bucket(116, 66, 9.28)],
	['mindmap', mindmapNode(140, 44, 5, false)],
	['mindmap-neo', mindmapNode(140, 44, 5, true)],
	['points', pathFromPoints(hexagon)],
	['points-open', pathFromPoints(brace).replace('Z', '')],
	['cubic', 'M10 10 C 20 0, 40 0, 50 10 S 80 20, 90 10'],
	['cubic-relative', 'm10 10 c10 -10 30 -10 40 0 s30 10 40 0 z'],
	['cubic-wide', 'M 0 0 C 0 300, 300 300, 300 0'],
	['smooth-cubic-alone', 'M0 0 S 40 20 60 0'],
	['quadratic', 'M0 0 Q 20 40 40 0 T 80 0 T 120 0'],
	['quadratic-relative', 'M0 0 q20 40 40 0 t40 0 Z'],
	['smooth-quadratic-alone', 'M0 0 T 40 0'],
	['subpaths', 'M10 20 L 80 20 L 80 70 Z M 100 20 l 30 0 l 0 30 z'],
	['implicit-lines', 'M 0 0 10 10 20 0 30 10'],
	['implicit-relative-lines', 'm 5 5 10 0 0 10 -10 0'],
	['no-move', 'L 50 50 L 80 10'],
	['move-only', 'M0 0'],
	['blank', '   '],
	['empty', ''],
	['arc', 'M 10 50 A 40 30 0 0 1 90 50'],
	['arc-large', 'M 10 50 A 40 30 0 1 0 90 50'],
	['arc-rotated', 'M 10 50 A 40 20 30 0 1 90 80 L 10 50'],
	['arc-small-radius', 'M 0 0 A 5 5 0 0 1 100 0'],
	['arc-zero-radius', 'M 0 0 A 0 10 0 0 1 50 50'],
	['arc-same-ends', 'M 20 20 A 10 10 0 0 1 20 20 L 40 40'],
	['arc-circle', 'M 0 50 a 50 50 0 1 0 100 0 a 50 50 0 1 0 -100 0'],
	['arc-large-rotated', 'M 0 0 A 60 30 45 1 1 40 40'],
	['numbers', 'M-.5e1,+3E0L1.5.5 2e-1-3l+.25-0.75'],
	['minus-space', 'M 10 10 L - 20 30\nL -\n40 10'],
	// roughjs replaces the text '/(\s\s)/g', which JavaScript reads as /(ss)/g.
	['literal-replace', 'M 0 0/(ss)/gL 10 10'],
	['vertical-horizontal', 'M 0 0 H 50 V 30 h -20 v 10 H 0 Z'],
]
const pathErrors = [
	['ended-short', 'M 0 0 L 10'],
	['param-not-a-number', 'M 0 0 L 10 Z'],
	['number-first', '50 50 L 80 10'],
	['bad-character', 'M 0 0 # 5'],
	['minus-two-spaces', 'M 0 0 L -  5 5'],
]
const pathOptionSets = {
	defaults: { seed: 1 },
	unseeded: { seed: 0 },
	smooth: { seed: 7, roughness: 0 },
	single: { seed: 3, disableMultiStroke: true },
	still: { seed: 8, maxRandomnessOffset: 0 },
	classic: { seed: 0, roughness: 0, ...solid, stroke: '#9370DB' },
	handDrawn: { seed: 42, roughness: 0.7, fill: 'none', stroke: '#9370DB' },
	filled: { seed: 11, roughness: 0.7, ...solid },
	vertices: { seed: 4, preserveVertices: true, ...solid },
	fillOnly: { seed: 12, stroke: 'none', ...solid },
	transparent: { seed: 14, fill: 'transparent' },
	simplified: { seed: 15, simplification: 0.5 },
	simplifiedFilled: { seed: 16, simplification: 0.2, roughness: 2, ...solid },
	notSimplified: { seed: 17, simplification: 1 },
}

const pathLines = header('path drawables')

function runPath(name, d, options) {
	pathLines.push(`case ${name} path`)
	const o = Object.assign({}, generator.defaultOptions, options)
	pathLines.push(optionsLine(o))
	pathLines.push(`d ${JSON.stringify(d)}`)
	let drawable
	let sets = []
	try {
		drawable = withSeed(() => generator.path(d, options))
		if (d) {
			// The generator's own call of pointsOnPath, on the d it cleans.
			const cleaned = d.replace(/\n/g, ' ').replace(/(-\s)/g, '-').replace('/(ss)/g', ' ')
			const simplified = !!(o.simplification && o.simplification < 1)
			const distance = simplified ? 4 - 4 * (o.simplification || 1) : (1 + o.roughness) / 2
			sets = pointsOnPath(cleaned, 1, distance)
		}
	} catch (error) {
		pathLines.push(`error ${error.message}`)
		return
	}
	for (const set of sets) pathLines.push(`flat ${set.flat().join(' ')}`.trimEnd())
	writeDrawable(pathLines, drawable)
}

for (const [optionName, options] of Object.entries(pathOptionSets)) {
	for (const [inputName, d] of pathInputs) runPath(`${inputName}/${optionName}`, d, options)
}
for (const [inputName, d] of pathErrors) runPath(`${inputName}/defaults`, d, pathOptionSets.defaults)

for (const [file, content] of [
	[outFile, lines],
	[pathsFile, pathLines],
	[path.join(path.dirname(outFile), 'fills.txt'), fillLines],
]) {
	fs.mkdirSync(path.dirname(file), { recursive: true })
	fs.writeFileSync(file, content.join('\n') + '\n')
}
