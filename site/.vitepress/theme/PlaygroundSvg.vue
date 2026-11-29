<script setup>
import { ref, onMounted, watch } from 'vue'

// Shows an SVG document in a shadow root, so its ids and its stylesheet stay apart from the page's and the other
// renderer's. Every text is drawn in the font the playground loads, as the oracle's page draws it.
const props = defineProps({ svg: { type: String, default: '' } })
const host = ref()
let root

const css = ':host{display:block}svg{display:block;margin:0 auto}*{font-family:"Liberation Sans" !important}'

// Each drawing is sized from its viewBox alone, at most one pixel per unit, so the two renderers' drawings of one
// viewBox cover each other whatever width and height attributes they carry.
function draw() {
	if (!root) return
	root.innerHTML = `<style>${css}</style>${props.svg}`
	const svg = root.querySelector('svg')
	const box = svg?.viewBox.baseVal
	if (!box?.width || !box.height) return
	Object.assign(svg.style, { width: '100%', maxWidth: `${box.width}px`, height: 'auto', aspectRatio: `${box.width} / ${box.height}` })
}

onMounted(() => {
	root = host.value.attachShadow({ mode: 'open' })
	draw()
})
watch(() => props.svg, draw)
</script>

<template>
	<div ref="host" class="pg-svg"></div>
</template>
