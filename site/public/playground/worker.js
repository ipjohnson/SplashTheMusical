// Runs STM in a worker, so a long render does not block the page and the page can stop one.
// site/scripts/playground.mjs publishes site/wasm and copies its _framework folder beside this file.
import { dotnet } from './_framework/dotnet.js'

const started = performance.now()
let stm

const ready = (async () => {
	const { getAssemblyExports, getConfig } = await dotnet.create()
	stm = (await getAssemblyExports(getConfig().mainAssemblyName)).Playground
	postMessage({ kind: 'ready', milliseconds: performance.now() - started })
})().catch(error => postMessage({ kind: 'failed', message: String(error?.message ?? error) }))

onmessage = async ({ data }) => {
	await ready
	if (!stm) return
	if (data.kind === 'frames') {
		const [status, manifest, still, ...frames] = stm.Frames(data.source, data.theme, data.look, data.svgId, data.fps)
		postMessage(status === 'ok'
			? { kind: 'frames', id: data.id, ok: true, manifest, still, frames }
			: { kind: 'frames', id: data.id, ok: false, message: manifest })
		return
	}
	const started = performance.now()
	const [status, type, parse, render, svg, parts, ...diagnostics] = stm.Render(data.source, data.theme, data.look, data.svgId, data.part)
	postMessage({
		kind: 'result',
		id: data.id,
		ok: status === 'ok',
		type,
		parse: Number(parse),
		render: Number(render),
		total: performance.now() - started,
		svg,
		parts: parts ? parts.split(' ') : [],
		diagnostics: diagnostics.map(entry => {
			const [severity, line, column, ...message] = entry.split(':')
			return { severity, line: Number(line), column: Number(column), message: message.join(':') }
		}),
	})
}
