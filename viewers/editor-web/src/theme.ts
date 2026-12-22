import { HighlightStyle, syntaxHighlighting } from '@codemirror/language';
import type { Extension } from '@codemirror/state';
import { EditorView } from '@codemirror/view';
import { stmTags } from './language.ts';
import type { StmKindName } from './source.ts';

/** The colours of a theme: the editor's own and one for each kind of the classifier. */
interface Palette {
	background: string;
	foreground: string;
	gutter: string;
	gutterText: string;
	activeLine: string;
	selection: string;
	kinds: Record<StmKindName, string>;
}

const light: Palette = {
	background: '#ffffff',
	foreground: '#24292f',
	gutter: '#f6f8fa',
	gutterText: '#6e7781',
	activeLine: '#f6f8fa',
	selection: '#0969da33',
	kinds: {
		'front-matter-key': '#0550ae',
		'front-matter-value': '#0a3069',
		directive: '#8250df',
		comment: '#6e7781',
		'diagram-type': '#cf222e',
		keyword: '#cf222e',
		id: '#953800',
		'class-name': '#8250df',
		property: '#0550ae',
		text: '#24292f',
		string: '#0a3069',
		number: '#0550ae',
		operator: '#116329',
		punctuation: '#57606a',
	},
};

const dark: Palette = {
	background: '#0d1117',
	foreground: '#c9d1d9',
	gutter: '#0d1117',
	gutterText: '#6e7681',
	activeLine: '#161b22',
	selection: '#388bfd40',
	kinds: {
		'front-matter-key': '#79c0ff',
		'front-matter-value': '#a5d6ff',
		directive: '#d2a8ff',
		comment: '#8b949e',
		'diagram-type': '#ff7b72',
		keyword: '#ff7b72',
		id: '#ffa657',
		'class-name': '#d2a8ff',
		property: '#79c0ff',
		text: '#c9d1d9',
		string: '#a5d6ff',
		number: '#79c0ff',
		operator: '#7ee787',
		punctuation: '#8b949e',
	},
};

function highlightStyle(palette: Palette): HighlightStyle {
	const specs = (Object.keys(stmTags) as StmKindName[]).map((kind) => ({
		tag: stmTags[kind],
		color: palette.kinds[kind],
		...(kind === 'comment' ? { fontStyle: 'italic' } : kind === 'diagram-type' ? { fontWeight: 'bold' } : {}),
	}));
	return HighlightStyle.define(specs);
}

function editorTheme(palette: Palette, isDark: boolean): Extension {
	return EditorView.theme(
		{
			'&': { color: palette.foreground, backgroundColor: palette.background },
			'.cm-scroller': { fontFamily: 'ui-monospace, SFMono-Regular, Menlo, Consolas, monospace' },
			'.cm-content': { caretColor: palette.foreground },
			'.cm-cursor, .cm-dropCursor': { borderLeftColor: palette.foreground },
			'&.cm-focused > .cm-scroller > .cm-selectionLayer .cm-selectionBackground, .cm-selectionBackground, .cm-content ::selection':
				{ backgroundColor: palette.selection },
			'.cm-gutters': { backgroundColor: palette.gutter, color: palette.gutterText, border: 'none' },
			'.cm-activeLine': { backgroundColor: palette.activeLine },
			'.cm-activeLineGutter': { backgroundColor: palette.activeLine },
		},
		{ dark: isDark },
	);
}

/** The colours of each kind on a light background. */
export const stmLightHighlightStyle: HighlightStyle = /* @__PURE__ */ highlightStyle(light);

/** The colours of each kind on a dark background. */
export const stmDarkHighlightStyle: HighlightStyle = /* @__PURE__ */ highlightStyle(dark);

/** The light theme: the editor's colours and stmLightHighlightStyle. */
export const stmLightTheme: Extension = [/* @__PURE__ */ editorTheme(light, false), /* @__PURE__ */ syntaxHighlighting(stmLightHighlightStyle)];

/** The dark theme: the editor's colours and stmDarkHighlightStyle. */
export const stmDarkTheme: Extension = [/* @__PURE__ */ editorTheme(dark, true), /* @__PURE__ */ syntaxHighlighting(stmDarkHighlightStyle)];
