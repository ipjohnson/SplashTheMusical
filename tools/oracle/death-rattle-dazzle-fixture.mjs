// Writes what the pinned @mermaid-js/core draws with its `layered` engine, the reference for the stages
// that src/SplashTheMusical.Layout/DeathRattleDazzle keeps from it:
//
//   node death-rattle-dazzle-fixture.mjs <graphs.txt> <out dir>
//
// <graphs.txt> is tests/SplashTheMusical.Tests/Fixtures/DeathRattleDazzle/graphs.txt, the corpus's
// flowcharts with STM's measured sizes. Each graph is laid out twice, with right-angle routes
// (`stepped`) and with curves (`curved`).
//
//   engine.txt  the LayoutModel of each layout: sizes, node and group boxes, routes and labels
//   flat.txt    every call the engine made to the flat `layered` of layered/layered.js, with the
//               inputs it read and what it wrote back. A call of a `stepped` layout also has the
//               order of its ranks after crossing reduction (`o`) and the place of every item
//               across the flow after `position` (`x`) and after the ends have settled (`p`), with
//               the offset of each segment's upper (`f`) and lower end (`t`) then. None of these
//               depends on the route style.
//
// The flat calls are recorded from a copy of the package's dist/layout whose layered.js has its
// export wrapped and three lines added that hand the order, the places and the offsets to the recorder. Nothing
// else of the copy differs from the package.
import { cpSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const [graphsPath, outDir] = process.argv.slice(2);
if (!graphsPath || !outDir) {
	console.error('usage: node death-rattle-dazzle-fixture.mjs <graphs.txt> <out dir>');
	process.exit(2);
}

const layoutDir = dirname(fileURLToPath(import.meta.resolve('@mermaid-js/core/layout')));
const copy = mkdtempSync(join(tmpdir(), 'stm-death-rattle-dazzle-'));
let engineText;
let flatText;
try {
	cpSync(layoutDir, join(copy, 'layout'), { recursive: true });
	wrapLayered(join(copy, 'layout', 'layered', 'layered.js'));
	const { layered } = await import(pathToFileURL(join(copy, 'layout', 'index.js')).href);
	[engineText, flatText] = run(layered, parse(readFileSync(graphsPath, 'utf8')));
} finally {
	rmSync(copy, { recursive: true, force: true });
}

mkdirSync(outDir, { recursive: true });
writeFileSync(join(outDir, 'engine.txt'), engineText);
writeFileSync(join(outDir, 'flat.txt'), flatText);

// Renames the flat `layered` and exports a wrapper that hands each call to `globalThis.__dreadCall`.
function wrapLayered(path) {
	const source = readFileSync(path, 'utf8');
	const head = 'export function layered(nodes, edges, opt) {';
	if (source.split(head).length !== 2) {
		throw new Error(`${path} does not have one "${head}"`);
	}

	const stages = [
		['sortNeighbours(g);', "globalThis.__dreadCall?.stage('o', g.order, g.n);"],
		['const xs = position(g, opt);', "globalThis.__dreadCall?.stage('x', xs, g.n);"],
		[
			'alignPorts(g, xs, empty);',
			"globalThis.__dreadCall?.stage('p', xs, g.n); globalThis.__dreadCall?.stage('f', g.EFD, g.EF.length); globalThis.__dreadCall?.stage('t', g.ETD, g.EF.length);",
		],
	];
	let patched = source.replace(head, 'function layeredInner(nodes, edges, opt) {');
	for (const [line, added] of stages) {
		if (patched.split(line).length !== 2) {
			throw new Error(`${path} does not have one "${line}"`);
		}

		patched = patched.replace(line, `${line}\n${added}`);
	}

	writeFileSync(
		path,
		patched +
			`
export function layered(nodes, edges, opt) {
	const record = globalThis.__dreadCall;
	if (!record) return layeredInner(nodes, edges, opt);
	const given = record.before(nodes, edges, opt);
	const result = layeredInner(nodes, edges, opt);
	record.after(given, nodes, edges, result);
	return result;
}
`,
	);
}

// The graphs of graphs.txt: `graph <name> | <direction> ...`, then `g <parent> [title chars]`,
// `n <width> <height> <declared> <group>` and `e <source> <target> <line> <label width> <label height>`.
function parse(text) {
	const graphs = [];
	let graph;
	for (const line of text.split('\n')) {
		const f = line.trim().split(' ');
		if (f[0] === 'graph') {
			graph = { name: f[1], direction: f[f.indexOf('|') + 1], groups: [], nodes: [], edges: [] };
			graphs.push(graph);
		} else if (f[0] === 'g') {
			graph.groups.push({ parent: Number(f[1]), chars: f.length > 2 ? Number(f[2]) : 0 });
		} else if (f[0] === 'n') {
			graph.nodes.push({ width: Number(f[1]), height: Number(f[2]), group: Number(f[4]) });
		} else if (f[0] === 'e') {
			graph.edges.push({ source: Number(f[1]), target: Number(f[2]), labelWidth: Number(f[4]), labelHeight: Number(f[5]) });
		}
	}

	return graphs;
}

// The LayoutGraph of a graph. The title's size is the one DreadOrderTests.Parse gives it, and the
// spacing, padding and head room are the px profile's.
function layoutGraph(graph, routing) {
	return {
		direction: graph.direction,
		nodes: graph.nodes.map((n, i) => ({
			id: `n${i}`,
			width: n.width,
			height: n.height,
			...(n.group >= 0 ? { parent: `g${n.group}` } : {}),
		})),
		edges: graph.edges.map((e, i) => ({
			id: `e${i}`,
			source: `n${e.source}`,
			target: `n${e.target}`,
			minLen: 1,
			...(e.labelWidth > 0 ? { label: { width: e.labelWidth, height: e.labelHeight } } : {}),
		})),
		groups: graph.groups.map((g, i) => {
			const title = g.chars > 0 ? { width: g.chars * 13 * 0.56, height: 24 } : undefined;
			return {
				id: `g${i}`,
				...(g.parent >= 0 ? { parent: `g${g.parent}` } : {}),
				padding: { top: 20 + (title ? title.height : 0), right: 20, bottom: 20, left: 20 },
				...(title ? { title } : {}),
			};
		}),
		spacing: { node: 50, rank: 50, edge: 20 },
		diagramPadding: 8,
		routing,
		headRoom: 7,
	};
}

// A number as JavaScript prints it, with the sign of a negative zero kept.
function num(value) {
	return Object.is(value, -0) ? '-0' : String(value);
}

function flag(value) {
	return value ? '1' : '0';
}

function run(layered, graphs) {
	const engine = [];
	const flat = [];
	let calls = 0;
	let label = '';
	let stepped = false;
	let metrics = '';
	let pending = [];
	const optionKeys = new Set(['nodeSep', 'edgeSep', 'rankSep', 'portSep', 'tracks', 'straight', 'apart', 'headRoom', 'groups', 'orderOnly', 'metrics', 'grid']);
	globalThis.__dreadCall = {
		before(nodes, edges, opt) {
			for (const key of Object.keys(opt)) {
				if (!optionKeys.has(key)) throw new Error(`layered was given the option ${key}, which the fixture does not record`);
			}

			if (opt.grid) throw new Error('layered was given grid hooks, which the fixture does not record');
			const lines = [`call ${label} ${calls++}`];
			lines.push(
				`opt ${num(opt.nodeSep)} ${num(opt.edgeSep)} ${num(opt.rankSep)} ${num(opt.portSep)} ${flag(opt.tracks)} ${flag(opt.straight)} ${flag(opt.apart)} ${opt.headRoom === undefined ? '-' : num(opt.headRoom)} ${flag(opt.orderOnly)}`,
			);
			const given = opt.metrics ? `metrics ${Object.entries(opt.metrics).map(([k, v]) => `${k}=${num(v)}`).join(' ')}` : 'metrics -';
			if (given !== metrics) {
				metrics = given;
				lines.push(given);
			}

			pending = [];
			if (opt.groups) {
				lines.push(`groups ${Array.from(opt.groups.of).join(',')} | ${Array.from(opt.groups.parent).join(',')}`);
			}

			return {
				lines,
				nodes: nodes.map((n) => `n ${num(n.w)} ${num(n.h)} ${n.kind} ${num(n.pin)} ${num(n.hint)} ${num(n.key)} ${num(n.span)} ${num(n.bias)}`),
				edges: edges.map(
					(e) =>
						`e ${e.tail} ${e.head} ${num(e.minlen)} ${num(e.labelW)} ${num(e.labelH)} ${num(e.tailDx)} ${num(e.headDx)} ${flag(e.tailFixed)} ${flag(e.headFixed)} ${num(e.tailEnd)} ${num(e.headEnd)} ${num(e.heads)} ${flag(e.port)}`,
				),
			};
		},
		stage(name, values, count) {
			if (stepped) pending.push(`${name} ${Array.from(values.subarray(0, count), num).join(' ')}`);
		},
		after(given, nodes, edges, result) {
			flat.push(...given.lines);
			flat.push(...pending);
			pending = [];
			nodes.forEach((n, i) => flat.push(`${given.nodes[i]} | ${num(n.x)} ${num(n.y)} ${n.rank}`));
			edges.forEach((e, i) => flat.push(`${given.edges[i]} | ${flag(e.reversed)} ${num(e.labelX)} ${num(e.labelY)} | ${e.points.map(num).join(' ')}`));
			flat.push(`r ${num(result.width)} ${num(result.height)} ${result.crossings === undefined ? '-' : num(result.crossings)} ${result.declared === undefined ? '-' : num(result.declared)}`);
		},
	};

	for (const graph of graphs) {
		for (const routing of ['stepped', 'curved']) {
			label = `${graph.name} ${routing}`;
			stepped = routing === 'stepped';
			calls = 0;
			const input = layoutGraph(graph, routing);
			const model = layered(input);
			engine.push(`graph ${label}`);
			engine.push(`size ${num(model.width)} ${num(model.height)} ${model.direction}`);
			for (const node of input.nodes) {
				const box = model.nodes.get(node.id);
				engine.push(`n ${num(box.x)} ${num(box.y)} ${num(box.width)} ${num(box.height)}`);
			}

			for (const group of input.groups) {
				const box = model.groups.get(group.id);
				engine.push(`g ${num(box.x)} ${num(box.y)} ${num(box.width)} ${num(box.height)} ${num(box.title.x)} ${num(box.title.y)}`);
			}

			for (const edge of input.edges) {
				const route = model.edges.get(edge.id);
				const at = route.label ? `${num(route.label.x)} ${num(route.label.y)}` : '-';
				engine.push(`e ${route.ports.source} ${route.ports.target} | ${at} | ${route.points.map((p) => `${num(p.x)} ${num(p.y)} ${p.axis}`).join(' ')}`);
			}
		}
	}

	delete globalThis.__dreadCall;
	return [engine.join('\n') + '\n', flat.join('\n') + '\n'];
}
