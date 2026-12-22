import { defaultKeymap, history, historyKeymap, indentWithTab } from '@codemirror/commands';
import { lintGutter, lintKeymap } from '@codemirror/lint';
import { EditorState, type Extension } from '@codemirror/state';
import { EditorView, drawSelection, highlightActiveLine, highlightActiveLineGutter, keymap, lineNumbers } from '@codemirror/view';
import { stm } from './language.ts';
import { stmDiagramSync, type StmDiagramTarget } from './pairing.ts';
import { stmDarkTheme, stmLightTheme } from './theme.ts';

export interface StmSetupOptions {
	/** Whether to use stmDarkTheme rather than stmLightTheme. */
	readonly dark?: boolean;
}

/**
 * The extensions of an STM editor: line numbers, undo, the default keys with Tab to indent, the lint gutter, STM's
 * language and a theme.
 */
export function stmSetup(options: StmSetupOptions = {}): Extension {
	return [
		lineNumbers(),
		highlightActiveLineGutter(),
		history(),
		drawSelection(),
		highlightActiveLine(),
		keymap.of([...defaultKeymap, ...historyKeymap, ...lintKeymap, indentWithTab]),
		lintGutter(),
		stm(),
		options.dark ? stmDarkTheme : stmLightTheme,
	];
}

export interface StmEditorOptions extends StmSetupOptions {
	/** The element the editor is put in. */
	readonly parent: Element | DocumentFragment;
	/** The source to start with. Left out, it is the diagram's source, or empty without a diagram. */
	readonly doc?: string;
	/** The <stm-diagram> to keep in step with the editor. */
	readonly diagram?: StmDiagramTarget;
	/** The milliseconds after the last edit before the diagram gets the source, 250 when left out. */
	readonly delay?: number;
	/** More extensions, after those of stmSetup. */
	readonly extensions?: Extension;
}

/** An editor of STM source in parent, with stmSetup's extensions, paired with the diagram when one is given. */
export function stmEditor(options: StmEditorOptions): EditorView {
	const extensions: Extension[] = [stmSetup(options)];
	if (options.diagram) {
		extensions.push(stmDiagramSync(options.diagram, options.delay === undefined ? {} : { delay: options.delay }));
	}

	if (options.extensions) {
		extensions.push(options.extensions);
	}

	const doc = options.doc ?? options.diagram?.source ?? '';
	return new EditorView({ parent: options.parent, state: EditorState.create({ doc, extensions }) });
}
