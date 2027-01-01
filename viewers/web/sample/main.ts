// The sample page: a <stm-diagram> for each diagram of cases.json, which cases.mjs writes at build time, each with the
// controls a host builds on the element's controller and events. The diagram of the editor group has an editor of
// splash-the-musical-editor beside it, which gives it its source.
import * as editor from 'splash-the-musical-editor';
import * as viewer from 'splash-the-musical-viewer';
import { StmRenderer, type StmAnimationState, type StmDiagramElement, type StmIconSet, type StmRenderErrorEventDetail, type StmRenderEventDetail } from 'splash-the-musical-viewer';
import { bundledIcons } from 'splash-the-musical-icons/browser';
import cases from './cases.json';
import sampleIcons from './icons.json';

interface SampleCase {
	id: string;
	group: 'editor' | 'animation' | 'mockup' | 'icons' | 'collapse' | 'level' | 'outline' | 'corpus';
	renderer: 'default' | 'added' | 'loaded' | 'url' | 'worker' | 'bundled' | 'schemas';
	path: string;
	source: string;
}

// The Chromium test reaches the packages through the page.
Object.assign(window, { stmViewer: viewer, stmEditor: editor });

// Each way a host gives its diagrams icons has a renderer of its own here, so one does not serve another's diagram.
const packageWorker = () => new Worker(new URL('./worker.js', import.meta.url), { type: 'module' });
const added = new StmRenderer(packageWorker());
void added.icons.add(sampleIcons as StmIconSet);
const loaded = new StmRenderer(packageWorker());
loaded.icons.use((prefix) => (prefix === sampleIcons.prefix ? (sampleIcons as StmIconSet) : null));
// The packs of splash-the-musical-icons, each loaded on the first use of one of its prefixes.
const bundled = new StmRenderer(packageWorker());
bundled.icons.use(bundledIcons);
const renderers = {
	added,
	loaded,
	bundled,
	url: new StmRenderer(packageWorker()),
	worker: new StmRenderer(new Worker(new URL('./icons-worker.js', import.meta.url), { type: 'module' })),
	schemas: new StmRenderer(new Worker(new URL('./schema-worker.js', import.meta.url), { type: 'module' })),
};

for (const sample of cases as SampleCase[]) {
	const figure = document.createElement('figure');
	const diagram = document.createElement('stm-diagram');
	diagram.dataset['case'] = sample.id;
	if (sample.renderer !== 'default') {
		diagram.renderer = renderers[sample.renderer];
	}

	if (sample.renderer === 'url') {
		diagram.setAttribute('icons', './icon-sets/{prefix}.json');
	}

	if (sample.group === 'collapse') {
		diagram.collapsible = true;
	}

	diagram.source = sample.source;
	const caption = document.createElement('figcaption');
	const name = document.createElement('span');
	name.className = 'name';
	name.textContent = sample.id;
	name.title = sample.path;
	const camera = document.createElement('span');
	camera.className = 'camera';
	caption.append(name, camera, button('Fit', () => diagram.controller.fit()), button('100%', () => diagram.controller.actualSize()));
	const bars = document.createElement('div');
	bars.className = 'bars';
	figure.append(diagram, bars, caption);
	const group = document.getElementById(sample.group)!;
	if (sample.group === 'editor') {
		// The figure sets the height of the row, and the editor fills the pane beside it.
		const source = document.createElement('div');
		source.className = 'source';
		const parent = document.createElement('div');
		source.append(parent);
		group.append(source, figure);
		// The Chromium test reads the editor's document and sets its selection through the view.
		Object.assign(window, { stmEditorView: editor.stmEditor({ parent, diagram, doc: sample.source }) });
	} else {
		group.append(figure);
	}

	const show = () => {
		const c = diagram.controller.camera;
		camera.textContent = `${Math.round(c.scale * 100)}%`;
	};
	diagram.addEventListener('stm-render', (event) => {
		show();
		const detail = (event as CustomEvent<StmRenderEventDetail>).detail;
		bars.replaceChildren(...[animationBar(diagram), stateTabs(diagram, detail), groupsBar(diagram, detail), levelBar(diagram, detail)].filter((bar) => bar !== null));
	});
	diagram.addEventListener('stm-camerachange', show);
	diagram.addEventListener('stm-render-error', (event) => {
		camera.textContent = 'error';
		console.warn(sample.id, (event as CustomEvent<StmRenderErrorEventDetail>).detail.message);
	});
}

// Play and pause, previous and next step, a scrubber, the step's caption and the endings, from the controller alone.
function animationBar(diagram: StmDiagramElement): HTMLElement | null {
	const controller = diagram.controller;
	if (controller.animation === null) {
		return null;
	}

	const bar = document.createElement('div');
	bar.className = 'bar animation';
	const previous = button('◀', () => controller.previousStep());
	previous.title = 'Previous step';
	const play = button('Play', () => controller.toggle());
	play.className = 'play';
	const next = button('▶', () => controller.nextStep());
	next.title = 'Next step';
	const scrub = document.createElement('input');
	scrub.type = 'range';
	scrub.min = '0';
	scrub.max = String(controller.duration);
	scrub.step = 'any';
	scrub.setAttribute('aria-label', 'Time');
	scrub.addEventListener('input', () => controller.seek(Number(scrub.value)));
	const text = document.createElement('span');
	text.className = 'caption';
	bar.append(previous, play, next, scrub);
	if (controller.endings.length > 0) {
		const endings = document.createElement('select');
		endings.setAttribute('aria-label', 'Ending');
		for (const ending of controller.endings) {
			endings.append(new Option(ending.name, ending.name, false, ending.name === controller.animation.ending));
		}

		endings.addEventListener('change', () => (diagram.ending = endings.value));
		bar.append(endings);
	}

	bar.append(text);
	const update = (state: StmAnimationState | null) => {
		if (state === null) {
			return;
		}

		play.textContent = state.playing ? 'Pause' : 'Play';
		previous.disabled = !state.canGoPrevious;
		next.disabled = !state.canGoNext;
		text.textContent = state.caption;
	};
	const onChange = (event: Event) => update((event as CustomEvent<StmAnimationState | null>).detail);
	diagram.addEventListener('stm-animationchange', onChange);
	// The scrubber follows the time while the bar is on the page, and the listeners go with the bar.
	const follow = () => {
		if (!bar.isConnected) {
			diagram.removeEventListener('stm-animationchange', onChange);
			return;
		}

		if (document.activeElement !== scrub) {
			scrub.value = String(controller.time);
		}

		requestAnimationFrame(follow);
	};
	requestAnimationFrame(follow);
	update(controller.animation);
	return bar;
}

// A tab for each state of a mockup, which sets the element's state.
function stateTabs(diagram: StmDiagramElement, detail: StmRenderEventDetail): HTMLElement | null {
	if (detail.states.length === 0 || detail.animated) {
		return null;
	}

	const bar = document.createElement('div');
	bar.className = 'bar states';
	bar.setAttribute('role', 'tablist');
	for (const state of detail.states) {
		const tab = button(state, () => (diagram.state = state));
		tab.setAttribute('role', 'tab');
		tab.setAttribute('aria-selected', String(state === detail.state));
		bar.append(tab);
	}

	const all = button('All', () => (diagram.allStates = !diagram.allStates));
	all.setAttribute('aria-pressed', String(detail.state === null));
	bar.append(all);
	return bar;
}

// Open all and close all, and how many groups are closed. A click on a group's title in the diagram does the rest.
function groupsBar(diagram: StmDiagramElement, detail: StmRenderEventDetail): HTMLElement | null {
	if (detail.groups.length === 0) {
		return null;
	}

	const bar = document.createElement('div');
	bar.className = 'bar groups';
	const count = document.createElement('span');
	count.className = 'caption';
	const closed = detail.groups.filter((group) => group.collapsed).length;
	count.textContent = `${closed} of ${detail.groups.length} groups closed. Click a group's title to open or close it.`;
	bar.append(button('Open all', () => diagram.controller.openAllGroups()), button('Close all', () => diagram.controller.closeAllGroups()), count);
	return bar;
}

// Back, the trail and the pager of a diagram drawn one level at a time, from the controller alone. A click on a row,
// a crumb or an arrow in the diagram does the same.
function levelBar(diagram: StmDiagramElement, detail: StmRenderEventDetail): HTMLElement | null {
	const level = detail.level;
	if (level === null) {
		return null;
	}

	const c = diagram.controller;
	const bar = document.createElement('div');
	bar.className = 'bar level';
	const back = button('Back', () => c.goUp());
	back.disabled = !c.canGoUp;
	const previous = button('‹', () => c.previousPage());
	previous.title = 'Previous page';
	previous.disabled = !c.hasPreviousPage;
	const next = button('›', () => c.nextPage());
	next.title = 'Next page';
	next.disabled = !c.hasNextPage;
	const trail = document.createElement('span');
	trail.className = 'caption';
	trail.textContent = level.crumbs.map((crumb) => crumb.text).join(' › ');
	trail.title = level.focus;
	bar.append(back, previous, next, trail);
	return bar;
}

function button(label: string, action: () => unknown): HTMLButtonElement {
	const b = document.createElement('button');
	b.type = 'button';
	b.textContent = label;
	b.addEventListener('click', () => void action());
	return b;
}
