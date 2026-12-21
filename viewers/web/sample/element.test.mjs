// The Chromium test of <stm-diagram>, on the sample page that build.sh writes to .artifacts/viewer-web/sample/site. It
// runs from that npm project with node --test, after WebViewerSvgsTests wrote .NET's SVG of each diagram of cases.txt
// to dotnet/ beside it, as test.sh does.
//
// It holds the SVG each element receives from its Worker, and the SVG it draws in its shadow root, to .NET's. Then it
// drives the input and the controller: a plain wheel scrolls the page until the diagram is clicked, ctrl and the wheel
// zoom about the pointer, the keys, the controller's calls, the events and the sources of an attribute and of text.
import { after, before, test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import puppeteer from 'puppeteer';
import { serve } from './serve.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const cases = JSON.parse(readFileSync(join(here, 'cases.json'), 'utf8'));
const expected = join(here, 'dotnet');
const renderTimeout = Number(process.env.STM_VIEWER_TEST_TIMEOUT) || 180_000;

let browser;
let server;
let page;

before(async () => {
	assert.ok(existsSync(expected), `${expected} is missing. WebViewerSvgsTests writes it, as test.sh runs it.`);
	const served = await serve(join(here, 'site'));
	server = served.server;
	browser = await puppeteer.launch({ headless: 'shell' });
	page = await browser.newPage();
	page.on('pageerror', (error) => console.error(`page error: ${error.message}`));
	await page.setViewport({ width: 1280, height: 900 });
	// Records each element's first drawing or failure, with the SVG it drew as the browser serializes it, before the
	// page's module runs.
	await page.evaluateOnNewDocument(() => {
		window.stmResults = {};
		const record = (event, ok) => {
			const element = event.target;
			const path = element.dataset.path;
			if (!path || path in window.stmResults) return;
			const drawn = element.shadowRoot.querySelector('.canvas > g > svg > svg');
			window.stmResults[path] = ok
				? { ok, svg: event.detail.svg, drawn: drawn ? new XMLSerializer().serializeToString(drawn) : null }
				: { ok, message: event.detail.message, diagnostics: event.detail.diagnostics };
		};
		document.addEventListener('stm-render', (event) => record(event, true));
		document.addEventListener('stm-render-error', (event) => record(event, false));
	});
	await page.goto(`${served.origin}/`);
	await page.waitForFunction((count) => Object.keys(window.stmResults).length >= count, { timeout: renderTimeout, polling: 250 }, cases.length);
});

after(async () => {
	await browser?.close();
	server?.close();
});

test("each element draws .NET's SVG", async () => {
	const results = await page.evaluate(() => window.stmResults);
	const problems = [];
	let compared = 0;
	for (const sample of cases) {
		const result = results[sample.path];
		const svgFile = join(expected, sample.path + '.svg');
		const errorFile = join(expected, sample.path + '.error');
		if (existsSync(errorFile)) {
			if (result.ok) problems.push(`${sample.path}: .NET does not draw it (${readFileSync(errorFile, 'utf8').split('\n')[0]}), and the element drew it.`);
			continue;
		}

		const dotnet = readFileSync(svgFile, 'utf8');
		if (!result.ok) {
			problems.push(`${sample.path}: .NET draws it, and the element fired stm-render-error: ${result.message}`);
			continue;
		}

		if (result.svg !== dotnet) {
			problems.push(`${sample.path}: the Worker's SVG differs from .NET's ${difference(dotnet, result.svg)}`);
			continue;
		}

		const parsed = await page.evaluate((text) => new XMLSerializer().serializeToString(new DOMParser().parseFromString(text, 'image/svg+xml').documentElement), dotnet);
		if (result.drawn !== parsed) {
			problems.push(`${sample.path}: the SVG in the shadow root differs from .NET's as the browser reads it ${difference(parsed, result.drawn ?? '')}`);
			continue;
		}

		compared++;
	}

	assert.deepEqual(problems, []);
	assert.ok(compared > 0);
	console.log(`${compared} of ${cases.length} diagrams draw .NET's SVG, and ${cases.length - compared} fail in both.`);
});

test('a plain wheel over an unfocused diagram scrolls the page, and after a click ctrl and the wheel zoom about the pointer', async () => {
	const path = cases.find((c) => c.group === 'corpus' && c.path.includes('/flowchart/')).path;
	const diagram = await page.$(`stm-diagram[data-path="${path}"]`);
	await diagram.evaluate((element) => {
		element.scrollIntoView({ block: 'center' });
		document.activeElement?.blur();
	});
	const box = await diagram.boundingBox();
	await page.mouse.move(box.x + box.width / 3, box.y + box.height / 2);
	const before = await state(diagram);

	await page.mouse.wheel({ deltaY: 120 });
	await page.waitForFunction((y) => window.scrollY > y, { timeout: 5000 }, before.scrollY);

	const scrolled = await state(diagram);
	assert.equal(scrolled.focused, false);
	assert.deepEqual(scrolled.camera, before.camera);

	const moved = await diagram.boundingBox();
	// A wheel event's clientX and clientY are whole pixels, so the pointer is put on one.
	const at = { x: Math.round(moved.x + moved.width / 3), y: Math.round(moved.y + moved.height / 2) };
	const pointer = { x: at.x - moved.x, y: at.y - moved.y };
	await page.mouse.click(at.x, at.y);
	const clicked = await state(diagram);
	assert.equal(clicked.focused, true);
	assert.deepEqual(clicked.camera, before.camera);
	const under = toDiagram(clicked.camera, pointer);

	await page.keyboard.down('Control');
	await page.mouse.wheel({ deltaY: -120 });
	await page.keyboard.up('Control');
	await page.waitForFunction((element, scale) => element.controller.camera.scale !== scale, { timeout: 5000 }, diagram, clicked.camera.scale);

	const zoomed = await state(diagram);
	assert.equal(zoomed.scrollY, clicked.scrollY);
	assert.ok(zoomed.camera.scale > clicked.camera.scale, `the scale went from ${clicked.camera.scale} to ${zoomed.camera.scale}`);
	const still = toDiagram(zoomed.camera, pointer);
	assert.ok(Math.abs(still.x - under.x) < 1e-6 && Math.abs(still.y - under.y) < 1e-6, `the point under the pointer moved from ${JSON.stringify(under)} to ${JSON.stringify(still)}`);

	await page.mouse.wheel({ deltaY: 60 });
	await page.waitForFunction((element, y) => element.controller.camera.offsetY !== y, { timeout: 5000 }, diagram, zoomed.camera.offsetY);
	const panned = await state(diagram);
	assert.equal(panned.scrollY, zoomed.scrollY);
	assert.equal(panned.camera.scale, zoomed.camera.scale);
});

test('the keys zoom about the middle and 0 fits the diagram', async () => {
	const diagram = await page.$('stm-diagram[data-path="viewers/web/sample/icons.mmd"]');
	await diagram.evaluate((element) => element.controller.fit());
	await diagram.focus();
	const fitted = await state(diagram);

	await page.keyboard.press('Equal');
	const zoomed = await state(diagram);
	assert.ok(zoomed.camera.scale > fitted.camera.scale);
	const middle = { x: zoomed.width / 2, y: zoomed.height / 2 };
	assert.ok(Math.abs(toDiagram(zoomed.camera, middle).x - toDiagram(fitted.camera, middle).x) < 1e-6);

	await page.keyboard.press('ArrowLeft');
	const panned = await state(diagram);
	assert.equal(panned.camera.offsetX, zoomed.camera.offsetX + 40);

	await page.emulateMediaFeatures([{ name: 'prefers-reduced-motion', value: 'reduce' }]);
	await page.keyboard.press('Digit0');
	assert.deepEqual((await state(diagram)).camera, fitted.camera);
	await page.emulateMediaFeatures([]);
});

test('the controller fits, sets 100%, zooms to an id and moves with a transition', async () => {
	const diagram = await page.$('stm-diagram[data-path="viewers/web/sample/icons.mmd"]');
	const result = await diagram.evaluate(async (element) => {
		const c = element.controller;
		await c.fit();
		const fitted = c.camera;
		await c.actualSize();
		const actual = c.camera;
		const node = element.shadowRoot.querySelector('.canvas > g > svg > svg [data-id="Starred"][id]');
		const id = node.id;
		const box = node.getBoundingClientRect();
		const host = element.getBoundingClientRect();
		const point = { x: box.left + box.width / 2 - host.left, y: box.top + box.height / 2 - host.top };
		const atNode = c.idAt(point);
		const moving = c.zoomTo(id);
		const midway = c.camera;
		const found = await moving;
		const zoomed = c.camera;
		const after = node.getBoundingClientRect();
		const missing = await c.zoomTo('there-is-no-such-id');
		c.panBy(10, -5);
		const panned = c.camera;
		c.zoomBy(2, { x: 0, y: 0 });
		const doubled = c.camera;
		return {
			fitted,
			actual,
			id,
			atNode,
			midway,
			found,
			zoomed,
			centre: { x: after.left + after.width / 2 - host.left, y: after.top + after.height / 2 - host.top },
			size: { width: host.width, height: host.height },
			missing,
			panned,
			doubled,
			bounds: c.diagramBounds,
		};
	});

	assert.equal(result.actual.scale, 1);
	assert.ok(result.bounds.width > 0 && result.bounds.height > 0);
	assert.equal(result.found, true);
	assert.equal(result.atNode, result.id);
	assert.notDeepEqual(result.midway, result.zoomed);
	assert.ok(Math.abs(result.centre.x - result.size.width / 2) < 1 && Math.abs(result.centre.y - result.size.height / 2) < 1, `${result.id} is centred at ${JSON.stringify(result.centre)}`);
	assert.equal(result.missing, false);
	assert.equal(result.panned.offsetX, result.zoomed.offsetX + 10);
	assert.equal(result.panned.offsetY, result.zoomed.offsetY - 5);
	assert.equal(result.doubled.scale, Math.min(result.panned.scale * 2, 8));
});

test('a drag pans, a pinch zooms about the point between the fingers and a double-click zooms in about the pointer', async () => {
	const diagram = await page.$('stm-diagram[data-path="viewers/web/sample/icons.mmd"]');
	await diagram.evaluate((element) => {
		element.scrollIntoView({ block: 'center' });
		return element.controller.actualSize();
	});
	const box = await diagram.boundingBox();
	const start = { x: Math.round(box.x + box.width / 2), y: Math.round(box.y + box.height / 2) };
	const fitted = await state(diagram);

	await page.mouse.move(start.x, start.y);
	await page.mouse.down();
	await page.mouse.move(start.x + 30, start.y + 10, { steps: 3 });
	await page.mouse.up();
	const dragged = await state(diagram);
	assert.equal(dragged.camera.scale, fitted.camera.scale);
	assert.ok(Math.abs(dragged.camera.offsetX - (fitted.camera.offsetX + 30)) < 1e-9, `offsetX went from ${fitted.camera.offsetX} to ${dragged.camera.offsetX}`);
	assert.ok(Math.abs(dragged.camera.offsetY - (fitted.camera.offsetY + 10)) < 1e-9, `offsetY went from ${fitted.camera.offsetY} to ${dragged.camera.offsetY}`);

	const middle = { x: start.x - box.x, y: start.y - box.y };
	const under = toDiagram(dragged.camera, middle);
	const touch = (type, spread) =>
		session.send('Input.dispatchTouchEvent', {
			type,
			touchPoints: type === 'touchEnd' ? [] : [{ x: start.x - spread, y: start.y, id: 1 }, { x: start.x + spread, y: start.y, id: 2 }],
		});
	const session = await page.createCDPSession();
	await touch('touchStart', 40);
	await touch('touchMove', 60);
	await touch('touchMove', 80);
	await touch('touchEnd', 0);
	await session.detach();
	const pinched = await state(diagram);
	assert.ok(Math.abs(pinched.camera.scale / dragged.camera.scale - 2) < 1e-9, `the scale went from ${dragged.camera.scale} to ${pinched.camera.scale}`);
	const still = toDiagram(pinched.camera, middle);
	assert.ok(Math.abs(still.x - under.x) < 1e-6 && Math.abs(still.y - under.y) < 1e-6, `the point between the fingers moved from ${JSON.stringify(under)} to ${JSON.stringify(still)}`);

	await page.emulateMediaFeatures([{ name: 'prefers-reduced-motion', value: 'reduce' }]);
	await diagram.evaluate((element) => element.controller.fit());
	const refitted = await state(diagram);
	const pointer = { x: Math.round(box.x + box.width / 3), y: Math.round(box.y + box.height / 2) };
	await page.mouse.click(pointer.x, pointer.y, { count: 2 });
	const doubled = await state(diagram);
	await page.emulateMediaFeatures([]);
	const local = { x: pointer.x - box.x, y: pointer.y - box.y };
	assert.ok(Math.abs(doubled.camera.scale / refitted.camera.scale - 2) < 1e-9, `the scale went from ${refitted.camera.scale} to ${doubled.camera.scale}`);
	assert.ok(Math.abs(toDiagram(doubled.camera, local).x - toDiagram(refitted.camera, local).x) < 1e-6);
});

test('the element fits again on a resize until the camera moves', async () => {
	const diagram = await page.$('stm-diagram[data-path="site/public/animation/flow.mmd"]');
	const fitted = await diagram.evaluate(async (element) => {
		await element.controller.fit();
		return element.controller.camera;
	});
	await diagram.evaluate((element) => (element.style.width = '60%'));
	await page.waitForFunction((element, scale) => element.controller.camera.scale !== scale, { timeout: 5000 }, diagram, fitted.scale);
	const refitted = await state(diagram);

	await diagram.evaluate((element) => element.controller.panBy(30, 0));
	const moved = await state(diagram);
	await diagram.evaluate((element) => (element.style.width = '80%'));
	await page.waitForFunction((element, width) => element.getBoundingClientRect().width !== width, { timeout: 5000 }, diagram, refitted.width);
	await new Promise((resolve) => setTimeout(resolve, 100));
	const kept = await state(diagram);
	assert.equal(kept.camera.scale, moved.camera.scale);
	assert.equal(kept.camera.offsetX, moved.camera.offsetX);
});

test('a source that does not parse fires stm-render-error with its diagnostics', async () => {
	const detail = await page.evaluate(
		() =>
			new Promise((resolve) => {
				const element = document.createElement('stm-diagram');
				element.addEventListener('stm-render-error', (event) => resolve({ ...event.detail, shown: !element.shadowRoot.querySelector('.error').hidden }));
				element.source = 'flowchart LR\n  A -->\n';
				document.body.append(element);
			}),
	);
	assert.ok(detail.diagnostics.length > 0);
	assert.equal(detail.diagnostics[0].severity, 'error');
	assert.ok(detail.diagnostics[0].line > 0);
	assert.ok(detail.message.length > 0);
	assert.equal(detail.shown, true);
});

test('the source attribute and the text content draw as the property does', async () => {
	const source = cases.find((c) => c.path.includes('/pie/')).source;
	const svgs = await page.evaluate(async (text) => {
		const draw = (setup) =>
			new Promise((resolve, reject) => {
				const element = document.createElement('stm-diagram');
				element.addEventListener('stm-render', (event) => resolve(event.detail.svg));
				element.addEventListener('stm-render-error', (event) => reject(new Error(event.detail.message)));
				setup(element);
				document.body.append(element);
			});
		const indented = '\n' + text.split('\n').map((line) => (line ? '      ' + line : line)).join('\n') + '\n    ';
		return Promise.all([
			draw((element) => (element.source = text)),
			draw((element) => element.setAttribute('source', text)),
			draw((element) => (element.textContent = indented)),
		]);
	}, source);
	assert.equal(svgs[1], svgs[0]);
	assert.equal(svgs[2], svgs[0]);
});

async function state(diagram) {
	return diagram.evaluate((element) => {
		const c = element.controller.camera;
		const box = element.getBoundingClientRect();
		return {
			camera: { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY },
			scrollY: window.scrollY,
			focused: document.activeElement === element,
			width: box.width,
			height: box.height,
		};
	});
}

/** The point of the diagram a pixel of the element shows, by the camera's definition in docs/viewers.md. */
function toDiagram(camera, pixel) {
	return { x: (pixel.x - camera.offsetX) / camera.scale, y: (pixel.y - camera.offsetY) / camera.scale };
}

function difference(expectedText, actualText) {
	let i = 0;
	while (i < expectedText.length && i < actualText.length && expectedText[i] === actualText[i]) i++;
	return `at character ${i}: .NET has ${JSON.stringify(expectedText.slice(i, i + 80))} and the element ${JSON.stringify(actualText.slice(i, i + 80))}.`;
}
