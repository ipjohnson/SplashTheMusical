// Runs the cases of the file the first argument names, viewer.txt beside this file, through the viewer kernel of the
// package, and prints a line for each, as ViewerProbe.Lines in tests/SplashTheMusical.Tests/Viewer does in .NET, whose
// remarks say what each segment does and prints.
import { readFileSync } from 'node:fs';
import {
	Camera,
	CameraEasing,
	CameraLimits,
	CameraTransition,
	CollapseGroup,
	CollapseMotionKind,
	CollapsePart,
	CollapseState,
	CollapseTransition,
	HitIndex,
	HitTarget,
	PlayerStep,
	PlayerTimeline,
	PlayerTiming,
	SourceClassifier,
	ViewerPoint,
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
			case 'hold':
				c = c.holding(new ViewerPoint(d(t[1]), d(t[2])), new ViewerPoint(d(t[3]), d(t[4])));
				outputs.push(camera(c));
				break;
			case 'reveal':
				c = c.reveal(new ViewerRect(d(t[1]), d(t[2]), d(t[3]), d(t[4])), viewport, d(t[5]), limits);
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

function collapseCase(head, segments) {
	const groups = head[1].split(',').map((each) => {
		const colon = each.indexOf(':');
		const parent = each.slice(colon + 1);
		return new CollapseGroup(each.slice(0, colon), parent === '-' ? null : parent);
	});
	let state = new CollapseState(groups, []);
	const outputs = [];
	for (const segment of segments.slice(1)) {
		const t = segment.split(' ');
		switch (t[0]) {
			case 'closed':
				state = new CollapseState(groups, t[1].split(','));
				break;
			case 'open':
				state = state.open(t[1]);
				break;
			case 'close':
				state = state.close(t[1]);
				break;
			case 'toggle':
				state = state.toggle(t[1]);
				break;
			case 'openall':
				state = state.openAll();
				break;
			case 'closeall':
				state = state.closeAll();
				break;
			case 'shown':
				outputs.push(flag(state.isShown(t[1])));
				continue;
			case 'hidden':
				outputs.push(state.hiddenBy(t[1]) ?? '-');
				continue;
			default:
				throw new Error(`A collapse case has no segment ${t[0]}.`);
		}
		outputs.push(state.closed.length === 0 ? '-' : state.closed.join(','));
	}
	return outputs;
}

const motions = {
	[CollapseMotionKind.Move]: 'move',
	[CollapseMotionKind.Grow]: 'grow',
	[CollapseMotionKind.Appear]: 'appear',
	[CollapseMotionKind.Leave]: 'leave',
	[CollapseMotionKind.Shrink]: 'shrink',
};

function motionCase(head, segments) {
	const before = [];
	const after = [];
	const outputs = [];
	for (const segment of segments.slice(1)) {
		const t = segment.split(' ');
		switch (t[0]) {
			case 'before':
			case 'after': {
				const title = t.length > 7 ? new ViewerPoint(d(t[7]), d(t[8])) : null;
				(t[0] === 'before' ? before : after).push(new CollapsePart(t[1], t[2] === 'g', new ViewerRect(d(t[3]), d(t[4]), d(t[5]), d(t[6])), title));
				break;
			}
			case 'plan': {
				const plan = CollapseTransition.plan(before, after, head[1] === '-' ? null : head[1]);
				const parts = [`${point(plan.heldFrom)} ${point(plan.heldTo)}`, plan.opened === null ? '-' : rect(plan.opened)];
				for (const m of plan.motions) parts.push(`${motions[m.kind]} ${m.id} ${rect(m.from)} ${rect(m.to)} ${m.begin} ${m.end}`);
				outputs.push(parts.join(', '));
				break;
			}
			default:
				throw new Error(`A motion case has no segment ${t[0]}.`);
		}
	}
	return outputs;
}

const escapes = { n: '\n', r: '\r', t: '\t', '\\': '\\' };
function unescape(escaped) {
	let text = '';
	for (let i = 0; i < escaped.length; i++) {
		if (escaped[i] !== '\\' || i + 1 === escaped.length) {
			text += escaped[i];
			continue;
		}
		i++;
		if (!Object.hasOwn(escapes, escaped[i])) throw new Error(`A classify case has no escape \\${escaped[i]}.`);
		text += escapes[escaped[i]];
	}
	return text;
}

function classifyCase(escaped) {
	const spans = SourceClassifier.classify(unescape(escaped));
	return spans.length === 0 ? '-' : spans.map((s) => `${s.start} ${s.length} ${SourceClassifier.kindName(s.kind)}`).join(', ');
}

const cases = { camera: (head, segments) => cameraCase(segments), player: playerCase, hits: (head, segments) => hitsCase(segments), collapse: collapseCase, motion: motionCase };
const lines = [];
for (const raw of readFileSync(process.argv[2], 'utf8').split('\n')) {
	const line = raw.replace(/\r$/, '');
	if (line.length === 0 || line.startsWith('#')) continue;
	if (line.startsWith('classify ')) {
		lines.push(`${line} | ${classifyCase(line.slice('classify '.length))}`);
		continue;
	}
	const segments = line.split('; ');
	const head = segments[0].split(' ');
	if (!Object.hasOwn(cases, head[0])) throw new Error(`A case is camera, player, hits, collapse, motion or classify, and this one is ${head[0]}.`);
	const outputs = cases[head[0]](head, segments);
	lines.push(`${segments[0]} | ${outputs.join(' | ')}`);
}
process.stdout.write(lines.join('\n') + '\n');
