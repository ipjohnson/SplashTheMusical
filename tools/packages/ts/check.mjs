// Checks the functions and exports of tools/packages/ts/index.ts in the npm package splash-the-musical that
// tools/packages/transpiled.sh builds in <folder>: a host's layout engine as the site's samples write it, the subpath
// schema-modules, a flowchart built from nothing, the wrappers of the overloads C# names one way, and the time of RenderDeadline and of an
// animation. It prints each problem and exits with 1 on any.
//
//   node tools/packages/ts/check.mjs <folder>
import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const [folderArg] = process.argv.slice(2);
if (!folderArg) {
	console.error('usage: node tools/packages/ts/check.mjs <folder>');
	process.exit(2);
}
const stm = await import(pathToFileURL(resolve(folderArg, 'dist/index.js')).href);

const problems = [];
const check = (condition, what) => {
	if (!condition) {
		problems.push(what);
	}
};
const throws = (call, what) => {
	try {
		call();
		problems.push(`${what} did not throw`);
	} catch {
		// Expected.
	}
};

// A layout engine of the host, called by its name layout with a CancellationToken.
const tokens = [];
const row = {
	name: 'row',
	layout(graph, cancellationToken) {
		tokens.push(cancellationToken);
		cancellationToken.throwIfCancellationRequested();
		let x = 0;
		for (const node of graph.nodes) {
			node.x = x + node.width / 2;
			node.y = node.height / 2;
			x += node.width + graph.nodeSpacing;
		}
		graph.width = x;
		graph.height = Math.max(...graph.nodes.map(node => node.height));
	},
};
const rowOptions = new stm.MermaidOptions();
rowOptions.siteConfig = stm.mermaidValue({ layout: 'row' });
const rowMermaid = stm.createMermaid({ options: rowOptions, layoutEngines: [row] });
check(stm.renderSvg('flowchart LR\n  a --> b', undefined, rowMermaid).startsWith('<svg'), 'a render with the engine row gives an SVG');
check(tokens.length === 1, `the engine row is called once, not ${tokens.length} times`);
check(tokens[0] instanceof stm.CancellationToken, 'the engine row gets a CancellationToken');

// The subpath schema-modules exports each module of C#'s SchemaModules, and a source of one without its module names it.
const core = await import(pathToFileURL(resolve(folderArg, 'dist/core.js')).href);
const schemaModules = await import(pathToFileURL(resolve(folderArg, 'dist/schema-modules.js')).href);
const members = Object.entries(Object.getOwnPropertyDescriptors(core.SchemaModules)).filter(([, d]) => d.get !== undefined).map(([name]) => name);
check(members.sort().join() === Object.keys(schemaModules).sort().join(), `schema-modules exports ${Object.keys(schemaModules)}, and SchemaModules has ${members}`);
check(core.SchemaModules.all.length === schemaModules.all.length, 'schema-modules.all has every module of SchemaModules.all');
check(core.SchemaModules.all.every((module, i) => module === schemaModules.all[i]), 'schema-modules.all has the modules of SchemaModules.all');
check(stm.SchemaModules === undefined, 'the root does not export the class SchemaModules, which a bundler keeps whole');
const avroSource = 'avro\n{"type": "record", "name": "Order", "fields": [{"name": "id", "type": "long"}]}';
const missing = stm.tryParse(avroSource).diagnostics[0]?.message ?? '';
const [, missingExport, missingSubpath] = /the export (\w+) of splash-the-musical\/([\w-]+) in JavaScript/.exec(missing) ?? [];
check(missingExport === 'avro' && missingExport in schemaModules, `an avro source without the module names an export of schema-modules, not: ${missing}`);
const manifest = JSON.parse(readFileSync(resolve(folderArg, 'package.json'), 'utf8'));
check(manifest.exports[`./${missingSubpath}`]?.default === './dist/schema-modules.js', `the subpath ${missingSubpath} that the problem names is the package's`);
check(stm.renderSvg(avroSource, undefined, stm.createMermaid({ modules: [schemaModules.avro] })).includes('>Order<'), 'an avro source draws with the module');

const graphQLSource = 'graphql\ntype Query { order(id: ID!): Order }\ntype Order { id: ID! }';
check(/the export graphQL of splash-the-musical\/schema-modules/.test(stm.tryParse(graphQLSource).diagnostics[0]?.message ?? ''), 'a graphql source without the module names the export graphQL');
const onOrder = new stm.RenderOptions();
onOrder.focus = 'Query > order';
const drawnOrder = stm.renderSvg(graphQLSource, onOrder, stm.createMermaid({ modules: [schemaModules.graphQL] }));
check(drawnOrder.includes('>returns<'), 'a graphql source draws the arguments of a field with the module');

const protobufSource = 'protobuf\nservice Orders { rpc Watch(Key) returns (stream Order); }\nmessage Key {}\nmessage Order { optional string id = 1; }';
check(/the export protobuf of splash-the-musical\/schema-modules/.test(stm.tryParse(protobufSource).diagnostics[0]?.message ?? ''), 'a protobuf source without the module names the export protobuf');
const onWatch = new stm.RenderOptions();
onWatch.focus = 'Orders > Watch > response';
const drawnWatch = stm.renderSvg(protobufSource, onWatch, stm.createMermaid({ modules: [schemaModules.protobuf] }));
check(drawnWatch.includes('>optional string<'), 'a protobuf source draws the message of a response with the module');

const xsdSource = 'xsd\n<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"><xs:complexType name="Gift"><xs:complexContent><xs:extension base="Line"/></xs:complexContent></xs:complexType>'
	+ '<xs:complexType name="Line"><xs:sequence><xs:element name="sku" type="xs:string" maxOccurs="unbounded"/></xs:sequence></xs:complexType></xs:schema>';
check(/the export xsd of splash-the-musical\/schema-modules/.test(stm.tryParse(xsdSource).diagnostics[0]?.message ?? ''), 'an xsd source without the module names the export xsd');
const onGift = new stm.RenderOptions();
onGift.focus = 'Gift';
const drawnGift = stm.renderSvg(xsdSource, onGift, stm.createMermaid({ modules: [schemaModules.xsd] }));
check(drawnGift.includes('>extends Line<') && drawnGift.includes('>1..*<'), 'an xsd source draws the fields of the type it extends with the module');

const wsdlSource = 'wsdl\n<definitions xmlns="http://schemas.xmlsoap.org/wsdl/" targetNamespace="urn:a" xmlns:a="urn:a">'
	+ '<types><schema xmlns="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:a"><element name="order"><complexType><sequence><element name="sku" type="string"/></sequence></complexType></element></schema></types>'
	+ '<message name="Place"><part name="body" element="a:order"/></message><portType name="Orders"><operation name="Place"><input message="a:Place"/></operation></portType></definitions>';
check(/the export wsdl of splash-the-musical\/schema-modules/.test(stm.tryParse(wsdlSource).diagnostics[0]?.message ?? ''), 'a wsdl source without the module names the export wsdl');
const onBody = new stm.RenderOptions();
onBody.focus = 'Orders > Place > input > body';
check(stm.renderSvg(wsdlSource, onBody, stm.createMermaid({ modules: [schemaModules.wsdl] })).includes('>sku<'), 'a wsdl source draws the fields of the element of a message with the module');

const sqlSource = 'sql\nCREATE TABLE a (id int PRIMARY KEY);\nCREATE TABLE b ("_a_" int REFERENCES a);';
check(/the export sql of splash-the-musical\/schema-modules/.test(stm.tryParse(sqlSource).diagnostics[0]?.message ?? ''), 'a sql source without the module names the export sql');
const drawnTables = stm.renderSvg(sqlSource, undefined, stm.createMermaid({ modules: [schemaModules.sql] }));
check(drawnTables.includes('>_a_<') && drawnTables.includes('id_entity-a-0_entity-b-1_0'), 'a sql source draws its tables and their foreign key with the module');

// A flowchart built from nothing has the type and keyword of C#'s new FlowchartDocument().
const order = new stm.FlowchartDocument();
check(order.diagramType === 'flowchart-v2', `new FlowchartDocument().diagramType is ${order.diagramType}`);
check(order.keyword === 'flowchart', `new FlowchartDocument().keyword is ${order.keyword}`);
order.direction = 'LR';
order.nodes.push(new stm.FlowchartNode('A'), new stm.FlowchartNode('B'));
order.edges.push(new stm.FlowchartEdge('A', 'B', 'A-B'));
const written = stm.write(order);
check(written.startsWith('flowchart LR'), `write of a new FlowchartDocument starts ${JSON.stringify(written.slice(0, 20))}`);
const parsed = stm.parse(written);
check(parsed.diagramType === 'flowchart-v2' && parsed.nodes.length === 2, 'the written flowchart parses back with its nodes');

// renderDocumentSvg gives the SVG renderDocument gives, and the styles are those of the document's type.
check(stm.renderDocumentSvg(order) === stm.renderDocument(order).svg, 'renderDocumentSvg gives renderDocument(...).svg');
const styles = stm.resolveStyles(order);
check(styles.key.diagramType === 'flowchart-v2', `resolveStyles gives the styles of ${styles.key.diagramType}`);
check(stm.resolveTypeStyles('pie').key.diagramType === 'pie', 'resolveTypeStyles gives the styles of its type');
const styled = new stm.RenderOptions();
styled.styles = styles;
check(stm.renderDocumentSvg(order, styled) === stm.renderDocumentSvg(order), 'a render with resolved styles draws what one without does');

// The values of the structs C# builds with a positional constructor or default arguments.
const paint = stm.lookPaint('#fff7ed', '#fdba74');
check(paint.fill === '#fff7ed' && paint.stroke === '#fdba74', 'lookPaint keeps its fill and stroke');
const metrics = stm.textMetrics(10, 8, 2);
check(metrics.width === 10 && metrics.ascent === 8 && metrics.descent === 2, 'textMetrics keeps its width, ascent and descent');
const plain = stm.mermaidIcon('<rect width="16" height="16"/>');
check(
	plain.width === 16 && plain.height === 16 && plain.left === 0 && plain.top === 0 && plain.rotate === 0 && !plain.horizontalFlip && !plain.verticalFlip,
	'mermaidIcon has the defaults of C#',
);
const turned = stm.mermaidIcon('<rect width="24" height="24"/>', { width: 24, height: 24, rotate: 1, verticalFlip: true });
check(turned.width === 24 && turned.height === 24 && turned.rotate === 1 && turned.verticalFlip && !turned.horizontalFlip, 'mermaidIcon takes what it is given');
throws(() => stm.mermaidIcon('<rect/>', { width: 0 }), 'mermaidIcon of width 0');

// RenderDeadline in seconds.
const deadline = stm.timeSpanFromSeconds(20.5);
check(deadline instanceof stm.TimeSpan && deadline.totalSeconds === 20.5, `timeSpanFromSeconds(20.5) is ${deadline.totalSeconds} seconds`);
throws(() => stm.timeSpanFromSeconds(Number.NaN), 'timeSpanFromSeconds of NaN');
const limits = stm.ResourceLimits.default_.copy();
limits.renderDeadline = stm.timeSpanFromSeconds(20);
const limited = new stm.RenderOptions();
limited.limits = limits;
check(stm.renderSvg('flowchart LR\n  a --> b', limited).startsWith('<svg'), 'a render with a deadline of 20 seconds gives an SVG');

// An animation at a time in seconds.
const animatedOptions = new stm.RenderOptions();
animatedOptions.output = stm.SvgOutput.attributes;
const animated = stm.render('---\nanimation: build\n---\nflowchart LR\n  a --> b --> c', animatedOptions).animation;
check(animated !== null, 'a source with animation: build renders an animation');
if (animated !== null) {
	const at = stm.TimeSpan.fromTicks(15000000n);
	check(stm.animationFrameAt(animated, 1.5) === animated.frameAt(at), 'animationFrameAt(1.5) is frameAt of 1.5 seconds');
	check(stm.animationStateAt(animated, 1.5).layers.length === animated.stateAt(at).layers.length, 'animationStateAt(1.5) is stateAt of 1.5 seconds');
}

// mermaidValue refuses what JSON has no form of.
throws(() => stm.mermaidValue({ f: () => 0 }), 'mermaidValue of a function');

for (const problem of problems) {
	console.error(problem);
}
if (problems.length > 0) {
	process.exit(1);
}
console.log('splash-the-musical: the entry functions hold');
