<script setup>
import { ref, shallowRef, computed, onMounted } from 'vue'
import { withBase } from 'vitepress'
import StmDiagram from './StmDiagram.vue'
import AnimationBar from './AnimationBar.vue'

// One of the animation guide's examples: public/animation/<name>.mmd, drawn live by <stm-diagram>, with its control bar.
// A source given as a prop is drawn in place of the file.
const props = defineProps({
	name: { type: String, default: null },
	source: { type: String, default: null },
	look: { type: String, default: undefined },
	height: { type: String, default: null },
})
const loaded = ref('')
const failed = ref(false)
const diagram = shallowRef(null)
const renders = ref(0)
const showing = ref(false)
const canvas = ref(null)
const sourceHeight = ref(null)

const text = computed(() => props.source ?? loaded.value)
const sourceUrl = computed(() => props.name && withBase(`/animation/${props.name}.mmd`))
const base64 = text =>
	btoa(Array.from(new TextEncoder().encode(text), b => String.fromCharCode(b)).join(''))
		.replaceAll('+', '-').replaceAll('/', '_').replace(/=+$/, '')
const playground = computed(() => text.value && `${withBase('/playground')}#s=${base64(text.value)}`)

onMounted(async () => {
	if (props.source !== null || !sourceUrl.value) return
	const response = await fetch(sourceUrl.value).catch(() => null)
	failed.value = !response?.ok
	loaded.value = response?.ok ? await response.text() : ''
})

// The source shows in place of the drawing, at the drawing's height, and the drawing stays mounted to keep its step.
function toggle() {
	if (!showing.value) sourceHeight.value = canvas.value?.offsetHeight ?? null
	showing.value = !showing.value
}

function drawn(_, element) {
	diagram.value = element
	renders.value++
}
</script>

<template>
	<figure class="stm-example">
		<div v-show="!showing" ref="canvas">
			<div class="stm-example-canvas">
				<p v-if="failed" class="stm-example-missing">The example's source did not load.</p>
				<StmDiagram v-else-if="text" :source="text" :look="look" :height="height" :max-height="560" @render="drawn" />
			</div>
			<AnimationBar :key="renders" :diagram="diagram" />
		</div>
		<pre v-if="showing" class="stm-example-source" tabindex="0" :style="{ height: sourceHeight ? `${sourceHeight}px` : null }"><code>{{ text }}</code></pre>
		<figcaption class="stm-example-foot">
			<button v-if="text" type="button" class="stm-example-switch" :aria-pressed="showing" @click="toggle">{{ showing ? 'Diagram' : 'Source' }}</button>
			<span>Drag to pan, pinch or ctrl and the wheel to zoom, 0 to fit</span>
			<a v-if="playground" :href="playground">Open in the playground</a>
		</figcaption>
	</figure>
</template>
