<script setup>
import StmDiagram from './StmDiagram.vue'
import releasePipeline from './diagrams/release-pipeline.mmd?raw'

// The looks guide's workflow drawn live in one look, on the look's StmLook.Background. The guide's column is narrow, so
// it draws the pipeline top to bottom, which the home page's wide frame draws left to right.
defineProps({ look: { type: String, required: true } })
const source = releasePipeline.replace('flowchart LR', 'flowchart TB')
</script>

<template>
	<figure class="stm-look">
		<StmDiagram :source="source" :look="look" :max-height="560" />
		<figcaption>{{ look }}</figcaption>
	</figure>
</template>
