<script setup>
import { ref, shallowRef, computed, onMounted, onBeforeUnmount } from 'vue'
import { loadFont } from './fonts.js'
import { lookBackground } from './looks.js'

// A live <stm-diagram> of the npm package splash-the-musical-viewer, which draws its source in a Worker. VitePress
// renders pages on the server, so the package loads in the browser only, when the component mounts.
const props = defineProps({
	source: { type: String, required: true },
	look: { type: String, default: null },
	state: { type: String, default: null },
	autoplay: { type: Boolean, default: true },
	height: { type: String, default: '24rem' },
})
const emit = defineEmits(['render', 'error'])
const element = shallowRef(null)
const ready = ref(false)
defineExpose({ element })

// STM's width tables are Liberation Sans's, so the drawing's text is that font, as in the playground.
const fontRule = '*{font-family:"Liberation Sans",Arial,sans-serif !important}'
let fontSheet

const style = computed(() => ({ height: props.height, background: lookBackground(props.look) ?? 'transparent' }))

onMounted(async () => {
	loadFont().catch(() => {})
	await import('splash-the-musical-viewer')
	ready.value = true
})

function drawn(event) {
	const root = element.value?.shadowRoot
	if (root && !root.adoptedStyleSheets.includes(fontSheet)) {
		fontSheet ??= new CSSStyleSheet()
		fontSheet.replaceSync(fontRule)
		root.adoptedStyleSheets = [...root.adoptedStyleSheets, fontSheet]
	}
	emit('render', event.detail, element.value)
}

onBeforeUnmount(() => (element.value = null))
</script>

<template>
	<stm-diagram
		v-if="ready"
		ref="element"
		class="stm-live"
		:source="source"
		:look="look || null"
		:state="state || null"
		:autoplay="autoplay"
		:style="style"
		tabindex="0"
		@stm-render="drawn"
		@stm-render-error="emit('error', $event.detail, element)"
	/>
	<div v-else class="stm-live stm-live-loading" :style="style" aria-hidden="true" />
</template>
