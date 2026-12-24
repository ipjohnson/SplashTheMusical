// Writes cases.json, the cases the Chromium test draws in mermaid.js and MermaidMockupSvgsTests draws in .NET: every
// case of corpus/mockup, the cases of tools/mermaid-mockup/test/cases, and corpus cases again under other site configs
// and through mermaid.js's other entry points.
//
// A case has a name, the path of its source in the repository, the site config mermaid.initialize and .NET's
// RenderOptions.SiteConfig take, the id of its svg element, and how the page draws it:
//
// - fence: a <pre class="mermaid"> of its own, which mermaid.run draws. Its id is mermaid-0, the first of
//   deterministicIds.
// - batch: one of the fences of the batch, which one mermaid.run draws, with the ids in their order.
// - render: mermaid.render with the case's id.
// - parse: mermaid.parse, then mermaid.run, for a source .NET refuses, a file of cases whose name starts with broken.
// - none: not drawn by the page, only by .NET.
//
// dotnet names the case whose .NET SVG the page's must be, when it is not the case's own: a .NET case whose source
// mermaid.js cannot hand on, such as the source without its animation block. A case of differs, a file of cases whose
// name starts with differs, is one .NET draws and mermaid.js refuses, as docs/mockup.md lists them.
//
//   node cases.mjs <repo> <out>
import { mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { join, relative } from 'node:path';

const [repo, out] = process.argv.slice(2);
if (!repo || !out) {
	console.error('usage: node cases.mjs <repo> <out>');
	process.exit(1);
}

const cases = [];
const add = (name, path, { siteConfig = null, svgId = 'mermaid-0', way = 'fence', dotnet = null, differs = false } = {}) =>
	cases.push({ name, path, siteConfig, svgId, way, dotnet, differs });

const corpus = 'corpus/mockup';
for (const file of readdirSync(join(repo, corpus)).filter((name) => name.endsWith('.mockup')).sort()) {
	add(`corpus/${file.slice(0, -'.mockup'.length)}`, `${corpus}/${file}`);
}

const own = 'tools/mermaid-mockup/test/cases';
for (const file of readdirSync(join(repo, own)).filter((name) => name.endsWith('.mockup')).sort()) {
	const name = file.slice(0, -'.mockup'.length);
	add(name, `${own}/${file}`, { way: name.startsWith('broken') ? 'parse' : 'fence', differs: name.startsWith('differs') });
}

// The site config of mermaid.initialize, as a host gives it.
add('site/dark', `${corpus}/states.mockup`, { siteConfig: { theme: 'dark' } });
add('site/dark-clean', `${corpus}/standard-screen-clean.mockup`, { siteConfig: { theme: 'dark' } });
add('site/forest', `${corpus}/preset-clean.mockup`, { siteConfig: { theme: 'forest' } });
add('site/neutral', `${corpus}/preset-wireframe.mockup`, { siteConfig: { theme: 'neutral' } });
add('site/base', `${corpus}/standard-card-clean.mockup`, {
	siteConfig: { theme: 'base', themeVariables: { background: '#1f2329', primaryColor: '#7b5cff', darkMode: true } },
});
add('site/font', `${corpus}/text.mockup`, { siteConfig: { fontFamily: 'Arial, sans-serif' } });
add('site/look', `${corpus}/preset-plans.mockup`, { siteConfig: { look: 'handDrawn' } });
add('site/loose', `${corpus}/standard-dialog.mockup`, { siteConfig: { securityLevel: 'loose' } });
add('site/sandbox', `${corpus}/standard-chat-screen.mockup`, { siteConfig: { securityLevel: 'sandbox' } });

// Three fences that one mermaid.run draws, with the page's other svg elements beside them.
for (const [i, name] of ['align', 'states', 'standard-navigation-bar'].entries()) {
	add(`batch/${name}`, `${corpus}/${name}.mockup`, { svgId: `mermaid-${i}`, way: 'batch' });
}
add('render/states', `${corpus}/states.mockup`, { svgId: 'stm-render', way: 'render' });

// mermaid.js hands a diagram no animation block, so a source with one draws as the source without it.
const walk = 'tests/SplashTheMusical.Tests/Fixtures/Animation/settings-walk.mockup';
const stripped = join(out, 'generated', 'settings-walk-without-animation.mockup');
mkdirSync(join(out, 'generated'), { recursive: true });
writeFileSync(stripped, withoutAnimation(readFileSync(join(repo, walk), 'utf8')));
add('dotnet/settings-walk-without-animation', relative(repo, stripped), { way: 'none' });
add('animation/settings-walk', walk, { dotnet: 'dotnet/settings-walk-without-animation' });

writeFileSync(join(out, 'cases.json'), JSON.stringify(cases, null, 2) + '\n');
console.log(`cases.json: ${cases.length} cases, ${cases.filter((c) => c.path.startsWith(corpus)).length} of corpus/mockup`);

/** The source without the animation block of its front matter. */
function withoutAnimation(source) {
	const lines = source.split('\n');
	const start = lines.indexOf('animation:');
	if (start < 0) throw new Error('The source has no animation block.');
	let end = start + 1;
	while (lines[end].startsWith(' ')) end++;
	lines.splice(start, end - start);
	return lines.join('\n');
}
