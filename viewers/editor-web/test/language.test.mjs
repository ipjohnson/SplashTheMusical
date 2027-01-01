// Holds the language of splash-the-musical-editor to SourceClassifier.classify: each kind has a tag of its own derived
// from a standard tag, and highlighting a source gives each span of the classifier the class of its kind.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { ensureSyntaxTree } from '@codemirror/language';
import { EditorState } from '@codemirror/state';
import { classHighlighter, highlightTree, tagHighlighter, tags } from '@lezer/highlight';
import { SourceClassifier, SourceKind } from 'splash-the-musical';
import { kindName, stm, stmLanguage, stmTagOf, stmTags } from 'splash-the-musical-editor';

const kinds = Object.keys(SourceKind)
	.filter((key) => typeof SourceKind[key] === 'number')
	.map((key) => SourceKind[key]);

const parents = {
	'front-matter-key': tags.attributeName,
	'front-matter-value': tags.attributeValue,
	directive: tags.meta,
	comment: tags.comment,
	'diagram-type': tags.definitionKeyword,
	keyword: tags.keyword,
	id: tags.variableName,
	'class-name': tags.className,
	property: tags.propertyName,
	text: tags.content,
	string: tags.string,
	number: tags.number,
	operator: tags.operator,
	punctuation: tags.punctuation,
};

const sources = {
	flowchart: [
		'---',
		'title: Orders',
		'animation:',
		'  steps:',
		'    - show: A',
		'---',
		'%%{init: {"theme": "dark"}}%%',
		'flowchart LR',
		'  %% the order flow',
		'  A[Order placed] -->|yes| B{"In stock?"}',
		'  B -.-> C((Ship)):::done',
		'  subgraph S [Store]',
		'    D@{ shape: rounded }',
		'  end',
		'  classDef done fill:#9f6,stroke-width:4px',
		'  style A fill:#f9f',
	].join('\n'),
	mockup: ['mockup', 'body:', '  - div#main.card:', '      text: "Hello"', 'style: |', '  .card > p:hover { color: red; }'].join('\n'),
	sequence: ['sequenceDiagram', '  participant Alice', '  Alice->>Bob: Hi 42', '  Note right of Bob: thinks'].join('\n'),
	jsonSchema: [
		'{',
		'  "$schema": "https://json-schema.org/draft/2020-12/schema",',
		'  "properties": { "age": { "type": "integer", "minimum": 18 } }',
		'}',
	].join('\n'),
	graphql: [
		'---',
		"title: A shop's API",
		'---',
		'graphql',
		'"""',
		'The shop, where a type is a word.',
		'"""',
		'type Query @key(fields: "id") {',
		'  orders(first: Int = 10): [Order!]! # newest first',
		'}',
	].join('\n'),
	sql: [
		'sql',
		'-- The orders of a shop',
		'CREATE TABLE "order" (',
		"  note varchar(80) DEFAULT 'none',",
		'  customer_id int REFERENCES customer',
		');',
	].join('\n'),
	unknown: 'notADiagram "quoted" 12 %% comment',
};

function stateOf(doc) {
	return EditorState.create({ doc, extensions: stm() });
}

// The runs of the highlighter over the tree of the language, each [from, to, class].
function highlighted(doc, highlighter) {
	const tree = ensureSyntaxTree(stateOf(doc), doc.length, 5000);
	assert.ok(tree, 'The language parses the whole source.');
	const runs = [];
	highlightTree(tree, highlighter, (from, to, cls) => runs.push([from, to, cls]));
	return runs;
}

// The runs a highlighter of the class of each kind makes of the classifier's spans: one for each span.
function expectedRuns(doc, classOf) {
	return SourceClassifier.classify(doc).map((span) => [span.start, span.start + span.length, classOf(span.kind)]);
}

const byKind = tagHighlighter(kinds.map((kind) => ({ tag: stmTagOf(kind), class: `stm-${kindName(kind)}` })));

test('each kind of the classifier has a tag, and no two share one', () => {
	assert.equal(kinds.length, 14);
	assert.deepEqual(new Set(kinds.map(kindName)), new Set(Object.keys(stmTags)));
	assert.equal(new Set(kinds.map(stmTagOf)).size, kinds.length);
});

test('each tag is derived from the standard tag of its kind', () => {
	for (const kind of kinds) {
		const name = kindName(kind);
		assert.ok(stmTagOf(kind).set.includes(parents[name]), `The tag of ${name} is not derived from its standard tag.`);
		assert.equal(stmTags[name], stmTagOf(kind));
	}
});

test('the language is named stm and comments with %%', () => {
	assert.equal(stmLanguage.name, 'stm');
	const state = stateOf('flowchart LR\n  A --> B');
	assert.deepEqual(state.languageDataAt('commentTokens', 0), [{ line: '%%' }]);
});

for (const [name, doc] of Object.entries(sources)) {
	test(`the highlighting of a ${name} source is the classifier's spans, each in the class of its kind`, () => {
		const runs = highlighted(doc, byKind);
		assert.ok(runs.length > 0);
		assert.deepEqual(runs, expectedRuns(doc, (kind) => `stm-${kindName(kind)}`));
	});
}

test('a highlighter of the standard tags alone colours each kind by its standard tag', () => {
	const doc = sources.flowchart;
	const runs = highlighted(doc, classHighlighter);
	const at = (from) => runs.find(([start, end]) => start <= from && from < end)?.[2];
	assert.equal(at(doc.indexOf('flowchart')), 'tok-keyword');
	assert.equal(at(doc.indexOf('title')), 'tok-propertyName');
	assert.equal(at(doc.indexOf('-.->')), 'tok-operator');
	assert.equal(at(doc.indexOf('subgraph')), 'tok-keyword');
	assert.equal(at(doc.indexOf('"In stock?"')), 'tok-string');
	assert.equal(at(doc.indexOf('%% the order')), 'tok-comment');
	assert.equal(at(doc.indexOf('4px')), 'tok-number');
});

test('the keys and the values of a JSON Schema are coloured apart', () => {
	const doc = sources.jsonSchema;
	const runs = highlighted(doc, byKind);
	const at = (text) => runs.find(([start, end]) => doc.slice(start, end) === text)?.[2];
	assert.equal(at('"$schema"'), 'stm-property');
	assert.equal(at('"minimum"'), 'stm-property');
	assert.equal(at('"integer"'), 'stm-string');
	assert.equal(at('18'), 'stm-number');
});

test('the words of a GraphQL schema are coloured apart from its descriptions', () => {
	const doc = sources.graphql;
	const runs = highlighted(doc, byKind);
	const at = (from) => runs.find(([start, end]) => start <= from && from < end)?.[2];
	assert.equal(at(doc.indexOf('graphql')), 'stm-diagram-type');
	assert.equal(at(doc.indexOf('a type is')), 'stm-string');
	assert.equal(at(doc.indexOf('type Query')), 'stm-keyword');
	assert.equal(at(doc.indexOf('Query')), 'stm-id');
	assert.equal(at(doc.indexOf('"id"')), 'stm-string');
	assert.equal(at(doc.indexOf('10')), 'stm-number');
	assert.equal(at(doc.indexOf('!]')), 'stm-operator');
	assert.equal(at(doc.indexOf('# newest')), 'stm-comment');
});

test('the words of a SQL file are coloured apart from its names and comments', () => {
	const doc = sources.sql;
	const runs = highlighted(doc, byKind);
	const at = (from) => runs.find(([start, end]) => start <= from && from < end)?.[2];
	assert.equal(at(0), 'stm-diagram-type');
	assert.equal(at(doc.indexOf('-- The')), 'stm-comment');
	assert.equal(at(doc.indexOf('CREATE')), 'stm-keyword');
	assert.equal(at(doc.indexOf('"order"')), 'stm-string');
	assert.equal(at(doc.indexOf('note')), 'stm-id');
	assert.equal(at(doc.indexOf('80')), 'stm-number');
	assert.equal(at(doc.indexOf("'none'")), 'stm-string');
});

test('an edit gives the tree of the new source', () => {
	let state = stateOf('flowchart LR\n  A --> B');
	state = state.update({ changes: { from: state.doc.length, insert: '\n  B --> C["quoted"]' } }).state;
	const doc = state.doc.toString();
	const tree = ensureSyntaxTree(state, doc.length, 5000);
	const runs = [];
	highlightTree(tree, byKind, (from, to, cls) => runs.push([from, to, cls]));
	assert.deepEqual(runs, expectedRuns(doc, (kind) => `stm-${kindName(kind)}`));
});
