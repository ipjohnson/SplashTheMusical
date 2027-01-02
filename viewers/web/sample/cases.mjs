// Writes the diagrams of the sample page: the first case of each folder of corpus, as tools/packages/cli-compare.sh
// picks them, the editor's first source, the animated diagrams, the mockups, the diagrams with icons, the collapsible
// flowcharts, the OpenAPI specs and the Avro schema drawn one level at a time, and the data documents whose rows open in
// place. cases.json holds each with its source for the page, and cases.txt holds .NET's renderer and the path of each for
// WebViewerSvgsTests, which writes .NET's SVGs. A level a case drills to has a line of its own with its trail and the name
// of its SVG, and then its list of open rows as JSON when it has one.
//
//   node viewers/web/sample/cases.mjs <repo> <out>
import { mkdirSync, readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { join, relative } from 'node:path';

const [repo, out] = process.argv.slice(2);
if (!repo || !out) {
	console.error('usage: node cases.mjs <repo> <out>');
	process.exit(1);
}

// Each case has an id of its own, the group of the page it is shown in, the page's renderer, .NET's renderer of the
// same icons, and its source's path.
const cases = [];
const add = (group, path, renderer = 'default', dotnet = 'default', id = path) => {
	const c = { id, group, renderer, dotnet, path };
	cases.push(c);
	return c;
};

add('editor', 'viewers/web/sample/editor.mmd');
add('animation', 'site/public/animation/flow.mmd');
add('animation', 'tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd');
add('animation', 'site/public/animation/flowchart-endings.mmd');
add('mockup', 'corpus/mockup/states.mockup');
add('mockup', 'tests/SplashTheMusical.Tests/Fixtures/Animation/settings-walk.mockup');
const icons = 'viewers/web/sample/icons.mmd';
add('icons', icons, 'added', 'icons', 'icons: a set the page adds');
add('icons', icons, 'loaded', 'icons', 'icons: a loader the page gives');
add('icons', icons, 'url', 'icons', 'icons: the icons attribute');
add('icons', icons, 'worker', 'icons', "icons: the page's own worker");
add('icons', 'viewers/web/sample/bundled-icons.mmd', 'bundled', 'bundled', 'icons: the bundled packs');

add('collapse', 'viewers/web/sample/shop.mmd', 'default', 'collapsible');
add('collapse', 'viewers/web/sample/garden.mmd', 'default', 'collapsible');
// A flowchart of 8 groups and 104 nodes, which the Chromium test times a click on.
const large = ['flowchart LR'];
for (let g = 0; g < 8; g++) {
	large.push(`  subgraph g${g} [Group ${g + 1}]`);
	for (let n = 0; n < 13; n++) {
		large.push(n === 0 ? `    n${g}_0[Node ${g + 1}.1]` : `    n${g}_${Math.floor((n - 1) / 3)} --> n${g}_${n}[Node ${g + 1}.${n + 1}]`);
	}
	large.push('  end');
	if (g > 0) large.push(`  n${g - 1}_12 --> n${g}_0`, `  n${g - 1}_5 --> n${g}_3`);
}
for (let g = 1; g < 8; g++) large.push(`  g${g}@{ view: collapsed }`);
mkdirSync(join(out, 'generated'), { recursive: true });
writeFileSync(join(out, 'generated', 'large.mmd'), large.join('\n') + '\n');
add('collapse', relative(repo, join(out, 'generated', 'large.mmd')), 'default', 'collapsible', 'collapse: 104 nodes in 8 groups');

// The specs a reader drills through: paths and operations, a Paths level of three pages, and schemas whose levels have
// a switch. The Chromium test drills plans.yaml down to each of its levels and holds the drawing to .NET's of the same
// trail.
add('level', 'corpus/openapi/plans.yaml').levels = ['/plans', '/plans/{id}'].map((focus, i) => ({ focus, file: `corpus/openapi/plans.yaml.level-${i + 1}` }));
add('level', 'corpus/openapi/long-lists.yaml');
add('level', 'corpus/openapi/cells.yaml');
add('level', 'corpus/openapi/plans.json');
// An Avro schema after its keyword line, drawn by the worker that has its module and refused by the one that does not.
writeFileSync(join(out, 'generated', 'order.mmd'), 'avro\n' + readFileSync(join(repo, 'corpus', 'avro', 'order.avsc'), 'utf8'));
const order = relative(repo, join(out, 'generated', 'order.mmd'));
add('level', order, 'schemas', 'schemas', 'level: an Avro schema').levels = ['customer', 'payment', 'payment > Card'].map((focus, i) => ({ focus, file: `corpus/avro/order.avsc.level-${i + 1}` }));
writeFileSync(join(out, 'generated', 'order-without-module.mmd'), 'avro\n"string"\n');
add('level', relative(repo, join(out, 'generated', 'order-without-module.mmd')), 'default', 'default', 'level: an Avro schema without its module');

// The data documents whose rows a reader opens in place: one that draws whole, and one whose 24 orders are cut with …. The
// Chromium test moves through these lists of open rows and holds each drawing to .NET's of the same list.
const outlined = (path, drawings) => {
	add('outline', path).levels = drawings.map(([focus, openRows], i) => ({ focus, openRows, file: `${path}.level-${i + 1}` }));
};
outlined('corpus/data/json-shop.data', [
	['', []],
	['', ['address']],
	['', ['till']],
	['', ['address', 'till']],
]);
outlined('corpus/data/json-orders.data', [
	['', []],
	['', ['orders']],
	['', ['staff']],
	['', ['staff', 'orders']],
	['orders', ['staff', 'orders']],
]);

const corpus = join(repo, 'corpus');
for (const folder of readdirSync(corpus).sort()) {
	if (!statSync(join(corpus, folder)).isDirectory()) continue;
	const first = readdirSync(join(corpus, folder))
		.filter((name) => name.endsWith('.mmd') || name.endsWith('.mockup'))
		.sort()[0];
	if (first) add('corpus', `corpus/${folder}/${first}`);
}

for (const c of cases) {
	c.source = readFileSync(join(repo, c.path), 'utf8');
}
writeFileSync(join(out, 'cases.json'), JSON.stringify(cases, null, '\t') + '\n');
const lines = cases.flatMap((c) => [`${c.dotnet}\t${c.path}\n`, ...(c.levels ?? []).map((l) => `${c.dotnet}\t${c.path}\t${l.focus}\t${l.file}${l.openRows ? `\t${JSON.stringify(l.openRows)}` : ''}\n`)]);
writeFileSync(join(out, 'cases.txt'), [...new Set(lines)].join(''));
console.log(`${cases.length} diagrams, ${cases.filter((c) => c.group === 'corpus').length} of them corpus cases`);
