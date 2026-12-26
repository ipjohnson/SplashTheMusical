<script setup>
import { ref } from 'vue'

// A live drawing of the home page with a switch to its source. The drawing stays mounted while the source shows, so an
// animation keeps its place, and the source takes the drawing's height so the section does not move.
defineProps({ source: { type: String, required: true } })
const showing = ref(false)
const drawing = ref(null)
const height = ref(null)

function toggle() {
	if (!showing.value) height.value = drawing.value?.offsetHeight ?? null
	showing.value = !showing.value
}
</script>

<template>
	<figure class="live home-figure">
		<div v-show="!showing" ref="drawing"><slot /></div>
		<pre v-if="showing" class="home-source" tabindex="0" :style="{ height: height ? `${height}px` : null }"><code>{{ source }}</code></pre>
		<figcaption class="home-figure-foot">
			<button type="button" class="home-figure-switch" :aria-pressed="showing" @click="toggle">{{ showing ? 'Diagram' : 'Source' }}</button>
			<slot name="tools" :showing="showing" />
		</figcaption>
	</figure>
</template>

<style scoped>
.home-figure-foot { display: flex; align-items: center; gap: 1rem; padding: .45rem .8rem; border-top: 1px solid #485066; background: #101725; }
.home-figure-switch { color: #80ffe4; font: inherit; font-size: .9rem; text-decoration: underline; text-underline-offset: .2em; }
.home-figure-switch:hover { color: #dcff57; }
.home-figure-switch:focus-visible { outline: 2px solid #dcff57; outline-offset: 2px; }
.home-source { box-sizing: border-box; min-height: 12rem; margin: 0; padding: .8rem 1rem; overflow: auto; background: #0b1423; color: #fff7df; font: .8rem/1.45 ui-monospace, monospace; white-space: pre; }
</style>
