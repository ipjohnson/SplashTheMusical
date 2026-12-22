import { linter, type Diagnostic, type LintSource } from '@codemirror/lint';
import type { Extension, Text } from '@codemirror/state';
import { severityName, type StmSourceDiagnostic } from './source.ts';

/**
 * CodeMirror's diagnostics of STM's, each over its line, column and length in doc, as diagnosticRange has it: a
 * point when the length is 0, the start of doc when the line is 0, and held to the end of its line or of doc past
 * them. A diagnostic's code is its source, which the tooltip shows.
 */
export function stmLintDiagnostics(doc: Text, diagnostics: readonly StmSourceDiagnostic[]): Diagnostic[] {
	const marks: Diagnostic[] = [];
	for (const diagnostic of diagnostics) {
		const { from, to } = rangeIn(doc, diagnostic);
		const mark: Diagnostic = { from, to, severity: severityName(diagnostic.severity), message: diagnostic.message };
		if (diagnostic.code) {
			mark.source = diagnostic.code;
		}

		marks.push(mark);
	}

	return marks;
}

/** A check of a source that gives its diagnostics, such as one over tryParse of splash-the-musical. */
export type StmSourceCheck = (source: string) => readonly StmSourceDiagnostic[] | Promise<readonly StmSourceDiagnostic[]>;

/** The lint source of a check: the marks of the diagnostics it gives for the editor's document. */
export function stmLintSource(check: StmSourceCheck): LintSource {
	return async (view) => {
		const doc = view.state.doc;
		return stmLintDiagnostics(doc, await check(doc.toString()));
	};
}

/**
 * A linter of a check the host runs on the source, for an editor with no <stm-diagram> beside it. CodeMirror runs it
 * after each pause in typing, as linter's config says.
 */
export function stmLinter(check: StmSourceCheck, config?: Parameters<typeof linter>[1]): Extension {
	return linter(stmLintSource(check), config);
}

function rangeIn(doc: Text, diagnostic: StmSourceDiagnostic): { from: number; to: number } {
	if (diagnostic.line <= 0) {
		return { from: 0, to: 0 };
	}

	if (diagnostic.line > doc.lines) {
		return { from: doc.length, to: doc.length };
	}

	const line = doc.line(diagnostic.line);
	const from = Math.min(line.from + Math.max(diagnostic.column - 1, 0), line.to);
	return { from, to: Math.min(from + Math.max(diagnostic.length, 0), doc.length) };
}
