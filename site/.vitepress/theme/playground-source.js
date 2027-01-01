// The first key of a document that STM draws as it is, after any comment lines.
const documentKey = /^(?:#[^\n]*\n\s*)*(['"]?)(?:asyncapi|openapi)\1[ \t]*:(?:\s|$)/

// The keywords of STM's own types. mermaid.js would read graphql as a flowchart, whose keyword graph it starts with.
const keywords = ['mockup', 'graphql', 'protobuf', 'sql', 'xsd', 'wsdl', 'avro', 'jsonschema']

// Whether a source is of a type of STM's own, such as a mockup, an AsyncAPI document or a GraphQL schema, which
// mermaid.js has no type for. The preview only needs the keyword or the key. The WASM parser handles validation and diagnostics.
export function isStmSource(source) {
	const text = source.replaceAll('\r\n', '\n').replaceAll('\r', '\n')
	let body = text.trimStart()
	const lineEnd = body.indexOf('\n')
	if (lineEnd >= 0 && body.slice(0, lineEnd).trimEnd() === '---') {
		const indent = text.slice(0, text.length - body.length)
		const lines = body.slice(lineEnd + 1).split('\n')
		const close = lines.findIndex(line => line.trimEnd() === indent + '---')
		if (close < 0) return false
		body = lines.slice(close + 1).join('\n').trimStart()
	}
	while (body.startsWith('%%')) {
		if (body.startsWith('%%{')) {
			const end = body.indexOf('}%%', 3)
			if (end < 0) return false
			body = body.slice(end + 3).trimStart()
		} else {
			const end = body.indexOf('\n')
			if (end < 0) return false
			body = body.slice(end).trimStart()
		}
	}
	// No type of mermaid.js starts with a brace, so this is a document in JSON.
	if (body.startsWith('{') || documentKey.test(body)) return true
	return keywords.some(keyword => body.startsWith(keyword) && (body.length === keyword.length || body[keyword.length].trim() === ''))
}
