// The Chromium test of splash-the-musical-mermaid. It runs from the npm project that build.sh writes to
// .artifacts/mermaid-mockup/test with node --test, after MermaidMockupSvgsTests wrote .NET's SVG of each case of
// cases.json to dotnet/ beside it, as test.sh does. STM_MERMAID_JS is the path of the oracle's pinned mermaid.min.js.
//
// The page holds the oracle's mermaid.js and the package as esbuild bundles it, registered with
// mermaid.registerExternalDiagrams. Each case is drawn the way cases.mjs names, and the markup mermaid.js gives must be
// the markup of .NET's SVG. mermaid.js serializes the svg element it draws with innerHTML, so the two are compared as
// the page's HTML parser reads them: a page draws the same tree from both. What mermaid.js draws of each case goes to
// mermaid/<name>.html, and what it logged to messages.txt.
import { after, before, test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, readFileSync, writeFileSync, existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import puppeteer from 'puppeteer';

const here = dirname(fileURLToPath(import.meta.url));
const repo = join(here, '..', '..', '..');
const mermaidJs = process.env.STM_MERMAID_JS;
const cases = JSON.parse(readFileSync(join(here, 'cases.json'), 'utf8'));
const expected = join(here, 'dotnet');
const drawn = join(here, 'mermaid');

let browser;
let page;
// What the page logged, with the case it was drawing.
const messages = [];
let current = '';

before(async () => {
	assert.ok(mermaidJs && existsSync(mermaidJs), `STM_MERMAID_JS names no file: ${mermaidJs}. test.sh sets it to the oracle's mermaid.min.js.`);
	assert.ok(existsSync(expected), `${expected} is missing. MermaidMockupSvgsTests writes it, as test.sh runs it.`);
	browser = await puppeteer.launch({ headless: 'shell' });
	page = await browser.newPage();
	page.on('console', (message) => messages.push(`${current}\t${message.type()}\t${message.text()}`));
	page.on('pageerror', (error) => messages.push(`${current}\tpageerror\t${error.message}`));
	await page.setContent('<!doctype html><html><head><meta charset="utf-8"></head><body></body></html>');
	await page.addScriptTag({ path: mermaidJs });
	await page.addScriptTag({ path: join(here, 'adapter.js') });
	await page.evaluate(async () => {
		await mermaid.registerExternalDiagrams([stmMermaidMockup.default]);
		const init = (siteConfig) => mermaid.initialize({ startOnLoad: false, deterministicIds: true, logLevel: 'warn', ...siteConfig });
		// The markup a page holds of an SVG: the tree the HTML parser reads of it, as innerHTML writes it back.
		window.stmMarkup = (svg) => {
			const div = document.createElement('div');
			div.innerHTML = svg;
			return div.innerHTML;
		};
		// A sandboxed diagram is an iframe whose src is a data: URL of the svg in a body.
		const unframe = (markup) => {
			const frame = new DOMParser().parseFromString(markup, 'text/html').querySelector('iframe');
			if (!frame) return markup;
			const data = frame.getAttribute('src').replace(/^data:text\/html;charset=UTF-8;base64,/, '');
			const html = new TextDecoder().decode(Uint8Array.from(atob(data), (c) => c.charCodeAt(0)));
			return new DOMParser().parseFromString(html, 'text/html').body.innerHTML;
		};
		window.stmFences = async (sources, siteConfig) => {
			init(siteConfig);
			const fences = sources.map((source) => {
				const pre = document.createElement('pre');
				pre.className = 'mermaid';
				pre.textContent = source;
				document.body.append(pre);
				return pre;
			});
			try {
				await mermaid.run({ nodes: fences });
				return { markups: fences.map((pre) => unframe(pre.innerHTML)) };
			} catch (error) {
				return { error: String(error?.message ?? error) };
			} finally {
				for (const pre of fences) pre.remove();
			}
		};
		window.stmRender = async (id, source, siteConfig) => {
			init(siteConfig);
			try {
				const { svg, diagramType } = await mermaid.render(id, source);
				return { markups: [stmMarkup(svg)], diagramType };
			} catch (error) {
				return { error: String(error?.message ?? error) };
			}
		};
		window.stmParse = async (source, siteConfig) => {
			init(siteConfig);
			try {
				return { type: (await mermaid.parse(source)).diagramType };
			} catch (error) {
				return { error: String(error?.message ?? error) };
			}
		};
	});
	mkdirSync(drawn, { recursive: true });
});

after(async () => {
	writeFileSync(join(here, 'messages.txt'), messages.join('\n') + '\n');
	await browser?.close();
});

const source = (c) => readFileSync(join(repo, c.path), 'utf8');

/** .NET's SVG of a case as the page's markup, or its error. */
async function dotnet(name) {
	const svg = join(expected, `${name}.svg`);
	if (existsSync(svg)) return { markup: await page.evaluate((text) => stmMarkup(text), readFileSync(svg, 'utf8')) };
	return { error: readFileSync(join(expected, `${name}.error`), 'utf8') };
}

/** A message that names the first column where the two markups differ, with the text around it in each. */
function difference(actual, wanted) {
	let column = 0;
	while (column < actual.length && actual[column] === wanted[column]) column++;
	const start = Math.max(0, column - 60);
	return `They differ at column ${column + 1}. .NET gives "${wanted.slice(start, column + 100)}" and mermaid.js gives "${actual.slice(start, column + 100)}".`;
}

async function draw(c) {
	current = c.name;
	const text = source(c);
	switch (c.way) {
		case 'fence':
			return await page.evaluate((s, config) => stmFences([s], config), text, c.siteConfig ?? {});
		case 'render':
			return await page.evaluate((id, s, config) => stmRender(id, s, config), c.svgId, text, c.siteConfig ?? {});
		default:
			throw new Error(`${c.name} is drawn by ${c.way}, which draw does not do.`);
	}
}

function holdTo(c, result) {
	assert.ok(!result.error, `${c.name}: mermaid.js refused it: ${result.error}`);
	writeFileSync(join(drawn, `${c.name.replaceAll('/', '--')}.html`), result.markups[0] + '\n');
	return result.markups[0];
}

for (const c of cases.filter((c) => c.way === 'fence' || c.way === 'render')) {
	const title = c.differs ? `${c.name} is drawn by .NET and refused by mermaid.js` : `${c.name} draws as .NET draws ${c.dotnet ?? 'it'}`;
	test(title, async () => {
		const result = await draw(c);
		const wanted = await dotnet(c.dotnet ?? c.name);
		if (c.differs) {
			assert.ok(!wanted.error, `${c.name}: .NET refused it: ${wanted.error}`);
			assert.ok(
				result.error,
				`${c.name}: mermaid.js draws it, so the difference of docs/mockup.md it stands for no longer holds. Take it out of the doc and rename the case.`,
			);
			return;
		}
		if (c.dotnet) {
			const own = await dotnet(c.name);
			assert.notEqual(own.markup, wanted.markup, `${c.name}: .NET draws it as it draws ${c.dotnet}, so the case shows nothing.`);
		}
		assert.ok(!wanted.error, `${c.name}: .NET refused it: ${wanted.error}`);
		const markup = holdTo(c, result);
		if (markup !== wanted.markup) assert.fail(`${c.name}: ${difference(markup, wanted.markup)}`);
		if (c.way === 'render') assert.equal(result.diagramType, 'mockup');
	});
}

test('the fences of one mermaid.run each draw as .NET draws them, with their own ids', async () => {
	const batch = cases.filter((c) => c.way === 'batch');
	current = 'batch';
	const result = await page.evaluate((sources) => stmFences(sources, {}), batch.map(source));
	assert.ok(!result.error, `mermaid.run refused the batch: ${result.error}`);
	for (const [i, c] of batch.entries()) {
		const wanted = await dotnet(c.name);
		writeFileSync(join(drawn, `${c.name.replaceAll('/', '--')}.html`), result.markups[i] + '\n');
		if (result.markups[i] !== wanted.markup) assert.fail(`${c.name}: ${difference(result.markups[i], wanted.markup)}`);
	}
});

for (const c of cases.filter((c) => c.way === 'parse')) {
	test(`${c.name} is refused by mermaid.parse and mermaid.run with .NET's message`, async () => {
		current = c.name;
		const wanted = await dotnet(c.name);
		assert.ok(wanted.error, `${c.name}: .NET draws it, and the case is one .NET refuses.`);
		const parsed = await page.evaluate((s) => stmParse(s, {}), source(c));
		assert.equal(parsed.error, wanted.error);
		const run = await page.evaluate((s) => stmFences([s], {}), source(c));
		assert.equal(run.error, wanted.error);
	});
}

test('mermaid.parse reads a mockup as the type mockup', async () => {
	current = 'parse';
	const parsed = await page.evaluate((s) => stmParse(s, {}), readFileSync(join(repo, 'corpus/mockup/states.mockup'), 'utf8'));
	assert.deepEqual(parsed, { type: 'mockup' });
});

test('mermaid.js logs no warning or error of its own while it draws the cases', () => {
	const own = messages.filter((line) => {
		const [name, type, text] = line.split('\t');
		return (type === 'warn' || type === 'warning' || type === 'error' || type === 'pageerror') && !text.includes('mockup: ') && !name.startsWith('broken') && !name.startsWith('differs');
	});
	assert.deepEqual(own, []);
});
