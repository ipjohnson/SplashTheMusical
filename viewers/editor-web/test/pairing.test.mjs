// Holds StmDiagramSync, the pairing of an editor with an <stm-diagram>: the diagram gets the source at once and a
// delay after the last edit, and the diagnostics of stm-render and stm-render-error become the editor's marks, mapped
// through the edits made since. A fake diagram stands for the element and a fake host for the EditorView.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { setTimeout as sleep } from 'node:timers/promises';
import { forEachDiagnostic } from '@codemirror/lint';
import { EditorState } from '@codemirror/state';
import { StmDiagramSync, StmSyncDelay, stmDiagramSync } from 'splash-the-musical-editor';

class FakeDiagram extends EventTarget {
	sources = [];
	#source = '';

	get source() {
		return this.#source;
	}

	set source(value) {
		this.#source = value ?? '';
		this.sources.push(this.#source);
	}

	render(diagnostics) {
		this.dispatchEvent(new CustomEvent('stm-render', { detail: { svg: '<svg/>', diagnostics } }));
	}

	fail(message, diagnostics) {
		this.dispatchEvent(new CustomEvent('stm-render-error', { detail: { message, diagnostics } }));
	}
}

function pair(doc, delay = 20) {
	const diagram = new FakeDiagram();
	const host = {
		state: EditorState.create({ doc }),
		dispatch(spec) {
			const tr = this.state.update(spec);
			this.state = tr.state;
			sync.update(tr);
		},
		type(from, insert, to = from) {
			this.dispatch({ changes: { from, to, insert } });
		},
		marks() {
			const marks = [];
			forEachDiagnostic(this.state, (d, from, to) => marks.push({ from, to, severity: d.severity, message: d.message }));
			return marks;
		},
	};
	const sync = new StmDiagramSync(host, diagram, { delay });
	return { diagram, host, sync };
}

const refused = (line, column, length) => ({ severity: 'error', message: 'refused', line, column, length, code: null });

test('the diagram gets the source when the pairing starts', () => {
	const { diagram } = pair('flowchart LR\n  A --> B');
	assert.deepEqual(diagram.sources, ['flowchart LR\n  A --> B']);
});

test('the diagram gets the source once, a delay after the last of quick edits', async () => {
	const { diagram, host } = pair('flowchart LR\n  A --> B');
	host.type(host.state.doc.length, '\n');
	await sleep(5);
	host.type(host.state.doc.length, '  B --> C');
	assert.equal(diagram.sources.length, 1);
	await sleep(60);
	assert.deepEqual(diagram.sources, ['flowchart LR\n  A --> B', 'flowchart LR\n  A --> B\n  B --> C']);
});

test('the default delay is 250 ms', () => {
	assert.equal(StmSyncDelay, 250);
});

test('flush gives the source now, and nothing when nothing changed', () => {
	const { diagram, host, sync } = pair('flowchart LR', 10_000);
	sync.flush();
	assert.equal(diagram.sources.length, 1);
	host.type(12, ' TD');
	sync.flush();
	assert.deepEqual(diagram.sources, ['flowchart LR', 'flowchart LR TD']);
});

test('the diagnostics of stm-render are marked, and a render without them clears the marks', () => {
	const { diagram, host } = pair('flowchart LR\n  A --> B');
	diagram.render([{ ...refused(2, 3, 1), severity: 'warning' }]);
	assert.deepEqual(host.marks(), [{ from: 15, to: 16, severity: 'warning', message: 'refused' }]);
	diagram.render([]);
	assert.deepEqual(host.marks(), []);
});

test('the diagnostics of stm-render-error are marked over the refused token', () => {
	const { diagram, host } = pair('sequenceDiagram\n  Alice ->> : Hi');
	diagram.fail('Parse error on line 2', [refused(2, 13, 4)]);
	const [mark] = host.marks();
	assert.equal(host.state.sliceDoc(mark.from, mark.to), ': Hi');
	assert.equal(mark.severity, 'error');
});

test('a failure without diagnostics marks its message at the start of the source', () => {
	const { diagram, host } = pair('flowchart LR');
	diagram.fail('The renderer stopped.', []);
	assert.deepEqual(host.marks(), [{ from: 0, to: 0, severity: 'error', message: 'The renderer stopped.' }]);
});

test('marks of a render are mapped through the edits made after the diagram got its source', () => {
	const { diagram, host } = pair('flowchart LR\n  A --> ]B', 10_000);
	host.type(0, '%% note\n');
	diagram.fail('Lexical error', [refused(2, 9, 2)]);
	const [mark] = host.marks();
	assert.equal(host.state.sliceDoc(mark.from, mark.to), ']B');
});

test('a render of a source another party gave the diagram is not marked', () => {
	const { diagram, host } = pair('flowchart LR\n  A --> B');
	diagram.source = 'pie\n  "a" : 1';
	diagram.render([refused(1, 1, 3)]);
	assert.deepEqual(host.marks(), []);
});

test('after destroy, the diagram gets no source and its events mark nothing', async () => {
	const { diagram, host, sync } = pair('flowchart LR\n  A --> B');
	host.type(0, '%% x\n');
	sync.destroy();
	await sleep(40);
	assert.equal(diagram.sources.length, 1);
	diagram.source = diagram.sources[0];
	diagram.render([refused(1, 1, 3)]);
	assert.deepEqual(host.marks(), []);
});

test('stmDiagramSync is an editor extension', () => {
	const state = EditorState.create({ doc: 'flowchart LR', extensions: stmDiagramSync(new FakeDiagram()) });
	assert.equal(state.doc.toString(), 'flowchart LR');
});
