<script setup>
import { ref, shallowRef, computed, onMounted } from 'vue'
import { withBase } from 'vitepress'
import PlaygroundSvg from './PlaygroundSvg.vue'
import AnimationBar from './AnimationBar.vue'
import { loadFont } from './fonts.js'

// One of the animation guide's examples: public/animation/<name>.svg, which `mise run site-animation` writes from
// <name>.mmd with `stm render`, with its control bar.
const props = defineProps({ name: { type: String, required: true } })
const svg = ref('')
const source = ref('')
const failed = ref(false)
const element = shallowRef(null)

const svgUrl = computed(() => withBase(`/animation/${props.name}.svg`))
const sourceUrl = computed(() => withBase(`/animation/${props.name}.mmd`))
const base64 = text =>
	btoa(Array.from(new TextEncoder().encode(text), b => String.fromCharCode(b)).join(''))
		.replaceAll('+', '-').replaceAll('/', '_').replace(/=+$/, '')
const playground = computed(() => source.value && `${withBase('/playground')}#s=${base64(source.value)}`)

onMounted(async () => {
	loadFont().catch(() => {})
	const [drawing, text] = await Promise.all([svgUrl.value, sourceUrl.value].map(url => fetch(url).then(r => (r.ok ? r.text() : ''))))
	failed.value = !drawing
	svg.value = drawing
	source.value = text
})
</script>

<template>
	<figure class="stm-example">
		<div class="stm-example-canvas">
			<p v-if="failed" class="stm-example-missing">The example's SVG did not load.</p>
			<PlaygroundSvg v-else :svg="svg" @drawn="element = $event" />
		</div>
		<AnimationBar :svg="element" />
		<figcaption class="stm-example-foot">
			<a :href="svgUrl" target="_blank" rel="noopener">SVG</a>
			<a :href="sourceUrl" target="_blank" rel="noopener">Source</a>
			<a v-if="playground" :href="playground">Open in the playground</a>
		</figcaption>
	</figure>
</template>
