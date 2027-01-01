<script setup>
import { ref, shallowRef, computed, onMounted, onBeforeUnmount } from 'vue'
import { loadFont } from './fonts.js'
import { lookBackground } from './looks.js'
import siteLooks from './site-looks.json'
import { siteRenderer } from './stm-renderer.js'

// A live <stm-diagram> of the npm package splash-the-musical-viewer, drawn by the site's worker, stm-worker.js.
// VitePress renders pages on the server, so the package loads in the browser only, when the component mounts.
//
// Without a look, it draws in the site's look that fits the page: splash on a dark page, splash-light on a light one,
// following the dark class VitePress puts on <html>. The look mermaid draws mermaid.js's own. Without a height, the
// frame takes the drawing's aspect between minHeight and maxHeight, so a wide flowchart is not drawn small in a tall frame.
const props = defineProps({
	source: { type: String, required: true },
	look: { type: String, default: undefined },
	state: { type: String, default: null },
	autoplay: { type: Boolean, default: true },
	height: { type: String, default: null },
	minHeight: { type: Number, default: 200 },
	maxHeight: { type: Number, default: 520 },
})
const emit = defineEmits(['render', 'error'])
const element = shallowRef(null)
const renderer = shallowRef(null)
const ready = ref(false)
const dark = ref(false)
const fitted = ref(null)
defineExpose({ element })

const chosen = computed(() => (props.look === undefined ? (dark.value ? 'splash' : 'splash-light') : props.look))
const siteBackground = name => siteLooks.find(look => look.name === name)?.palette.background ?? null
const background = computed(() => siteBackground(chosen.value) ?? lookBackground(chosen.value) ?? 'transparent')
const style = computed(() => ({
	height: props.height ?? `${fitted.value ?? props.minHeight}px`,
	background: background.value,
}))

// STM's width tables are Liberation Sans's, so the drawing's text is that font, as in the playground.
const fontRule = '*{font-family:"Liberation Sans",Arial,sans-serif !important}'
let fontSheet
let observer

onMounted(async () => {
	const root = document.documentElement
	dark.value = root.classList.contains('dark')
	observer = new MutationObserver(() => (dark.value = root.classList.contains('dark')))
	observer.observe(root, { attributes: true, attributeFilter: ['class'] })
	loadFont().catch(() => {})
	renderer.value = await siteRenderer()
	ready.value = true
})

onBeforeUnmount(() => observer?.disconnect())

function fit(el) {
	const bounds = el.controller.diagramBounds
	if (props.height || !bounds || bounds.width <= 0) return
	const width = el.clientWidth - 32
	const height = Math.round((width * bounds.height) / bounds.width) + 32
	fitted.value = Math.max(props.minHeight, Math.min(props.maxHeight, height))
}

function drawn(event) {
	const el = element.value
	const root = el?.shadowRoot
	if (root && !root.adoptedStyleSheets.includes(fontSheet)) {
		fontSheet ??= new CSSStyleSheet()
		fontSheet.replaceSync(fontRule)
		root.adoptedStyleSheets = [...root.adoptedStyleSheets, fontSheet]
	}
	if (el) fit(el)
	emit('render', event.detail, el)
}
</script>

<template>
	<stm-diagram
		v-if="ready"
		ref="element"
		class="stm-live"
		:renderer="renderer"
		:source="source"
		:look="chosen || null"
		:state="state || null"
		:autoplay="autoplay"
		:style="style"
		tabindex="0"
		@stm-render="drawn"
		@stm-render-error="emit('error', $event.detail, element)"
	/>
	<div v-else class="stm-live stm-live-loading" :style="style" aria-hidden="true" />
</template>
