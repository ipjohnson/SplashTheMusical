<script setup>
import { ref } from 'vue'
import { withBase } from 'vitepress'
import AnimatedDiagram from './AnimatedDiagram.vue'
import skyline from './skyline.webp'

const looks = ['Paper', 'Studio', 'Neon']
const selected = ref('Neon')
const pulse = ref(null)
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
					<a class="ticket" :href="withBase('/playground')">Open playground ↗</a>
					<a :href="withBase('/guide/getting-started')">Get started →</a>
				</div>
			</section>
			<section class="scene signal">
				<h2>Follow the signal.</h2>
				<div class="console">
					<div class="controls"><span>Sequence diagram</span><button class="ticket" @click="pulse?.beginElement()">▶ Run scene</button></div>
					<svg viewBox="0 0 680 180" role="img" aria-label="The page sends source through a worker to STM and receives SVG in return">
						<defs><path id="signal-route" d="M118 70 H560 V125 H75 V92" /></defs>
						<use href="#signal-route" fill="none" stroke="#41efde" stroke-width="2" />
						<g v-for="(label, index) in ['Page', 'Worker', 'STM']" :key="label" :transform="'translate(' + (75 + index * 242) + ',70)'">
							<rect x="-45" y="-20" width="90" height="40" rx="7" fill="#19152a" stroke="#bd94ff" />
							<text y="6">{{ label }}</text>
						</g>
						<g class="messages"><text x="196" y="58">source →</text><text x="438" y="58">Render(source) →</text><text x="317" y="149">← SVG</text></g>
						<circle class="scroll-pulse" r="5" fill="#9ae9de" aria-hidden="true" />
						<circle r="5" fill="#dcff57" transform="translate(118 70)">
							<animateMotion ref="pulse" path="M0 0 H442 V55 H-43 V22" dur="2.6s" begin="indefinite" />
						</circle>
					</svg>
				</div>
			</section>
			<section class="scene lighting">
				<div class="look-heading">
					<h2>Change the lighting.</h2>
					<div class="looks" role="group" aria-label="Diagram look">
						<button v-for="look in looks" :key="look" :aria-pressed="selected === look" @click="selected = look">{{ look }}</button>
					</div>
				</div>
				<img class="sample" :src="withBase('/looks/' + selected.toLowerCase() + '.png')" :alt="'Workflow drawn in the ' + selected + ' look'" />
			</section>
			<section class="scene backstage">
				<div><h2>Behind the scenes.</h2><p>Follow a request through the playground and back as SVG.</p></div>
				<AnimatedDiagram name="sequence-steps" />
			</section>
		</main>
		<footer><a :href="withBase('/compare/')">Compare with mermaid.js →</a><a :href="withBase('/parity')">Parity report →</a></footer>
	</div>
</template>

<style scoped src="./home.css"></style>
