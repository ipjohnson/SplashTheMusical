// Writes the diagrams of the sample page: the first case of each folder of corpus, as tools/packages/cli-compare.sh
// picks them, the diagram with the host's icons and an animated diagram. cases.json holds each with its source for the
// page, and cases.txt holds the renderer and the path of each for WebViewerSvgsTests, which writes .NET's SVGs.
//
//   node viewers/web/sample/cases.mjs <repo> <out>
import { readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [repo, out] = process.argv.slice(2);
if (!repo || !out) {
	console.error('usage: node cases.mjs <repo> <out>');
	process.exit(1);
}

const cases = [];
const corpus = join(repo, 'corpus');
for (const folder of readdirSync(corpus).sort()) {
	if (!statSync(join(corpus, folder)).isDirectory()) continue;
	const first = readdirSync(join(corpus, folder))
		.filter((name) => name.endsWith('.mmd') || name.endsWith('.mockup'))
		.sort()[0];
	if (first) cases.push({ group: 'corpus', renderer: 'default', path: `corpus/${folder}/${first}` });
}
cases.push({ group: 'icons', renderer: 'icons', path: 'viewers/web/sample/icons.mmd' });
cases.push({ group: 'animation', renderer: 'default', path: 'site/public/animation/flow.mmd' });

for (const c of cases) {
	c.source = readFileSync(join(repo, c.path), 'utf8');
}
writeFileSync(join(out, 'cases.json'), JSON.stringify(cases, null, '\t') + '\n');
writeFileSync(join(out, 'cases.txt'), cases.map((c) => `${c.renderer}\t${c.path}\n`).join(''));
console.log(`${cases.length} diagrams, ${cases.filter((c) => c.group === 'corpus').length} of them corpus cases`);
