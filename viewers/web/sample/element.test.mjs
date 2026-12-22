// The Chromium test of <stm-diagram>, on the sample page that build.sh writes to .artifacts/viewer-web/sample/site. It
// runs from that npm project with node --test, after WebViewerSvgsTests wrote .NET's SVG of each diagram of cases.txt
// to dotnet/ beside it, as test.sh does.
//
// It holds the SVG each element receives from its Worker, and the SVG it draws in its shadow root, to .NET's. Then it
// drives the input and the controller: a plain wheel scrolls the page until the diagram is clicked, ctrl and the wheel
// zoom about the pointer, the keys, the controller's calls, the events and the sources of an attribute and of text.
// Then the animation's playback, a mockup's states, the ways a host gives a renderer icons, and the groups of a
// collapsible flowchart, with the time a click takes.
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

const iconsCase = 'icons: a set the page adds';
const flowCase = 'site/public/animation/flow.mmd';
const requestFlowCase = 'tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd';
const endingsCase = 'site/public/animation/flowchart-endings.mmd';
const statesCase = 'corpus/mockup/states.mockup';
const shopCase = 'viewers/web/sample/shop.mmd';
const largeCase = 'collapse: 104 nodes in 8 groups';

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
		// The element makes each group's title a button, which .NET's SVG does not have.
		const drawn = (result.drawn ?? '').replace(/ data-stm-group="[^"]*" role="button" tabindex="0" aria-expanded="(?:true|false)" aria-label="[^"]*"/g, '');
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
			return drawn.getAnimations({ subtree: true }).some((a) => !(a instanceof CSSAnimation) && a.playState !== 'finished' && a.playState !== 'idle') || drawn.querySelector('.stm-ghosts') !== null;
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
