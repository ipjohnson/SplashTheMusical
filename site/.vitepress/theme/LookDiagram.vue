<script setup>
import StmDiagram from './StmDiagram.vue'
import diskSpace from './diagrams/disk-space.mmd?raw'
import libraryLoans from './diagrams/library-loans.mmd?raw'
import libraryShares from './diagrams/library-shares.mmd?raw'
import libraryTables from './diagrams/library-tables.mmd?raw'
import libraryVisit from './diagrams/library-visit.mmd?raw'
import projectReferences from './diagrams/project-references.mmd?raw'
import releasePipeline from './diagrams/release-pipeline.mmd?raw'
import roomBooking from './diagrams/room-booking.mmd?raw'
import shopPlan from './diagrams/shop-plan.mmd?raw'
import shopRelease from './diagrams/shop-release.mmd?raw'

// A diagram of the looks guide drawn live in one look, on the look's StmLook.Background: the release pipeline, the gantt
// chart with diagram="plan", the sequence diagram with diagram="booking", the ER diagram with diagram="tables", the XY
// chart with diagram="loans", the user journey with diagram="library", the git graph with diagram="release", the treemap as
// bars with diagram="disk", the flowchart as a matrix with diagram="projects", or the pie with a title and a source with
// diagram="shares". The guide's column is narrow, so it draws the pipeline top to bottom, which the home page's wide frame
// draws left to right.
const props = defineProps({ look: { type: String, required: true }, diagram: { type: String, default: 'pipeline' } })
const sources = { pipeline: releasePipeline.replace('flowchart LR', 'flowchart TB'), plan: shopPlan, booking: roomBooking, tables: libraryTables, loans: libraryLoans, library: libraryVisit, release: shopRelease, disk: diskSpace, projects: projectReferences, shares: libraryShares }
const source = sources[props.diagram]
</script>

<template>
	<figure class="stm-look">
		<StmDiagram :source="source" :look="look" :max-height="560" />
		<figcaption>{{ look }}</figcaption>
	</figure>
</template>
