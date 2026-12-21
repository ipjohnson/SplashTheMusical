<script setup>
import { ref, reactive, computed, watch, onMounted, onBeforeUnmount } from 'vue'
import { withBase } from 'vitepress'
import { loadFont } from './fonts.js'
import shop from './collapse/shop.mmd?raw'
import { derive } from './collapse/derive.js'
import { drawingMetrics, moveMetrics } from './collapse/metrics.js'

// A prototype: STM lays the flowchart out again in the worker on each collapse or expand, and the page moves each
// element from where the last drawing had it to where the new one has it. The camera is the svg's viewBox alone.
const svgId = 'stm-collapse'
const duration = 300

const source = ref(shop)
const editing = ref(shop)
const collapsed = ref(new Set())
const state = reactive({ status: 'loading', message: '', render: 0, total: 0 })
const query = ref('')
const variants = [
	['baseline', '1. Baseline: dread'],
	['compact', '2. Dread compact'],
	['stable-soft', '3. Stable, soft hints'],
	['stable-strong', '3. Stable, strong hints'],
	['derived', '4. Derived from the full drawing'],
	['dagre', '5. Dagre'],
	['areas', '6. Areas: each group laid out alone, rough lines'],
	['areas-bundled', '6a. Areas, lines bundled per pair of groups'],
	['areas-lines', '6b. Areas, one line per pair of items'],
	['areas-trunks', '6c. Areas, lines trunked into each target'],
	['dread:tight', '2a. Dread, tight alignment only'],
	['dread:latest,declared', '2b. Dread, cycle fix only'],
	['dread:nosink', '2c. Dread, no end-node move only'],
	['dread:c1', '2d. Dread, compaction 1 only'],
	['dread:s25', '2e. Dread, spacing 25 only'],
	['dread:tight,latest,declared', '2f. Dread, tight alignment and cycle fix'],
	['dread:tight,latest,declared,nosink,s25', '2g. Dread compact without compaction'],
]
const variant = ref('areas')
const metrics = ref(null)
const moves = ref([])
const last = computed(() => moves.value.at(-1))
const host = ref()
const index = ref([])
const byId = computed(() => new Map(index.value.map(entry => [entry.id, entry])))
const searchable = computed(() => index.value.filter(entry => entry.kind === 'node' || entry.kind === 'subgraph')
	.map(entry => ({ ...entry, text: plain(entry.label) })))

let root
let svg
let content
let camera
let worker
let requests = 0
let pending
let started

function plain(label) {
	return label.replace(/<[^>]*>/g, ' ').replace(/\s+/g, ' ').trim()
}

function startWorker() {
	let resolve
	started = new Promise(r => (resolve = r))
	worker = new Worker(withBase(__PLAYGROUND_WORKER__), { type: 'module' })
	worker.onmessage = ({ data }) => {
		if (data.kind === 'ready') resolve()
		else if (data.kind === 'failed') Object.assign(state, { status: 'failed', message: data.message })
		else if (data.kind === 'collapse' && data.id === pending?.id) {
			pending.resolve(data)
			pending = undefined
		}
	}
	worker.onerror = event => Object.assign(state, { status: 'failed', message: event.message || 'The worker did not start.' })
}

async function layout(set, using = variant.value) {
	await started
	return new Promise(resolve => {
		pending = { id: ++requests, resolve }
		worker.postMessage({ kind: 'collapse', id: requests, source: source.value, collapsed: [...set], svgId, variant: using })
	})
}

// Each element STM gave a source id, by that id, with its box in the svg's user space and its matrix there.
function measure(drawing) {
	const result = new Map()
	if (!drawing) return result
	const toRoot = drawing.getScreenCTM().inverse()
	for (const element of drawing.querySelectorAll('[data-id]')) {
		const id = element.getAttribute('data-id')
		if (result.has(id) || !(element.classList.contains('node') || element.classList.contains('cluster'))) continue
		const matrix = toRoot.multiply(element.getScreenCTM())
		const box = element.getBBox()
		const corner = new DOMPoint(box.x, box.y).matrixTransform(matrix)
		const far = new DOMPoint(box.x + box.width, box.y + box.height).matrixTransform(matrix)
		result.set(id, {
			element,
			kind: element.classList.contains('cluster') ? 'cluster' : 'node',
			matrix,
			x: corner.x, y: corner.y, width: far.x - corner.x, height: far.y - corner.y,
			cx: (corner.x + far.x) / 2, cy: (corner.y + far.y) / 2,
		})
	}
	return result
}

function edges(drawing) {
	const result = new Map()
	if (!drawing) return result
	for (const path of drawing.querySelectorAll('.edgePaths path[data-id], .edgePaths path[id]')) {
		result.set(path.getAttribute('data-id') ?? path.id, path)
	}
	return result
}

function commands(d) {
	return (d ?? '').replace(/[^A-Za-z]/g, '')
}

function setCamera(box) {
	camera = box
	svg?.setAttribute('viewBox', `${box.x} ${box.y} ${box.width} ${box.height}`)
}

// The camera keeps the aspect of the viewer, so a pointer maps to user space without letterboxing.
function aspect() {
	const rect = host.value.getBoundingClientRect()
	return rect.height / rect.width
}

function fitBox(box, margin = 24) {
	const ratio = aspect()
	let width = box.width + margin * 2
	let height = box.height + margin * 2
	if (height / width > ratio) width = height / ratio
	else height = width * ratio
	return { x: box.x + box.width / 2 - width / 2, y: box.y + box.height / 2 - height / 2, width, height }
}

function flyTo(target) {
	const from = { ...camera }
	const begin = performance.now()
	const step = now => {
		const t = Math.min(1, (now - begin) / duration)
		const k = t < 0.5 ? 2 * t * t : 1 - (-2 * t + 2) ** 2 / 2
		setCamera({
			x: from.x + (target.x - from.x) * k,
			y: from.y + (target.y - from.y) * k,
			width: from.width + (target.width - from.width) * k,
			height: from.height + (target.height - from.height) * k,
		})
		if (t < 1) requestAnimationFrame(step)
	}
	requestAnimationFrame(step)
}

function fit() {
	if (content) flyTo(fitBox(content))
}

// Draws the set and moves each element from its old place. anchor is the id whose place on screen stays put.
async function draw(set, anchor, reason) {
	state.status = 'busy'
	const clicked = performance.now()
	const result = await layout(set)
	if (!result.ok) {
		Object.assign(state, { status: 'error', message: result.message })
		return
	}
	await loadFont()
	const oldSvg = svg
	const before = measure(oldSvg)
	const oldEdges = edges(oldSvg)
	const oldIndex = byId.value

	const holder = document.createElement('div')
	holder.innerHTML = result.svg
	const next = holder.querySelector('svg')
	const box = next.viewBox.baseVal
	content = { x: box.x, y: box.y, width: box.width, height: box.height }
	next.removeAttribute('width')
	next.removeAttribute('height')
	next.setAttribute('style', 'width:100%;height:100%;max-width:none;display:block')
	root.appendChild(next)
	svg = next
	index.value = result.index
	collapsed.value = new Set(set)
	if (variant.value === 'derived') content = derive(next, result.index, set)
	setCamera(camera ?? fitBox(content))
	const after = measure(next)
	const drawn = performance.now()
	metrics.value = drawingMetrics(next, after, content)
	// STM's layout and render in the worker, the worker's round trip, and the click until the drawing is in the page.
	Object.assign(metrics.value, { stm: result.render, worker: result.total, onScreen: drawn - clicked, phases: result.timing })
	globalThis.__collapseMetrics = metrics.value

	// The shift that keeps the anchor where it was on screen, applied to the camera and to every start position.
	let shift = { x: 0, y: 0 }
	if (anchor && before.has(anchor) && after.has(anchor)) {
		const a = before.get(anchor)
		const b = after.get(anchor)
		shift = { x: b.cx - a.cx, y: b.cy - a.cy }
		setCamera({ ...camera, x: camera.x + shift.x, y: camera.y + shift.y })
	}

	const easing = 'cubic-bezier(.4,0,.2,1)'
	for (const [id, now] of after) {
		// A group that opened, or a member of one, fades in from the place of the collapsed node it came out of.
		const then = before.get(id)?.kind === now.kind ? before.get(id) : undefined
		const origin = before.get(id) ?? before.get(oldIndex.get(id)?.hiddenBy ?? '') ?? undefined
		const local = now.element.transform.baseVal.consolidate()?.matrix ?? new DOMMatrix()
		if (origin) {
			const dx = origin.cx + shift.x - now.cx
			const dy = origin.cy + shift.y - now.cy
			const frames = [
				{ transform: `translate(${local.e + dx}px, ${local.f + dy}px)` },
				{ transform: `translate(${local.e}px, ${local.f}px)` },
			]
			if (!then) {
				frames[0].opacity = 0
				frames[1].opacity = 1
			}
			now.element.animate(frames, { duration, easing })
			if (then && now.kind === 'cluster') {
				const rect = now.element.querySelector(':scope > rect')
				if (rect) {
					rect.animate([
						{ width: `${then.width}px`, height: `${then.height}px` },
						{ width: `${rect.width.baseVal.value}px`, height: `${rect.height.baseVal.value}px` },
					], { duration, easing })
				}
			}
		} else {
			now.element.animate([{ opacity: 0 }, { opacity: 1 }], { duration, easing })
		}
	}

	// Edges change shape: one with the same commands morphs, the others fade in after the nodes have moved.
	for (const [id, path] of edges(next)) {
		const old = oldEdges.get(id)
		const d = path.getAttribute('d')
		const oldD = old?.getAttribute('d')
		if (old && commands(d) === commands(oldD)) {
			const [a, b] = [oldD, d].map(value => `path("${value}")`)
			path.animate([{ d: a }, { d: b }], { duration, easing })
			path.animate([{ transform: `translate(${shift.x}px, ${shift.y}px)` }, { transform: 'translate(0px, 0px)' }], { duration, easing })
		} else {
			path.animate([{ opacity: 0 }, { opacity: 0, offset: 0.6 }, { opacity: 1 }], { duration: duration * 1.4, easing })
		}
	}
	for (const label of next.querySelectorAll('.edgeLabels > g')) {
		label.animate([{ opacity: 0 }, { opacity: 0, offset: 0.6 }, { opacity: 1 }], { duration: duration * 1.4, easing })
	}

	// What leaves fades out on a copy laid over the new drawing, sliding to the collapsed node that took it in.
	if (oldSvg) {
		const ghosts = document.createElementNS('http://www.w3.org/2000/svg', 'g')
		ghosts.setAttribute('class', 'ghosts')
		next.querySelector(':scope > g, :scope > .root')?.parentNode.appendChild(ghosts)
		for (const [id, then] of before) {
			if (after.has(id) && after.get(id).kind === then.kind) continue
			const target = after.get(result.index.find(entry => entry.id === id)?.hiddenBy ?? id)
			const wrap = document.createElementNS('http://www.w3.org/2000/svg', 'g')
			const copy = then.element.cloneNode(true)
			copy.removeAttribute('transform')
			wrap.appendChild(copy)
			ghosts.appendChild(wrap)
			const m = then.matrix
			const dx = target ? target.cx - (then.cx + shift.x) : 0
			const dy = target ? target.cy - (then.cy + shift.y) : 0
			const start = `matrix(${m.a},${m.b},${m.c},${m.d},${m.e + shift.x},${m.f + shift.y})`
			const end = `translate(${dx}px, ${dy}px) ${start}`
			wrap.style.transform = start
			wrap.animate([{ transform: start, opacity: 1 }, { transform: end, opacity: 0 }], { duration, easing, fill: 'forwards' })
		}
		for (const old of oldEdges.values()) {
			const copy = old.cloneNode(true)
			copy.removeAttribute('marker-end')
			copy.removeAttribute('marker-start')
			ghosts.insertBefore(copy, ghosts.firstChild)
			copy.animate([{ transform: `translate(${shift.x}px, ${shift.y}px)`, opacity: 0.6 }, { transform: `translate(${shift.x}px, ${shift.y}px)`, opacity: 0 }], { duration: duration * 0.6, fill: 'forwards' })
		}
		oldSvg.remove()
		setTimeout(() => ghosts.remove(), duration * 1.5)
	}

	const moved = oldSvg ? moveMetrics(before, after, shift) : null
	if (moved) {
		const action = reason ?? (anchor ? `${set.has(anchor) ? 'collapse' : 'expand'} ${anchor}` : 'all')
		moves.value = [...moves.value, { variant: variant.value, action, ...moved, stm: result.render, worker: result.total, onScreen: drawn - clicked }]
		globalThis.__collapseMoves = moves.value
	}
	Object.assign(state, { status: 'ready', render: result.render, total: result.total })
}

// A switch waits for the drawing under way, so the page has drawn its first state before the variant draws anything.
watch(variant, async () => {
	while (state.status === 'loading' || state.status === 'busy') await new Promise(r => setTimeout(r, 50))
	draw(collapsed.value, undefined, `switch to ${variant.value}`)
})

// Opens group id and closes the groups directly inside it, so a click shows one level.
function openOne(set, id, keep) {
	set.delete(id)
	for (const entry of index.value) {
		if (entry.kind === 'subgraph' && entry.parent === id && entry.id !== keep) set.add(entry.id)
	}
}

// The measuring script toggles a group by id, past the hit test.
globalThis.__collapseToggle = id => toggle(id)
// The measuring script picks a variant the switch does not list, such as one with knobs after a tilde.
globalThis.__collapseVariant = value => (variant.value = value)

function toggle(id) {
	const entry = byId.value.get(id)
	if (entry?.kind !== 'subgraph' || state.status === 'busy') return
	const set = new Set(collapsed.value)
	if (set.has(id)) openOne(set, id)
	else set.add(id)
	return draw(set, id)
}

async function collapseAll() {
	if (state.status === 'busy') return
	await draw(new Set(index.value.filter(entry => entry.kind === 'subgraph').map(entry => entry.id)))
	fit()
}

async function expandAll() {
	if (state.status === 'busy') return
	await draw(new Set())
	fit()
}

async function search() {
	const text = query.value.trim().toLowerCase()
	if (!text) return
	const hit = searchable.value.find(entry => entry.id.toLowerCase() === text || entry.text.toLowerCase() === text)
		?? searchable.value.find(entry => entry.id.toLowerCase().includes(text) || entry.text.toLowerCase().includes(text))
	if (!hit) {
		state.message = `No node matches “${query.value}”.`
		return
	}
	state.message = ''
	const set = new Set(collapsed.value)
	let opened = false
	const path = []
	for (let parent = hit.parent; parent; parent = byId.value.get(parent)?.parent) path.unshift(parent)
	for (let i = 0; i < path.length; i++) {
		if (!set.has(path[i])) continue
		openOne(set, path[i], path[i + 1] ?? hit.id)
		opened = true
	}
	if (opened) await draw(set)
	await Promise.all(svg.getAnimations({ subtree: true }).map(animation => animation.finished.catch(() => {})))
	const found = measure(svg).get(hit.id)
	if (!found) return
	const width = Math.min(camera.width, Math.max(found.width * 8, 900))
	flyTo(fitBox({ x: found.cx - width / 2, y: found.cy - found.height, width, height: found.height * 2 }, 0))
	const ring = document.createElementNS('http://www.w3.org/2000/svg', 'rect')
	Object.entries({ x: found.x - 6, y: found.y - 6, width: found.width + 12, height: found.height + 12, rx: 6, fill: 'none', stroke: '#e11d48', 'stroke-width': 3 })
		.forEach(([name, value]) => ring.setAttribute(name, value))
	svg.appendChild(ring)
	ring.animate([{ opacity: 0 }, { opacity: 1 }, { opacity: 0 }, { opacity: 1 }, { opacity: 0 }], { duration: 1600, delay: duration }).finished.then(() => ring.remove())
}

// Draws the source once to learn its groups, then shows them all collapsed.
async function startCollapsed() {
	// Dagre keeps nothing between layouts, so learning the groups leaves the areas variants' levels untouched.
	const result = await layout(new Set(), 'dagre')
	if (!result.ok) return draw(new Set())
	await draw(new Set(result.index.filter(entry => entry.kind === 'subgraph').map(entry => entry.id)))
}

function reload() {
	source.value = editing.value
	camera = undefined
	moves.value = []
	startCollapsed()
}

// Drag pans and the wheel zooms about the pointer. A press that moves less than four pixels is a click.
let drag
function pointerDown(event) {
	if (!camera) return
	drag = { x: event.clientX, y: event.clientY, camera: { ...camera }, moved: false }
	host.value.setPointerCapture(event.pointerId)
}

function pointerMove(event) {
	if (!drag) return
	const dx = event.clientX - drag.x
	const dy = event.clientY - drag.y
	if (Math.hypot(dx, dy) > 4) drag.moved = true
	if (!drag.moved) return
	const scale = camera.width / host.value.getBoundingClientRect().width
	setCamera({ ...camera, x: drag.camera.x - dx * scale, y: drag.camera.y - dy * scale })
}

function pointerUp(event) {
	const press = drag
	drag = undefined
	if (!press || press.moved) return
	const hit = root.elementsFromPoint(event.clientX, event.clientY)
		.map(element => element.closest?.('g.node[data-id], g.cluster[data-id]'))
		.find(Boolean)
	if (hit) toggle(hit.getAttribute('data-id'))
}

function wheel(event) {
	if (!camera) return
	event.preventDefault()
	const rect = host.value.getBoundingClientRect()
	const px = (event.clientX - rect.left) / rect.width
	const py = (event.clientY - rect.top) / rect.height
	const k = Math.exp(event.deltaY * 0.0015)
	const width = Math.min(Math.max(camera.width * k, 40), 40000)
	const height = width * (camera.height / camera.width)
	const ux = camera.x + px * camera.width
	const uy = camera.y + py * camera.height
	setCamera({ x: ux - px * width, y: uy - py * height, width, height })
}

let resize
onMounted(() => {
	root = host.value.attachShadow({ mode: 'open' })
	const style = document.createElement('style')
	style.textContent = ':host{display:block}*{font-family:"Liberation Sans",Arial,sans-serif !important}'
		+ '.cluster,.node.stmCollapsed,.node.stmDerived{cursor:pointer}.cluster:hover>rect{stroke-width:2px}.node.stmCollapsed:hover{filter:brightness(.95)}'
	root.appendChild(style)
	host.value.addEventListener('wheel', wheel, { passive: false })
	resize = new ResizeObserver(() => camera && setCamera({ ...camera, height: camera.width * aspect() }))
	resize.observe(host.value)
	startWorker()
	startCollapsed()
})

onBeforeUnmount(() => {
	worker?.terminate()
	resize?.disconnect()
})
</script>

<template>
	<div class="cv">
		<div class="cv-bar">
			<select v-model="variant" class="cv-variant">
				<option v-for="[value, name] in variants" :key="value" :value="value">{{ name }}</option>
			</select>
			<button @click="fit">Fit</button>
			<button @click="collapseAll">Collapse all</button>
			<button @click="expandAll">Expand all</button>
			<form class="cv-search" @submit.prevent="search">
				<input v-model="query" list="cv-names" placeholder="Find a node by label or id" />
				<datalist id="cv-names">
					<option v-for="entry in searchable" :key="entry.id" :value="entry.text">{{ entry.id }}</option>
				</datalist>
				<button type="submit">Find</button>
			</form>
			<span class="cv-status">
				<template v-if="state.status === 'loading'">Loading STM…</template>
				<template v-else-if="state.status === 'busy'">Laying out…</template>
				<template v-else-if="state.status === 'ready'">Layout and render {{ state.render.toFixed(0) }} ms</template>
				<template v-else>{{ state.message }}</template>
			</span>
		</div>
		<div
			ref="host"
			class="cv-view"
			@pointerdown="pointerDown"
			@pointermove="pointerMove"
			@pointerup="pointerUp"
		></div>
		<p v-if="state.message && state.status === 'ready'" class="cv-note">{{ state.message }}</p>
		<div v-if="metrics" class="cv-metrics">
			<span><b>Drawing</b> {{ metrics.width.toFixed(0) }} × {{ metrics.height.toFixed(0) }}</span>
			<span><b>Area per node</b> {{ (metrics.areaPerNode / 1000).toFixed(1) }}k</span>
			<span><b>Empty in frames</b> {{ (metrics.emptyInFrames * 100).toFixed(0) }}%</span>
			<span><b>Crossings</b> {{ metrics.crossings }}</span>
			<span><b>Edge length</b> {{ (metrics.edgeLength / 1000).toFixed(1) }}k</span>
			<span><b>Time</b> STM {{ metrics.stm.toFixed(0) }} ms, worker {{ metrics.worker.toFixed(0) }} ms, click to drawn {{ metrics.onScreen.toFixed(0) }} ms</span>
			<template v-if="last">
				<span><b>Last change</b> {{ last.action }}</span>
				<span><b>Move less median shift</b> mean {{ last.mean.toFixed(0) }}, largest {{ last.max.toFixed(0) }} ({{ last.worst[0]?.id }})</span>
				<span><b>Median shift</b> {{ last.shift.toFixed(0) }}</span>
				<span><b>Pairs flipped</b> {{ (last.flipped * 100).toFixed(1) }}% (left-right {{ (last.flippedX * 100).toFixed(1) }}%, top-bottom {{ (last.flippedY * 100).toFixed(1) }}%)</span>
			</template>
		</div>
		<details class="cv-source">
			<summary>Source</summary>
			<textarea v-model="editing" rows="16" spellcheck="false"></textarea>
			<button @click="reload">Draw this source</button>
		</details>
	</div>
</template>

<style scoped>
.cv-bar { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; margin: 12px 0; }
.cv-bar button, .cv-source button { border: 1px solid var(--vp-c-divider); border-radius: 6px; padding: 4px 12px; background: var(--vp-c-bg-soft); }
.cv-bar button:hover { border-color: var(--vp-c-brand-1); }
.cv-search { display: flex; gap: 6px; }
.cv-search input { border: 1px solid var(--vp-c-divider); border-radius: 6px; padding: 4px 8px; width: 240px; }
.cv-status { color: var(--vp-c-text-2); font-size: 13px; }
.cv-view { height: 72vh; border: 1px solid var(--vp-c-divider); border-radius: 8px; background: #fff; overflow: hidden; touch-action: none; cursor: grab; user-select: none; }
.cv-note { font-size: 13px; color: var(--vp-c-text-2); }
.cv-metrics { display: flex; flex-wrap: wrap; gap: 6px 18px; font-size: 13px; color: var(--vp-c-text-2); margin: 8px 0; }
.cv-metrics b { color: var(--vp-c-text-1); font-weight: 600; }
.cv-variant { border: 1px solid var(--vp-c-divider); border-radius: 6px; padding: 4px 8px; background: var(--vp-c-bg-soft); }
.cv-source textarea { width: 100%; font-family: var(--vp-font-family-mono); font-size: 12px; border: 1px solid var(--vp-c-divider); border-radius: 6px; padding: 8px; }
</style>
