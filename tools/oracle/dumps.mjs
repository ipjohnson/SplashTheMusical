// The dumps that do not belong to one case: the theme variables, the default config and the shape table, and the dagre
// recorder that runs per flowchart, state, class and ER case. tools/oracle/README.md describes the formats.
//
// readShapes, readThemeNames and hookDagre run in Node and read mermaid's dist. configDumps and dagreLayouts are handed
// to page.evaluate, so each must be self-contained: puppeteer sends the function's source to the page, not its module
// scope.
import fs from 'node:fs'
import path from 'node:path'

// The unminified chunk of mermaid's ESM build that holds a marker, and the marker's offset in it.
export function findInDist(mermaidDir, marker, what) {
	const chunks = path.join(mermaidDir, 'dist', 'chunks', 'mermaid.esm')
	for (const file of fs.readdirSync(chunks).filter(f => f.endsWith('.mjs')).sort()) {
		const code = fs.readFileSync(path.join(chunks, file), 'utf8')
		const start = code.indexOf(marker)
		if (start >= 0) return { code, start }
	}
	throw new Error(`${marker} not found in mermaid's dist; ${what} moved`)
}

// Whether mermaidDir holds mermaid 12, whose dist has the unminified chunks. mermaid 13 splits into @mermaid-js packages
// with unbundled ES modules, and its mermaid.min.js only loads mermaid.esm.min.mjs.
const isV12 = mermaidDir => fs.existsSync(path.join(mermaidDir, 'dist', 'chunks', 'mermaid.esm'))

// The text of a file of a mermaid 13 package, such as @mermaid-js/core, nested under mermaid or hoisted next to it.
export function readPackageFile(mermaidDir, name, file) {
	for (const dir of [path.join(mermaidDir, 'node_modules', name), path.join(mermaidDir, '..', name)]) {
		const full = path.join(dir, file)
		if (fs.existsSync(full)) return fs.readFileSync(full, 'utf8')
	}
	throw new Error(`${name}/${file} not found next to ${mermaidDir}`)
}

// The quoted strings of the source text from the marker to the first `end` after it.
function quotedAfter(code, marker, end, what) {
	const start = code.indexOf(marker)
	if (start < 0) throw new Error(`${marker} not found; ${what} moved`)
	return code.slice(start, code.indexOf(end, start))
}

// mermaid 12: shapesDefs, the documented shapes in table order, and undocumentedShapes, the shapes mermaid's diagrams
// use internally. Each handler is the drawing function's name in the unminified dist. `keys` is the lookup table
// mermaid builds from both, generateShapeMap: the undocumented shapes first, then each shape's short name, aliases and
// internal aliases, with a later entry replacing an earlier one.
//
// mermaid 13: SHAPE_GROUPS and UNDOCUMENTED of @mermaid-js/diagram-flowchart's parser/shapes.js. A group is a short
// name and its aliases, and the renderer draws the short name, so it is the handler. 13 has no shape names,
// descriptions or internal aliases.
export function readShapes(mermaidDir) {
	if (!isV12(mermaidDir)) {
		const code = readPackageFile(mermaidDir, '@mermaid-js/diagram-flowchart', 'dist/parser/shapes.js')
		const groups = quotedAfter(code, 'SHAPE_GROUPS = [', '\n];', 'the shape table').split('\n')
			.map(line => [...line.matchAll(/'([^']+)'/g)].map(m => m[1])).filter(g => g.length)
		const defs = groups.map(([shortName, ...aliases]) =>
			({ shortName, name: '', semanticName: '', description: '', aliases, internalAliases: [], handler: shortName }))
		const undocumented = [...quotedAfter(code, 'const UNDOCUMENTED = ', ';', 'the undocumented shapes').matchAll(/'([^']*)'/g)]
			.map(m => m[1]).join('').split(' ').filter(s => s).map(key => ({ key, handler: key }))
		const keys = new Map(undocumented.map(s => [s.key, s.handler]))
		for (const d of defs)
			for (const k of [d.shortName, ...d.aliases]) keys.set(k, d.handler)
		return { defs, undocumented, keys }
	}
	const { code, start } = findInDist(mermaidDir, 'shapesDefs = [', 'the shape table')
	const table = code.slice(start, code.indexOf('\n];', start))
	const defs = []
	for (const entry of table.split(/\n {2}\{/).slice(1)) {
		const field = name => {
			const m = new RegExp(`\\n\\s+${name}: "((?:[^"\\\\]|\\\\.)*)"`).exec(entry)
			return m ? JSON.parse(`"${m[1]}"`) : ''
		}
		const list = name => [...(new RegExp(`\\n\\s+${name}: \\[([^\\]]*)\\]`).exec(entry)?.[1] ?? '').matchAll(/"([^"]+)"/g)].map(m => m[1])
		const shortName = field('shortName')
		if (!shortName) continue
		defs.push({
			shortName, name: field('name'), semanticName: field('semanticName'), description: field('description'),
			aliases: list('aliases'), internalAliases: list('internalAliases'), handler: /\n\s+handler: ([\w$]+)/.exec(entry)?.[1] ?? '',
		})
	}
	const u = code.indexOf('const undocumentedShapes = {')
	if (u < 0) throw new Error('undocumentedShapes not found in mermaid\'s dist; the shape table moved')
	const undocumented = []
	for (const line of code.slice(u, code.indexOf('\n  };', u)).split('\n').slice(1)) {
		const m = /^\s*(?:"([^"]+)"|([\w$]+))(?::\s*([\w$]+))?,?$/.exec(line)
		if (m) undocumented.push({ key: m[1] ?? m[2], handler: m[3] ?? m[2] })
	}
	const keys = new Map(undocumented.map(s => [s.key, s.handler]))
	for (const d of defs)
		for (const k of [d.shortName, ...d.aliases, ...d.internalAliases]) keys.set(k, d.handler)
	return { defs, undocumented, keys }
}

// The names in mermaid's themes table, in source order: themes_default in 12, THEME_NAMES of @mermaid-js/core's
// theme/registry.js in 13.
export function readThemeNames(mermaidDir) {
	if (!isV12(mermaidDir)) {
		const code = readPackageFile(mermaidDir, '@mermaid-js/core', 'dist/theme/registry.js')
		return [...quotedAfter(code, 'THEME_NAMES = [', '];', 'the themes table').matchAll(/'([^']+)'/g)].map(m => m[1])
	}
	const { code, start } = findInDist(mermaidDir, 'var themes_default = {', 'the themes table')
	const block = code.slice(start, code.indexOf('\n};', start))
	return [...block.matchAll(/^ {2}"?([\w-]+)"?: \{/gm)].map(m => m[1])
}

// mermaid.min.js with a hook around dagre's layout(g, opts), the one function every dagre layout goes through. The hook
// calls globalThis.__oracleDagre.before(g) and .after(g) when a recorder is set. The function is found by its timing
// labels, which minification keeps; the run fails when it is not found exactly once.
export function hookDagre(code) {
	const re = /function ([\w$]+)\(([\w$]+),([\w$]+)\)\{var [\w$]+=\3&&\3\.debugTiming\?[\w$]+:[\w$]+;[\w$]+\("layout",\(\)=>\{var [\w$]+=[\w$]+\("  buildLayoutGraph"/g
	const found = [...code.matchAll(re)]
	if (found.length !== 1) throw new Error(`dagre's layout function found ${found.length} times in mermaid.min.js, expected once; the dagre hook in tools/oracle/dumps.mjs needs updating`)
	const [, fn, g, opts] = found[0]
	const head = `function ${fn}(${g},${opts}){`
	const hook = `function ${fn}(${g},${opts}){globalThis.__oracleDagre?.before(${g});__oracleDagreLayout(${g},${opts});globalThis.__oracleDagre?.after(${g})}function __oracleDagreLayout(${g},${opts}){`
	return code.slice(0, found[0].index) + hook + code.slice(found[0].index + head.length)
}

// mermaid.min.js with a hook around the one ELK call of mermaid's code, `graph = await elk.layout(elkGraph)` in
// runElkLayout of src/rendering-util/layout-algorithms/elk/render.ts. The hook calls globalThis.__oracleElk.before(graph)
// with the graph mermaid hands ELK and .after(result) with the graph ELK returns, when a recorder is set. It only wraps
// the call: elkjs is run as it is. The call is found by the "layoutCore" profiler label around it, which minification
// keeps; the run fails when it is not found exactly once.
export function hookElk(code) {
	const re = /\?\.begin\("layoutCore"\);let ([\w$]+);try\{\1=await ([\w$]+)\.layout\(([\w$]+)\)\}/g
	const found = [...code.matchAll(re)]
	if (found.length !== 1) throw new Error(`mermaid's elk.layout call found ${found.length} times in mermaid.min.js, expected once; the ELK hook in tools/oracle/dumps.mjs needs updating`)
	const [text, result, elk, graph] = found[0]
	const hook = `?.begin("layoutCore");let ${result};try{globalThis.__oracleElk?.before(${graph});${result}=await ${elk}.layout(${graph});globalThis.__oracleElk?.after(${result})}`
	return code.slice(0, found[0].index) + hook + code.slice(found[0].index + text.length)
}

// mermaid.min.js with hooks in runSwimlaneLayoutCore of src/rendering-util/layout-algorithms/swimlanes/layoutCore.ts and
// postProcessSwimlaneLayout of its postProcessing.ts. They call globalThis.__oracleSwimlane.before(layout) when the core
// starts, .placed(layout) after the LR, RL or BT transform and before the edge cleanup, .routed(layout) before the
// passes that move lane title bands off the routed edges, and .after(layout) when post-processing ends, when a recorder
// is set. The functions are found by the name labels minification keeps; the run
// fails when one is not found exactly once.
export function hookSwimlane(code) {
	const once = (re, what) => {
		const found = [...code.matchAll(re)]
		if (found.length !== 1) throw new Error(`${what} found ${found.length} times in mermaid.min.js, expected once; the swimlane hook in tools/oracle/dumps.mjs needs updating`)
		return found[0]
	}
	const core = once(/[\w$]+\(([\w$]+),"runSwimlaneLayoutCore"\)/g, 'runSwimlaneLayoutCore')[1]
	const post = once(/[\w$]+\(([\w$]+),"postProcessSwimlaneLayout"\)/g, 'postProcessSwimlaneLayout')[1]
	const coreStart = once(new RegExp(`function ${core.replace(/\$/g, '\\$')}\\(([\\w$]+)\\)\\{`, 'g'), 'runSwimlaneLayoutCore\'s body')
	const layout = coreStart[1]
	const coreEnd = once(new RegExp(`return ${post.replace(/\$/g, '\\$')}\\(${layout}(,[\\w$]+)\\),`, 'g'), 'runSwimlaneLayoutCore\'s call of postProcessSwimlaneLayout')
	const postStart = once(new RegExp(`function ${post.replace(/\$/g, '\\$')}\\(([\\w$]+),[\\w$]+\\)\\{[^]*?\\)return;for\\(`, 'g'), 'postProcessSwimlaneLayout\'s direction transform')
	const titles = once(/"finalizeRenderedEdges"\);([\w$]+)\(\),[\w$]+\([\w$]+,[\w$]+\),\1\(\),/g, 'postProcessSwimlaneLayout\'s title band passes')
	const edits = [
		[titles.index + titles[0].length, `globalThis.__oracleSwimlane?.routed(${postStart[1]}),`],
		[coreStart.index + coreStart[0].length, `globalThis.__oracleSwimlane?.before(${layout});`],
		[coreEnd.index + coreEnd[0].length, `globalThis.__oracleSwimlane?.after(${layout}),`],
		[postStart.index + postStart[0].length - 'for('.length, `globalThis.__oracleSwimlane?.placed(${postStart[1]});`],
	].sort((a, b) => b[0] - a[0])
	for (const [at, text] of edits) code = code.slice(0, at) + text + code.slice(at)
	return code
}

// mermaid.min.js with hooks in the cose-bilkent layout of src/rendering-util/layout-algorithms/cose-bilkent. They call
// globalThis.__oracleCose.before(cy) just before createCytoscapeInstance runs the layout, .after() just after it, and
// .result(nodes, edges) with what executeCoseBilkentLayout returns, when a recorder is set. The bundle holds two copies
// of layout-base, and each copy's RandomSeed is added to globalThis.__oracleRandomSeeds, so the recorder can read the
// seed a layout starts from. The places are found by the strings minification keeps; the run fails when the layout's are
// not found exactly once, or when no RandomSeed is found.
export function hookCose(code) {
	const once = (re, what) => {
		const found = [...code.matchAll(re)]
		if (found.length !== 1) throw new Error(`${what} found ${found.length} times in mermaid.min.js, expected once; the cose-bilkent hook in tools/oracle/dumps.mjs needs updating`)
		return found[0]
	}
	const run = once(/let ([\w$]+)=\{name:"cose-bilkent",quality:"proof",styleEnabled:!1,animate:!1\};([\w$]+)\.layout\(\1\)\.run\(\),/g, 'createCytoscapeInstance\'s layout call')
	const result = once(/`Layout completed: \$\{([\w$]+)\.length\} nodes, \$\{([\w$]+)\.length\} edges`\),/g, 'executeCoseBilkentLayout\'s result')
	const seeds = [...code.matchAll(/function ([\w$]+)\(\)\{\}[\w$]+\(\1,"RandomSeed"\),/g)]
	if (!seeds.length) throw new Error('layout-base\'s RandomSeed not found in mermaid.min.js; the cose-bilkent hook in tools/oracle/dumps.mjs needs updating')
	const [, options, cy] = run
	const edits = [
		[run.index, run[0], `let ${options}={name:"cose-bilkent",quality:"proof",styleEnabled:!1,animate:!1};globalThis.__oracleCose?.before(${cy}),${cy}.layout(${options}).run(),globalThis.__oracleCose?.after(),`],
		[result.index, result[0], `${result[0]}globalThis.__oracleCose?.result(${result[1]},${result[2]}),`],
		...seeds.map(m => [m.index, m[0], `${m[0]}(globalThis.__oracleRandomSeeds??=[]).push(${m[1]}),`]),
	].sort((a, b) => b[0] - a[0])
	for (const [at, text, replacement] of edits) code = code.slice(0, at) + replacement + code.slice(at + text.length)
	return code
}

// In the page: sets globalThis.__oracleCose to a recorder of every cose-bilkent layout, in call order, as the lines of a
// .cose.txt file. The input is the cytoscape graph mermaid builds: each node's id, layout width and height and start
// position, and each edge's id and ends, in cytoscape's order, with the RandomSeed.seed of each copy of layout-base.
// While the layout runs, Math.random is wrapped to record what it returns. The output is RandomSeed.seed of each copy,
// the numbers Math.random gave, and the nodes' positions and edges' start, middle and end points that
// executeCoseBilkentLayout returns. Numbers are written in full, as JavaScript's String writes them.
export function recordCoseLayouts() {
	const esc = v => v === undefined || v === null ? '' : String(v).replace(/\\/g, '\\\\').replace(/\t/g, '\\t').replace(/\n/g, '\\n').replace(/\r/g, '\\r')
	const line = (...fields) => fields.map(esc).join('\t')
	const seeds = () => (globalThis.__oracleRandomSeeds ?? []).map(s => s.seed).join(' ')
	const lines = []
	let calls = 0
	let draws
	let mathRandom
	globalThis.__oracleCose = {
		before(cy) {
			lines.push(line('layout', ++calls))
			lines.push(line('seed', seeds()))
			for (const n of cy.nodes()) {
				const d = n.layoutDimensions({})
				const p = n.position()
				lines.push(line('node', n.id(), d.w, d.h, p.x, p.y, n.isParent() ? 'parent' : ''))
			}
			for (const e of cy.edges()) lines.push(line('edge', e.id(), e.data('source'), e.data('target')))
			draws = []
			mathRandom ??= Math.random
			Math.random = () => {
				const x = mathRandom()
				draws.push(x)
				return x
			}
		},
		after() {
			Math.random = mathRandom
			mathRandom = undefined
			lines.push(line('result', seeds()))
			lines.push(line('random', draws.join(' ')))
		},
		result(nodes, edges) {
			for (const n of nodes) lines.push(line('place', n.id, n.x, n.y))
			for (const e of edges) lines.push(line('route', e.id, e.startX, e.startY, e.midX, e.midY, e.endX, e.endY))
		},
		take() {
			// A layout that throws never reaches after().
			if (mathRandom) Math.random = mathRandom
			globalThis.__oracleCose = undefined
			return lines
		},
	}
}

// In the page: sets globalThis.__oracleSwimlane to a recorder of every swimlane layout, in call order, as the lines of a
// .swimlane.txt file. The input is what runSwimlaneLayoutCore reads: the options, and the nodes and edges in the
// layout's order after mermaid has added the default lane and the edge label nodes and measured every node. The output
// is each node's box after the direction transform, each drawn edge's points before the title band passes, and each
// node's box when post-processing ends. Numbers are written in full, as
// JavaScript's String writes them.
export function recordSwimlaneLayouts() {
	const esc = v => v === undefined || v === null ? '' : String(v).replace(/\\/g, '\\\\').replace(/\t/g, '\\t').replace(/\n/g, '\\n').replace(/\r/g, '\\r')
	const line = (...fields) => fields.map(esc).join('\t').replace(/\t+$/, '')
	const flags = (...pairs) => pairs.filter(([on]) => on).map(([, name]) => name).join(',')
	const lines = []
	let calls = 0
	const boxes = (kind, layout) => {
		for (const n of layout.nodes ?? []) lines.push(line(kind, n.id, n.x, n.y, n.width, n.height))
	}
	globalThis.__oracleSwimlane = {
		before(layout) {
			lines.push(line('layout', ++calls))
			const config = layout.config ?? {}
			lines.push(line('option', 'direction', layout.direction ?? 'TB'))
			lines.push(line('option', 'nodeSpacing', config.flowchart?.nodeSpacing))
			lines.push(line('option', 'rankSpacing', config.flowchart?.rankSpacing))
			for (const key of ['ignoreCrossLaneEdges', 'optimizeRanksByCrossings', 'automaticLaneOrdering'])
				lines.push(line('option', key, config.swimlane?.[key]))
			for (const n of layout.nodes ?? []) {
				const metadata = n.metadata ?? {}
				const anchor = metadata.anchorTo === undefined ? undefined : JSON.stringify(metadata.anchorTo)
				lines.push(line('node', n.id, n.parentId, flags([n.isGroup, 'group'], [n.isEdgeLabel, 'edge-label'], [n.isDummy, 'dummy']),
					n.width, n.height, n.padding, n.x, n.y, metadata.laneRole, metadata.laneIndex, anchor))
			}
			for (const e of layout.edges ?? [])
				lines.push(line('edge', e.id, e.start, e.end, flags([e.isLayoutOnly, 'layout-only']), e.labelNodeId))
		},
		placed(layout) {
			boxes('placed', layout)
		},
		routed(layout) {
			for (const e of layout.edges ?? [])
				if (!e.isLayoutOnly) lines.push(line('route', e.id, (e.points ?? []).map(p => `${p.x},${p.y}`).join(' ')))
		},
		after(layout) {
			lines.push(line('result'))
			boxes('place', layout)
		},
		take() {
			globalThis.__oracleSwimlane = undefined
			return lines
		},
	}
}

// In the page: sets globalThis.__oracleElk to a recorder of every ELK layout, in call order, as the lines of an .elk.txt
// file. The input lines are written when ELK is called, before it runs, and the output lines when it returns. Each
// side holds the fields of ELK's JSON graph format: nodes with their ports, labels and children, edges, layout options
// and, on the output, positions, sections and bend points. Fields mermaid adds that ELK does not read are left out.
// Numbers are written in full, as JavaScript's String writes them.
export function recordElkLayouts() {
	const esc = v => v === undefined || v === null ? '' : String(v).replace(/\\/g, '\\\\').replace(/\t/g, '\\t').replace(/\n/g, '\\n').replace(/\r/g, '\\r')
	// A field written as it is, because it is escaped already.
	const escaped = text => ({ escaped: text })
	const line = (...fields) => fields.map(f => f?.escaped ?? esc(f)).join('\t').replace(/\t+$/, '')
	// A list of ids, separated by spaces; a space in an id is written \s.
	const ids = list => escaped((list ?? []).map(id => esc(id).replace(/ /g, '\\s')).join(' '))
	const point = p => p ? `${p.x},${p.y}` : ''
	const points = list => (list ?? []).map(point).join(' ')
	const lines = []
	let calls = 0
	// layoutOptions and properties, ELK's two names for an element's options, in key order. An option whose value is
	// undefined is one ELK never sees, so it is left out.
	const options = (lines, kind, owner, index, element) => {
		for (const field of ['layoutOptions', 'properties'])
			for (const [key, value] of Object.entries(element[field] ?? {}))
				if (value !== undefined) lines.push(line(field === 'layoutOptions' ? 'option' : 'property', kind, owner, index, key, value))
	}
	const inLabels = (kind, owner, labels) => (labels ?? []).forEach((l, i) => {
		lines.push(line('label', kind, owner, i, l.text, l.width, l.height, l.x, l.y))
		options(lines, kind + '-label', owner, i, l)
	})
	const input = (node, parent) => {
		lines.push(line('node', node.id, parent, node.width, node.height, node.x, node.y))
		options(lines, 'node', node.id, '', node)
		inLabels('node', node.id, node.labels)
		for (const port of node.ports ?? []) {
			lines.push(line('port', port.id, node.id, port.width, port.height, port.x, port.y))
			options(lines, 'port', port.id, '', port)
			inLabels('port', port.id, port.labels)
		}
		for (const child of node.children ?? []) input(child, node.id)
		for (const edge of node.edges ?? []) {
			lines.push(line('edge', edge.id, node.id, ids(edge.sources), ids(edge.targets)))
			options(lines, 'edge', edge.id, '', edge)
			inLabels('edge', edge.id, edge.labels)
		}
	}
	const outLabels = (kind, owner, labels) => (labels ?? []).forEach((l, i) =>
		lines.push(line('place-label', kind, owner, i, l.x, l.y, l.width, l.height)))
	const output = (node, parent) => {
		lines.push(line('place', node.id, parent, node.x, node.y, node.width, node.height))
		outLabels('node', node.id, node.labels)
		for (const port of node.ports ?? []) {
			lines.push(line('place-port', port.id, node.id, port.x, port.y, port.width, port.height))
			outLabels('port', port.id, port.labels)
		}
		for (const child of node.children ?? []) output(child, node.id)
		for (const edge of node.edges ?? []) {
			lines.push(line('route', edge.id, node.id, edge.container, points(edge.junctionPoints)))
			for (const s of edge.sections ?? [])
				lines.push(line('section', edge.id, s.id, point(s.startPoint), point(s.endPoint), points(s.bendPoints),
					ids(s.incomingShape === undefined ? [] : [s.incomingShape]), ids(s.outgoingShape === undefined ? [] : [s.outgoingShape]),
					ids(s.incomingSections), ids(s.outgoingSections)))
			outLabels('edge', edge.id, edge.labels)
		}
	}
	globalThis.__oracleElk = {
		before(graph) {
			lines.push(line('layout', ++calls))
			input(graph, undefined)
		},
		after(graph) {
			lines.push(line('result'))
			output(graph, undefined)
		},
		take() {
			globalThis.__oracleElk = undefined
			return lines
		},
	}
}

// mermaid.min.js with its preprocessDiagram set on globalThis.__oraclePreprocess. preprocessDiagram returns the front
// matter title and the config of the front matter and the directives, which no public function returns together. The
// function is found by the name label minification keeps; the run fails when it is not found exactly once.
export function hookPreprocess(code) {
	const found = [...code.matchAll(/[\w$]+\(([\w$]+),"preprocessDiagram"\);/g)]
	if (found.length !== 1) throw new Error(`preprocessDiagram found ${found.length} times in mermaid.min.js, expected once; the preprocess hook in tools/oracle/dumps.mjs needs updating`)
	const end = found[0].index + found[0][0].length
	return code.slice(0, end) + `globalThis.__oraclePreprocess=${found[0][1]};` + code.slice(end)
}

// mermaid.min.js with each copy of generateId's counter reset by the functions in globalThis.__oracleIdResets. generateId
// names an element id-<random>-<n>, with n a count that runs on across the page's renders, so without a reset a case's
// facts depend on the cases drawn before it in the page, as a state diagram's last concurrent region does. Each copy is
// found by its name label and its counter; the run fails when none is found.
export function hookGenerateId(code) {
	const found = [...code.matchAll(/\(\(\)=>\(([\w$]+)\+\+,"id-"\+Math\.random\(\)\.toString\(36\)\.substr\(2,12\)\+"-"\+\1\),"generateId"\)/g)]
	if (!found.length) throw new Error('generateId found 0 times in mermaid.min.js, expected at least once; the generateId hook in tools/oracle/dumps.mjs needs updating')
	let out = ''
	let at = 0
	for (const m of found) {
		const end = m.index + m[0].length
		out += code.slice(at, end) + `,(globalThis.__oracleIdResets??=[]).push(()=>{${m[1]}=0})`
		at = end
	}
	return out + code.slice(at)
}

// mermaid.min.js with a call to globalThis.__oracleAddDirective at the end of config.ts's addDirective. render() applies
// the preamble config there, with the diagram's config scope set, and clears the scope before it returns, so getConfig()
// gives the config a case is drawn with only inside this call. The function is found by its name label and the end of
// its block body; the run fails when that is not found exactly once.
export function hookAddDirective(code) {
	const found = [...code.matchAll(/\},"addDirective"\)/g)]
	if (found.length !== 1) throw new Error(`addDirective found ${found.length} times in mermaid.min.js, expected once; the addDirective hook in tools/oracle/dumps.mjs needs updating`)
	return code.slice(0, found[0].index) + ';globalThis.__oracleAddDirective?.()' + code.slice(found[0].index)
}

// The sources whose stylesheets styles.txt records, as [name, source]. A quadrant chart's own styles are empty, so its
// stylesheet is only the rules every diagram shares. The classdef cases add the rules classDef statements write, with
// HTML labels on and off. The flowchart-theme cases are a flowchart with a subgraph in each theme, and the
// flowchart-styled cases set style, classDef, class and linkStyle in the classic look and in the flowchart's default
// redux-color theme and neo look.
export function styleCases(themeNames) {
	const themed = themeNames.map(theme => [`theme-${theme}`, `---\nconfig:\n  theme: ${theme}\n---\nquadrantChart\n`])
	const flowcharts = themeNames.map(theme => [`flowchart-theme-${theme}`, `---\nconfig:\n  theme: ${theme}\n---\nflowchart LR\nsubgraph S\nA --> B\nend\nB --> C\n`])
	const styled = [
		'flowchart LR',
		'classDef default fill:#ffe,stroke:#963',
		'classDef hex fill:#f9f,stroke:#333,stroke-width:4px,color:#00f',
		'classDef warn stroke:#f00,stroke-dasharray:5 5',
		'classDef sg fill:#eef,color:#060',
		'subgraph S [Group]',
		'A:::hex --> B',
		'end',
		'subgraph T',
		'E[(Data)]',
		'end',
		'B --> C((Circle))',
		'C -.->|label| D{Rhombus}',
		'D e1@==> E',
		'E --o F',
		'style B fill:#0f0,color:red,font-size:20px',
		'style S fill:#eee,stroke:#f00',
		'class T sg',
		'class D hex',
		'class e1 warn',
		'linkStyle 0 stroke:#ff3,stroke-width:4px,color:red',
		'linkStyle default stroke:#0a0',
	].join('\n') + '\n'
	const classDefs = [
		'classDef hex fill:#f9f,stroke:#333,stroke-width:4px',
		'classDef named fill:red,color:white,font-weight:bold',
		'classDef alpha fill:#ff000080,stroke:#0f08,stroke-dasharray: 5 5',
		'classDef numbers opacity:50%,stroke-width:2.5px,fill-opacity:0.5',
		'classDef text color:#00f,font-size:12px,font-style:italic',
		'classDef unitless stroke-width:4,font-size:12,opacity:.5,stroke-dasharray:5',
		'classDef keywords fill:none,stroke:Red,stroke-linecap:round,font-weight:700,text-decoration:underline',
		'classDef numbers2 stroke-width:2.50px,font-size:1.5em,stroke-opacity:0.25,fill:#ABCDEF',
		'classDef families font-family:Times New Roman,color:currentColor,fill:transparent',
		'classDef invalid fill:#12345,stroke-width:-1px,radius:10,opacity:150%,stroke-dasharray:5 5 2',
		'classDef others display:none,visibility:hidden,font-weight:Bold,fill-opacity:30%,stroke-linejoin:bevel',
	].join('\n')
	return [
		...themed,
		['classdef-html', `flowchart LR\n${classDefs}\nA:::hex --> B:::named\n`],
		['classdef-svg', `---\nconfig:\n  htmlLabels: false\n---\nflowchart LR\n${classDefs}\nA:::hex --> B:::named\n`],
		...flowcharts,
		['flowchart-styled', `---\nconfig:\n  theme: default\n  look: classic\n---\n${styled}`],
		['flowchart-styled-neo', styled],
	]
}

// In the page: for each case, `source\t<name>\t<source as JSON>`, then `class\t<name>\t<index>\t<id>\t<styles as
// JSON>\t<textStyles as JSON>` for each class the diagram's getClasses returns, in its order, and `style\t<name>\t<the
// text of the style element>` from a render with the SVG id `styles`. A flowchart case also gets `element` lines with
// the style attributes the renderer wrote: `element\t<name>\tnode\t<id>\t<shape style>\t<label style>` with the style
// of the node's label-container element and of its label group, `element\t<name>\tcluster\t<id>\t<rect
// style>\t<data-color-id>`, and `element\t<name>\tedge\t<id>\t<path style>\t<marker-start>\t<marker-end>`.
export async function styleDumps(cases, init) {
	const lines = []
	try {
		mermaid.initialize(init)
		for (const [name, source] of cases) {
			lines.push(`source\t${name}\t${JSON.stringify(source)}`)
			const diagram = await mermaid.mermaidAPI.getDiagramFromText(source)
			let index = 0
			for (const c of diagram.db.getClasses?.()?.values() ?? [])
				lines.push(`class\t${name}\t${String(index++).padStart(2, '0')}\t${c.id}\t${JSON.stringify(c.styles)}\t${JSON.stringify(c.textStyles ?? [])}`)
			const { svg } = await mermaid.render('styles', source)
			const doc = new DOMParser().parseFromString(svg, 'image/svg+xml')
			lines.push(`style\t${name}\t${doc.querySelector('style').textContent}`)
			if (!name.startsWith('flowchart-')) continue
			const attr = (element, attribute) => element?.getAttribute(attribute) ?? ''
			const id = element => attr(element, 'id').replace(/^styles-/, '')
			for (const node of doc.querySelectorAll('g.node[id]'))
				lines.push(`element\t${name}\tnode\t${id(node)}\t${attr(node.querySelector('.label-container'), 'style')}\t${attr(node.querySelector(':scope > g.label'), 'style')}`)
			for (const cluster of doc.querySelectorAll('g.cluster[id]'))
				lines.push(`element\t${name}\tcluster\t${id(cluster)}\t${attr(cluster.querySelector(':scope > rect'), 'style')}\t${attr(cluster, 'data-color-id')}`)
			for (const edge of doc.querySelectorAll('path[data-edge][data-id]'))
				lines.push(`element\t${name}\tedge\t${attr(edge, 'data-id')}\t${attr(edge, 'style')}\t${attr(edge, 'marker-start')}\t${attr(edge, 'marker-end')}`)
		}
	} finally {
		mermaid.initialize(init)
	}
	return lines
}

// In the page: the computed variables of each theme and the default config, as lines of `<kind>\t<fields>`. A value is
// JSON, `undefined` for a key that is present without a value, or NaN or Infinity as JavaScript writes them. Nested
// objects and arrays are flattened into dotted paths; an empty one is written as {} or [].
export function configDumps(themeNames, init) {
	const value = v => v === undefined ? 'undefined' : typeof v === 'number' && !Number.isFinite(v) ? String(v) : JSON.stringify(v)
	const flatten = (prefix, v, out) => {
		if (typeof v === 'function') return
		if (v !== null && typeof v === 'object') {
			const keys = Object.keys(v)
			if (!keys.length) out.push([prefix, Array.isArray(v) ? '[]' : '{}'])
			for (const k of keys) flatten(prefix ? `${prefix}.${k}` : k, v[k], out)
		} else out.push([prefix, value(v)])
		return out
	}
	const themes = []
	try {
		for (const theme of themeNames) {
			mermaid.initialize({ ...init, theme })
			const site = mermaid.mermaidAPI.getSiteConfig()
			if (site.theme !== theme) throw new Error(`mermaid did not accept the theme '${theme}'`)
			for (const [k, v] of flatten('', site.themeVariables, [])) themes.push(`theme\t${theme}\t${k}\t${v}`)
		}
	} finally {
		mermaid.initialize(init)
	}
	const config = flatten('', mermaid.mermaidAPI.defaultConfig, []).map(([k, v]) => `key\t${k}\t${v}`)
	// The key names sanitizeDirective keeps: defaultConfig.ts's configKeys, built by keyify, which takes every key name
	// at any depth, leaves out array keys and does not look inside arrays.
	const names = new Set()
	const keyify = v => {
		for (const k of Object.keys(v)) {
			if (Array.isArray(v[k])) continue
			names.add(k)
			if (typeof v[k] === 'object' && v[k] !== null) keyify(v[k])
		}
	}
	keyify(mermaid.mermaidAPI.defaultConfig)
	for (const n of names) config.push(`name\t${n}`)
	return { themes, config }
}

// In the page: renders the source with `layout: dagre` and returns each dagre layout as lines, in call order. The input
// is what dagre's buildLayoutGraph reads, with its defaults applied. The output is what dagre writes back to the graph.
// Numbers are written in full, as JavaScript's String writes them.
export async function dagreLayouts(source, name, init) {
	const esc = v => v === undefined || v === null ? '' : String(v).replace(/\\/g, '\\\\').replace(/\t/g, '\\t').replace(/\n/g, '\\n').replace(/\r/g, '\\r')
	const line = (...fields) => fields.map(esc).join('\t').replace(/\t+$/, '')
	// dagre's canonicalize: keys lower-cased, a later key replacing an earlier one.
	const canonical = label => {
		const out = {}
		for (const [k, v] of Object.entries(label ?? {})) out[k.toLowerCase()] = v
		return out
	}
	// dagre's selectNumberAttrs and merge with defaults: a present key is passed through Number, and a missing one keeps
	// the default. pick sees inherited keys too, hence `in`.
	const number = (label, key, fallback) => key in label ? Number(label[key]) : fallback
	const text = (label, key, fallback) => key in label && label[key] !== undefined ? label[key] : fallback
	const lines = []
	let calls = 0
	globalThis.__oracleDagre = {
		before(g) {
			const gl = canonical(g.graph())
			lines.push(line('layout', ++calls))
			lines.push(line('graph', text(gl, 'rankdir', 'tb'), number(gl, 'nodesep', 50), number(gl, 'edgesep', 20), number(gl, 'ranksep', 50),
				number(gl, 'marginx'), number(gl, 'marginy'), text(gl, 'align'), text(gl, 'acyclicer'), text(gl, 'ranker')))
			for (const v of g.nodes()) {
				const n = canonical(g.node(v))
				lines.push(line('node', v, g.parent(v), number(n, 'width', 0), number(n, 'height', 0)))
			}
			for (const e of g.edges()) {
				const l = canonical(g.edge(e))
				lines.push(line('edge', e.v, e.w, e.name, number(l, 'minlen', 1), number(l, 'weight', 1), number(l, 'width', 0), number(l, 'height', 0),
					number(l, 'labeloffset', 10), text(l, 'labelpos', 'r')))
			}
		},
		after(g) {
			lines.push(line('size', g.graph().width, g.graph().height))
			for (const v of g.nodes()) {
				const n = g.node(v)
				lines.push(line('place', v, n.x, n.y, n.width, n.height))
			}
			for (const e of g.edges()) {
				const l = g.edge(e)
				lines.push(line('route', e.v, e.w, e.name, l.x, l.y, (l.points ?? []).map(p => `${p.x},${p.y}`).join(' ')))
			}
		},
	}
	try {
		mermaid.initialize({ ...init, layout: 'dagre' })
		await mermaid.render('dagre' + name.replace(/[^A-Za-z0-9]/g, ''), source)
	} finally {
		globalThis.__oracleDagre = undefined
		mermaid.initialize(init)
	}
	return lines
}
