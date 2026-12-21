// The derived variant: STM draws the whole graph once, and each collapsed state is made from that drawing without a
// new layout. A collapsed group becomes one box at its frame's corner, the empty space left closes up with every order
// kept, the frames shrink around what they hold, and the edges are drawn again as rough elbows.
const SVG = 'http://www.w3.org/2000/svg'
const GAP = 70
const PAD = 14
const TITLE = 26

function el(name, attributes) {
	const element = document.createElementNS(SVG, name)
	for (const [key, value] of Object.entries(attributes)) element.setAttribute(key, value)
	return element
}

function boxOf(svg, element) {
	const toRoot = svg.getScreenCTM().inverse().multiply(element.getScreenCTM())
	const b = element.getBBox()
	const a = new DOMPoint(b.x, b.y).matrixTransform(toRoot)
	const c = new DOMPoint(b.x + b.width, b.y + b.height).matrixTransform(toRoot)
	return { x: a.x, y: a.y, width: c.x - a.x, height: c.y - a.y }
}

function translate(element, dx, dy) {
	const m = element.transform.baseVal.consolidate()?.matrix ?? new DOMMatrix()
	element.setAttribute('transform', `translate(${m.e + dx},${m.f + dy})`)
}

// A map of a coordinate after the empty runs between the intervals are cut down to GAP.
function closer(intervals) {
	const sorted = intervals.map(([a, b]) => [a, b]).sort((p, q) => p[0] - q[0])
	const cuts = []
	let reach = -Infinity
	for (const [a, b] of sorted) {
		if (reach > -Infinity && a - reach > GAP) cuts.push({ at: reach, by: a - reach - GAP })
		reach = Math.max(reach, b)
	}
	return value => {
		let shift = 0
		for (const cut of cuts) if (value > cut.at) shift += cut.by
		return value - shift
	}
}

export function derive(svg, index, collapsed) {
	const byId = new Map(index.map(entry => [entry.id, entry]))
	const elements = new Map()
	for (const element of svg.querySelectorAll('g.node[data-id], g.cluster[data-id]')) {
		if (!elements.has(element.getAttribute('data-id'))) elements.set(element.getAttribute('data-id'), element)
	}
	const visible = id => byId.get(id)?.hiddenBy ?? id
	const open = id => collapsed.has(id) && !byId.get(id)?.hiddenBy

	// Collapsed groups become boxes at their frame's corner, and what they hide leaves the drawing.
	const root = svg.querySelector('g.root') ?? svg.querySelector(':scope > g')
	const boxes = new Map()
	for (const entry of index) {
		if (entry.kind !== 'subgraph' || !open(entry.id)) continue
		const frame = elements.get(entry.id)
		if (!frame) continue
		const b = boxOf(svg, frame.querySelector(':scope > rect') ?? frame)
		const width = Math.max(140, 8 * entry.label.length + 30)
		const group = el('g', { class: 'node stmDerived', 'data-id': entry.id, transform: `translate(${b.x + width / 2},${b.y + 24})` })
		group.appendChild(el('rect', { x: -width / 2, y: -24, width, height: 48, rx: 4, fill: '#fff4d6', stroke: '#b7791f', 'stroke-width': 2, 'stroke-dasharray': '6 3' }))
		const plain = 'stroke:none;stroke-width:0;fill:#28253d'
		const title = el('text', { x: 0, y: -4, 'text-anchor': 'middle', 'font-size': 14, style: plain })
		title.textContent = entry.label
		const count = el('text', { x: 0, y: 14, 'text-anchor': 'middle', 'font-size': 13, style: plain })
		count.textContent = `(${entry.leaves} ${entry.leaves === 1 ? 'node' : 'nodes'})`
		// Not the class stmCollapsed, whose important stroke would reach the text.
		group.append(title, count)
		boxes.set(entry.id, group)
	}
	for (const entry of index) {
		if (entry.kind === 'edge') continue
		if (entry.hiddenBy || open(entry.id)) {
			elements.get(entry.id)?.remove()
			elements.delete(entry.id)
		}
	}
	for (const [id, group] of boxes) {
		root.appendChild(group)
		elements.set(id, group)
	}
	for (const group of svg.querySelectorAll('.edgePaths, .edgeLabels')) group.remove()

	// The empty runs across and along close up, which keeps every order.
	const nodes = [...elements.entries()].filter(([, element]) => element.classList.contains('node'))
	const before = new Map(nodes.map(([id, element]) => [id, boxOf(svg, element)]))
	const mapX = closer([...before.values()].map(b => [b.x, b.x + b.width]))
	const mapY = closer([...before.values()].map(b => [b.y, b.y + b.height]))
	const after = new Map()
	for (const [id, element] of nodes) {
		const b = before.get(id)
		const x = mapX(b.x)
		const y = mapY(b.y)
		translate(element, x - b.x, y - b.y)
		after.set(id, { ...b, x, y })
	}

	// Frames shrink around what they hold, the innermost first.
	const depth = id => {
		let d = 0
		for (let p = byId.get(id)?.parent; p; p = byId.get(p)?.parent) d++
		return d
	}
	const frames = index.filter(entry => entry.kind === 'subgraph' && elements.has(entry.id) && !boxes.has(entry.id))
		.sort((a, b) => depth(b.id) - depth(a.id))
	for (const entry of frames) {
		const inside = []
		for (const other of index) {
			if (other.kind === 'edge' || other.parent !== entry.id) continue
			const box = after.get(other.id) ?? after.get(`frame:${other.id}`)
			if (box) inside.push(box)
		}
		if (!inside.length) continue
		const x = Math.min(...inside.map(b => b.x)) - PAD
		const y = Math.min(...inside.map(b => b.y)) - PAD - TITLE
		const width = Math.max(...inside.map(b => b.x + b.width)) + PAD - x
		const height = Math.max(...inside.map(b => b.y + b.height)) + PAD - y
		const frame = elements.get(entry.id)
		const rect = frame.querySelector(':scope > rect')
		if (rect) {
			const old = { x: rect.x.baseVal.value, y: rect.y.baseVal.value, width: rect.width.baseVal.value }
			Object.entries({ x, y, width, height }).forEach(([k, v]) => rect.setAttribute(k, v))
			const label = frame.querySelector(':scope > g.cluster-label')
			if (label) translate(label, x + width / 2 - (old.x + old.width / 2), y - old.y)
		}
		after.set(`frame:${entry.id}`, { x, y, width, height })
	}

	// Edges as elbows between the boxes they now join, one per pair of ends with a count.
	const marker = svg.querySelector('marker[id*="pointEnd"]')?.id
	const paths = el('g', { class: 'edgePaths' })
	const labels = el('g', { class: 'edgeLabels' })
	const pairs = new Map()
	for (const edge of index) {
		if (edge.kind !== 'edge') continue
		const a = visible(edge.start)
		const b = visible(edge.end)
		if (a === b || !after.has(a) || !after.has(b)) continue
		const key = `${a}->${b}`
		pairs.set(key, { a, b, count: (pairs.get(key)?.count ?? 0) + 1 })
	}
	const bottom = Math.max(...[...after.values()].map(b => b.y + b.height))
	for (const [key, { a, b, count }] of pairs) {
		const s = after.get(a)
		const t = after.get(b)
		const sy = s.y + s.height / 2
		const ty = t.y + t.height / 2
		let points
		if (t.x > s.x + s.width + 10) {
			const mx = (s.x + s.width + t.x) / 2
			points = [[s.x + s.width, sy], [mx, sy], [mx, ty], [t.x, ty]]
		} else if (t.y > s.y + s.height) {
			const my = (s.y + s.height + t.y) / 2
			points = [[s.x + s.width / 2, s.y + s.height], [s.x + s.width / 2, my], [t.x + t.width / 2, my], [t.x + t.width / 2, t.y]]
		} else if (s.y > t.y + t.height) {
			const my = (t.y + t.height + s.y) / 2
			points = [[s.x + s.width / 2, s.y], [s.x + s.width / 2, my], [t.x + t.width / 2, my], [t.x + t.width / 2, t.y + t.height]]
		} else {
			const low = bottom + 20
			points = [[s.x + s.width, sy], [s.x + s.width + 15, sy], [s.x + s.width + 15, low], [t.x - 15, low], [t.x - 15, ty], [t.x, ty]]
		}
		const d = 'M' + points.map(([x, y]) => `${x},${y}`).join(' L')
		const path = el('path', { d, 'data-id': key, fill: 'none', stroke: '#333', 'stroke-width': 1.2 })
		if (marker) path.setAttribute('marker-end', `url(#${marker})`)
		paths.appendChild(path)
		if (count > 1) {
			const [x1, y1] = points[1]
			const [x2, y2] = points[2]
			const text = el('text', { x: (x1 + x2) / 2 + 4, y: (y1 + y2) / 2 - 4, 'font-size': 12, fill: '#555' })
			text.textContent = `×${count}`
			labels.appendChild(text)
		}
	}
	root.insertBefore(paths, root.firstChild)
	root.appendChild(labels)

	const all = [...after.values()]
	const x = Math.min(...all.map(b => b.x)) - 20
	const y = Math.min(...all.map(b => b.y)) - 20
	return {
		x, y,
		width: Math.max(...all.map(b => b.x + b.width)) + 20 - x,
		height: Math.max(bottom + 40, ...all.map(b => b.y + b.height + 20)) - y,
	}
}
