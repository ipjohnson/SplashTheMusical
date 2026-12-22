<script setup>
import { ref, shallowRef, watch, onMounted, onBeforeUnmount } from 'vue'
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

// The Animate section is longer than the screen, and its content stays pinned while the reader scrolls through it. That
// scroll seeks the checkout story from its start to its end, and scrolling up rewinds it. A press of the control bar
// hands the diagram to the reader until the section leaves the screen. Under reduced motion, or when the section is no
// longer than the screen, scroll drives nothing and the diagram stays at its final state.
const animateSection = ref(null)
let handed = false
let frame = 0
let seen
let reduced

function progress(section) {
	const box = section.getBoundingClientRect()
	const length = box.height - window.innerHeight
	return length > 0 ? Math.min(1, Math.max(0, -box.top / length)) : null
}

function drive() {
	frame = 0
	const section = animateSection.value
	const controller = animate.element.value?.controller
	const duration = controller?.animation ? controller.duration : 0
	if (handed || reduced?.matches || !section || !duration) return
	const at = progress(section)
	if (at !== null) controller.seek(at * duration)
}

function scrolled() {
	frame ||= requestAnimationFrame(drive)
}

function pressed(event) {
	const inBar = event.target.closest?.('.stm-bar')
	if (event.type === 'click' ? event.target.closest?.('button') && inBar : inBar && (event.key === 'ArrowLeft' || event.key === 'ArrowRight')) {
		handed = true
	}
}

watch(() => animate.renders.value, scrolled)

onMounted(() => {
	reduced = matchMedia('(prefers-reduced-motion: reduce)')
	window.addEventListener('scroll', scrolled, { passive: true })
	window.addEventListener('resize', scrolled, { passive: true })
	seen = new IntersectionObserver(entries => {
		if (!entries[entries.length - 1].isIntersecting) handed = false
		scrolled()
	})
	seen.observe(animateSection.value)
})

onBeforeUnmount(() => {
	window.removeEventListener('scroll', scrolled)
	window.removeEventListener('resize', scrolled)
	seen?.disconnect()
	cancelAnimationFrame(frame)
})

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
			<section ref="animateSection" class="scene animate">
				<div class="pin">
					<div>
						<h2>Animate.</h2>
						<p>An <code>animation:</code> block in the front matter tells the story step by step. mermaid.js ignores it. Scroll to play it.</p>
						<a :href="withBase('/guide/animation')">Animated diagrams →</a>
					</div>
					<figure class="live" @click.capture="pressed" @keydown.capture="pressed">
						<StmDiagram :source="checkout" look="splash" :autoplay="false" height="min(440px, 58svh)" @render="animate.drawn" />
						<AnimationBar :key="animate.renders.value" :diagram="animate.element.value" />
					</figure>
				</div>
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
					<StmDiagram :source="teamInvites" :state="mockupState" :autoplay="mockupState === null" look="splash" height="min(440px, 58svh)" @render="mockupDrawn" />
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
				<StmDiagram class="sample" :source="releasePipeline" :look="selected.toLowerCase()" height="min(460px, 52svh)" />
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
