// The Chromium test of <stm-diagram>, on the sample page that build.sh writes to .artifacts/viewer-web/sample/site. It
// runs from that npm project with node --test, after WebViewerSvgsTests wrote .NET's SVG of each diagram of cases.txt
// to dotnet/ beside it, as test.sh does.
//
// It holds the SVG each element receives from its Worker, and the SVG it draws in its shadow root, to .NET's. Then it
// drives the input and the controller: a plain wheel scrolls the page until the diagram is clicked, ctrl and the wheel
// zoom about the pointer, the keys, the controller's calls, the events, a host's layer moved by stm-camerachange, stm-click
// and stm-dblclick, and the sources of an attribute and of text. Then the editor beside a diagram: its colours, a
// redraw as it is typed into, and the lint mark of a refused token.
// Then the animation's playback, a mockup's states, the ways a host gives a renderer icons, the groups of a
// collapsible flowchart, the levels of an OpenAPI spec and of an Avro schema, and the rows of a data document that open in
// place, with the time a click takes.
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

const editorCase = 'viewers/web/sample/editor.mmd';
// Typed on a line of its own at the end of the editor's flowchart, where the parser refuses refusedToken.
const refusedTyping = '\n  Home --> end';
const refusedToken = 'end';
const modifier = process.platform === 'darwin' ? 'Meta' : 'Control';
const iconsCase = 'icons: a set the page adds';
const flowCase = 'site/public/animation/flow.mmd';
const requestFlowCase = 'tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd';
const endingsCase = 'site/public/animation/flowchart-endings.mmd';
const statesCase = 'corpus/mockup/states.mockup';
const shopCase = 'viewers/web/sample/shop.mmd';
const gardenCase = 'viewers/web/sample/garden.mmd';
const largeCase = 'collapse: 104 nodes in 8 groups';
const plansCase = 'corpus/openapi/plans.yaml';
const longListsCase = 'corpus/openapi/long-lists.yaml';
const avroCase = 'level: an Avro schema';
const smallDataCase = 'corpus/data/json-shop.data';
const ordersDataCase = 'corpus/data/json-orders.data';
const avroWithoutModuleCase = 'level: an Avro schema without its module';

let browser;
let server;
let page;
// Each element's drawing when the page had drawn them all, by the case's id.
let results;

before(async () => {
	assert.ok(existsSync(expected), `${expected} is missing. WebViewerSvgsTests writes it, as test.sh runs it.`);
	const served = await serve(join(here, 'site'));
	server = served.server;
	browser = await puppeteer.launch({ headless: 'shell' });
	page = await browser.newPage();
	page.on('pageerror', (error) => console.error(`page error: ${error.message}`));
	await page.setViewport({ width: 1280, height: 900 });
	// Records each element's last drawing or failure, with the SVG it drew as the browser serializes it, before the
	// page's module runs. A diagram whose icons take long to load draws twice.
	await page.evaluateOnNewDocument(() => {
		window.stmResults = {};
		const record = (event, ok) => {
			const element = event.target;
			const path = element.dataset.case;
			if (!path) return;
			const drawn = element.shadowRoot.querySelector('.canvas > g > svg > svg');
			window.stmResults[path] = ok
				? { ok, svg: event.detail.svg, drawn: drawn ? new XMLSerializer().serializeToString(drawn) : null }
				: { ok, message: event.detail.message, diagnostics: event.detail.diagnostics };
		};
		document.addEventListener('stm-render', (event) => record(event, true));
		document.addEventListener('stm-render-error', (event) => record(event, false));
	});
	await page.goto(`${served.origin}/`);
	await page.waitForFunction(
		(count) => Object.keys(window.stmResults).length >= count && document.querySelector('stm-diagram[aria-busy]') === null,
		{ timeout: renderTimeout, polling: 250 },
		cases.length,
	);
	results = await page.evaluate(() => window.stmResults);
});

after(async () => {
	await browser?.close();
	server?.close();
});

test("each element draws .NET's SVG", async () => {
	const problems = [];
	let compared = 0;
	for (const sample of cases) {
		const result = results[sample.id];
		const svgFile = join(expected, sample.path + '.svg');
		const errorFile = join(expected, sample.path + '.error');
		if (existsSync(errorFile)) {
			if (result.ok) problems.push(`${sample.id}: .NET does not draw it (${readFileSync(errorFile, 'utf8').split('\n')[0]}), and the element drew it.`);
			continue;
		}

		const dotnet = readFileSync(svgFile, 'utf8');
		if (!result.ok) {
			problems.push(`${sample.id}: .NET draws it, and the element fired stm-render-error: ${result.message}`);
			continue;
		}

		if (result.svg !== dotnet) {
			problems.push(`${sample.id}: the Worker's SVG differs from .NET's ${difference(dotnet, result.svg)}`);
			continue;
		}

		const parsed = await page.evaluate((text) => new XMLSerializer().serializeToString(new DOMParser().parseFromString(text, 'image/svg+xml').documentElement), dotnet);
		// The element makes each group's title and each part that moves through levels a button, which .NET's SVG does not
		// have.
		const drawn = (result.drawn ?? '')
			.replace(/ data-stm-group="[^"]*" role="button" tabindex="0" aria-expanded="(?:true|false)" aria-label="[^"]*"/g, '')
			.replace(/ data-stm-drill="" role="button" tabindex="0"(?: aria-expanded="(?:true|false)")?/g, '');
		if (drawn !== parsed) {
			problems.push(`${sample.id}: the SVG in the shadow root differs from .NET's as the browser reads it ${difference(parsed, drawn)}`);
			continue;
		}

		compared++;
	}

	assert.deepEqual(problems, []);
	assert.ok(compared > 0);
	console.log(`${compared} of ${cases.length} diagrams draw .NET's SVG, and ${cases.length - compared} fail in both.`);
});

test('a plain wheel over an unfocused diagram scrolls the page, and after a click ctrl and the wheel zoom about the pointer', async () => {
	const diagram = await element(cases.find((c) => c.group === 'corpus' && c.path.includes('/flowchart/')).id);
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
	const diagram = await element(iconsCase);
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
	const diagram = await element(iconsCase);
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
	const diagram = await element(iconsCase);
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
	const diagram = await element(flowCase);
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

test('a layer the host moves with each stm-camerachange stays over a node through a drag, a pinch, a wheel zoom, zoomTo, fit, a resize and each frame of a transition', async () => {
	const diagram = await hostDiagram();
	// The first fit comes with the first drawing, or with the first resize when the drawing comes before it.
	await atRest(diagram);
	const first = await diagram.evaluate((e) => ({ before: e.stmFirst, after: e.stmLog, camera: e.controller.camera }));
	const events = [...first.before, ...first.after];
	assert.ok(events.length >= 1, 'the first fit fired no stm-camerachange');
	assert.ok(events.every((entry) => entry.shown));
	assert.ok(first.after.every((entry) => entry.off < 1), `the layer is off the node after the first fit: ${JSON.stringify(first.after)}`);
	assert.deepEqual(events.at(-1).camera, cameraOf(first.camera));

	await diagram.evaluate((e) => e.scrollIntoView({ block: 'center' }));
	await atRest(diagram);
	await takeCameras(diagram);
	const box = await diagram.boundingBox();
	const middle = { x: Math.round(box.x + box.width / 2), y: Math.round(box.y + box.height / 2) };

	await page.mouse.move(middle.x, middle.y);
	await page.mouse.down();
	await page.mouse.move(middle.x + 40, middle.y + 15, { steps: 4 });
	await page.mouse.up();
	assertLayerOver(await takeCameras(diagram), 'a drag');

	const session = await page.createCDPSession();
	const touch = (type, spread) =>
		session.send('Input.dispatchTouchEvent', {
			type,
			touchPoints: type === 'touchEnd' ? [] : [{ x: middle.x - spread, y: middle.y, id: 1 }, { x: middle.x + spread, y: middle.y, id: 2 }],
		});
	await touch('touchStart', 40);
	await touch('touchMove', 60);
	await touch('touchMove', 70);
	await touch('touchEnd', 0);
	await session.detach();
	assertLayerOver(await takeCameras(diagram), 'a pinch');

	const zoomedFrom = (await state(diagram)).camera.scale;
	await page.keyboard.down('Control');
	await page.mouse.wheel({ deltaY: -120 });
	await page.keyboard.up('Control');
	await page.waitForFunction((element, scale) => element.controller.camera.scale !== scale, { timeout: 5000 }, diagram, zoomedFrom);
	await atRest(diagram);
	assertLayerOver(await takeCameras(diagram), 'a wheel zoom');

	await diagram.evaluate((e) => e.controller.zoomTo(e.stmNodeId));
	assertLayerOver(await takeCameras(diagram), 'zoomTo', 3);

	await diagram.evaluate((e) => e.controller.fit());
	assertLayerOver(await takeCameras(diagram), 'fit', 3);

	const fittedScale = (await state(diagram)).camera.scale;
	await diagram.evaluate((e) => (e.parentElement.style.width = '480px'));
	await page.waitForFunction((element, scale) => element.controller.camera.scale !== scale, { timeout: 5000 }, diagram, fittedScale);
	await atRest(diagram);
	assertLayerOver(await takeCameras(diagram), 'a resize', 2);
});

test('a click on a node fires stm-click with its id and diagram point at any zoom, and a drag fires none', async () => {
	const diagram = await hostDiagram();
	await diagram.evaluate((e) => {
		e.scrollIntoView({ block: 'center' });
		e.stmClicks = [];
		e.addEventListener('stm-click', (event) => {
			const { point, diagramPoint, id, originalEvent } = event.detail;
			e.stmClicks.push({ point, diagramPoint, id, type: originalEvent.type, cancelable: event.cancelable, bubbles: event.bubbles, composed: event.composed });
		});
	});
	const clicks = () => diagram.evaluate((e) => e.stmClicks.length);

	for (const factor of [1, 0.4, 4]) {
		const at = await diagram.evaluate(async (e, by) => {
			await e.controller.fit();
			const host = () => e.getBoundingClientRect();
			const centre = () => {
				const node = e.stmNode.getBoundingClientRect();
				return { x: (node.left + node.right) / 2 - host().left, y: (node.top + node.bottom) / 2 - host().top };
			};
			e.controller.zoomBy(by, centre());
			const c = e.controller.camera;
			const bounds = e.hitIndex().bounds(e.stmNodeId);
			const point = centre();
			return {
				id: e.stmNodeId,
				camera: { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY },
				bounds: { x: bounds.x, y: bounds.y, width: bounds.width, height: bounds.height },
				client: { x: Math.round(point.x + host().left), y: Math.round(point.y + host().top) },
				host: { left: host().left, top: host().top },
			};
		}, factor);
		const before = await clicks();
		await page.mouse.click(at.client.x, at.client.y);
		await page.waitForFunction((element, count) => element.stmClicks.length > count, { timeout: 5000 }, diagram, before);
		const click = await diagram.evaluate((e) => e.stmClicks.at(-1));
		const what = `at the scale ${at.camera.scale}`;
		assert.equal(click.id, at.id, what);
		assert.equal(click.type, 'pointerup');
		assert.ok(click.cancelable && click.bubbles && click.composed);
		assert.ok(Math.abs(click.point.x - (at.client.x - at.host.left)) < 1e-6 && Math.abs(click.point.y - (at.client.y - at.host.top)) < 1e-6, `${what}: the point is ${JSON.stringify(click.point)}`);
		const expectedPoint = toDiagram(at.camera, click.point);
		assert.ok(Math.abs(click.diagramPoint.x - expectedPoint.x) < 1e-9 && Math.abs(click.diagramPoint.y - expectedPoint.y) < 1e-9, `${what}: the diagram point is ${JSON.stringify(click.diagramPoint)}, not ${JSON.stringify(expectedPoint)}`);
		const { x, y, width, height } = at.bounds;
		assert.ok(click.diagramPoint.x >= x && click.diagramPoint.x <= x + width && click.diagramPoint.y >= y && click.diagramPoint.y <= y + height, `${what}: ${JSON.stringify(click.diagramPoint)} is outside the node's ${JSON.stringify(at.bounds)}`);
	}

	const box = await diagram.boundingBox();
	const start = { x: Math.round(box.x + box.width / 2), y: Math.round(box.y + box.height / 2) };
	const before = await clicks();
	await page.mouse.move(start.x, start.y);
	await page.mouse.down();
	await page.mouse.move(start.x + 30, start.y, { steps: 3 });
	await page.mouse.up();
	await page.mouse.down();
	await page.mouse.move(start.x + 32, start.y + 2, { steps: 2 });
	await page.mouse.move(start.x + 50, start.y + 2, { steps: 2 });
	await page.mouse.move(start.x + 30, start.y, { steps: 2 });
	await page.mouse.up();
	await new Promise((resolve) => setTimeout(resolve, 100));
	assert.equal(await clicks(), before, 'a drag fired stm-click');

	await page.mouse.down();
	await page.mouse.move(start.x + 32, start.y + 2, { steps: 2 });
	await page.mouse.up();
	await page.waitForFunction((element, count) => element.stmClicks.length > count, { timeout: 5000 }, diagram, before);
	assert.equal(await clicks(), before + 1, 'a press and a release within ClickSlop is one click');
});

test('a prevented stm-dblclick leaves the camera where it was, and one not prevented zooms in', async () => {
	const diagram = await hostDiagram();
	const at = await diagram.evaluate(async (e) => {
		e.scrollIntoView({ block: 'center' });
		await e.controller.fit();
		e.stmDoubles = [];
		e.stmPreventDouble = true;
		e.addEventListener('stm-dblclick', (event) => {
			e.stmDoubles.push({ id: event.detail.id, type: event.detail.originalEvent.type, cancelable: event.cancelable });
			if (e.stmPreventDouble) {
				event.preventDefault();
			}
		});
		const node = e.stmNode.getBoundingClientRect();
		return { x: Math.round((node.left + node.right) / 2), y: Math.round((node.top + node.bottom) / 2), id: e.stmNodeId };
	});
	const fitted = (await state(diagram)).camera;

	await page.mouse.click(at.x, at.y, { count: 2 });
	await page.waitForFunction((element) => element.stmDoubles.length > 0, { timeout: 5000 }, diagram);
	await new Promise((resolve) => setTimeout(resolve, 400));
	assert.deepEqual((await state(diagram)).camera, fitted);
	const prevented = await diagram.evaluate((e) => e.stmDoubles[0]);
	assert.deepEqual(prevented, { id: at.id, type: 'dblclick', cancelable: true });

	await diagram.evaluate((e) => (e.stmPreventDouble = false));
	await new Promise((resolve) => setTimeout(resolve, 600));
	await page.mouse.click(at.x, at.y, { count: 2 });
	await page.waitForFunction((element, scale) => element.controller.camera.scale !== scale, { timeout: 5000 }, diagram, fitted.scale);
	await atRest(diagram);
	const zoomed = (await state(diagram)).camera;
	assert.ok(Math.abs(zoomed.scale / fitted.scale - 2) < 1e-9, `the scale went from ${fitted.scale} to ${zoomed.scale}`);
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

test('stm-render-error and stm-render carry the length of the source a diagnostic is about', async () => {
	const directive = '%%{init: {theme: dark}}%%';
	const details = await page.evaluate(
		(warned) => {
			const draw = (source, name) =>
				new Promise((resolve) => {
					const element = document.createElement('stm-diagram');
					element.addEventListener(name, (event) => resolve(event.detail.diagnostics));
					element.source = source;
					document.body.append(element);
				});
			return Promise.all([draw('---\ntitle: "a \\q"\n---\npie\n  "A": 1\n', 'stm-render-error'), draw(warned, 'stm-render')]);
		},
		`${directive}\npie\n  "A": 1\n`,
	);
	const [refused, warned] = details;
	assert.deepEqual(
		refused.map(({ severity, line, column, length }) => ({ severity, line, column, length })),
		[{ severity: 'error', line: 2, column: 8, length: 6 }],
	);
	assert.deepEqual(
		warned.map(({ severity, line, column, length }) => ({ severity, line, column, length })),
		[{ severity: 'warning', line: 1, column: 1, length: directive.length }],
	);
});

test("the editor colours a keyword, an arrow and a string with the light theme's classes", async () => {
	const runs = await page.evaluate(() => {
		const { stmLightHighlightStyle, stmTags } = window.stmEditor;
		const spans = [...document.querySelectorAll('#editor .cm-content .cm-line span')];
		const runs = {};
		for (const kind of ['keyword', 'operator', 'string']) {
			const classes = (stmLightHighlightStyle.style([stmTags[kind]]) ?? '').split(' ').filter((name) => name !== '');
			runs[kind] = { classes, texts: spans.filter((span) => classes.length > 0 && classes.every((name) => span.classList.contains(name))).map((span) => span.textContent) };
		}

		return runs;
	});
	assert.equal(new Set(Object.values(runs).map((run) => run.classes.join(' '))).size, 3);
	assert.ok(runs.keyword.texts.includes('subgraph'), `the keyword runs are ${JSON.stringify(runs.keyword.texts)}`);
	assert.ok(runs.operator.texts.includes('-->'), `the operator runs are ${JSON.stringify(runs.operator.texts)}`);
	assert.ok(runs.string.texts.includes('"Paid?"'), `the string runs are ${JSON.stringify(runs.string.texts)}`);
});

test('typing into the editor redraws the diagram beside it', async () => {
	const diagram = await element(editorCase);
	await diagram.evaluate((element) => element.scrollIntoView({ block: 'center' }));
	assert.equal(await diagram.evaluate((element) => element.shadowRoot.querySelector('.canvas > g > svg > svg [data-id="Home"]')), null);

	await putCursorAtEnd();
	await page.keyboard.type('  Door --> Home[Home]');
	await page.waitForFunction((element) => element.shadowRoot.querySelector('.canvas > g > svg > svg [data-id="Home"][id]') !== null, { timeout: 10_000 }, diagram);
	const shown = await page.evaluate(() => ({
		doc: window.stmEditorView.state.doc.toString(),
		source: document.querySelector(`#editor stm-diagram`).source,
		marks: document.querySelectorAll('#editor .cm-lintRange').length,
	}));
	assert.ok(shown.doc.endsWith('\n  Door --> Home[Home]'), JSON.stringify(shown.doc));
	assert.equal(shown.source, shown.doc);
	assert.equal(shown.marks, 0);
});

test('a token the render refuses is marked in the editor over the extent of its diagnostic, and undo clears the mark', async () => {
	const diagram = await element(editorCase);
	await diagram.evaluate((element) => {
		element.stmErrors = [];
		element.addEventListener('stm-render-error', (event) => element.stmErrors.push(event.detail));
	});
	await putCursorAtEnd();
	await page.keyboard.type(refusedTyping);
	await page.waitForSelector('#editor .cm-lintRange-error', { timeout: 10_000 });
	const marked = await page.evaluate(() => {
		const source = window.stmEditorView.state.doc.toString();
		const element = document.querySelector('#editor stm-diagram');
		const [diagnostic] = element.stmErrors.at(-1).diagnostics;
		return {
			source,
			drawn: element.source,
			diagnostic,
			range: window.stmEditor.diagnosticRange(source, diagnostic),
			text: [...document.querySelectorAll('#editor .cm-lintRange-error')].map((span) => span.textContent).join(''),
			gutter: document.querySelectorAll('#editor .cm-lint-marker-error').length,
		};
	});
	assert.equal(marked.drawn, marked.source);
	assert.equal(marked.diagnostic.severity, 'error');
	assert.ok(marked.diagnostic.length > 0, JSON.stringify(marked.diagnostic));
	assert.equal(marked.range.to - marked.range.from, marked.diagnostic.length);
	assert.equal(marked.text, marked.source.slice(marked.range.from, marked.range.to));
	assert.equal(marked.text, refusedToken);
	assert.equal(marked.gutter, 1);

	await page.keyboard.down(modifier);
	await page.keyboard.press('KeyZ');
	await page.keyboard.up(modifier);
	await page.waitForFunction(
		(element) => element.source === window.stmEditorView.state.doc.toString() && document.querySelector('#editor .cm-lintRange') === null,
		{ timeout: 10_000 },
		diagram,
	);
	assert.ok((await page.evaluate(() => window.stmEditorView.state.doc.toString())).endsWith('\n  Door --> Home[Home]'));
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

test('an animated diagram plays when it comes into view, and pauses, seeks and steps through the controller', async () => {
	// A diagram below the fold shows its final state until it is scrolled into view.
	const source = cases.find((c) => c.id === requestFlowCase).source;
	const diagram = await page.evaluateHandle(async (text) => {
		const e = document.createElement('stm-diagram');
		e.style.marginTop = '300vh';
		e.source = text;
		const drawn = new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		document.body.append(e);
		await drawn;
		await new Promise((resolve) => setTimeout(resolve, 100));
		return e;
	}, source);
	const start = await diagram.evaluate((e) => ({ ...e.controller.animation, time: e.controller.time, duration: e.controller.duration, steps: e.controller.steps.map((s) => s.label) }));
	assert.equal(start.playing, false);
	assert.equal(start.time, start.duration);
	assert.equal(start.stepCount, 7);
	assert.equal(start.step, 6);

	const events = await diagram.evaluate(
		(e) =>
			new Promise((resolve) => {
				const seen = [];
				for (const type of ['stm-playstatechange', 'stm-stepchange', 'stm-animationchange']) {
					e.addEventListener(type, (event) => seen.push([type, event.detail.playing, event.detail.step]));
				}

				e.addEventListener('stm-playstatechange', () => setTimeout(() => resolve(seen), 50), { once: true });
				e.scrollIntoView({ block: 'center' });
			}),
	);
	assert.deepEqual(events[0], ['stm-stepchange', true, 0]);
	assert.deepEqual(events[1], ['stm-playstatechange', true, 0]);

	const played = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const first = c.time;
		await new Promise((resolve) => setTimeout(resolve, 200));
		const later = c.time;
		c.pause();
		const paused = c.time;
		await new Promise((resolve) => setTimeout(resolve, 100));
		return { first, later, paused, after: c.time, playing: c.animation.playing };
	});
	assert.ok(played.later > played.first, `the time went from ${played.first} to ${played.later}`);
	assert.equal(played.playing, false);
	assert.equal(played.after, played.paused);

	// Next and previous show each step's end in order, and the drawing is the frame at that time.
	const walked = await diagram.evaluate((e) => {
		const c = e.controller;
		const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
		const opacity = (id) => {
			let value = 1;
			for (let node = drawn.querySelector(`[data-id="${id}"]`); node && node !== drawn; node = node.parentElement) {
				value *= Number(getComputedStyle(node).opacity);
			}

			return value;
		};
		const frames = () => drawn.getAnimations({ subtree: true }).filter((a) => a.animationName?.startsWith(`${drawn.id}-stm-anim-`));
		const at = () => ({
			step: c.animation.step,
			caption: c.animation.caption,
			time: c.time,
			client: opacity('Client'),
			api: opacity('API'),
			onTime: frames().every((a) => Math.abs(a.currentTime - (c.time * 1000 + a.effect.getTiming().delay)) < 1e-6 && a.playState === 'paused'),
			animations: frames().length,
		});
		c.seek(0);
		const zero = at();
		const forward = [];
		while (c.nextStep()) forward.push(at());
		const backward = [];
		while (c.previousStep()) backward.push(at());
		c.goToStep(3);
		const fourth = at();
		c.seek(1e9);
		return { zero, forward, backward, fourth, end: at(), ends: c.steps.map((s) => s.end), next: c.nextStep(), canGoNext: c.animation.canGoNext };
	});
	assert.equal(walked.zero.time, 0);
	assert.ok(walked.zero.client < 1e-6, `Client's opacity at 0 is ${walked.zero.client}`);
	assert.deepEqual(walked.forward.map((f) => f.step), [0, 1, 2, 3, 4, 5, 6]);
	assert.deepEqual(walked.forward.map((f) => f.time), walked.ends);
	assert.ok(walked.forward.every((f) => f.onTime && f.animations > 0), 'each animation of the drawing is paused at the time shown');
	assert.ok(walked.forward[0].client > 1 - 1e-6 && walked.forward[0].api < 1e-6, `after step 1, Client's opacity is ${walked.forward[0].client} and API's ${walked.forward[0].api}`);
	assert.ok(walked.forward[1].api > 1 - 1e-6, `after step 2, API's opacity is ${walked.forward[1].api}`);
	assert.equal(walked.forward[1].caption, 'Step 2 of 7: Browser → API gateway · The browser posts the login form');
	assert.deepEqual(walked.backward.map((f) => f.step), [5, 4, 3, 2, 1, 0]);
	assert.equal(walked.fourth.time, walked.ends[3]);
	assert.equal(walked.end.time, walked.ends[6]);
	assert.equal(walked.next, false);
	assert.equal(walked.canGoNext, false);
	await diagram.evaluate((e) => e.remove());
});

test('with reduced motion, play jumps from step end to step end', async () => {
	const diagram = await element(requestFlowCase);
	const times = await diagram.evaluate(async (e) => {
		const c = e.controller;
		e.scrollIntoView({ block: 'center' });
		c.seek(0);
		c.setReducedMotion(true);
		const ends = new Set(c.steps.map((s) => s.end));
		const seen = [];
		c.play();
		const until = performance.now() + 2200;
		while (performance.now() < until) {
			seen.push(c.time);
			await new Promise((resolve) => requestAnimationFrame(resolve));
		}

		c.pause();
		const reduced = c.animation.reducedMotion;
		c.setReducedMotion(null);
		return { offEnds: seen.filter((t) => !ends.has(t)), distinct: [...new Set(seen)], reduced, after: c.animation.reducedMotion };
	});
	assert.deepEqual(times.offEnds, []);
	assert.ok(times.distinct.length >= 2, `it showed the step ends ${times.distinct}`);
	assert.equal(times.reduced, true);
	assert.equal(times.after, false);
});

test('the autoplay attribute set to false starts a diagram paused at its final state', async () => {
	const source = cases.find((c) => c.id === flowCase).source;
	const result = await page.evaluate(async (text) => {
		const e = document.createElement('stm-diagram');
		e.setAttribute('autoplay', 'false');
		e.source = text;
		const drawn = new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		document.body.prepend(e);
		await drawn;
		await new Promise((resolve) => setTimeout(resolve, 200));
		const state = { playing: e.controller.animation.playing, time: e.controller.time, duration: e.controller.duration };
		e.remove();
		return state;
	}, source);
	assert.equal(result.playing, false);
	assert.equal(result.time, result.duration);
});

test('another ending draws its steps and keeps the playback among the steps every ending shares', async () => {
	const diagram = await element(endingsCase);
	const result = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const drawn = () => new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		const endings = c.endings.map((x) => x.name);
		const first = { ending: c.animation.ending, steps: c.steps.map((s) => s.label) };
		c.goToStep(0);
		const next = drawn();
		e.ending = endings[1];
		await next;
		const second = { ending: c.animation.ending, steps: c.steps.map((s) => s.label), time: c.time, playing: c.animation.playing };
		c.seek(1e9);
		const back = drawn();
		e.ending = null;
		await back;
		return { endings, first, second, shared: c.endings[1].begin, last: { ending: c.animation.ending, time: c.time, duration: c.duration } };
	});
	assert.deepEqual(result.endings, ['Happy path', 'API 1 times out']);
	assert.equal(result.first.ending, 'Happy path');
	assert.equal(result.second.ending, 'API 1 times out');
	assert.notDeepEqual(result.second.steps, result.first.steps);
	assert.equal(result.second.time, result.shared);
	assert.equal(result.second.playing, false);
	assert.equal(result.last.ending, 'Happy path');
	assert.equal(result.last.time, result.last.duration);
});

test('a mockup with states opens on its first, and the state attribute and all-states flip it', async () => {
	const diagram = await element(statesCase);
	const first = results[statesCase];
	assert.ok(first.ok);
	const result = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const drawn = () => new Promise((resolve) => e.addEventListener('stm-render', (event) => resolve(event.detail), { once: true }));
		const open = { states: [...c.states], state: c.state };
		let next = drawn();
		e.setAttribute('state', 'List');
		const list = await next;
		next = drawn();
		e.allStates = true;
		e.removeAttribute('state');
		const all = await next;
		next = drawn();
		e.allStates = false;
		const again = await next;
		const failed = new Promise((resolve) => e.addEventListener('stm-render-error', (event) => resolve(event.detail.message), { once: true }));
		e.state = 'Nope';
		const message = await failed;
		next = drawn();
		e.state = undefined;
		await next;
		return { open, list: { state: list.state, svg: list.svg }, all: { state: all.state, svg: all.svg }, again: again.svg, message, width: c.diagramBounds.width };
	});
	assert.deepEqual(result.open, { states: ['Empty', 'List', 'In Review'], state: 'Empty' });
	assert.equal(result.list.state, 'List');
	assert.notEqual(result.list.svg, first.svg);
	assert.ok(result.list.svg.includes('Two plans') && !first.svg.includes('Two plans'));
	assert.equal(result.all.state, null);
	assert.ok(result.all.svg.includes('In Review') && result.all.svg.includes('No plans yet'));
	assert.equal(result.again, first.svg);
	assert.ok(result.message.includes('Nope'), result.message);
	assert.equal(result.width, 360);
});

test('the look attribute draws the diagram in that look, and a look the renderer lacks is an error', async () => {
	const source = cases.find((c) => c.path.includes('/flowchart/')).source;
	const result = await page.evaluate(async (text) => {
		const e = document.createElement('stm-diagram');
		const drawn = () => new Promise((resolve) => e.addEventListener('stm-render', (event) => resolve(event.detail.svg), { once: true }));
		e.source = text;
		let next = drawn();
		document.body.prepend(e);
		const plain = await next;
		next = drawn();
		e.setAttribute('look', 'midnight');
		const midnight = await next;
		const failed = new Promise((resolve) => e.addEventListener('stm-render-error', (event) => resolve(event.detail.message), { once: true }));
		e.look = 'no-such-look';
		const message = await failed;
		next = drawn();
		e.look = undefined;
		e.removeAttribute('look');
		const again = await next;
		e.remove();
		return { changed: midnight !== plain, back: again === plain, message };
	}, source);
	assert.equal(result.changed, true);
	assert.equal(result.back, true);
	assert.ok(result.message.length > 0);
});

test('a loader is asked once for the icons a diagram lacks, and a set added later draws the rest', async () => {
	const source = "flowchart LR\n  A@{ icon: 'sample:star', label: 'Star' } --> B@{ icon: 'sample:nope', label: 'None' }\n  B --> C@{ icon: 'late:dot', label: 'Late' }\n";
	const set = JSON.parse(readFileSync(join(here, 'icons.json'), 'utf8'));
	const result = await page.evaluate(
		async (text, icons) => {
			const { StmRenderer } = window.stmViewer;
			const renderer = new StmRenderer(new Worker(new URL('./worker.js', location.href), { type: 'module' }));
			const asked = [];
			renderer.icons.use((prefix, names) => {
				asked.push([prefix, [...names].sort()]);
				return prefix === 'sample' ? icons : null;
			});
			const make = () => {
				const e = document.createElement('stm-diagram');
				e.renderer = renderer;
				e.source = text;
				return e;
			};
			const drawn = (e) => new Promise((resolve) => e.addEventListener('stm-render', (event) => resolve(event.detail), { once: true }));
			const one = make();
			let next = drawn(one);
			document.body.prepend(one);
			const first = await next;
			const two = make();
			next = drawn(two);
			document.body.prepend(two);
			const second = await next;
			const askedBefore = asked.length;
			// A set added after the drawing draws the diagrams that lacked an icon again.
			const again = Promise.all([drawn(one), drawn(two)]);
			await renderer.icons.add({ prefix: 'late', width: 24, height: 24, icons: { dot: { body: '<circle cx="12" cy="12" r="7.5"/>' } } });
			const [third] = await again;
			one.remove();
			two.remove();
			renderer.terminate();
			return { asked, askedBefore, first: first.svg, second: second.svg, third: third.svg, warnings: third.diagnostics.length };
		},
		source,
		set,
	);
	assert.deepEqual(result.asked.slice(0, 2), [
		['late', ['dot']],
		['sample', ['nope', 'star']],
	].sort((a, b) => (result.asked[0][0] === a[0] ? -1 : 1)));
	assert.equal(result.askedBefore, 2, 'the second diagram asks no loader for names that were asked for');
	assert.ok(result.first.includes('M12 2l2.9 6.6'), 'the first drawing has the icon the loader gave');
	assert.equal(result.second, result.first);
	assert.ok(!result.first.includes('r="7.5"') && result.third.includes('r="7.5"'), 'the set added later is drawn');
	assert.ok(result.asked.length > result.askedBefore, 'a new set or loader lets the names no loader had be asked for again');
});

test('the icons attribute fetches a set once for each prefix a diagram names', async () => {
	const requests = [];
	const listen = (request) => {
		if (request.url().includes('/icon-sets/')) requests.push(new URL(request.url()).pathname + new URL(request.url()).search);
	};
	page.on('request', listen);
	const svg = await page.evaluate(async () => {
		const { StmRenderer } = window.stmViewer;
		const renderer = new StmRenderer(new Worker(new URL('./worker.js', location.href), { type: 'module' }));
		const draw = async (text) => {
			const e = document.createElement('stm-diagram');
			e.renderer = renderer;
			e.setAttribute('icons', './icon-sets/{prefix}.json?icons={names}');
			e.source = text;
			const drawn = new Promise((resolve) => e.addEventListener('stm-render', (event) => resolve(event.detail.svg), { once: true }));
			document.body.prepend(e);
			const result = await drawn;
			e.remove();
			return result;
		};
		const first = await draw("flowchart LR\n  A@{ icon: 'sample:cube', label: 'Cube' } --> B@{ icon: 'absent:thing', label: 'None' }\n");
		await draw("flowchart LR\n  A@{ icon: 'sample:cube', label: 'Cube' } --> B@{ icon: 'absent:thing', label: 'None' }\n");
		renderer.terminate();
		return first;
	});
	page.off('request', listen);
	assert.deepEqual(requests.sort(), ['/icon-sets/absent.json?icons=thing', '/icon-sets/sample.json?icons=cube']);
	assert.ok(svg.includes('M12 2l9 5v10l-9 5-9-5V7z'));
});

test('a click on a group title opens the group in place, and a second click closes it and puts the camera back', async () => {
	const diagram = await element(shopCase);
	await diagram.evaluate((e) => e.scrollIntoView({ block: 'center' }));
	const open = await diagram.evaluate((e) => ({ groups: e.controller.groups.map((g) => [g.id, g.collapsed]), closed: [...e.controller.closedGroups] }));
	// The source closes Ordering and Platform with view: collapsed.
	assert.deepEqual(open.closed, ['ordering', 'platform']);
	assert.equal(open.groups.length, 6);

	const title = (id) =>
		diagram.evaluate((e, group) => {
			const node = e.shadowRoot.querySelector(`[data-stm-group="${group}"]`);
			const box = node.getBoundingClientRect();
			return { x: box.left + box.width / 2, y: box.top + box.height / 2, expanded: node.getAttribute('aria-expanded'), role: node.getAttribute('role') };
		}, id);
	const settle = () => atRest(diagram);

	const before = await title('ordering');
	assert.equal(before.expanded, 'false');
	assert.equal(before.role, 'button');
	const camera = (await state(diagram)).camera;
	let next = await groupsChange(diagram);
	await page.mouse.click(before.x, before.y);
	const opened = await next();
	assert.equal(opened.group, 'ordering');
	assert.deepEqual(opened.closed, ['platform']);
	await settle();
	const after = await title('ordering');
	assert.equal(after.expanded, 'true');
	// The title of the opened group is where the closed group's label was, unless the camera had to bring it into view.
	const moved = await diagram.evaluate((e) => e.controller.camera.scale);
	if (moved === camera.scale) {
		const frame = await diagram.evaluate((e) => {
			const host = e.getBoundingClientRect();
			const box = e.shadowRoot.querySelector('g.cluster[data-id="ordering"] > rect').getBoundingClientRect();
			return { left: box.left - host.left, top: box.top - host.top, right: host.right - box.right, bottom: host.bottom - box.bottom };
		});
		assert.ok(Math.min(frame.left, frame.top, frame.right, frame.bottom) >= 23, `the opened group is in view with its padding: ${JSON.stringify(frame)}`);
	}

	next = await groupsChange(diagram);
	await page.mouse.click(after.x, after.y);
	const closed = await next();
	assert.deepEqual(closed.closed, ['ordering', 'platform']);
	await settle();
	const back = await title('ordering');
	assert.ok(Math.abs(back.x - before.x) <= 1 && Math.abs(back.y - before.y) <= 1, `the title went from ${JSON.stringify(before)} to ${JSON.stringify(back)}`);
	const restored = (await state(diagram)).camera;
	assert.ok(Math.abs(restored.scale - camera.scale) < 1e-9, `the scale went from ${camera.scale} to ${restored.scale}`);
});

test('a diagram that plays in the title and the notes of its comments finds the same elements, keeps its title still and closes a group', async () => {
	const diagram = await element(gardenCase);
	await diagram.evaluate((e) => e.scrollIntoView({ block: 'center' }));
	const walked = await diagram.evaluate((e) => {
		const c = e.controller;
		const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
		const host = e.getBoundingClientRect();
		const middle = (element) => {
			const box = element.getBoundingClientRect();
			return { x: box.left + box.width / 2 - host.left, y: box.top + box.height / 2 - host.top };
		};
		const title = [...drawn.querySelectorAll('.stm-frame text')].find((text) => text.textContent === 'What the garden gave');
		const node = (id) => drawn.querySelector(`g.node[data-id="${id}"]`);
		const at = () => ({ title: middle(title), opacity: Number(getComputedStyle(title).opacity), gate: middle(node('gate')), width: node('gate').getBoundingClientRect().width });
		c.pause();
		const steps = c.steps.map((_, i) => {
			c.goToStep(i);
			return at();
		});
		return { steps, found: ['beds', 'gate', 'shelf', 'kitchen'].map((id) => [node(id).id, c.idAt(middle(node(id)))]) };
	});
	assert.equal(walked.steps.length, 3);
	for (const step of walked.steps) {
		assert.ok(Math.abs(step.title.x - walked.steps[0].title.x) < 0.01 && Math.abs(step.title.y - walked.steps[0].title.y) < 0.01, `the title moved: ${JSON.stringify(walked.steps)}`);
		assert.equal(step.opacity, 1);
	}
	assert.ok(walked.steps[1].width > walked.steps[0].width * 1.1, `the close focus draws the gate larger: ${JSON.stringify(walked.steps)}`);
	for (const [id, found] of walked.found) {
		assert.equal(found, id);
	}

	const title = () =>
		diagram.evaluate((e) => {
			const box = e.shadowRoot.querySelector('[data-stm-group="store"]').getBoundingClientRect();
			return { x: box.left + box.width / 2, y: box.top + box.height / 2 };
		});
	for (const closed of [['store'], []]) {
		const next = await groupsChange(diagram);
		const at = await title();
		await page.mouse.click(at.x, at.y);
		assert.deepEqual((await next()).closed, closed);
		await atRest(diagram);
		const words = await diagram.evaluate((e) => [...e.shadowRoot.querySelectorAll('.stm-frame text')].map((text) => text.textContent));
		assert.ok(words.includes('What the garden gave') && words.includes('Source: The garden book'), `the frame says ${JSON.stringify(words)}`);
	}
});

test("a click in an open group's frame away from its nodes closes it, and a click on a node inside it does not", async () => {
	const diagram = await element(shopCase);
	await diagram.evaluate(async (e) => {
		e.scrollIntoView({ block: 'center' });
		const drawn = new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		if (e.controller.openAllGroups()) {
			await drawn;
		}
		await e.controller.fit();
	});
	await atRest(diagram);
	const places = await diagram.evaluate((e) => {
		const host = e.getBoundingClientRect();
		const frame = e.shadowRoot.querySelector('g.cluster[data-id="ordering"] > rect').getBoundingClientRect();
		const area = (box) => box.width * box.height;
		const inside = (box, x, y) => x >= box.left && x <= box.right && y >= box.top && y <= box.bottom;
		const nodes = [...e.shadowRoot.querySelectorAll('g.node[data-id]')].map((n) => n.getBoundingClientRect());
		const frames = [...e.shadowRoot.querySelectorAll('g.cluster[data-id] > rect')].map((r) => r.getBoundingClientRect()).filter((box) => area(box) < area(frame));
		const node = nodes.find((box) => inside(frame, box.left + box.width / 2, box.top + box.height / 2) && !frames.some((f) => inside(f, box.left + box.width / 2, box.top + box.height / 2)));
		let empty = null;
		for (let y = frame.bottom - 3; empty === null && y > frame.top; y -= 4) {
			for (let x = frame.left + 3; x < frame.right; x += 4) {
				const visible = x > host.left && x < host.right && y > host.top && y < host.bottom;
				if (visible && ![...nodes, ...frames].some((box) => inside(box, x, y))) {
					empty = { x, y };
					break;
				}
			}
		}

		return { node: node === undefined ? null : { x: node.left + node.width / 2, y: node.top + node.height / 2 }, empty, closed: [...e.controller.closedGroups] };
	});
	assert.deepEqual(places.closed, []);
	assert.ok(places.node !== null, 'ordering holds a node of its own');
	assert.ok(places.empty !== null, 'ordering has room away from its nodes');

	await diagram.evaluate((e) => {
		e.stmChanges = 0;
		e.stmCountChange = () => e.stmChanges++;
		e.addEventListener('stm-groupschange', e.stmCountChange);
	});
	await page.mouse.click(places.node.x, places.node.y);
	await new Promise((resolve) => setTimeout(resolve, 300));
	const kept = await diagram.evaluate((e) => {
		e.removeEventListener('stm-groupschange', e.stmCountChange);
		return { closed: [...e.controller.closedGroups], changes: e.stmChanges };
	});
	assert.deepEqual(kept, { closed: [], changes: 0 });

	const next = await groupsChange(diagram);
	await page.mouse.click(places.empty.x, places.empty.y);
	const closed = await next();
	assert.equal(closed.group, 'ordering');
	assert.deepEqual(closed.closed, ['ordering']);
	await atRest(diagram);
});

test('the title of an opened group stays under the pointer when the group fits', async () => {
	const diagram = await element(shopCase);
	const result = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const changed = () => new Promise((resolve) => e.addEventListener('stm-groupschange', (event) => resolve(event.detail), { once: true }));
		// The motion has ended and the camera has stopped.
		const rest = async () => {
			const drawn = () => e.shadowRoot.querySelector('.canvas > g > svg > svg');
			const moving = () => drawn().getAnimations({ subtree: true }).some((a) => !(a instanceof CSSAnimation) && a.playState !== 'finished' && a.playState !== 'idle') || drawn().querySelector('.stm-ghosts') !== null;
			let last = null;
			for (let still = 0; still < 3; ) {
				await new Promise((resolve) => requestAnimationFrame(resolve));
				const camera = `${c.camera.scale} ${c.camera.offsetX} ${c.camera.offsetY}`;
				still = !moving() && camera === last ? still + 1 : 0;
				last = camera;
			}
		};
		const centre = (id) => {
			const host = e.getBoundingClientRect();
			const box = e.shadowRoot.querySelector(`[data-stm-group="${id}"]`).getBoundingClientRect();
			return { x: box.left + box.width / 2 - host.left, y: box.top + box.height / 2 - host.top };
		};
		// Zoomed out far enough, every group fits in the viewer, so the camera has no reason to move.
		let next = changed();
		c.closeAllGroups();
		await next;
		await rest();
		c.zoomBy(0.4);
		const before = centre('commerce');
		const scale = c.camera.scale;
		next = changed();
		c.toggleGroup('commerce');
		const detail = await next;
		await rest();
		const after = centre('commerce');
		return { before, after, scale, scaleAfter: c.camera.scale, closed: detail.closed, shown: c.groups.filter((g) => g.parent === 'commerce').map((g) => [g.id, g.collapsed]) };
	});
	assert.equal(result.scaleAfter, result.scale);
	assert.ok(Math.abs(result.after.x - result.before.x) <= 1 && Math.abs(result.after.y - result.before.y) <= 1, `the title went from ${JSON.stringify(result.before)} to ${JSON.stringify(result.after)}`);
	// The groups inside the opened group keep their state, so after close all it opens to one level.
	assert.deepEqual(result.shown, [['catalogue', true], ['ordering', true]]);
});

test('the same closed groups give the same drawing in either order, and Enter on a title toggles its group', async () => {
	const diagram = await element(shopCase);
	const result = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const drawn = () => new Promise((resolve) => e.addEventListener('stm-render', (event) => resolve(event.detail.svg), { once: true }));
		const set = async (change) => {
			const next = drawn();
			return change() ? next : e.svg;
		};
		await set(() => c.closeAllGroups());
		await set(() => c.openGroup('edge'));
		const one = await set(() => c.openGroup('fulfilment'));
		await set(() => c.closeAllGroups());
		await set(() => c.openGroup('fulfilment'));
		const other = await set(() => c.openGroup('edge'));
		// Opening a group inside a closed group opens the groups that hold it.
		await set(() => c.openGroup('ordering'));
		const nested = [...c.closedGroups];
		const unchanged = c.openGroup('ordering');
		return { same: one === other, closed: nested, unchanged };
	});
	assert.equal(result.same, true);
	assert.deepEqual(result.closed, ['catalogue', 'platform']);
	assert.equal(result.unchanged, false);

	const focusedBefore = await diagram.evaluate((e) => {
		e.shadowRoot.querySelector('[data-stm-group="platform"]').focus();
		return e.shadowRoot.activeElement?.getAttribute('data-stm-group');
	});
	assert.equal(focusedBefore, 'platform');
	const next = await groupsChange(diagram);
	await page.keyboard.press('Enter');
	const detail = await next();
	assert.equal(detail.group, 'platform');
	assert.ok(!detail.closed.includes('platform'));
	const focused = await diagram.evaluate((e) => [e.shadowRoot.activeElement?.getAttribute('data-stm-group'), e.shadowRoot.activeElement?.getAttribute('aria-expanded')]);
	assert.deepEqual(focused, ['platform', 'true']);
});

test('a host that prevents stm-click on a group title leaves the group as it was, and the next click toggles it', async () => {
	const diagram = await element(shopCase);
	await diagram.evaluate(async (e) => {
		e.scrollIntoView({ block: 'center' });
		const drawn = () => new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		const set = async (change) => {
			const next = drawn();
			if (change()) {
				await next;
			}
		};
		// Opening catalogue opens the groups that hold it, so its closed node is drawn once it closes.
		await set(() => e.controller.openGroup('catalogue'));
		await set(() => e.controller.closeGroup('catalogue'));
		await e.controller.fit();
	});
	await atRest(diagram);
	const title = (id) =>
		diagram.evaluate((e, group) => {
			const box = e.shadowRoot.querySelector(`[data-stm-group="${group}"]`).getBoundingClientRect();
			return { x: box.left + box.width / 2, y: box.top + box.height / 2 };
		}, id);
	const before = await diagram.evaluate((e) => {
		e.stmChanges = 0;
		e.stmCountChange = () => e.stmChanges++;
		e.addEventListener('stm-groupschange', e.stmCountChange);
		e.stmPrevented = [];
		e.stmPreventClick = (event) => {
			event.preventDefault();
			e.stmPrevented.push(event.detail.id);
		};
		e.addEventListener('stm-click', e.stmPreventClick);
		return [...e.controller.closedGroups];
	});
	assert.ok(before.includes('catalogue'), `catalogue is not closed, the closed groups are ${before.join(' ')}`);

	const at = await title('catalogue');
	await page.mouse.click(at.x, at.y);
	await page.waitForFunction((element) => element.stmPrevented.length > 0, { timeout: 5000 }, diagram);
	await new Promise((resolve) => setTimeout(resolve, 300));
	const kept = await diagram.evaluate((e) => {
		e.removeEventListener('stm-click', e.stmPreventClick);
		e.removeEventListener('stm-groupschange', e.stmCountChange);
		return { closed: [...e.controller.closedGroups], changes: e.stmChanges, expanded: e.shadowRoot.querySelector('[data-stm-group="catalogue"]').getAttribute('aria-expanded') };
	});
	assert.deepEqual(kept, { closed: before, changes: 0, expanded: 'false' });

	let next = await groupsChange(diagram);
	await page.mouse.click(at.x, at.y);
	const opened = await next();
	assert.equal(opened.group, 'catalogue');
	assert.ok(!opened.closed.includes('catalogue'));
	await atRest(diagram);
	const back = await title('catalogue');
	next = await groupsChange(diagram);
	await page.mouse.click(back.x, back.y);
	assert.deepEqual((await next()).closed, before);
	await atRest(diagram);
});

test('on 104 nodes in 8 groups, the first motion of a click comes within 100 ms at the median and the motion lasts at most 300 ms', async () => {
	const diagram = await element(largeCase);
	await diagram.evaluate((e) => e.scrollIntoView({ block: 'center' }));
	const sizes = await diagram.evaluate((e) => ({ groups: e.controller.groups.length, nodes: e.controller.groups.reduce((sum, g) => sum + g.nodes, 0) }));
	assert.ok(sizes.groups >= 8 && sizes.nodes >= 100, JSON.stringify(sizes));
	// One click that is not timed lets the engine compile the layout's code, as a reader's first diagram does.
	const timings = [];
	for (const id of ['g1', 'g3', 'g5', 'g3', 'g0', 'g5', 'g1']) {
		// The camera goes to the group first, since the last click may have left its title outside the element, and the
		// title is measured once the camera is there.
		await atRest(diagram);
		const title = (e, group) => {
			const box = e.shadowRoot.querySelector(`[data-stm-group="${group}"]`).getBoundingClientRect();
			return { x: box.left + box.width / 2, y: box.top + box.height / 2 };
		};
		// zoomTo fits a closed group's small node at a scale that is slow to paint, so the scale is brought back to at
		// most 1.5 about the title, which keeps the title in view.
		await diagram.evaluate(async (e, group, titleOf) => {
			const c = e.controller;
			await c.zoomTo(`${e.shadowRoot.querySelector('.canvas > g > svg > svg').id}-${group}`);
			const scale = c.camera.scale;
			if (scale > 1.5) {
				const at = new Function(`return (${titleOf})`)()(e, group);
				const host = e.getBoundingClientRect();
				c.zoomBy(1.5 / scale, { x: at.x - host.left, y: at.y - host.top });
			}
		}, id, title.toString());
		await atRest(diagram);
		const at = await diagram.evaluate(title, id);
		const next = await groupsChange(diagram, true);
		await page.mouse.click(at.x, at.y);
		timings.push(await next().catch((error) => Promise.reject(new Error(`A click on ${id} at ${Math.round(at.x)},${Math.round(at.y)}: ${error.message}`))));
	}

	timings.shift();
	console.log(timings.map((t) => `${t.group}: first motion after ${t.latency.toFixed(1)} ms, ${t.moving} motions over ${t.longest} ms`).join('\n'));
	for (const t of timings) {
		assert.ok(t.moving > 0, `${t.group} moved nothing`);
		assert.ok(t.duration <= 300 && t.longest <= 300, `the motion of ${t.group} lasts ${t.longest} ms`);
	}

	// A busy machine can hold a click up, so the budget is held on the median of the six.
	const latencies = timings.map((t) => t.latency).sort((a, b) => a - b);
	const median = latencies[Math.floor(latencies.length / 2)];
	assert.ok(median <= 100, `the median first motion came after ${median} ms: ${latencies.map((l) => l.toFixed(1)).join(', ')}`);
});

test('with reduced motion a group opens with no motion', async () => {
	const diagram = await element(largeCase);
	await page.emulateMediaFeatures([{ name: 'prefers-reduced-motion', value: 'reduce' }]);
	const detail = await diagram.evaluate(async (e) => {
		const changed = new Promise((resolve) => e.addEventListener('stm-groupschange', (event) => resolve(event.detail), { once: true }));
		e.controller.toggleGroup('g6');
		const result = await changed;
		const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
		return { duration: result.duration, moving: drawn.getAnimations({ subtree: true }).filter((a) => !(a instanceof CSSAnimation)).length, ghosts: drawn.querySelectorAll('.stm-ghosts').length };
	});
	await page.emulateMediaFeatures([]);
	assert.deepEqual(detail, { duration: 0, moving: 0, ghosts: 0 });
});

test('a click on a row drills down two levels, a crumb and Escape go back up, and each level is .NET\'s drawing of its trail', async () => {
	const sample = cases.find((c) => c.id === plansCase);
	const diagram = await atTop(plansCase);
	await diagram.evaluate((e) => {
		e.stmClicks = [];
		e.addEventListener('stm-click', (event) => e.stmClicks.push(event.detail.drill));
	});
	await atRest(diagram);
	const top = await diagram.evaluate((e) => ({ svg: e.svg, level: e.controller.level, camera: e.controller.camera, trail: e.controller.trail }));
	assert.equal(top.trail, '');
	assert.deepEqual(top.level.crumbs.map((c) => c.text), ['Paths']);
	const dotnet = (i) => readFileSync(join(expected, sample.levels[i].file + '.svg'), 'utf8');

	const moves = [];
	const move = async (what, input) => {
		const next = await levelChange(diagram);
		await input();
		const detail = await next();
		moves.push({ what, ...detail });
		await atRest(diagram);
		return detail;
	};
	const clickPart = async (id) => {
		const at = await partCentre(diagram, id);
		await page.mouse.click(at.x, at.y);
	};

	let detail = await move('row /plans', () => clickPart(`row-${top.level.rows.findIndex((r) => r.focus === '/plans')}`));
	assert.deepEqual([detail.kind, detail.focus, detail.crumbs], ['down', '/plans', ['Paths', '/plans']]);
	assert.equal(await diagram.evaluate((e) => e.svg), dotnet(0));

	const first = await diagram.evaluate((e) => e.controller.level);
	detail = await move('row /plans/{id}', () => clickPart(`row-${first.rows.findIndex((r) => r.focus === '/plans/{id}')}`));
	assert.deepEqual([detail.kind, detail.focus, detail.crumbs], ['down', '/plans/{id}', ['Paths', '/plans', '{id}']]);
	assert.equal(await diagram.evaluate((e) => e.svg), dotnet(1));

	detail = await move('crumb /plans', () => clickPart('crumb-1'));
	assert.deepEqual([detail.kind, detail.focus], ['up', '/plans']);
	assert.equal(await diagram.evaluate((e) => e.svg), dotnet(0));

	detail = await move('Escape', () => page.keyboard.press('Escape'));
	assert.deepEqual([detail.kind, detail.focus], ['up', '']);
	const back = await diagram.evaluate((e) => ({ svg: e.svg, camera: e.controller.camera, clicks: e.stmClicks }));
	assert.equal(back.svg, top.svg);
	// Every level has the same frame, so the camera never moved.
	assert.deepEqual(cameraOf(back.camera), cameraOf(top.camera));
	assert.deepEqual(
		back.clicks.map((d) => d && [d.kind, d.focus]),
		[
			['down', '/plans'],
			['down', '/plans/{id}'],
			['up', '/plans'],
		],
	);

	console.log(moves.map((m) => `${m.what}: first motion after ${m.latency.toFixed(1)} ms, ${m.moving} motions over ${m.longest} ms`).join('\n'));
	for (const m of moves) {
		assert.ok(m.moving > 0, `${m.what} moved nothing`);
		assert.ok(m.duration <= 300 && m.longest <= 300, `the slide of ${m.what} lasts ${m.longest} ms`);
	}

	const latencies = moves.map((m) => m.latency).sort((a, b) => a - b);
	const median = latencies[Math.floor(latencies.length / 2)];
	assert.ok(median <= 100, `the median first motion came after ${median} ms: ${latencies.map((l) => l.toFixed(1)).join(', ')}`);
});

test("with the module of avro in the page's worker, a click on a field opens its type, and each level is .NET's drawing", async () => {
	const sample = cases.find((c) => c.id === avroCase);
	const diagram = await atTop(avroCase);
	await atRest(diagram);
	assert.deepEqual((await diagram.evaluate((e) => e.controller.level)).crumbs.map((c) => c.text), ['Order']);
	const click = async (focus) => {
		const next = await levelChange(diagram);
		const index = await diagram.evaluate((e, focus) => e.controller.level.rows.findIndex((r) => r.focus === focus), focus);
		const at = await partCentre(diagram, `row-${index}`);
		await page.mouse.click(at.x, at.y);
		const detail = await next();
		await atRest(diagram);
		return detail;
	};
	const dotnet = (focus) => readFileSync(join(expected, sample.levels.find((l) => l.focus === focus).file + '.svg'), 'utf8');

	let detail = await click('customer');
	assert.deepEqual([detail.kind, detail.focus, detail.crumbs], ['down', 'customer', ['Order', 'Customer']]);
	assert.equal(await diagram.evaluate((e) => e.svg), dotnet('customer'));

	await atTop(avroCase);
	await atRest(diagram);
	detail = await click('payment');
	assert.deepEqual([detail.kind, detail.focus, detail.crumbs], ['down', 'payment', ['Order', 'payment']]);
	assert.equal(await diagram.evaluate((e) => e.svg), dotnet('payment'));

	detail = await click('payment > Card');
	assert.deepEqual([detail.kind, detail.focus, detail.crumbs], ['down', 'payment > Card', ['Order', 'payment', 'Card']]);
	assert.equal(await diagram.evaluate((e) => e.svg), dotnet('payment > Card'));
});

test("in the package's own worker an Avro schema is an error that names the module to add", () => {
	const result = results[avroWithoutModuleCase];
	assert.equal(result.ok, false);
	assert.match(result.message, /the export avro of splash-the-musical\/schema-modules in JavaScript/);
	assert.deepEqual([result.diagnostics[0].line, result.diagnostics[0].column], [1, 1]);
});

test('the pager\'s arrows, PageDown and PageUp turn the page, and going up from a row of the second page shows that page again', async () => {
	const diagram = await atTop(longListsCase);
	const top = await diagram.evaluate((e) => e.controller.level);
	assert.deepEqual([top.page, top.pages], [0, 3]);

	let next = await levelChange(diagram);
	let at = await partCentre(diagram, 'page-next');
	await page.mouse.click(at.x, at.y);
	let detail = await next();
	assert.deepEqual([detail.kind, detail.focus, detail.page], ['next-page', '', 1]);
	await atRest(diagram);

	next = await levelChange(diagram);
	await page.keyboard.press('PageDown');
	detail = await next();
	assert.deepEqual([detail.kind, detail.page], ['next-page', 2]);
	assert.equal(await diagram.evaluate((e) => e.controller.hasNextPage), false);
	await atRest(diagram);

	next = await levelChange(diagram);
	await page.keyboard.press('PageUp');
	detail = await next();
	assert.deepEqual([detail.kind, detail.page], ['previous-page', 1]);
	await atRest(diagram);

	// A row of the second page, which has the same index in level.rows on every page.
	const row = top.rowsPerPage;
	next = await levelChange(diagram);
	at = await partCentre(diagram, `row-${row}`);
	await page.mouse.click(at.x, at.y);
	detail = await next();
	assert.deepEqual([detail.kind, detail.focus], ['down', top.rows[row].focus]);
	await atRest(diagram);

	next = await levelChange(diagram);
	await page.keyboard.press('Backspace');
	detail = await next();
	assert.deepEqual([detail.kind, detail.focus, detail.page], ['up', '', 1]);
	await atRest(diagram);
});

test('Enter on a focused row drills in, and going up gives the focus back to that row', async () => {
	const diagram = await atTop(plansCase);
	const { id, focus } = await diagram.evaluate((e) => {
		const level = e.controller.level;
		const part = e.shadowRoot.getElementById(`${level.svgId}-row-1`);
		part.focus();
		return { id: e.shadowRoot.activeElement?.id, focus: level.rows[1].focus };
	});
	assert.ok(id?.endsWith('-row-1'), `the focused part is ${id}`);
	let next = await levelChange(diagram);
	await page.keyboard.press('Enter');
	let detail = await next();
	assert.deepEqual([detail.kind, detail.focus], ['down', focus]);
	await atRest(diagram);
	const inside = await diagram.evaluate((e) => [e.shadowRoot.activeElement?.getAttribute('role'), e.shadowRoot.activeElement?.id]);
	assert.equal(inside[0], 'button');
	assert.ok(inside[1]?.includes('-row-'), `the focused part is ${inside[1]}`);

	next = await levelChange(diagram);
	await page.keyboard.press('Escape');
	detail = await next();
	assert.deepEqual([detail.kind, detail.focus], ['up', '']);
	await atRest(diagram);
	assert.equal(await diagram.evaluate((e) => e.shadowRoot.activeElement?.id), id);
});

test('a host that prevents stm-click on a row stays on its level, and the controller moves by a trail and up', async () => {
	const diagram = await atTop(plansCase);
	await diagram.evaluate((e) => {
		e.stmChanges = 0;
		e.stmCountChange = () => e.stmChanges++;
		e.addEventListener('stm-levelchange', e.stmCountChange);
		e.stmPrevented = [];
		e.stmPreventClick = (event) => {
			event.preventDefault();
			e.stmPrevented.push(event.detail.drill);
		};
		e.addEventListener('stm-click', e.stmPreventClick);
	});
	const at = await partCentre(diagram, 'row-0');
	await page.mouse.click(at.x, at.y);
	await page.waitForFunction((element) => element.stmPrevented.length > 0, { timeout: 5000 }, diagram);
	await new Promise((resolve) => setTimeout(resolve, 300));
	const prevented = await diagram.evaluate((e) => {
		e.removeEventListener('stm-click', e.stmPreventClick);
		e.removeEventListener('stm-levelchange', e.stmCountChange);
		return { changes: e.stmChanges, trail: e.controller.trail, drill: e.stmPrevented[0] };
	});
	assert.deepEqual(prevented, { changes: 0, trail: '', drill: { kind: 'down', focus: '/plans', page: 0, filter: null, depth: 1 } });

	const result = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const changed = () => new Promise((resolve) => e.addEventListener('stm-levelchange', (event) => resolve(event.detail), { once: true }));
		let next = changed();
		const set = c.setTrail('/plans/{id}');
		const down = await next;
		next = changed();
		const up = c.goUp();
		const upDetail = await next;
		next = changed();
		c.setTrail('');
		const top = await next;
		return {
			set,
			down: [down.move.kind, down.level.focus, down.level.crumbs.length],
			up,
			upDetail: [upDetail.move.kind, upDetail.level.focus],
			top: [top.move.kind, top.level.focus],
			unchanged: c.setTrail(''),
			atTop: c.goUp(),
		};
	});
	assert.deepEqual(result, {
		set: true,
		down: ['down', '/plans/{id}', 3],
		up: true,
		upDetail: ['up', '/plans'],
		top: ['up', ''],
		unchanged: false,
		atTop: false,
	});
	await atRest(diagram);
});

test('with reduced motion a row drills in with no motion', async () => {
	const diagram = await atTop(plansCase);
	await page.emulateMediaFeatures([{ name: 'prefers-reduced-motion', value: 'reduce' }]);
	const detail = await diagram.evaluate(async (e) => {
		const changed = (resolveWith) => new Promise((resolve) => e.addEventListener('stm-levelchange', (event) => resolve(resolveWith(event.detail)), { once: true }));
		const measure = (d) => {
			const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
			return { duration: d.duration, moving: drawn.getAnimations({ subtree: true }).filter((a) => !(a instanceof CSSAnimation)).length, ghosts: drawn.querySelectorAll('.stm-drill-ghosts').length };
		};
		let next = changed(measure);
		e.controller.openRow(0);
		const down = await next;
		next = changed(measure);
		e.controller.goUp();
		return [down, await next];
	});
	await page.emulateMediaFeatures([]);
	assert.deepEqual(detail, [
		{ duration: 0, moving: 0, ghosts: 0 },
		{ duration: 0, moving: 0, ghosts: 0 },
	]);
});

test('a click on + and – opens and closes rows in place, each drawing is .NET\'s of the same open rows, and the camera stays', async () => {
	const diagram = await atRoot(smallDataCase);
	const start = await outlineOf(diagram);
	assert.deepEqual(start.openRows, ['address', 'till']);
	assert.equal(start.svg, dotnetOutline(smallDataCase, '', ['address', 'till']));
	const moves = [];
	for (const [kind, trail, openRows] of [
		['close-row', 'till', ['address']],
		['close-row', 'address', []],
		['open-row', 'till', ['till']],
		['close-row', 'till', []],
		['open-row', 'address', ['address']],
		['open-row', 'till', ['address', 'till']],
	]) {
		const before = await outlineOf(diagram);
		const next = await levelChange(diagram);
		await clickRow(diagram, trail);
		const detail = await next();
		moves.push({ what: `${kind} ${trail}`, ...detail });
		assert.deepEqual([detail.kind, detail.row, detail.focus], [kind, trail, '']);
		await atRest(diagram);
		const after = await outlineOf(diagram);
		assert.deepEqual(after.openRows, openRows);
		assert.equal(after.svg, dotnetOutline(smallDataCase, '', openRows));
		assert.deepEqual(after.camera, start.camera);
		assert.deepEqual(after.leftovers, { ghosts: 0, motions: 0, overflowing: false });

		// The rows under the one clicked are lower after it opens, by the rows it shows, at the same size.
		const row = before.rows.find((r) => r.trail === trail);
		const opened = (kind === 'open-row' ? after : before).rows.filter((r) => r.trail.startsWith(`${trail} > `)).length;
		assert.ok(opened > 0);
		assert.equal(after.height - before.height, (kind === 'open-row' ? 1 : -1) * opened * row.box.height);
		const expanded = await diagram.evaluate((e, t) => {
			const outline = e.controller.level.outline;
			return e.shadowRoot.getElementById(outline.rows.find((r) => r.trail === t).id).getAttribute('aria-expanded');
		}, trail);
		assert.equal(expanded, String(kind === 'open-row'));
	}

	console.log(moves.map((m) => `${m.what}: first motion after ${m.latency.toFixed(1)} ms, ${m.moving} motions over ${m.longest} ms`).join('\n'));
	for (const m of moves) {
		assert.ok(m.moving > 0, `${m.what} moved nothing`);
		assert.ok(m.duration > 0 && m.duration <= 300 && m.longest <= 300, `the motion of ${m.what} lasts ${m.longest} ms`);
	}

	const latencies = moves.map((m) => m.latency).sort((a, b) => a - b);
	const median = latencies[Math.floor(latencies.length / 2)];
	assert.ok(median <= 100, `the median first motion came after ${median} ms: ${latencies.map((l) => l.toFixed(1)).join(', ')}`);
});

test('a row that opens leaves a camera the reader zoomed past the limits of a pan where it is', async () => {
	const diagram = await atRoot(smallDataCase);
	const zoomed = await diagram.evaluate((e) => {
		// A zoom out about a corner leaves the drawing off the middle, where a pan would be held back.
		e.controller.zoomBy(0.3, { x: 0, y: 0 });
		const c = e.controller.camera;
		return { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY };
	});
	const next = await levelChange(diagram);
	assert.equal(await diagram.evaluate((e) => e.controller.closeInPlace('till')), true);
	await next();
	await atRest(diagram);
	assert.deepEqual((await outlineOf(diagram)).camera, zoomed);
	await diagram.evaluate((e) => e.controller.fit());
});

test('the rows a motion draws move from their old place to their new one inside the frame, and the rows above it are still', async () => {
	const diagram = await atRoot(smallDataCase);
	// The motion is held at its start and at its end, where its rows are where the two drawings have them.
	const held = await diagram.evaluate(async (e) => {
		const rowsAt = (root) =>
			[...root.querySelectorAll('.stm-level-row')]
				.filter((row) => getComputedStyle(row).visibility === 'visible')
				.map((row) => ({ name: row.querySelector('.stm-level-name').textContent, y: row.getBoundingClientRect().y }));
		const place = (rows, name) => rows.find((row) => row.name === name).y;
		const drawing = () => e.shadowRoot.querySelector('.canvas > g > svg > svg');
		const before = rowsAt(drawing());
		const frameBefore = drawing().querySelector('.stm-level-frame').getBoundingClientRect().height;
		const seen = await new Promise((resolve) => {
			e.addEventListener(
				'stm-levelchange',
				() => {
					const drawn = drawing();
					const motions = drawn.getAnimations({ subtree: true }).filter((a) => !(a instanceof CSSAnimation));
					const at = (time) => {
						for (const motion of motions) {
							motion.pause();
							motion.currentTime = time;
						}
						const clips = [...drawn.querySelectorAll('.stm-drill-ghosts > g > g')];
						return {
							bands: clips.map((band) => ({ rows: rowsAt(band), opacity: Number(getComputedStyle(band).opacity) })),
							own: rowsAt(drawn.querySelector(':scope > .stm-level')).map((row) => row.name),
							frame: drawn.querySelector(':scope > .stm-level .stm-level-frame').getBoundingClientRect().height,
							overflow: getComputedStyle(drawn).overflow,
						};
					};
					resolve({ start: at(0), end: at(250) });
				},
				{ once: true },
			);
			e.controller.closeInPlace('address');
		});
		await new Promise((resolve) => setTimeout(resolve, 400));
		const after = rowsAt(drawing());
		const frameAfter = drawing().querySelector('.stm-level-frame').getBoundingClientRect().height;
		const band = (at) => at.bands.at(-1).rows;
		return {
			start: [place(band(seen.start), 'till'), place(before, 'till')],
			end: [place(band(seen.end), 'till'), place(after, 'till')],
			frames: [seen.start.frame, frameBefore, seen.end.frame, frameAfter],
			leaving: [seen.start.bands[0].opacity, seen.end.bands[0].opacity],
			own: seen.start.own,
			overflow: seen.start.overflow,
			overflowAfter: getComputedStyle(drawing()).overflow,
		};
	});
	const close = ([a, b]) => assert.ok(Math.abs(a - b) < 0.1, `${a} is not ${b}`);
	close(held.start);
	close(held.end);
	close(held.frames.slice(0, 2));
	close(held.frames.slice(2));
	assert.ok(held.frames[0] > held.frames[2]);
	assert.deepEqual(held.leaving, [1, 0]);
	assert.deepEqual(held.own, ['address']);
	assert.deepEqual([held.overflow, held.overflowAfter], ['visible', 'hidden']);
});

test('a click on the … row of a cut list makes the list the top, and Escape goes back to the outline with the same rows open', async () => {
	const diagram = await atRoot(ordersDataCase, []);
	const start = await outlineOf(diagram);
	assert.equal(start.svg, dotnetOutline(ordersDataCase, '', []));
	for (const [trail, openRows] of [
		['staff', ['staff']],
		['orders', ['staff', 'orders']],
	]) {
		const next = await levelChange(diagram);
		await clickRow(diagram, trail);
		await next();
		await atRest(diagram);
		assert.equal((await outlineOf(diagram)).svg, dotnetOutline(ordersDataCase, '', openRows));
	}

	const root = await outlineOf(diagram);
	let next = await levelChange(diagram);
	await clickRow(diagram, 'orders', 'more');
	let detail = await next();
	assert.deepEqual([detail.kind, detail.focus, detail.crumbs], ['down', 'orders', ['root', 'orders']]);
	assert.ok(detail.moving > 0 && detail.longest <= 300, `${detail.moving} motions over ${detail.longest} ms`);
	await atRest(diagram);
	const top = await outlineOf(diagram);
	assert.equal(top.svg, dotnetOutline(ordersDataCase, 'orders', ['staff', 'orders']));
	assert.ok(top.height > root.height);
	assert.deepEqual(top.leftovers, { ghosts: 0, motions: 0, overflowing: false });

	next = await levelChange(diagram);
	await page.keyboard.press('PageDown');
	detail = await next();
	assert.deepEqual([detail.kind, detail.page], ['next-page', 1]);
	await atRest(diagram);

	next = await levelChange(diagram);
	await page.keyboard.press('Escape');
	detail = await next();
	assert.deepEqual([detail.kind, detail.focus], ['up', '']);
	await atRest(diagram);
	const back = await outlineOf(diagram);
	assert.deepEqual(back.openRows, ['staff', 'orders']);
	assert.equal(back.svg, root.svg);
	assert.deepEqual(back.camera, start.camera);
	assert.deepEqual(back.leftovers, { ghosts: 0, motions: 0, overflowing: false });
});

test('Enter on a focused row opens and closes it, and the row has the focus once the motion ends', async () => {
	const diagram = await atRoot(ordersDataCase, []);
	const focused = () =>
		diagram.evaluate((e) => {
			const id = e.shadowRoot.activeElement?.id;
			return e.controller.level.outline.rows.find((r) => r.id === id)?.trail;
		});
	const focusStaff = () => diagram.evaluate((e) => e.shadowRoot.getElementById(e.controller.level.outline.rows.find((r) => r.trail === 'staff').id).focus());
	await focusStaff();
	for (const [key, kind, openRows] of [
		['Enter', 'open-row', ['staff']],
		['Enter', 'close-row', []],
		['Space', 'open-row', ['staff']],
	]) {
		const next = await levelChange(diagram);
		await page.keyboard.press(key);
		const detail = await next();
		assert.deepEqual([detail.kind, detail.row], [kind, 'staff']);
		await atRest(diagram);
		assert.equal(await focused(), 'staff');
		const drawn = await outlineOf(diagram);
		assert.equal(drawn.svg, dotnetOutline(ordersDataCase, '', openRows));
	}

	// In a full frame the rows that staff gives up go to the list above it, so the row moves while it has the focus.
	let next = await levelChange(diagram);
	await diagram.evaluate((e) => e.controller.openInPlace('orders'));
	await next();
	await atRest(diagram);
	await focusStaff();
	const index = (drawn) => drawn.rows.findIndex((r) => r.trail === 'staff');
	const full = await outlineOf(diagram);
	next = await levelChange(diagram);
	await page.keyboard.press('Enter');
	const detail = await next();
	assert.deepEqual([detail.kind, detail.row], ['close-row', 'staff']);
	await atRest(diagram);
	const closed = await outlineOf(diagram);
	assert.ok(index(closed) > index(full), `staff went from row ${index(full)} to ${index(closed)}`);
	assert.equal(closed.svg, dotnetOutline(ordersDataCase, '', ['orders']));
	assert.equal(await focused(), 'staff');
});

test('a second click while a motion plays, and a new source, each end on their own drawing with nothing of the motion left', async () => {
	const diagram = await atRoot(smallDataCase);
	const clickDuring = async (trail) => {
		const next = await levelChange(diagram);
		await clickRow(diagram, trail);
		const detail = await next();
		assert.ok(detail.moving > 0);
	};
	await clickDuring('till');
	const playing = await outlineOf(diagram);
	assert.ok(playing.leftovers.ghosts === 1, 'the first motion had ended before the second click');
	await clickDuring('address');
	const second = await outlineOf(diagram);
	assert.equal(second.leftovers.ghosts, 1);
	await atRest(diagram);
	const ended = await outlineOf(diagram);
	assert.deepEqual(ended.openRows, []);
	assert.equal(ended.svg, dotnetOutline(smallDataCase, '', []));
	assert.deepEqual(ended.leftovers, { ghosts: 0, motions: 0, overflowing: false });

	// Two calls before the first draws: the second is the one drawn.
	const last = await levelChange(diagram);
	await diagram.evaluate(async (e) => {
		e.controller.openInPlace('address');
		await new Promise((resolve) => queueMicrotask(resolve));
		e.controller.openInPlace('till');
	});
	assert.equal((await last()).row, 'till');
	await atRest(diagram);
	assert.equal((await outlineOf(diagram)).svg, dotnetOutline(smallDataCase, '', ['till']));

	await clickDuring('address');
	const source = cases.find((c) => c.id === ordersDataCase).source;
	const moved = await diagram.evaluate(async (e, text) => {
		const drawn = new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		e.source = text;
		// The drawing is still the old source's, whose rows the new one does not have.
		const taken = e.controller.closeInPlace('till');
		await drawn;
		return taken;
	}, source);
	assert.equal(moved, false);
	const replaced = await outlineOf(diagram);
	assert.deepEqual(replaced.leftovers, { ghosts: 0, motions: 0, overflowing: false });
	assert.equal(replaced.svg, results[ordersDataCase].svg);
	await new Promise((resolve) => setTimeout(resolve, 350));
	assert.equal((await outlineOf(diagram)).svg, replaced.svg);

	await diagram.evaluate(async (e, text) => {
		const drawn = new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
		e.source = text;
		await drawn;
	}, cases.find((c) => c.id === smallDataCase).source);
	assert.equal((await outlineOf(diagram)).svg, results[smallDataCase].svg);
});

test('a host that prevents stm-click on a row leaves it closed, and the controller opens and closes it by its trail', async () => {
	const diagram = await atRoot(smallDataCase, []);
	await diagram.evaluate((e) => {
		e.stmPrevented = [];
		e.stmPreventClick = (event) => {
			event.preventDefault();
			e.stmPrevented.push(event.detail.drill);
		};
		e.addEventListener('stm-click', e.stmPreventClick);
	});
	await clickRow(diagram, 'till');
	await page.waitForFunction((e) => e.stmPrevented.length > 0, { timeout: 5000 }, diagram);
	await new Promise((resolve) => setTimeout(resolve, 300));
	const prevented = await diagram.evaluate((e) => {
		e.removeEventListener('stm-click', e.stmPreventClick);
		return { openRows: e.controller.openRows, drill: e.stmPrevented[0] };
	});
	assert.deepEqual(prevented, { openRows: [], drill: { kind: 'open-row', focus: '', page: 0, filter: null, depth: 0, openRows: ['till'], row: 'till' } });

	const result = await diagram.evaluate(async (e) => {
		const c = e.controller;
		const changed = () => new Promise((resolve) => e.addEventListener('stm-levelchange', (event) => resolve(event.detail.move.kind), { once: true }));
		const refused = [c.openInPlace('street'), c.closeInPlace('till')];
		let next = changed();
		const opened = [c.openInPlace('till'), await next, [...c.openRows]];
		const again = c.openInPlace('till');
		next = changed();
		const closed = [c.closeInPlace('till'), await next, [...c.openRows]];
		return { refused, opened, again, closed };
	});
	assert.deepEqual(result, { refused: [false, false], opened: [true, 'open-row', ['till']], again: false, closed: [true, 'close-row', []] });
	assert.deepEqual(await (await element(plansCase)).evaluate((e) => [e.controller.openRows, e.controller.openInPlace('/plans')]), [[], false]);
	await atRest(diagram);
});

test('with reduced motion a row opens with no motion', async () => {
	const diagram = await atRoot(smallDataCase, []);
	await page.emulateMediaFeatures([{ name: 'prefers-reduced-motion', value: 'reduce' }]);
	const next = await levelChange(diagram);
	await clickRow(diagram, 'till');
	const detail = await next();
	const drawn = await outlineOf(diagram);
	await page.emulateMediaFeatures([]);
	assert.deepEqual([detail.kind, detail.duration, detail.moving], ['open-row', 0, 0]);
	assert.deepEqual(drawn.leftovers, { ghosts: 0, motions: 0, overflowing: false });
	assert.equal(drawn.svg, dotnetOutline(smallDataCase, '', ['till']));
});

/** .NET's SVG of a data document at a level with a list of open rows, which cases.mjs lists. */
function dotnetOutline(id, focus, openRows) {
	const level = cases.find((c) => c.id === id).levels.find((l) => l.focus === focus && JSON.stringify(l.openRows) === JSON.stringify(openRows));
	assert.ok(level, `cases.mjs lists no drawing of ${id} at ${JSON.stringify(focus)} with ${JSON.stringify(openRows)} open`);
	return readFileSync(join(expected, level.file + '.svg'), 'utf8');
}

/**
 * The element of a data document scrolled into view, fitted and at rest, drawn anew from its source, whose rows open as
 * they do without a list. With openRows empty, each open row is closed.
 */
async function atRoot(id, openRows = null) {
	const diagram = await element(id);
	await diagram.evaluate(
		async (e, text, close) => {
			e.scrollIntoView({ block: 'center' });
			const drawn = () => new Promise((resolve) => e.addEventListener('stm-render', resolve, { once: true }));
			let next = drawn();
			e.source = text + '\n';
			await next;
			next = drawn();
			e.source = text;
			await next;
			while (close && e.controller.openRows.length > 0) {
				next = drawn();
				e.controller.closeInPlace(e.controller.openRows[0]);
				await next;
			}

			await e.controller.fit();
		},
		cases.find((c) => c.id === id).source,
		openRows !== null,
	);
	await atRest(diagram);
	return diagram;
}

/** Clicks the middle of a data document's row, by its trail, or of the … row that cuts its branch with the mark more. */
async function clickRow(diagram, trail, mark = null) {
	const at = await diagram.evaluate(
		(e, t, m) => {
			const row = e.controller.level.outline.rows.find((r) => r.trail === t && (m === null ? r.mark !== 'more' : r.mark === m));
			const c = e.controller.camera;
			const host = e.getBoundingClientRect();
			return { x: host.left + c.offsetX + c.scale * (row.box.x + row.box.width / 2), y: host.top + c.offsetY + c.scale * (row.box.y + row.box.height / 2) };
		},
		trail,
		mark,
	);
	await page.mouse.click(at.x, at.y);
}

/** What a data document's element shows: its SVG, open rows, rows, height and camera, and what is left of a motion. */
function outlineOf(diagram) {
	return diagram.evaluate((e) => {
		const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
		const c = e.controller.camera;
		const outline = e.controller.level.outline;
		return {
			svg: e.svg,
			openRows: [...e.controller.openRows],
			rows: outline.rows,
			height: outline.height,
			camera: { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY },
			leftovers: {
				ghosts: e.shadowRoot.querySelectorAll('.stm-drill-ghosts').length,
				motions: drawn.getAnimations({ subtree: true }).filter((a) => !(a instanceof CSSAnimation)).length,
				overflowing: drawn.hasAttribute('data-stm-motion'),
			},
		};
	});
}

/**
 * Listens for the element's next stm-levelchange, and resolves with a function that awaits its detail: the move's kind,
 * the level's focus, page and crumbs, the latency and duration, and the count and the longest end time of the drawing's
 * motions when it fired.
 */
async function levelChange(diagram) {
	await diagram.evaluate((e) => {
		e.stmLevelChange = new Promise((resolve) =>
			e.addEventListener(
				'stm-levelchange',
				(event) => {
					const d = event.detail;
					const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
					const ends = drawn.getAnimations({ subtree: true }).filter((a) => !(a instanceof CSSAnimation)).map((a) => a.effect.getComputedTiming().endTime);
					resolve({
						kind: d.move.kind,
						row: d.move.row,
						focus: d.level.focus,
						page: d.level.page,
						crumbs: d.level.crumbs.map((c) => c.text),
						latency: d.latency,
						duration: d.duration,
						moving: ends.length,
						longest: Math.max(0, ...ends),
					});
				},
				{ once: true },
			),
		);
	});
	return () =>
		diagram.evaluate((e) =>
			Promise.race([e.stmLevelChange, new Promise((_, reject) => setTimeout(() => reject(new Error(`No level changed. The trail is ${JSON.stringify(e.controller.trail)}.`)), 10_000))]),
		);
}

/** The element of a case drawn one level at a time, scrolled into view and at rest on the first page of its top level. */
async function atTop(id) {
	const diagram = await element(id);
	await diagram.evaluate(async (e) => {
		e.scrollIntoView({ block: 'center' });
		const changed = () => new Promise((resolve) => e.addEventListener('stm-levelchange', resolve, { once: true }));
		for (const move of [() => e.controller.setTrail(''), () => e.controller.previousPage()]) {
			while (true) {
				const next = changed();
				if (!move()) break;
				await next;
			}
		}
	});
	await atRest(diagram);
	return diagram;
}

/** The page's pixel at the middle of the drawn part with the id {svgId}-{part}. */
function partCentre(diagram, part) {
	return diagram.evaluate((e, name) => {
		const node = e.shadowRoot.getElementById(`${e.controller.level.svgId}-${name}`);
		const box = node.getBoundingClientRect();
		return { x: box.left + box.width / 2, y: box.top + box.height / 2 };
	}, part);
}

/**
 * Listens for the element's next stm-groupschange, and resolves with a function that awaits its detail. The listener
 * is on before this resolves, so an input sent after it cannot be missed. With motions, the detail has the count and
 * the longest end time of the drawing's motions too.
 */
async function groupsChange(diagram, motions = false) {
	await diagram.evaluate((e, withMotions) => {
		e.stmGroupsChange = new Promise((resolve) =>
			e.addEventListener(
				'stm-groupschange',
				(event) => {
					if (!withMotions) {
						resolve(event.detail);
						return;
					}

					const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
					const ends = drawn.getAnimations({ subtree: true }).filter((a) => !(a instanceof CSSAnimation)).map((a) => a.effect.getComputedTiming().endTime);
					resolve({ group: event.detail.group, latency: event.detail.latency, duration: event.detail.duration, moving: ends.length, longest: Math.max(0, ...ends) });
				},
				{ once: true },
			),
		);
	}, motions);
	// An input that changes no group says where the groups were, rather than waiting for the protocol's timeout.
	return () =>
		diagram.evaluate((e) =>
			Promise.race([
				e.stmGroupsChange,
				new Promise((_, reject) =>
					setTimeout(() => {
						const host = e.getBoundingClientRect();
						const titles = [...e.shadowRoot.querySelectorAll('[data-stm-group]')].map((node) => {
							const box = node.getBoundingClientRect();
							return `${node.getAttribute('data-stm-group')} at ${Math.round(box.left + box.width / 2 - host.left)},${Math.round(box.top + box.height / 2 - host.top)}`;
						});
						reject(new Error(`No group changed. The element is ${Math.round(host.width)} by ${Math.round(host.height)} at ${Math.round(host.left)},${Math.round(host.top)}, closed: ${e.controller.closedGroups.join(' ')}, titles: ${titles.join('; ')}`));
					}, 10_000),
				),
			]),
		);
}

/** Waits until the element's collapse motion has ended and its camera has stopped, so what is measured next is at rest. */
function atRest(diagram) {
	return diagram.evaluate(async (e) => {
		const frame = () => new Promise((resolve) => requestAnimationFrame(resolve));
		const moving = () => {
			const drawn = e.shadowRoot.querySelector('.canvas > g > svg > svg');
			return (
				drawn.getAnimations({ subtree: true }).some((a) => !(a instanceof CSSAnimation) && a.playState !== 'finished' && a.playState !== 'idle') ||
				drawn.querySelector('.stm-ghosts, .stm-drill-ghosts') !== null
			);
		};
		let last = null;
		for (let still = 0; still < 3; ) {
			await frame();
			const c = e.controller.camera;
			const now = `${c.scale} ${c.offsetX} ${c.offsetY}`;
			still = !moving() && now === last ? still + 1 : 0;
			last = now;
		}
	});
}

function element(id) {
	return page.$(`stm-diagram[data-case="${id}"]`);
}

/** Focuses the sample page's editor with its cursor at the end of its document. */
function putCursorAtEnd() {
	return page.evaluate(() => {
		const view = window.stmEditorView;
		view.focus();
		view.dispatch({ selection: { anchor: view.state.doc.length } });
	});
}

const hostSource = 'flowchart LR\n  Order[Order placed] --> Packed[Packed]\n  Packed --> Shipped[Shipped]\n';

/**
 * The element of the tests of a host's events, made on the first call. A host's HTML layer lies over it, which the
 * host gives each stm-camerachange camera as a CSS transform, with a box in it at the node Packed's bounds in viewBox
 * units. Each event logs its camera, whether the camera group's transform shows that camera, and the pixels between
 * the box and the node. The events before the first stm-render go to stmFirst, and the rest to stmLog.
 */
async function hostDiagram() {
	const made = await page.$('stm-diagram[data-host]');
	if (made !== null) {
		return made;
	}

	await page.evaluate(
		(source) =>
			new Promise((resolve) => {
				const wrapper = document.createElement('div');
				wrapper.style.cssText = 'position: relative; width: 640px; margin: 2rem 0;';
				const diagram = document.createElement('stm-diagram');
				diagram.dataset.host = '';
				const layer = document.createElement('div');
				layer.style.cssText = 'position: absolute; left: 0; top: 0; width: 0; height: 0; transform-origin: 0 0; pointer-events: none;';
				const box = document.createElement('div');
				box.style.position = 'absolute';
				layer.append(box);
				wrapper.append(diagram, layer);
				diagram.stmFirst = [];
				diagram.stmLog = [];
				diagram.addEventListener('stm-camerachange', (event) => {
					const c = event.detail;
					layer.style.transform = `matrix(${c.scale}, 0, 0, ${c.scale}, ${c.offsetX}, ${c.offsetY})`;
					const camera = { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY };
					const shown = diagram.shadowRoot.querySelector('[part="camera"]').getAttribute('transform') === `matrix(${c.scale} 0 0 ${c.scale} ${c.offsetX} ${c.offsetY})`;
					const node = diagram.stmNode;
					if (node === undefined) {
						diagram.stmFirst.push({ camera, shown });
						return;
					}

					const a = node.getBoundingClientRect();
					const b = box.getBoundingClientRect();
					const off = Math.max(Math.abs(a.left - b.left), Math.abs(a.top - b.top), Math.abs(a.right - b.right), Math.abs(a.bottom - b.bottom));
					diagram.stmLog.push({ camera, shown, off });
				});
				diagram.addEventListener(
					'stm-render',
					() => {
						const node = diagram.shadowRoot.querySelector('.canvas > g > svg > svg [data-id="Packed"][id]');
						const bounds = diagram.hitIndex().bounds(node.id);
						Object.assign(box.style, { left: `${bounds.x}px`, top: `${bounds.y}px`, width: `${bounds.width}px`, height: `${bounds.height}px` });
						diagram.stmNode = node;
						diagram.stmNodeId = node.id;
						resolve();
					},
					{ once: true },
				);
				diagram.source = source;
				document.body.append(wrapper);
			}),
		hostSource,
	);
	return page.$('stm-diagram[data-host]');
}

/** The host element's stm-camerachange log since the last call, which it clears, with the camera at rest. */
function takeCameras(diagram) {
	return diagram.evaluate((e) => {
		const log = e.stmLog;
		e.stmLog = [];
		const c = e.controller.camera;
		return { log, camera: { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY } };
	});
}

/** Holds that a move fired at least least events, that each was drawn and kept the layer on the node, and that the last is the camera at rest. */
function assertLayerOver(taken, what, least = 1) {
	assert.ok(taken.log.length >= least, `${what} fired ${taken.log.length} stm-camerachange events, fewer than ${least}`);
	for (const entry of taken.log) {
		assert.ok(entry.shown, `${what}: the camera group's transform does not show ${JSON.stringify(entry.camera)}`);
		assert.ok(entry.off < 1, `${what}: the layer is ${entry.off} px off the node at ${JSON.stringify(entry.camera)}`);
	}

	assert.deepEqual(taken.log.at(-1).camera, taken.camera, `${what}: the last event is not the camera at rest`);
}

function cameraOf(c) {
	return { scale: c.scale, offsetX: c.offsetX, offsetY: c.offsetY };
}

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
