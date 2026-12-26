<script setup>
import { ref, shallowRef, computed, watch, onMounted, onBeforeUnmount } from 'vue'
import { withBase } from 'vitepress'
import StmDiagram from './StmDiagram.vue'
import AnimationBar from './AnimationBar.vue'
import HomeFigure from './HomeFigure.vue'
import { looks as allLooks } from './looks.js'
import skyline from './skyline.webp'
import checkout from './diagrams/checkout.mmd?raw'
import checkoutAuto from './diagrams/checkout-auto.mmd?raw'
import teamInvites from './diagrams/team-invites.mockup?raw'
import teamInvitesHtml from './diagrams/team-invites-html.mockup?raw'
import plansApi from './diagrams/plans-api.yaml?raw'
import releasePipeline from './diagrams/release-pipeline.mmd?raw'
import sequence from './examples/sequence.mmd?raw'
import accountSettings from './examples/account-settings.mockup?raw'
import accountSettingsHtml from './diagrams/account-settings-html.mockup?raw'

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

// The mockup's animation moves through its states, so a state's button goes to the first step that shows it, and the
// button of the state the current step shows is pressed. A render that names a state of an animated mockup draws it
// blank, so the buttons never set the drawing's state.
function stateSteps(source) {
	const lines = source.split('\n')
	const end = lines.indexOf('---', 1)
	const found = []
	let indent = -1
	let step = -1
	for (const line of lines.slice(1, end)) {
		const text = line.trimStart()
		const at = line.length - text.length
		if (text === 'steps:') {
			indent = at + 2
			continue
		}
		if (indent < 0 || at < indent) continue
		const item = at === indent && text.startsWith('- ')
		if (item) step++
		const field = item ? text.slice(2) : text
		if (field.startsWith('state: ') && !found.some(s => s.name === field.slice(7).trim())) {
			found.push({ name: field.slice(7).trim(), step })
		}
	}
	return found
}

const mockup = drawing()
const mockupStates = stateSteps(teamInvites)
const mockupStep = ref(0)
const mockupSyntax = ref('YAML')
const mockupSource = computed(() => (mockupSyntax.value === 'HTML' ? teamInvitesHtml : teamInvites))
const mockupState = computed(() => mockupStates.findLast(s => s.step <= mockupStep.value)?.name ?? null)
function mockupDrawn(detail, el) {
	mockup.drawn(detail, el)
	mockupStep.value = el.controller.animation?.step ?? 0
}
function showState(state) {
	mockup.element.value?.controller.goToStep(state.step)
}

const looks = ['Paper', 'Studio', 'Neon']
const selected = ref('Neon')

// Try it yourself: the source redraws a moment after the reader stops typing.
// The mockup example has its source in YAML and in HTML, which draw the same SVG, and the reader picks which to edit.
const examples = [
	{ name: 'Flowchart', source: releasePipeline },
	{ name: 'Animated', source: checkoutAuto },
	{ name: 'Sequence', source: sequence },
	{ name: 'Mockup', source: accountSettings, html: accountSettingsHtml },
	{ name: 'OpenAPI', source: plansApi },
]
const chosen = ref(examples[0])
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
function choose(example, html = false) {
	const source = html ? example.html : example.source
	chosen.value = example
	typed.value = source
	drawn.value = source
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
					<HomeFigure :source="checkout" @click.capture="pressed" @keydown.capture="pressed">
						<StmDiagram :source="checkout" look="splash" :autoplay="false" height="min(440px, 58svh)" @render="animate.drawn" />
						<AnimationBar :key="animate.renders.value" :diagram="animate.element.value" />
					</HomeFigure>
				</div>
			</section>
			<section class="scene mockup">
				<div>
					<h2>Mock it up.</h2>
					<p>A mockup is a screen written as a tree of tags in YAML or HTML, with states a reader flips between.</p>
					<div v-if="mockupStates.length" class="looks" role="group" aria-label="Mockup state">
						<button
							v-for="state in mockupStates"
							:key="state.name"
							:aria-pressed="mockupState === state.name"
							@click="showState(state)"
						>{{ state.name }}</button>
					</div>
				</div>
				<HomeFigure :source="mockupSource" @stm-stepchange="mockupStep = $event.detail?.step ?? 0">
					<StmDiagram :source="mockupSource" look="splash" height="min(440px, 58svh)" @render="mockupDrawn" />
					<AnimationBar :key="mockup.renders.value" :diagram="mockup.element.value" />
					<template #tools="{ showing }">
						<div v-if="showing" class="looks" role="group" aria-label="Mockup syntax">
							<button v-for="syntax in ['YAML', 'HTML']" :key="syntax" :aria-pressed="mockupSyntax === syntax" @click="mockupSyntax = syntax">{{ syntax }}</button>
						</div>
					</template>
				</HomeFigure>
			</section>
			<section class="scene openapi">
				<div>
					<h2>Drill into an API.</h2>
					<p>An OpenAPI spec draws as it is, one level at a time. Click a row to open its level, and a crumb or Escape to go back up.</p>
					<a href="https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/openapi.md">The openapi diagram →</a>
				</div>
				<HomeFigure :source="plansApi">
					<StmDiagram :source="plansApi" look="splash" height="min(440px, 58svh)" />
				</HomeFigure>
			</section>
			<section class="scene lighting">
				<div class="look-heading">
					<h2>Change the lighting.</h2>
					<div class="looks" role="group" aria-label="Diagram look">
						<button v-for="look in looks" :key="look" :aria-pressed="selected === look" @click="selected = look">{{ look }}</button>
					</div>
				</div>
				<HomeFigure :source="releasePipeline">
					<StmDiagram :source="releasePipeline" :look="selected.toLowerCase()" height="min(460px, 52svh)" />
				</HomeFigure>
				<a :href="withBase('/guide/looks')">All ten looks →</a>
			</section>
			<section id="try" class="scene try">
				<div class="look-heading">
					<h2>Try it yourself.</h2>
					<div class="try-tools">
						<div class="looks" role="group" aria-label="Example">
							<button v-for="example in examples" :key="example.name" :aria-pressed="typed === example.source || typed === example.html" @click="choose(example)">{{ example.name }}</button>
						</div>
						<div v-if="chosen.html" class="looks" role="group" aria-label="Mockup syntax">
							<button :aria-pressed="typed !== chosen.html" @click="choose(chosen)">YAML</button>
							<button :aria-pressed="typed === chosen.html" @click="choose(chosen, true)">HTML</button>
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
					<textarea v-model="typed" spellcheck="false" aria-label="Diagram source" />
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
