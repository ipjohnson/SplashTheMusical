<script setup>
import StmDiagram from './StmDiagram.vue'
import releasePipeline from './diagrams/release-pipeline.mmd?raw'
import shopPlan from './diagrams/shop-plan.mmd?raw'

// A diagram of the looks guide drawn live in one look, on the look's StmLook.Background: the release pipeline, or the
// gantt chart with diagram="plan". The guide's column is narrow, so it draws the pipeline top to bottom, which the home
// page's wide frame draws left to right.
const props = defineProps({ look: { type: String, required: true }, diagram: { type: String, default: 'pipeline' } })
const source = props.diagram === 'plan' ? shopPlan : releasePipeline.replace('flowchart LR', 'flowchart TB')
</script>

<template>
	<figure class="stm-look">
		<StmDiagram :source="source" :look="look" :max-height="560" />
		<figcaption>{{ look }}</figcaption>
	</figure>
</template>
