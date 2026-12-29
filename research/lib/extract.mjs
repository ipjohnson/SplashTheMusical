// Reads a finished SVG in headless Chromium and returns what it shows, in the SVG's own units. It knows the
// class names mermaid 12, mermaid 13 and STM give a graph's parts, and nothing of how an engine laid them out.
// facts.mjs turns the result into the facts the metrics read.

// Runs in the page, on the one svg under #c.
export function readDrawing() {
	const svg = document.querySelector('#c svg')
	if (!svg) return { error: 'no svg' }
	const inv = svg.getScreenCTM().inverse()
	const mat = el => inv.multiply(el.getScreenCTM())
	const tp = (m, x, y) => [m.a * x + m.c * y + m.e, m.b * x + m.d * y + m.f]
	const r2 = v => Math.round(v * 100) / 100
	const box = el => {
		let bb
		try { bb = el.getBBox() } catch { return null }
		const m = mat(el)
		const ps = [tp(m, bb.x, bb.y), tp(m, bb.x + bb.width, bb.y), tp(m, bb.x, bb.y + bb.height), tp(m, bb.x + bb.width, bb.y + bb.height)]
		const xs = ps.map(p => p[0]), ys = ps.map(p => p[1])
		const x = Math.min(...xs), y = Math.min(...ys)
		return { x: r2(x), y: r2(y), w: r2(Math.max(...xs) - x), h: r2(Math.max(...ys) - y) }
	}
	const hidden = el => !!el.closest('defs,marker,clipPath,symbol') || getComputedStyle(el).display === 'none' || getComputedStyle(el).visibility === 'hidden'
	const trace = (el, step) => {
		let total = 0
		try { total = el.getTotalLength() } catch { return null }
		if (!(total > 0)) return null
		const m = mat(el)
		const n = Math.min(4000, Math.max(2, Math.ceil(total / step)))
		const pts = []
		for (let i = 0; i <= n; i++) {
			const q = el.getPointAtLength(total * i / n)
			const t = tp(m, q.x, q.y)
			pts.push([r2(t[0]), r2(t[1])])
		}
		return pts
	}
	// A text's box is its ink: an HTML label's content, not the foreignObject an engine may have sized by guess.
	const textOf = el => {
		const text = (el.tagName === 'foreignObject' ? (el.firstElementChild?.innerText ?? el.textContent) : [...el.querySelectorAll('tspan')].length ? [...el.childNodes].map(n => n.textContent).join('\n') : el.textContent) ?? ''
		if (!text.trim()) return null
		let b = box(el)
		if (el.tagName === 'foreignObject' && el.firstElementChild) {
			const range = document.createRange()
			range.selectNodeContents(el)
			const r = range.getBoundingClientRect()
			if (r.width > 0 && r.height > 0) {
				const a = tp(inv, r.left, r.top), c = tp(inv, r.right, r.bottom)
				b = { x: r2(a[0]), y: r2(a[1]), w: r2(c[0] - a[0]), h: r2(c[1] - a[1]) }
			}
		}
		if (!b || b.w < 0.5 || b.h < 0.5) return null
		return { text: text.trim().replace(/\s*\n\s*/g, '\n'), box: b, size: parseFloat(getComputedStyle(el.tagName === 'foreignObject' ? (el.querySelector('span,p,div') ?? el) : el).fontSize) || 16 }
	}
	const textsIn = el => {
		const out = []
		for (const t of el.querySelectorAll('foreignObject, text')) {
			if (t.tagName === 'text' && t.closest('foreignObject')) continue
			if (hidden(t)) continue
			const one = textOf(t)
			if (one) out.push(one)
		}
		return out
	}
	const NodeSel = 'g.node, g.rough-node'
	const GroupSel = 'g.cluster, g.statediagram-cluster'
	const nodes = []
	for (const g of svg.querySelectorAll(NodeSel)) {
		if (hidden(g) || g.parentElement?.closest(NodeSel)) continue
		const b = box(g)
		if (!b || b.w < 1 || b.h < 1) continue
		// The outline is the geometry child with the largest box.
		let shape = null, area = 0
		for (const s of g.querySelectorAll('rect, polygon, circle, ellipse, path')) {
			if (s.closest('foreignObject') || s.closest('.label')) continue
			const sb = box(s)
			if (sb && sb.w * sb.h > area) {
				area = sb.w * sb.h
				shape = s
			}
		}
		const sb = shape ? box(shape) : null
		nodes.push({ id: g.getAttribute('data-id') ?? '', dom: g.id, cls: g.getAttribute('class'), box: sb && sb.w > 1 && sb.h > 1 ? sb : b, outline: shape ? trace(shape, 3) : null, texts: textsIn(g) })
	}
	const groups = []
	for (const g of svg.querySelectorAll(GroupSel)) {
		if (hidden(g)) continue
		const rect = g.querySelector(':scope > rect, :scope > g > rect, :scope > path, :scope > g > path')
		const b = rect ? box(rect) : box(g)
		if (!b || b.w < 1 || b.h < 1) continue
		const own = [...g.querySelectorAll('foreignObject, text')].filter(t => t.closest(GroupSel) === g && !t.closest(NodeSel) && !(t.tagName === 'text' && t.closest('foreignObject')))
		groups.push({ id: g.getAttribute('data-id') ?? '', dom: g.id, box: b, texts: own.map(textOf).filter(Boolean) })
	}
	const labels = []
	for (const g of svg.querySelectorAll('g.edgeLabel')) {
		if (hidden(g)) continue
		const texts = textsIn(g)
		if (!texts.length) continue
		const b = box(g)
		if (!b || b.w < 2 || b.h < 2) continue
		labels.push({ id: g.getAttribute('data-id') ?? g.querySelector('[data-id]')?.getAttribute('data-id') ?? g.id ?? '', box: b, texts })
	}
	const edges = []
	const taken = new Set()
	for (const p of svg.querySelectorAll('g.edgePaths path, path[data-edge="true"], g.edge > path')) {
		if (hidden(p) || taken.has(p)) continue
		taken.add(p)
		if (p.classList.contains('marker') || p.closest('.marker')) {
			const mb = box(p)
			if (edges.length && mb) edges[edges.length - 1].heads.push(mb)
			continue
		}
		const pts = trace(p, 1)
		if (!pts) continue
		const cs = getComputedStyle(p)
		const holder = p.closest('g.edge')
		edges.push({ id: p.getAttribute('data-id') ?? holder?.getAttribute('data-id') ?? p.id ?? '', pts, heads: [],
			markerStart: !!p.getAttribute('marker-start') && p.getAttribute('marker-start') !== 'none', markerEnd: !!p.getAttribute('marker-end') && p.getAttribute('marker-end') !== 'none',
			invisible: parseFloat(cs.strokeWidth) === 0 || cs.stroke === 'none' || parseFloat(cs.opacity) === 0 })
	}
	const texts = []
	for (const t of svg.querySelectorAll('foreignObject, text')) {
		if (t.tagName === 'text' && t.closest('foreignObject')) continue
		if (hidden(t)) continue
		const one = textOf(t)
		if (!one) continue
		// Whether ink of another element lies over the text's centre, which a later sibling's fill does.
		texts.push(one)
	}
	const vb = svg.viewBox.baseVal
	return { canvas: { x: vb.x, y: vb.y, w: vb.width, h: vb.height }, role: svg.getAttribute('aria-roledescription') ?? '', svgId: svg.id, nodes, groups, labels, edges, texts }
}

// A page that draws sources with a mermaid bundle, or holds an SVG given as text, and reads the drawing.
export async function openPage(browser, bundle) {
	const page = await browser.newPage()
	await page.setViewport({ width: 1600, height: 1200 })
	await page.setContent('<!doctype html><html><head><meta charset="utf-8"></head><body style="margin:0;background:white"><div id="c" style="width:60000px"></div></body></html>')
	if (bundle) {
		await page.addScriptTag({ path: bundle })
		await page.evaluate(() => window.mermaid.initialize({ startOnLoad: false, securityLevel: 'loose' }))
	}
	let n = 0
	return {
		page,
		// The SVG text a mermaid bundle draws of a source.
		async draw(source) {
			return page.evaluate(async (src, id) => (await window.mermaid.render(id, src)).svg, source, 'd' + n++)
		},
		async read(svgText) {
			await page.evaluate(t => { document.getElementById('c').innerHTML = t }, svgText)
			return page.evaluate(readDrawing)
		},
	}
}
