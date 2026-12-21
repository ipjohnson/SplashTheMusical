// Writes the diagrams of the sample page: the first case of each folder of corpus, as tools/packages/cli-compare.sh
// picks them, the animated diagrams, the mockups and the diagrams with icons. cases.json holds each with its source for
// the page, and cases.txt holds .NET's renderer and the path of each for WebViewerSvgsTests, which writes .NET's SVGs.
//
//   node viewers/web/sample/cases.mjs <repo> <out>
import { readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [repo, out] = process.argv.slice(2);
if (!repo || !out) {
	console.error('usage: node cases.mjs <repo> <out>');
	process.exit(1);
}

// Each case has an id of its own, the group of the page it is shown in, the page's renderer, .NET's renderer of the
// same icons, and its source's path.
const cases = [];
const add = (group, path, renderer = 'default', dotnet = 'default', id = path) => cases.push({ id, group, renderer, dotnet, path });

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
writeFileSync(join(out, 'cases.txt'), [...new Set(cases.map((c) => `${c.dotnet}\t${c.path}\n`))].join(''));
console.log(`${cases.length} diagrams, ${cases.filter((c) => c.group === 'corpus').length} of them corpus cases`);
