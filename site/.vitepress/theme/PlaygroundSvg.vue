<script setup>
import { ref, onMounted, onBeforeUnmount, watch } from 'vue'

// Shows an SVG document in a shadow root, so its ids, its stylesheet and its @keyframes names stay apart from the
// page's and the other renderer's. Every text is drawn in the font the playground loads, as the oracle's page draws it.
// It emits drawn with the svg element after each drawing, and with null when it has none. Each id of parts is an element
// that opens another level of the diagram, or opens or closes a row in place: it is a button, and a click or Enter on it
// emits open with the id.
const props = defineProps({ svg: { type: String, default: '' }, parts: { type: Array, default: () => [] } })
const emit = defineEmits(['drawn', 'open'])
const host = ref()
let root
// Whether a key opened the level that is drawn next. A click leaves no focus, because the page would show its outline.
let keyed = false

const css = ':host{display:block}svg{display:block;margin:0 auto}*{font-family:"Liberation Sans",Arial,sans-serif !important}' +
	'[data-stm-drill]{cursor:pointer}[data-stm-drill]:focus-visible{outline:2px solid Highlight;outline-offset:-2px}'

// Each drawing is sized from its viewBox alone, at most one pixel per unit, so the two renderers' drawings of one
// viewBox cover each other whatever width and height attributes they carry.
function draw() {
	if (!root) return
	const focused = keyed ? root.activeElement?.id : undefined
	keyed = false
	root.innerHTML = `<style>${css}</style>${props.svg}`
	const svg = root.querySelector('svg')
	const box = svg?.viewBox.baseVal
	if (box?.width && box.height) {
		Object.assign(svg.style, { width: '100%', maxWidth: `${box.width}px`, height: 'auto', aspectRatio: `${box.width} / ${box.height}` })
	}
	for (const id of props.parts) {
		const part = root.getElementById(id)
		part?.setAttribute('data-stm-drill', '')
		part?.setAttribute('role', 'button')
		part?.setAttribute('tabindex', '0')
	}
	if (focused) focusPart(focused)
	emit('drawn', svg ?? null)
}

// The drawing replaces the part that had the focus, so a keyboard goes on from the same arrow of the pager, or else from
// the first row that opens a level.
function focusPart(id) {
	const arrow = id.includes('-page-') ? root.getElementById(id) : null
	const part = arrow?.hasAttribute('data-stm-drill')
		? arrow
		: root.querySelector('.stm-level-row[data-stm-drill]') ?? root.querySelector('[data-stm-drill]')
	part?.focus({ preventScroll: true })
}

function open(event) {
	const part = event.target.closest('[data-stm-drill]')
	if (!part) return
	event.preventDefault()
	keyed = event.type === 'keydown'
	emit('open', part.id)
}

function key(event) {
	if (event.key === 'Enter' || event.key === ' ') open(event)
}

onMounted(() => {
	root = host.value.attachShadow({ mode: 'open' })
	root.addEventListener('click', open)
	root.addEventListener('keydown', key)
	draw()
})
onBeforeUnmount(() => emit('drawn', null))
watch(() => props.svg, draw)
</script>

<template>
	<div ref="host" class="pg-svg"></div>
</template>
