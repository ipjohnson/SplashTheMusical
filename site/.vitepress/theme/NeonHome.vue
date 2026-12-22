<script setup>
import { ref, shallowRef, watch, onBeforeUnmount } from 'vue'
import { withBase } from 'vitepress'
import StmDiagram from './StmDiagram.vue'
import AnimationBar from './AnimationBar.vue'
import { looks as allLooks } from './looks.js'
import skyline from './skyline.webp'
import checkout from './diagrams/checkout.mmd?raw'
import teamInvites from './diagrams/team-invites.mockup?raw'
import releasePipeline from './diagrams/release-pipeline.mmd?raw'
import sequence from './examples/sequence.mmd?raw'
import accountSettings from './examples/account-settings.mockup?raw'

// Each live drawing's element after its latest stm-render, and a count of its renders, which remounts its bar.
function drawing() {
	const element = shallowRef(null)
	const renders = ref(0)
	return {
		element,
		renders,
		drawn: (_, el) => {
			element.value = el
			renders.value++
		},
	}
}

const animate = drawing()

const mockup = drawing()
const states = ref([])
const mockupState = ref(null)
function mockupDrawn(detail, el) {
	mockup.drawn(detail, el)
	states.value = el.controller.states ?? []
}

const looks = ['Paper', 'Studio', 'Neon']
const selected = ref('Neon')

// Try it yourself: the source redraws a moment after the reader stops typing.
const examples = [
	{ name: 'Flowchart', source: releasePipeline },
	{ name: 'Animated', source: checkout },
	{ name: 'Sequence', source: sequence },
	{ name: 'Mockup', source: accountSettings },
]
const typed = ref(releasePipeline)
const drawn = ref(releasePipeline)
const tryLook = ref('splash')
const diagnostics = ref([])
const failure = ref('')
const editor = drawing()
let pending
watch(typed, text => {
	clearTimeout(pending)
	pending = setTimeout(() => (drawn.value = text), 300)
})
onBeforeUnmount(() => clearTimeout(pending))
function choose(example) {
	typed.value = example.source
	drawn.value = example.source
}
function rendered(detail, el) {
	editor.drawn(detail, el)
	diagnostics.value = detail.diagnostics ?? []
	failure.value = ''
}
function refused(detail) {
	diagnostics.value = detail.diagnostics ?? []
	failure.value = detail.message ?? 'The source does not draw.'
}
const where = d => (d.line > 0 ? `${d.line}:${d.column} ` : '')
</script>

<template>
	<div class="neon-home">
		<a class="skip" href="#VPContent">Skip to content</a>
		<header>
			<a href="#poster">Splash the Musical</a>
			<nav aria-label="Main navigation">
				<a :href="withBase('/guide/getting-started')">Guide</a>
				<a :href="withBase('/playground')">Playground</a>
				<a href="https://github.com/ipjohnson/SplashTheMusical">GitHub</a>
			</nav>
		</header>
		<main id="VPContent" tabindex="-1">
			<section id="poster" class="scene poster">
				<img :src="skyline" alt="" class="skyline" />
				<div class="billing">
					<p class="medium">Mermaid rendering in C#</p>
					<h1>Splash <em>the Musical</em></h1>
					<p>Write the scene in Mermaid. Render it in .NET.</p>
					<a class="ticket" href="#try">Try it here ↓</a>
					<a class="ticket" :href="withBase('/playground')">Open playground ↗</a>
					<a :href="withBase('/guide/getting-started')">Get started →</a>
				</div>
			</section>
			<section class="scene animate">
				<div>
					<h2>Animate.</h2>
					<p>An <code>animation:</code> block in the front matter tells the story step by step. mermaid.js ignores it.</p>
					<a :href="withBase('/guide/animation')">Animated diagrams →</a>
				</div>
				<figure class="live">
					<StmDiagram :source="checkout" look="splash" :max-height="440" @render="animate.drawn" />
					<AnimationBar :key="animate.renders.value" :diagram="animate.element.value" />
				</figure>
			</section>
			<section class="scene mockup">
				<div>
					<h2>Mock it up.</h2>
					<p>A mockup is a screen written as a tree of tags, with states a reader flips between.</p>
					<div v-if="states.length" class="looks" role="group" aria-label="Mockup state">
						<button
							v-for="name in states"
							:key="name"
							:aria-pressed="mockupState === name"
							@click="mockupState = name"
						>{{ name }}</button>
					</div>
				</div>
				<figure class="live">
					<StmDiagram :source="teamInvites" :state="mockupState" :autoplay="mockupState === null" look="splash" :min-height="320" :max-height="440" @render="mockupDrawn" />
					<AnimationBar v-if="mockupState === null" :key="mockup.renders.value" :diagram="mockup.element.value" />
				</figure>
			</section>
			<section class="scene lighting">
				<div class="look-heading">
					<h2>Change the lighting.</h2>
					<div class="looks" role="group" aria-label="Diagram look">
						<button v-for="look in looks" :key="look" :aria-pressed="selected === look" @click="selected = look">{{ look }}</button>
					</div>
				</div>
				<StmDiagram class="sample" :source="releasePipeline" :look="selected.toLowerCase()" :max-height="460" />
				<a :href="withBase('/guide/looks')">All ten looks →</a>
			</section>
			<section id="try" class="scene try">
				<div class="look-heading">
					<h2>Try it yourself.</h2>
					<div class="try-tools">
						<div class="looks" role="group" aria-label="Example">
							<button v-for="example in examples" :key="example.name" :aria-pressed="typed === example.source" @click="choose(example)">{{ example.name }}</button>
						</div>
						<label>Look
							<select v-model="tryLook">
								<option value="splash">splash</option>
								<option v-for="look in allLooks" :key="look.name" :value="look.name">{{ look.name }}</option>
								<option value="">mermaid.js</option>
							</select>
						</label>
					</div>
				</div>
				<div class="editor">
					<textarea v-model="typed" spellcheck="false" aria-label="Mermaid or mockup source" />
					<figure class="live">
						<StmDiagram :source="drawn" :look="tryLook" height="26rem" @render="rendered" @error="refused" />
						<AnimationBar :key="editor.renders.value" :diagram="editor.element.value" />
					</figure>
				</div>
				<ul class="diagnostics" aria-live="polite">
					<li v-if="failure && !diagnostics.length" class="error">{{ failure }}</li>
					<li v-for="(d, i) in diagnostics" :key="i" :class="d.severity">{{ where(d) }}{{ d.severity }}: {{ d.message }}</li>
					<li v-if="!failure && !diagnostics.length" class="ok">No diagnostics</li>
				</ul>
				<p><a :href="withBase('/playground')">The playground</a> sets STM beside mermaid.js and shares a source by its address.</p>
			</section>
		</main>
		<footer><a :href="withBase('/compare/')">Compare with mermaid.js →</a><a :href="withBase('/parity')">Parity report →</a></footer>
	</div>
</template>

<style scoped src="./home.css"></style>
