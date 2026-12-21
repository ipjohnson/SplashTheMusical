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
		const [status, manifest, still, ...frames] = stm.Frames(data.source, data.theme, data.svgId, data.fps)
		postMessage(status === 'ok'
			? { kind: 'frames', id: data.id, ok: true, manifest, still, frames }
			: { kind: 'frames', id: data.id, ok: false, message: manifest })
		return
	}
	if (data.kind === 'collapse') {
		const started = performance.now()
		const [status, milliseconds, svg, index, timing] = stm.RenderCollapsed(data.source, data.collapsed.join('\n'), data.svgId, data.variant ?? 'baseline')
		postMessage(status === 'ok'
			? { kind: 'collapse', id: data.id, ok: true, render: Number(milliseconds), total: performance.now() - started, svg, index: JSON.parse(index), timing: timing ? JSON.parse(timing) : null }
			: { kind: 'collapse', id: data.id, ok: false, message: milliseconds })
		return
	}
	const started = performance.now()
	const [status, type, parse, render, svg, ...diagnostics] = stm.Render(data.source, data.theme, data.svgId)
	postMessage({
		kind: 'result',
		id: data.id,
		ok: status === 'ok',
		type,
		parse: Number(parse),
		render: Number(render),
		total: performance.now() - started,
		svg,
		diagnostics: diagnostics.map(entry => {
			const [severity, line, column, ...message] = entry.split(':')
			return { severity, line: Number(line), column: Number(column), message: message.join(':') }
		}),
	})
}
