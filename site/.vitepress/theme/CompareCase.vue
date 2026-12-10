<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import { withBase } from 'vitepress'
import {
	load,
	imageUrl,
	sourceUrl,
	typeUrl,
	issueUrl,
	formatScore,
	hasWorst,
	hasLabels,
	issueLink,
	openIssuesOf,
	passRule,
	worstText,
	regionStyle,
	repository,
} from './data.js'

const name = ref('')
const history = ref()
const index = ref()
const issues = ref({})
const loaded = ref(false)
const selected = ref(0)
const source = ref()

onMounted(async () => {
	name.value = new URLSearchParams(window.location.search).get('name') ?? ''
	const type = name.value.split('/')[0]
	if (type) {
		;[history.value, index.value, issues.value] = await Promise.all([
			load(`history/${type}.json`),
			load('snapshots.json'),
			load('issues.json'),
		])
	}
	issues.value ??= {}
	selected.value = Math.max(0, entries.value.length - 1)
	loaded.value = true
})

const type = computed(() => name.value.split('/')[0])
const entries = computed(() => (history.value?.cases[name.value] ?? []).filter(e => !e.removed))
const entry = computed(() => entries.value[selected.value])
const snapshotOf = id => index.value?.snapshots.find(s => s.id === id)
const snapshot = computed(() => entry.value && snapshotOf(entry.value.snapshot))
const openIssues = computed(() => openIssuesOf(issues.value, name.value))

// The natural size of each shown image, by its hash, which the mark over the worst region is placed by. Rasters that
// score 1 in every block have no block to mark.
const sizes = ref({})
const measured = e => {
	sizes.value = { ...sizes.value, [e.target.dataset.hash]: [e.target.naturalWidth, e.target.naturalHeight] }
}
const marked = computed(() => Boolean(entry.value?.region) && entry.value.worst < 1)
const mark = hash => {
	const size = sizes.value[hash]
	return marked.value && size ? regionStyle(entry.value.region, ...size) : undefined
}

watch(entry, async e => {
	source.value = undefined
	if (e?.source) source.value = await fetch(sourceUrl(e.source)).then(r => (r.ok ? r.text() : undefined))
})

const report = computed(() =>
	entry.value && issueUrl({ name: name.value, entry: entry.value, snapshot: snapshot.value, history: history.value, source: source.value }),
)
</script>

<template>
	<p v-if="!loaded">Loading the comparison data.</p>
	<p v-else-if="!entry">
		There is no comparison of <code>{{ name || 'this case' }}</code>. Pick a case from the
		<a href="./">comparison overview</a>.
	</p>
	<template v-else>
		<h1 class="compare-title">{{ name }}</h1>
		<p>
			<a :href="typeUrl(type)">All {{ type }} cases</a>.
			Snapshot <a :href="`${repository}/commit/${snapshot?.commit}`">{{ entry.snapshot }}</a>,
			mermaid.js {{ snapshot?.mermaid }}.
			Similarity <strong>{{ formatScore(entry.score) }}</strong> against a threshold of {{ history.threshold }},
			<span :class="['compare-outcome', entry.outcome.replace('/', '')]">{{ entry.outcome }}</span>.
		</p>
		<p>
			{{ passRule(history) }}<span v-if="history.reportOnly"> {{ type }} is report-only, so its scores are not judged.</span>
		</p>
		<p v-if="hasWorst(entry)">
			{{ worstText(entry) }}<template v-if="marked"> (marked on the images)</template>.
		</p>
		<p v-else-if="entry.score !== null">This snapshot has no score for the least similar block.</p>
		<div class="compare-actions">
			<a class="compare-button brand" :href="report" target="_blank" rel="noopener">Report a difference</a>
			<a v-if="entry.source" class="compare-button" :href="withBase('/playground#case=' + entry.source)">Open in the playground</a>
		</div>
		<ul v-if="openIssues.length" class="compare-issues">
			<li v-for="issue in openIssues" :key="issue.number">
				Open issue
				<a :href="`${repository}/issues/${issue.number}`" target="_blank" rel="noopener">#{{ issue.number }}</a
				><template v-if="issue.title">: {{ issue.title }}</template>
			</li>
		</ul>
		<div class="compare-large">
			<figure>
				<figcaption>mermaid.js</figcaption>
				<div v-if="entry.oracle" class="compare-marked">
					<img :src="imageUrl(entry.oracle)" :data-hash="entry.oracle" alt="mermaid.js's drawing" @load="measured" />
					<span v-if="mark(entry.oracle)" class="compare-region" :style="mark(entry.oracle)" title="The least similar block"></span>
				</div>
				<span v-else class="compare-missing">mermaid.js refuses this case</span>
			</figure>
			<figure>
				<figcaption>STM</figcaption>
				<div v-if="entry.stm" class="compare-marked">
					<img :src="imageUrl(entry.stm)" :data-hash="entry.stm" alt="STM's drawing" @load="measured" />
					<span v-if="mark(entry.stm)" class="compare-region" :style="mark(entry.stm)" title="The least similar block"></span>
				</div>
				<span v-else class="compare-missing">STM drew nothing</span>
			</figure>
		</div>
		<h2>Labels</h2>
		<p v-if="!hasLabels(entry)">This snapshot has no label comparison.</p>
		<p v-else-if="!entry.labels.length">Every label reads as mermaid.js's.</p>
		<template v-else>
			<p>
				{{ entry.labels.length }} {{ entry.labels.length === 1 ? 'label reads' : 'labels read' }} differently from
				mermaid.js's in the L1 and L2 facts of the conformance tests. They do not decide the outcome. A side shows
				none when it has no text of that fact to set beside the other's.
			</p>
			<table class="compare-labels">
				<thead>
					<tr><th>Fact</th><th>Level</th><th>mermaid.js</th><th>STM</th><th>Ledger</th></tr>
				</thead>
				<tbody>
					<tr v-for="(d, i) in entry.labels" :key="i">
						<td><code>{{ d.fact }}</code></td>
						<td>{{ d.level }}</td>
						<td>
							<code v-if="d.oracle">{{ d.oracle }}</code>
							<span v-else class="compare-none">{{ d.oracle === null ? 'none' : 'empty' }}</span>
						</td>
						<td>
							<code v-if="d.stm">{{ d.stm }}</code>
							<span v-else class="compare-none">{{ d.stm === null ? 'none' : 'empty' }}</span>
						</td>
						<td>
							<template v-if="d.ledger">
								{{ d.ledger.category }}
								<a v-if="d.ledger.issue" :href="issueLink(d.ledger.issue)" target="_blank" rel="noopener">{{ d.ledger.issue }}</a>
								<div v-if="d.ledger.comment" class="compare-ledger-comment">{{ d.ledger.comment }}</div>
							</template>
							<span v-else class="compare-none">not in the ledger</span>
						</td>
					</tr>
				</tbody>
			</table>
		</template>
		<template v-if="entries.length > 1">
			<h2>History</h2>
			<p>STM's drawing at each snapshot where this case changed. Pick one to show it above.</p>
			<input v-model.number="selected" class="compare-slider" type="range" min="0" :max="entries.length - 1" step="1" />
			<div class="compare-history">
				<button
					v-for="(e, i) in entries"
					:key="e.snapshot"
					:class="['compare-step', { active: i === selected }]"
					@click="selected = i"
				>
					<img v-if="e.stm" :src="imageUrl(e.stm)" loading="lazy" alt="" />
					<span v-else class="compare-missing">nothing</span>
					<span>{{ e.snapshot }}</span>
					<span>{{ formatScore(e.score) }}</span>
					<span v-if="hasWorst(e)" title="The least similar block">block {{ formatScore(e.worst) }}</span>
				</button>
			</div>
		</template>
		<h2>Source</h2>
		<pre class="compare-source"><code>{{ source ?? 'Loading.' }}</code></pre>
	</template>
</template>
