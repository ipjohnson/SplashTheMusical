import { setDiagnostics, type Diagnostic } from '@codemirror/lint';
import { ChangeSet, type EditorState, type Extension, type Text, type TransactionSpec } from '@codemirror/state';
import { ViewPlugin } from '@codemirror/view';
import { stmLintDiagnostics } from './lint.ts';
import type { StmSourceDiagnostic } from './source.ts';

/**
 * What the pairing needs of an <stm-diagram>: its source, and the events stm-render and stm-render-error with their
 * diagnostics. A StmDiagramElement of splash-the-musical-viewer is one.
 */
export interface StmDiagramTarget extends EventTarget {
	source: string;
}

export interface StmDiagramSyncOptions {
	/** The milliseconds after the last edit before the diagram gets the source, 250 when left out. */
	readonly delay?: number;
}

/** What the pairing needs of an editor. An EditorView is one. */
export interface StmEditorHost {
	readonly state: EditorState;
	dispatch(spec: TransactionSpec): void;
}

/** The default milliseconds between the last edit and the diagram's new source. */
export const StmSyncDelay = 250;

/**
 * Keeps an <stm-diagram> in step with an editor. It gives the diagram the editor's source at once, and again each
 * delay after the last edit. It marks the diagnostics of each stm-render and stm-render-error over the source the
 * diagram drew, mapped through the edits made since, and a failure with no diagnostics at the start of the source.
 */
export class StmDiagramSync {
	readonly #host: StmEditorHost;
	readonly #element: StmDiagramTarget;
	readonly #delay: number;
	readonly #listener = (event: Event) => this.#mark(event);
	#timer: ReturnType<typeof setTimeout> | null = null;
	/** The document the diagram was given last, and the source of it. */
	#sent: Text;
	#sentSource: string;
	/** The changes from #sent to the editor's document. */
	#since: ChangeSet;
	#destroyed = false;

	constructor(host: StmEditorHost, element: StmDiagramTarget, options: StmDiagramSyncOptions = {}) {
		this.#host = host;
		this.#element = element;
		this.#delay = options.delay ?? StmSyncDelay;
		this.#sent = host.state.doc;
		this.#sentSource = this.#sent.toString();
		this.#since = ChangeSet.empty(this.#sent.length);
		element.addEventListener('stm-render', this.#listener);
		element.addEventListener('stm-render-error', this.#listener);
		element.source = this.#sentSource;
	}

	/** Takes the changes of a transaction or a view update, and gives the diagram the source a delay after the last. */
	update(update: { readonly docChanged: boolean; readonly changes: ChangeSet }): void {
		if (!update.docChanged || this.#destroyed) {
			return;
		}

		this.#since = this.#since.compose(update.changes);
		if (this.#timer !== null) {
			clearTimeout(this.#timer);
		}

		this.#timer = setTimeout(() => this.flush(), this.#delay);
	}

	/** Gives the diagram the editor's source now, when it differs from the source it was given last. */
	flush(): void {
		if (this.#timer !== null) {
			clearTimeout(this.#timer);
			this.#timer = null;
		}

		if (this.#destroyed || this.#since.empty) {
			return;
		}

		this.#sent = this.#host.state.doc;
		this.#sentSource = this.#sent.toString();
		this.#since = ChangeSet.empty(this.#sent.length);
		this.#element.source = this.#sentSource;
	}

	destroy(): void {
		this.#destroyed = true;
		if (this.#timer !== null) {
			clearTimeout(this.#timer);
			this.#timer = null;
		}

		this.#element.removeEventListener('stm-render', this.#listener);
		this.#element.removeEventListener('stm-render-error', this.#listener);
	}

	#mark(event: Event): void {
		// The diagram fires only for its source, so a source another party gave it is not the editor's to mark.
		if (this.#destroyed || this.#element.source !== this.#sentSource) {
			return;
		}

		const detail = (event as CustomEvent<{ message?: string; diagnostics?: readonly StmSourceDiagnostic[] }>).detail;
		let diagnostics = detail?.diagnostics ?? [];
		if (event.type === 'stm-render-error' && diagnostics.length === 0) {
			diagnostics = [{ severity: 'error', message: detail?.message ?? 'The source does not draw.', line: 0, column: 0, length: 0 }];
		}

		const since = this.#since;
		const marks = stmLintDiagnostics(this.#sent, diagnostics).map((mark): Diagnostic => {
			if (since.empty) {
				return mark;
			}

			const from = since.mapPos(mark.from, 1);
			return { ...mark, from, to: Math.max(from, since.mapPos(mark.to, -1)) };
		});
		this.#host.dispatch(setDiagnostics(this.#host.state, marks));
	}
}

/**
 * An editor extension that keeps an <stm-diagram> in step with the editor, as StmDiagramSync says. The diagram gets
 * the editor's source when the editor starts, so a diagram paired with an editor takes its source from it alone.
 */
export function stmDiagramSync(element: StmDiagramTarget, options: StmDiagramSyncOptions = {}): Extension {
	return ViewPlugin.define((view) => new StmDiagramSync(view, element, options));
}
