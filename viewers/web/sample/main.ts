// The sample page: a <stm-diagram> for each diagram of cases.json, which cases.mjs writes at build time.
import { StmRenderer, type StmRenderErrorEventDetail } from 'splash-the-musical-viewer';
import cases from './cases.json';

interface SampleCase {
	group: 'corpus' | 'icons' | 'animation';
	renderer: 'default' | 'icons';
	path: string;
	source: string;
}

const icons = new StmRenderer(new Worker(new URL('./icons-worker.js', import.meta.url), { type: 'module' }));

for (const sample of cases as SampleCase[]) {
	const figure = document.createElement('figure');
	const diagram = document.createElement('stm-diagram');
	diagram.dataset['path'] = sample.path;
	if (sample.renderer === 'icons') {
		diagram.renderer = icons;
	}

	diagram.source = sample.source;
	const caption = document.createElement('figcaption');
	const name = document.createElement('span');
	name.className = 'name';
	name.textContent = sample.path;
	name.title = sample.path;
	const camera = document.createElement('span');
	camera.className = 'camera';
	caption.append(name, camera, button('Fit', () => diagram.controller.fit()), button('100%', () => diagram.controller.actualSize()));
	figure.append(diagram, caption);
	document.getElementById(sample.group)!.append(figure);

	const show = () => {
		const c = diagram.controller.camera;
		camera.textContent = `${Math.round(c.scale * 100)}%`;
	};
	diagram.addEventListener('stm-render', show);
	diagram.addEventListener('pointerup', show);
	diagram.addEventListener('wheel', () => requestAnimationFrame(show));
	diagram.addEventListener('keyup', show);
	diagram.addEventListener('stm-render-error', (event) => {
		camera.textContent = 'error';
		console.warn(sample.path, (event as CustomEvent<StmRenderErrorEventDetail>).detail.message);
	});
}

function button(label: string, action: () => Promise<unknown>): HTMLButtonElement {
	const b = document.createElement('button');
	b.type = 'button';
	b.textContent = label;
	b.addEventListener('click', () => void action());
	return b;
}
