// The one StmRenderer every <stm-diagram> of the site draws with, over the site's worker, stm-worker.js.
let renderer

export async function siteRenderer() {
	if (!renderer) {
		const { StmRenderer } = await import('splash-the-musical-viewer')
		renderer = new StmRenderer(new Worker(new URL('./stm-worker.js', import.meta.url), { type: 'module' }))
	}
	return renderer
}
