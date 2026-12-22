<script setup>
import StmDiagram from './StmDiagram.vue'
import releasePipeline from './diagrams/release-pipeline.mmd?raw'

// The looks guide's workflow drawn live in one look, on the look's StmLook.Background.
defineProps({ look: { type: String, required: true } })
</script>

<template>
	<figure class="stm-look">
		<StmDiagram :source="releasePipeline" :look="look" height="17rem" />
		<figcaption>{{ look }}</figcaption>
	</figure>
</template>
