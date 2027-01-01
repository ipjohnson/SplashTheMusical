// The first key of a document that STM draws as it is, after any comment lines.
const documentKey = /^(?:#[^\n]*\n\s*)*(['"]?)(?:asyncapi|openapi)\1[ \t]*:(?:\s|$)/

// The keyword lines of STM's own types.
const keywords = ['mockup', 'avro', 'graphql', 'protobuf']

// Whether a source is of a type of STM's own, such as a mockup or an OpenAPI spec, which mermaid.js has no type for. The
// preview only needs the keyword or the key. The WASM parser handles validation and diagnostics.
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
	return keywords.some(keyword => {
		const rest = body.slice(keyword.length)
		return body.startsWith(keyword) && (rest.length === 0 || rest[0].trim() === '')
	})
}
