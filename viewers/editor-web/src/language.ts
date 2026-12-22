// The CodeMirror language of STM source. Its parser runs SourceClassifier.classify of the viewer kernel on the whole
// document and builds a flat tree with a node for each span, whose type is the span's kind. styleTags gives each type
// its tag of stmTags, so a HighlightStyle colours the source by the classifier's kinds.
import { Language, LanguageSupport, defineLanguageFacet, languageDataProp } from '@codemirror/language';
import { NodeSet, NodeType, Parser, Tree, type Input, type PartialParse, type TreeFragment } from '@lezer/common';
import { Tag, styleTags, tags as t } from '@lezer/highlight';
import { SourceClassifier, SourceKind } from 'splash-the-musical';
import type { StmKindName } from './source.ts';

/**
 * The highlight tag of each kind of the classifier. Each is a tag of its own, derived from a standard tag of
 * @lezer/highlight, so a HighlightStyle that styles the standard tags colours STM source too, and one that styles these
 * tags tells apart kinds that share a standard tag.
 */
export const stmTags: Readonly<Record<StmKindName, Tag>> = {
	'front-matter-key': Tag.define('front-matter-key', t.attributeName),
	'front-matter-value': Tag.define('front-matter-value', t.attributeValue),
	directive: Tag.define('directive', t.meta),
	comment: Tag.define('comment', t.comment),
	'diagram-type': Tag.define('diagram-type', t.definitionKeyword),
	keyword: Tag.define('keyword', t.keyword),
	id: Tag.define('id', t.variableName),
	'class-name': Tag.define('class-name', t.className),
	property: Tag.define('property', t.propertyName),
	text: Tag.define('text', t.content),
	string: Tag.define('string', t.string),
	number: Tag.define('number', t.number),
	operator: Tag.define('operator', t.operator),
	punctuation: Tag.define('punctuation', t.punctuation),
};

/** The SourceKinds in the order of their values, which is the order of the node types after the top one. */
const kinds: readonly number[] = [
	SourceKind.FrontMatterKey,
	SourceKind.FrontMatterValue,
	SourceKind.Directive,
	SourceKind.Comment,
	SourceKind.DiagramType,
	SourceKind.Keyword,
	SourceKind.Id,
	SourceKind.ClassName,
	SourceKind.Property,
	SourceKind.Text,
	SourceKind.String,
	SourceKind.Number,
	SourceKind.Operator,
	SourceKind.Punctuation,
];

/** The tag of a SourceKind. */
export function stmTagOf(kind: number): Tag {
	return stmTags[SourceClassifier.kindName(kind) as StmKindName];
}

const data = defineLanguageFacet({ commentTokens: { line: '%%' } });

// The node type of a kind is its value plus one, and 0 is the document.
const nodeName = (kind: number) =>
	SourceClassifier.kindName(kind)
		.split('-')
		.map((word) => word.charAt(0).toUpperCase() + word.slice(1))
		.join('');
const styles: Record<string, Tag> = {};
for (const kind of kinds) {
	styles[nodeName(kind)] = stmTagOf(kind);
}

const nodeSet = new NodeSet([
	NodeType.define({ id: 0, name: 'Document', top: true, props: [[languageDataProp, data]] }),
	...kinds.map((kind) => NodeType.define({ id: kind + 1, name: nodeName(kind) })),
]).extend(styleTags(styles));

class StmParse implements PartialParse {
	parsedPos: number;
	stoppedAt: number | null = null;
	readonly #input: Input;
	readonly #from: number;
	readonly #to: number;

	constructor(input: Input, from: number, to: number) {
		this.#input = input;
		this.#from = from;
		this.#to = to;
		this.parsedPos = from;
	}

	advance(): Tree {
		const from = this.#from;
		const buffer: number[] = [];
		for (const span of SourceClassifier.classify(this.#input.read(from, this.#to))) {
			buffer.push(span.kind + 1, from + span.start, from + span.start + span.length, 4);
		}

		this.parsedPos = this.#to;
		return Tree.build({ buffer, nodeSet, topID: 0, start: from, length: this.#to - from });
	}

	stopAt(pos: number): void {
		this.stoppedAt = pos;
	}
}

class StmParser extends Parser {
	override createParse(input: Input, _fragments: readonly TreeFragment[], ranges: readonly { from: number; to: number }[]): PartialParse {
		const from = ranges.length > 0 ? ranges[0]!.from : 0;
		const to = ranges.length > 0 ? ranges[ranges.length - 1]!.to : input.length;
		return new StmParse(input, from, to);
	}
}

/** The language of STM source: Mermaid of every type STM parses, mockup and the front matter with its animation: block. */
export const stmLanguage = new Language(data, new StmParser(), [], 'stm');

/** STM's language, as an extension of an editor. Its line comment is %%. */
export function stm(): LanguageSupport {
	return new LanguageSupport(stmLanguage);
}
