// The playground's examples. Each source is a file of ./examples, which PlaygroundExampleTests in
// tests/SplashTheMusical.Tests/Site checks with STM, so every file there is an example of this list.
const sources = import.meta.glob('./examples/*.{mmd,mockup}', { query: '?raw', import: 'default', eager: true })

function example(name, file) {
	const source = sources[`./examples/${file}.mmd`] ?? sources[`./examples/${file}.mockup`]
	if (source === undefined) throw new Error(`The playground has no example named ${file}.`)
	return { name, file, source }
}

export const examples = [
	example('Flowchart', 'flowchart'),
	example('Animated request flow', 'request-flow'),
	example('Sequence', 'sequence'),
	example('Class', 'class'),
	example('State', 'state'),
	example('ER', 'er'),
	example('C4', 'c4'),
	example('Requirement', 'requirement'),
	example('Block', 'block'),
	example('Mockup', 'account-settings'),
	example('AsyncAPI', 'asyncapi'),
	example('JSON Schema', 'json-schema'),
	example('GraphQL', 'graphql'),
	example('Protobuf', 'protobuf'),
	example('SQL', 'sql'),
	example('XML Schema', 'xsd'),
	example('WSDL', 'wsdl'),
]

// One row per preset of docs/animation.md, each with the viewer's question and an example per diagram type.
export const presets = [
	{
		name: 'Walk',
		question: 'What happens, in order?',
		examples: [
			example('Flowchart', 'walk-flowchart'),
			example('Sequence', 'walk-sequence'),
			example('State', 'walk-state'),
			example('Gantt', 'walk-gantt'),
			example('Git graph', 'walk-gitgraph'),
			example('Timeline', 'walk-timeline'),
		],
	},
	{
		name: 'Build',
		question: 'What is it made of?',
		examples: [
			example('Flowchart', 'build-flowchart'),
			example('Class', 'build-class'),
			example('Mindmap', 'build-mindmap'),
			example('XY chart', 'build-xychart'),
		],
	},
	{
		name: 'Tour',
		question: 'What is each part?',
		examples: [
			example('Flowchart', 'tour-flowchart'),
			example('ER', 'tour-er'),
			example('Pie', 'tour-pie'),
			example('Kanban', 'tour-kanban'),
		],
	},
	{
		name: 'Point',
		question: 'Where should I look?',
		examples: [
			example('Pie', 'point-pie'),
			example('XY chart', 'point-xychart'),
			example('Journey', 'point-journey'),
			example('Kanban', 'point-kanban'),
			example('Flowchart with only', 'point-flowchart-only'),
		],
	},
	{
		name: 'Flow',
		question: 'Which way does it move?',
		examples: [
			example('Flowchart', 'flow-flowchart'),
			example('Flowchart with path', 'flow-flowchart-path'),
			example('Sankey', 'flow-sankey'),
		],
	},
	{
		name: 'Auto',
		question: 'The preset the type gets',
		examples: [
			example('Flowchart', 'auto-flowchart'),
			example('Sequence', 'auto-sequence'),
			example('State', 'auto-state'),
			example('Gantt', 'auto-gantt'),
			example('Class', 'auto-class'),
			example('Pie', 'auto-pie'),
			example('Sankey', 'auto-sankey'),
		],
	},
]
