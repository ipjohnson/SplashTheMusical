// The preview only needs the keyword. The WASM parser handles validation and diagnostics.
export function isMockupSource(source) {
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
	const keyword = 'mockup'
	const rest = body.slice(keyword.length)
	return body.startsWith(keyword) && (rest.length === 0 || rest[0].trim() === '')
}
