// What the metrics panel shows of a drawing: its size, its area per node, the empty share inside the outermost frames,
// the crossings of its edges and their length. boxes is measure()'s map of id to box and kind.
const STEP = 12

function polyline(svg, path) {
	const toRoot = svg.getScreenCTM().inverse().multiply(path.getScreenCTM())
	const length = path.getTotalLength()
	const count = Math.max(2, Math.min(400, Math.ceil(length / STEP) + 1))
	const points = []
	for (let i = 0; i < count; i++) {
		const p = path.getPointAtLength((length * i) / (count - 1))
		points.push(new DOMPoint(p.x, p.y).matrixTransform(toRoot))
	}
	return { points, length }
}

function cross(a, b, c, d) {
	const den = (b.x - a.x) * (d.y - c.y) - (b.y - a.y) * (d.x - c.x)
	if (Math.abs(den) < 1e-9) return null
	const t = ((c.x - a.x) * (d.y - c.y) - (c.y - a.y) * (d.x - c.x)) / den
	const u = ((c.x - a.x) * (b.y - a.y) - (c.y - a.y) * (b.x - a.x)) / den
	return t > 0 && t < 1 && u > 0 && u < 1 ? { x: a.x + t * (b.x - a.x), y: a.y + t * (b.y - a.y) } : null
}

function near(p, q, distance) {
	return Math.hypot(p.x - q.x, p.y - q.y) < distance
}

export function drawingMetrics(svg, boxes, content) {
	const nodes = [...boxes.values()].filter(b => b.kind === 'node')
	const clusters = [...boxes.values()].filter(b => b.kind === 'cluster')
	const inside = (b, f) => b.cx > f.x && b.cx < f.x + f.width && b.cy > f.y && b.cy < f.y + f.height
	const outermost = clusters.filter(f => !clusters.some(g => g !== f && g.width * g.height > f.width * f.height && inside(f, g)))
	const frameArea = outermost.reduce((sum, f) => sum + f.width * f.height, 0)
	const held = nodes.filter(n => outermost.some(f => inside(n, f))).reduce((sum, n) => sum + n.width * n.height, 0)

	const lines = [...svg.querySelectorAll('.edgePaths path')].map(path => polyline(svg, path))
	let crossings = 0
	for (let i = 0; i < lines.length; i++) {
		for (let j = i + 1; j < lines.length; j++) {
			const a = lines[i].points
			const b = lines[j].points
			const seen = []
			for (let p = 0; p + 1 < a.length; p++) {
				for (let q = 0; q + 1 < b.length; q++) {
					const hit = cross(a[p], a[p + 1], b[q], b[q + 1])
					if (!hit) continue
					// Two edges that meet at a shared end, and one crossing cut into pieces, count once or not at all.
					if ([a[0], a.at(-1), b[0], b.at(-1)].some(end => near(hit, end, 8))) continue
					if (seen.some(s => near(s, hit, 6))) continue
					seen.push(hit)
				}
			}
			crossings += seen.length
		}
	}

	return {
		width: content.width,
		height: content.height,
		areaPerNode: nodes.length ? (content.width * content.height) / nodes.length : 0,
		emptyInFrames: frameArea ? 1 - held / frameArea : 0,
		crossings,
		edgeLength: lines.reduce((sum, l) => sum + l.length, 0),
		nodes: nodes.length,
	}
}

// What moved on a click: each node in both drawings less the median shift, and the share of node pairs whose order
// across or along flipped.
export function moveMetrics(before, after, shift) {
	const ids = [...after.keys()].filter(id => after.get(id).kind === 'node' && before.get(id)?.kind === 'node')
	if (!ids.length) return null
	const moves = ids.map(id => ({
		id,
		dx: after.get(id).cx - before.get(id).cx - shift.x,
		dy: after.get(id).cy - before.get(id).cy - shift.y,
	}))
	const median = values => [...values].sort((a, b) => a - b)[Math.floor(values.length / 2)]
	const mx = median(moves.map(m => m.dx))
	const my = median(moves.map(m => m.dy))
	const residual = moves.map(m => ({ id: m.id, distance: Math.hypot(m.dx - mx, m.dy - my) }))
	let pairs = 0
	let flippedX = 0
	let flippedY = 0
	let flipped = 0
	for (let i = 0; i < ids.length; i++) {
		for (let j = i + 1; j < ids.length; j++) {
			const [a, b] = [ids[i], ids[j]]
			const ox = Math.sign(Math.round(before.get(a).cx - before.get(b).cx))
			const nx = Math.sign(Math.round(after.get(a).cx - after.get(b).cx))
			const oy = Math.sign(Math.round(before.get(a).cy - before.get(b).cy))
			const ny = Math.sign(Math.round(after.get(a).cy - after.get(b).cy))
			const fx = ox !== 0 && nx !== 0 && ox !== nx
			const fy = oy !== 0 && ny !== 0 && oy !== ny
			pairs++
			if (fx) flippedX++
			if (fy) flippedY++
			if (fx || fy) flipped++
		}
	}
	return {
		count: ids.length,
		shift: Math.hypot(mx + shift.x, my + shift.y),
		mean: residual.reduce((sum, r) => sum + r.distance, 0) / residual.length,
		max: Math.max(...residual.map(r => r.distance)),
		worst: residual.sort((a, b) => b.distance - a.distance).slice(0, 5),
		flipped: pairs ? flipped / pairs : 0,
		flippedX: pairs ? flippedX / pairs : 0,
		flippedY: pairs ? flippedY / pairs : 0,
	}
}
