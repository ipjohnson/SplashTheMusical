// Holds the lint marks of splash-the-musical-editor: each diagnostic over its line, column and length, a point when the
// length is 0, held to the end of its line or of the source past them, and the same range from diagnosticRange.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { EditorState, Text } from '@codemirror/state';
import { DiagnosticSeverity, tryParse } from 'splash-the-musical';
import { diagnosticRange, severityName, stmLintDiagnostics, stmLintSource } from 'splash-the-musical-editor';

const source = 'flowchart LR\n  A --> B\n  B --> C';
const doc = Text.of(source.split('\n'));
const error = (line, column, length, rest = {}) => ({ severity: 'error', message: 'refused', line, column, length, ...rest });

const cases = [
	['a token over its length', error(2, 3, 1), 15, 16],
	['a point when the length is 0', error(2, 7, 0), 19, 19],
	['the start of the source with no line', error(0, 0, 4), 0, 0],
	['the end of the source past the last line', error(9, 1, 3), source.length, source.length],
	['the end of its line past the last column', error(1, 40, 2), 12, 14],
	['the start of its line with no column', error(3, 0, 1), 23, 24],
	['the end of the source past it', error(3, 9, 50), 31, source.length],
	['nothing for a negative length', error(2, 3, -2), 15, 15],
];

for (const [name, diagnostic, from, to] of cases) {
	test(`a diagnostic marks ${name}`, () => {
		const [mark] = stmLintDiagnostics(doc, [diagnostic]);
		assert.deepEqual([mark.from, mark.to], [from, to]);
		assert.deepEqual(diagnosticRange(source, diagnostic), { from, to });
	});
}

test('a mark has the message, the severity by name or by DiagnosticSeverity, and the code as its source', () => {
	const marks = stmLintDiagnostics(doc, [
		error(1, 1, 9, { code: 'STM-A001' }),
		{ ...error(1, 1, 0), severity: 'warning' },
		{ ...error(1, 1, 0), severity: DiagnosticSeverity.Error, code: null },
		{ ...error(1, 1, 0), severity: DiagnosticSeverity.Warning },
		{ ...error(1, 1, 0), severity: DiagnosticSeverity.Info },
	]);
	assert.deepEqual(
		marks.map((m) => m.severity),
		['error', 'warning', 'error', 'warning', 'info'],
	);
	assert.equal(marks[0].message, 'refused');
	assert.equal(marks[0].source, 'STM-A001');
	assert.equal('source' in marks[2], false);
	assert.equal(severityName('info'), 'info');
});

test('the refused token of a parse is marked over its text', () => {
	const text = 'sequenceDiagram\n  Alice ->> : Hi';
	const { diagnostics } = tryParse(text);
	assert.equal(diagnostics.length, 1);
	assert.ok(diagnostics[0].length > 0);
	const [mark] = stmLintDiagnostics(Text.of(text.split('\n')), diagnostics);
	assert.equal(mark.severity, 'error');
	assert.equal(text.slice(mark.from, mark.to), ': Hi');
	assert.deepEqual(diagnosticRange(text, diagnostics[0]), { from: mark.from, to: mark.to });
});

test('a lint source gives the marks of its check over the editor document', async () => {
	const state = EditorState.create({ doc: 'sequenceDiagram\n  Alice ->> : Hi' });
	const seen = [];
	const lint = stmLintSource(async (text) => {
		seen.push(text);
		return tryParse(text).diagnostics;
	});
	const marks = await lint({ state });
	assert.deepEqual(seen, [state.doc.toString()]);
	assert.equal(marks.length, 1);
	assert.equal(state.sliceDoc(marks[0].from, marks[0].to), ': Hi');
	assert.deepEqual(await stmLintSource(() => [])({ state }), []);
});
