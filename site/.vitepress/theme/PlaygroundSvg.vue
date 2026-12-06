<script setup>
import { ref, onMounted, onBeforeUnmount, watch } from 'vue'

// Shows an SVG document in a shadow root, so its ids, its stylesheet and its @keyframes names stay apart from the
// page's and the other renderer's. Every text is drawn in the font the playground loads, as the oracle's page draws it.
// It emits drawn with the svg element after each drawing, and with null when it has none.
const props = defineProps({ svg: { type: String, default: '' } })
const emit = defineEmits(['drawn'])
const host = ref()
let root

const css = ':host{display:block}svg{display:block;margin:0 auto}*{font-family:"Liberation Sans",Arial,sans-serif !important}'

// Each drawing is sized from its viewBox alone, at most one pixel per unit, so the two renderers' drawings of one
// viewBox cover each other whatever width and height attributes they carry.
function draw() {
	if (!root) return
	root.innerHTML = `<style>${css}</style>${props.svg}`
	const svg = root.querySelector('svg')
	const box = svg?.viewBox.baseVal
	if (box?.width && box.height) {
		Object.assign(svg.style, { width: '100%', maxWidth: `${box.width}px`, height: 'auto', aspectRatio: `${box.width} / ${box.height}` })
	}
	emit('drawn', svg ?? null)
}

onMounted(() => {
	root = host.value.attachShadow({ mode: 'open' })
	draw()
})
onBeforeUnmount(() => emit('drawn', null))
watch(() => props.svg, draw)
</script>

<template>
	<div ref="host" class="pg-svg"></div>
</template>
