// Runs the cases of the file the first argument names, viewer.txt beside this file, through the viewer kernel of the
// package, and prints a line for each, as ViewerProbe.Lines in tests/SplashTheMusical.Tests/Viewer does in .NET, whose
// remarks say what each segment does and prints.
import { readFileSync } from 'node:fs';
import {
	Camera,
	CameraEasing,
	CameraLimits,
	CameraTransition,
	HitIndex,
	HitTarget,
	PlayerStep,
	PlayerTimeline,
	PlayerTiming,
	ViewerRect,
	ViewerSize,
} from 'splash-the-musical';

const easings = { linear: CameraEasing.Linear, easeout: CameraEasing.EaseOut, easeinout: CameraEasing.EaseInOut };
const easing = (name) => {
	if (!(name in easings)) throw new Error(`There is no easing ${name}.`);
	return easings[name];
};
const d = Number;
const flag = (value) => (value ? '1' : '0');
const camera = (c) => `${c.scale} ${c.offsetX} ${c.offsetY}`;
const point = (p) => `${p.x} ${p.y}`;
const rect = (r) => `${r.x} ${r.y} ${r.width} ${r.height}`;

function cameraCase(segments) {
	const outputs = [];
	let c = Camera.identity;
	let diagram = new ViewerRect(0, 0, 0, 0);
	let viewport = new ViewerSize(0, 0);
	let limits = CameraLimits.default_;
	let move = null;
	for (const segment of segments.slice(1)) {
		const t = segment.split(' ');
		switch (t[0]) {
			case 'diagram':
				diagram = new ViewerRect(d(t[1]), d(t[2]), d(t[3]), d(t[4]));
				break;
			case 'viewport':
				viewport = new ViewerSize(d(t[1]), d(t[2]));
				break;
			case 'limits':
				limits = new CameraLimits(d(t[1]), d(t[2]), d(t[3]));
				break;
			case 'move':
				move = new CameraTransition(c, new Camera(d(t[1]), d(t[2]), d(t[3])), d(t[4]), d(t[5]), easing(t[6]));
				break;
			case 'fit':
				c = Camera.fit(diagram, viewport, d(t[1]), limits);
				outputs.push(camera(c));
				break;
			case 'fitbox':
				c = Camera.fit(new ViewerRect(d(t[1]), d(t[2]), d(t[3]), d(t[4])), viewport, d(t[5]), limits);
				outputs.push(camera(c));
				break;
			case 'zoom':
				c = c.zoomAbout(d(t[1]), d(t[2]), d(t[3]), limits);
				outputs.push(camera(c));
				break;
			case 'scale':
				c = c.scaleAbout(d(t[1]), d(t[2]), d(t[3]), limits);
				outputs.push(camera(c));
				break;
			case 'pan':
				c = c.pan(d(t[1]), d(t[2]));
				outputs.push(camera(c));
				break;
			case 'clamp':
				c = c.clamp(diagram, viewport, limits);
				outputs.push(camera(c));
				break;
			case 'screen':
				outputs.push(point(c.toScreen(d(t[1]), d(t[2]))));
				break;
			case 'point':
				outputs.push(point(c.toDiagram(d(t[1]), d(t[2]))));
				break;
			case 'visible':
				outputs.push(rect(c.visible(viewport)));
				break;
			case 'at':
				outputs.push(camera(move.at(d(t[1]))));
				break;
			case 'done':
				outputs.push(flag(move.isDone(d(t[1]))));
				break;
			case 'ease':
				outputs.push(String(CameraTransition.ease(easing(t[1]), d(t[2]))));
				break;
			default:
				throw new Error(`A camera case has no segment ${t[0]}.`);
		}
	}
	return outputs;
}

function playerCase(head, segments) {
	const boundaries = head[6].split(',');
	const steps = [];
	for (let i = 1; i < boundaries.length; i++) steps.push(new PlayerStep(d(boundaries[i - 1]), d(boundaries[i])));
	const timeline = new PlayerTimeline(d(head[1]), head[2] === '1', head[3] === '1', d(head[4]), d(head[5]), steps, [], -1);
	const outputs = [];
	let player = null;
	for (const segment of segments.slice(1)) {
		const t = segment.split(' ');
		let answer = '';
		switch (t[0]) {
			case 'new':
				player = new PlayerTiming(timeline, d(t[1]), t[2] === '1', t[3] === '-' ? null : t[3] === '1');
				break;
			case 'play':
				player.play(d(t[1]));
				break;
			case 'pause':
				player.pause(d(t[1]));
				break;
			case 'toggle':
				player.toggle(d(t[1]));
				break;
			case 'tick':
				player.tick(d(t[1]));
				break;
			case 'seek':
				player.seek(d(t[1]));
				break;
			case 'step':
				player.goToStep(Number.parseInt(t[1], 10));
				break;
			case 'reduced':
				player.setReducedMotion(t[1] === '1', d(t[2]));
				break;
			case 'next':
				answer = flag(player.nextStep(d(t[1]))) + ' ';
				break;
			case 'prev':
				answer = flag(player.previousStep(d(t[1]))) + ' ';
				break;
			default:
				throw new Error(`A player case has no segment ${t[0]}.`);
		}
		outputs.push(`${answer}${player.time} ${player.currentStep} ${flag(player.isPlaying)} ${flag(player.canGoPrevious)} ${flag(player.canGoNext)}`);
	}
	return outputs;
}

function hitsCase(segments) {
	const outputs = [];
	const targets = [];
	for (const segment of segments.slice(1)) {
		const t = segment.split(' ');
		switch (t[0]) {
			case 'target':
				targets.push(new HitTarget(t[1], new ViewerRect(d(t[2]), d(t[3]), d(t[4]), d(t[5]))));
				break;
			case 'at':
				outputs.push(new HitIndex(targets).at(d(t[1]), d(t[2])) ?? '-');
				break;
			case 'in': {
				const ids = new HitIndex(targets).within(new ViewerRect(d(t[1]), d(t[2]), d(t[3]), d(t[4])));
				outputs.push(ids.length === 0 ? '-' : ids.join(','));
				break;
			}
			case 'bounds': {
				const bounds = new HitIndex(targets).bounds(t[1]);
				outputs.push(bounds === null ? '-' : rect(bounds));
				break;
			}
			default:
				throw new Error(`A hits case has no segment ${t[0]}.`);
		}
	}
	return outputs;
}

const lines = [];
for (const raw of readFileSync(process.argv[2], 'utf8').split('\n')) {
	const line = raw.replace(/\r$/, '');
	if (line.length === 0 || line.startsWith('#')) continue;
	const segments = line.split('; ');
	const head = segments[0].split(' ');
	const outputs =
		head[0] === 'camera' ? cameraCase(segments) : head[0] === 'player' ? playerCase(head, segments) : head[0] === 'hits' ? hitsCase(segments) : null;
	if (outputs === null) throw new Error(`A case is camera, player or hits, and this one is ${head[0]}.`);
	lines.push(`${segments[0]} | ${outputs.join(' | ')}`);
}
process.stdout.write(lines.join('\n') + '\n');
