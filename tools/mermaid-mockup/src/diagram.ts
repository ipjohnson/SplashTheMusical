// The mockup type as mermaid.js's diagram API takes it: a db, a parser and a renderer over STM's Mockup.default_.
//
// mermaid.js reads the front matter itself and hands a diagram only its title and the config it merged from the site
// config, the front matter and the directives. The renderer gives STM the title in a front matter of its own and that
// config as the site config, and replaces the svg element mermaid.js made with the one STM writes. STM measures text
// with its own width tables, so the SVG is the one stm render draws of the same source and config.
import type { DiagramDefinition, MermaidConfig } from './mermaid.ts';
import {
	Mockup,
	MermaidDiagnostic,
	MermaidDocument,
	RenderOptions,
	mermaidValue,
	parse,
	render,
	renderDocument,
} from 'splash-the-musical';

interface Log {
	warn: (...message: unknown[]) => void;
}

/** What mermaid.js gives a diagram before it draws it, and the document the parse read. */
interface MockupDb {
	config: MermaidConfig;
	title: string;
	frontmatterLines: number;
	/** The text the parse read, and its document. */
	parsed: { text: string; document: MermaidDocument } | null;
	clear(): void;
	setDiagramTitle(title: string): void;
	getDiagramTitle(): string;
	setFrontmatterLineOffset(offset: number): void;
}

let log: Log = console;

const db: MockupDb = {
	config: {},
	title: '',
	frontmatterLines: 0,
	parsed: null,
	clear() {
		this.config = {};
		this.title = '';
		this.frontmatterLines = 0;
		this.parsed = null;
	},
	setDiagramTitle(title: string) {
		this.title = title;
	},
	getDiagramTitle() {
		return this.title;
	},
	setFrontmatterLineOffset(offset: number) {
		this.frontmatterLines = offset;
	},
};

/**
 * The text mermaid.js's encodeEntities wrote back as it was: it writes `#name;` as `ﬂ°name¶ß` and `#123;` as
 * `ﬂ°°123¶ß`, which a colour such as `color: #333;` is. Its other change, the last `;` of a line that holds `style`, a
 * `:` and a `#`, cannot be undone, and the renderer, which mermaid.js gives the text before it encodes it, draws that
 * text instead.
 */
export function decodeEntities(text: string): string {
	return text.replace(/ﬂ°°(\d+)¶ß/g, '#$1;').replace(/ﬂ°(\w+)¶ß/g, '#$1;');
}

/**
 * The source STM reads: the title in a front matter, and the text. The front matter takes as many lines as the one
 * mermaid.js took away, so a problem's line is the line of the source as it was written.
 */
export function stmSource(text: string, title: string, frontmatterLines: number): string {
	if (title === '' && frontmatterLines < 2) {
		return text;
	}

	const lines = ['---'];
	if (title !== '') {
		lines.push(`title: ${JSON.stringify(title)}`);
	}
	while (lines.length < frontmatterLines - 1) {
		lines.push('');
	}
	lines.push('---');
	return lines.join('\n') + '\n' + text;
}

/** mermaid.js's config as STM's site config. JSON leaves out a function and an undefined value, as STM's config has none. */
function siteConfig(config: MermaidConfig) {
	return mermaidValue(JSON.parse(JSON.stringify(config)));
}

function renderOptions(id: string, diagnostics: MermaidDiagnostic[]): RenderOptions {
	const options = new RenderOptions();
	options.svgId = id;
	options.siteConfig = siteConfig(db.config);
	options.diagnostics = diagnostics;
	return options;
}

/** The document that holds the svg element mermaid.js made, which is a sandboxed frame's under securityLevel sandbox. */
function documentOf(id: string): Document {
	if (db.config.securityLevel === 'sandbox') {
		const frame = document.querySelector<HTMLIFrameElement>(`[id="i${id}"]`);
		if (frame?.contentDocument) {
			return frame.contentDocument;
		}
	}
	return document;
}

function draw(text: string, id: string): void {
	const source = stmSource(text, db.title, db.frontmatterLines);
	const diagnostics: MermaidDiagnostic[] = [];
	const options = renderOptions(id, diagnostics);
	const rendered = db.parsed?.text === source ? renderDocument(db.parsed.document, options, Mockup.default_) : render(source, options, Mockup.default_);
	for (const diagnostic of diagnostics) {
		log.warn(`mockup: ${diagnostic.toString()}`);
	}

	const owner = documentOf(id);
	const target = owner.querySelector(`[id="${id}"]`);
	if (!target) {
		throw new Error(`mockup: mermaid.js made no svg element with the id ${id}.`);
	}
	const svg = new DOMParser().parseFromString(rendered.svg, 'image/svg+xml').documentElement;
	target.replaceWith(owner.importNode(svg, true));
}

export const diagram: DiagramDefinition = {
	db,
	parser: {
		parse(text: string) {
			// mermaid.js adds a line feed to the text it gives the parser and not to the one it gives the renderer.
			const decoded = decodeEntities(text.endsWith('\n') ? text.slice(0, -1) : text);
			const source = stmSource(decoded, db.title, db.frontmatterLines);
			db.parsed = { text: source, document: parse(source, undefined, Mockup.default_) };
		},
	},
	renderer: { draw },
	styles: () => '',
	init(config: MermaidConfig) {
		db.config = config;
	},
	injectUtils(mermaidLog: Log) {
		log = mermaidLog;
	},
};
