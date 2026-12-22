// What any editor needs from STM, with no CodeMirror: the names of the classifier's kinds and the range of the source a
// diagnostic is about. The subpath splash-the-musical-editor/source exports it alone, for a host with another editor.
import { DiagnosticSeverity, SourceClassifier } from 'splash-the-musical';

/** The name SourceClassifier.kindName gives each SourceKind, as an editor's style names it. */
export type StmKindName =
	| 'front-matter-key'
	| 'front-matter-value'
	| 'directive'
	| 'comment'
	| 'diagram-type'
	| 'keyword'
	| 'id'
	| 'class-name'
	| 'property'
	| 'text'
	| 'string'
	| 'number'
	| 'operator'
	| 'punctuation';

/** The severity of a diagnostic as CodeMirror and the events of <stm-diagram> name it. */
export type StmSeverity = 'error' | 'warning' | 'info';

/**
 * A problem of a source: a StmDiagnostic of the events stm-render and stm-render-error, whose severity is a name, or a
 * MermaidDiagnostic of splash-the-musical, whose severity is a DiagnosticSeverity. line and column are 1-based and 0
 * when unknown, and length is the UTF-16 code units from there that the problem is about, 0 when unknown.
 */
export interface StmSourceDiagnostic {
	readonly severity: StmSeverity | number;
	readonly message: string;
	readonly line: number;
	readonly column: number;
	readonly length: number;
	readonly code?: string | null;
}

/** The kind name of a SourceKind. */
export function kindName(kind: number): StmKindName {
	return SourceClassifier.kindName(kind) as StmKindName;
}

/** The severity's name, from a name or a DiagnosticSeverity. */
export function severityName(severity: StmSeverity | number): StmSeverity {
	if (typeof severity === 'string') {
		return severity;
	}

	return severity === DiagnosticSeverity.Error ? 'error' : severity === DiagnosticSeverity.Warning ? 'warning' : 'info';
}

/**
 * The UTF-16 offsets of source that a diagnostic marks. A line or column past the end is held to the end of the source
 * or of its line, and a diagnostic with no line marks the start of the source. from equals to when the length is 0,
 * so an editor marks a point. Lines end at '\n', as in the source the renderer was given.
 */
export function diagnosticRange(source: string, diagnostic: StmSourceDiagnostic): { from: number; to: number } {
	if (diagnostic.line <= 0) {
		return { from: 0, to: 0 };
	}

	let lineStart = 0;
	for (let line = 1; line < diagnostic.line; line++) {
		const next = source.indexOf('\n', lineStart);
		if (next < 0) {
			return { from: source.length, to: source.length };
		}

		lineStart = next + 1;
	}

	const newline = source.indexOf('\n', lineStart);
	const lineEnd = newline < 0 ? source.length : newline;
	const from = Math.min(lineStart + Math.max(diagnostic.column - 1, 0), lineEnd);
	return { from, to: Math.min(from + Math.max(diagnostic.length, 0), source.length) };
}
