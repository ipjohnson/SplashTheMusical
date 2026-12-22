<script setup>
import { shallowRef, watch, onBeforeUnmount } from 'vue'
import { AnimationController } from './animation/controller.js'
import { attachDiagram } from './animation/element.js'

// The controls of an SVG of STM's stylesheet output, or of a <stm-diagram> after its stm-render event. It shows nothing
// for a drawing without an animation.
const props = defineProps({ svg: { type: Object, default: null }, diagram: { type: Object, default: null } })
const controller = shallowRef(null)
const state = shallowRef(null)
let unsubscribe

function release() {
	unsubscribe?.()
	unsubscribe = undefined
	controller.value?.destroy()
	controller.value = null
	state.value = null
}

watch(
	() => [props.svg, props.diagram],
	([svg, diagram]) => {
		release()
		const attached = diagram ? attachDiagram(diagram) : svg ? AnimationController.attach(svg) : null
		if (!attached) return
		controller.value = attached
		state.value = attached.state
		unsubscribe = attached.subscribe(next => (state.value = next))
	},
	{ immediate: true },
)
onBeforeUnmount(release)

// The buttons keep their focus at the ends, so they say they are disabled with aria-disabled and ignore the click.
function previous() {
	if (state.value?.canGoPrevious) controller.value.previousStep()
}
function next() {
	if (state.value?.canGoNext) controller.value.nextStep()
}

// An animation of one step has nothing to step through, so the bar has no Previous, no Next and no keys for them.
function key(event) {
	if (state.value?.stepCount === 1) return
	if (event.key === 'ArrowLeft') previous()
	else if (event.key === 'ArrowRight') next()
	else return
	event.preventDefault()
}
</script>

<template>
	<div
		v-if="state"
		class="stm-bar"
		role="group"
		aria-label="Animation"
		:aria-keyshortcuts="state.stepCount > 1 ? 'ArrowLeft ArrowRight' : undefined"
		@keydown="key"
	>
		<button v-if="state.stepCount > 1" type="button" class="stm-bar-button" :aria-disabled="!state.canGoPrevious" @click="previous">
			<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M4 3h2v10H4zM13 3v10L7 8z" /></svg>
			<span>Previous</span>
		</button>
		<button type="button" class="stm-bar-button stm-bar-play" @click="controller.toggle()">
			<svg v-if="state.playing" viewBox="0 0 16 16" aria-hidden="true"><path d="M4 3h3v10H4zM9 3h3v10H9z" /></svg>
			<svg v-else viewBox="0 0 16 16" aria-hidden="true"><path d="M4 2.5v11L13 8z" /></svg>
			<span>{{ state.playing ? 'Pause' : 'Play' }}</span>
		</button>
		<button v-if="state.stepCount > 1" type="button" class="stm-bar-button" :aria-disabled="!state.canGoNext" @click="next">
			<span>Next</span>
			<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M3 3v10l6-5zM10 3h2v10h-2z" /></svg>
		</button>
		<div class="stm-bar-caption" aria-live="polite">{{ state.caption }}</div>
		<span v-if="state.reducedMotion" class="stm-bar-note" title="Your system asks for reduced motion, so each step shows its end without motion">
			Reduced motion
		</span>
	</div>
</template>
