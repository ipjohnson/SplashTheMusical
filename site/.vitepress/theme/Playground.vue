<script setup>
import { ref, shallowRef, reactive, computed, onMounted, onBeforeUnmount, watch } from 'vue'
import { withBase } from 'vitepress'
import { repository, sourceUrl } from './data.js'
import { examples } from './playground-examples.js'
import { isStmSource } from './playground-source.js'
import PlaygroundSvg from './PlaygroundSvg.vue'
import PlaygroundPresets from './PlaygroundPresets.vue'
import AnimationBar from './AnimationBar.vue'
import { loadFont } from './fonts.js'
import { animatedPng } from './animation/animated-png.js'

const themes = ['default', 'neutral', 'dark', 'forest', 'base']
// The looks that draw in the theme picked: STM's default, and mermaid.js's drawing. STM's other looks have themes of
// their own.
const looks = ['stm', 'mermaid']
const views = [
	{ id: 'split', text: 'Side by side' },
	{ id: 'overlay', text: 'Overlay' },
	{ id: 'stm', text: 'STM only' },
]
// A render STM has not answered after this long is stopped, and the worker is started again.
const deadline = 10_000

const source = ref(examples[0].source)
const theme = ref('default')
const look = ref('stm')
const view = ref('split')
const stmOnly = computed(() => isStmSource(source.value))
const previewView = computed(() => stmOnly.value ? 'stm' : view.value)
const opacity = ref(50)
const difference = ref(false)
const example = ref(examples[0].file)
const copied = ref('')
const editor = ref()
const gutter = ref()
// STM's svg element, whose animation the control bar drives. mermaid.js ignores the animation block and draws the
// final state.
const stmSvg = shallowRef(null)
const animated = computed(() => !!stmSvg.value?.querySelector(':scope > metadata.stm-animation'))
// The animated PNG being written: its progress, or the reason it failed.
const exporting = reactive({ busy: false, text: '' })

const stm = reactive({ state: 'loading', loaded: 0, busy: false, result: undefined, message: '' })
const mjs = reactive({ state: 'loading', version: '', busy: false, svg: '', error: '', total: 0 })

const lines = computed(() => source.value.split('\n').length)
const diagnostics = computed(() => stm.result?.diagnostics ?? [])
const errorLines = computed(() => new Set(diagnostics.value.filter(d => d.severity === 'error').map(d => d.line)))
const dark = computed(() => theme.value === 'dark')

const viewBox = svg => {
	const match = /viewBox="([^"]+)"/.exec(svg ?? '')
	const parts = match?.[1].trim().split(/[\s,]+/).map(Number)
	return parts?.length === 4 ? { width: parts[2], height: parts[3] } : undefined
}
const size = box => `${+box.width.toFixed(1)} × ${+box.height.toFixed(1)}`
const canvas = computed(() => {
	const ours = stm.result?.ok ? viewBox(stm.result.svg) : undefined
	const theirs = viewBox(mjs.svg)
	if (!ours || !theirs) return undefined
	const same = Math.abs(ours.width - theirs.width) < 0.5 && Math.abs(ours.height - theirs.height) < 0.5
	return same ? { same, text: `Same canvas, ${size(ours)}` } : { same, text: `STM ${size(ours)}, mermaid.js ${size(theirs)}` }
})
// STM parses some types it does not draw yet, and gives an SVG with no drawing for them.
const nothingDrawn = computed(() => stm.result?.ok && !/<(path|rect|circle|ellipse|line|polygon|polyline|text|foreignObject|image)\b/.test(stm.result.svg))
const milliseconds = value => (value < 10 ? value.toFixed(1) : value.toFixed(0)) + ' ms'
const kilobytes = text => (new Blob([text]).size / 1024).toFixed(1) + ' kB'

// Runs one request at a time and, of the requests made meanwhile, only the last.
function latestOnly(run) {
	let busy = false
	let next
	return async value => {
		next = value
		if (busy) return
		busy = true
		while (next !== undefined) {
			const current = next
			next = undefined
			await run(current).catch(() => {})
		}
		busy = false
	}
}

let worker
let started
let settle
let requests = 0
// The frames the worker is writing for an animated PNG, which a restart of the worker refuses.
let frameRequest
let frameRequests = 0
// Frames per second of an animated PNG.
const fps = 20

function startWorker() {
	stm.state = 'loading'
	frameRequest?.reject(new Error('STM was restarted.'))
	frameRequest = undefined
	let resolve
	started = new Promise(r => (resolve = r))
	worker = new Worker(withBase(__PLAYGROUND_WORKER__), { type: 'module' })
	const failed = message => {
		Object.assign(stm, { state: 'failed', message })
		resolve()
		settle?.()
	}
	worker.onmessage = ({ data }) => {
		if (data.kind === 'ready') {
			Object.assign(stm, { state: 'ready', loaded: data.milliseconds })
			resolve()
		} else if (data.kind === 'failed') {
			failed(data.message)
		} else if (data.kind === 'result' && data.id === requests) {
			stm.result = data
			settle?.()
		} else if (data.kind === 'frames' && data.id === frameRequest?.id) {
			frameRequest.resolve(data)
			frameRequest = undefined
		}
	}
	worker.onerror = event => failed(event.message || 'The worker did not start.')
}

// The deadline starts when the worker is ready, so a slow download of STM is not taken for a long render.
const drawStm = latestOnly(async request => {
	await started
	if (stm.state !== 'ready') return
	await new Promise(resolve => {
		stm.busy = true
		const timer = setTimeout(() => {
			worker.terminate()
			stm.result = {
				ok: false,
				diagnostics: [{ severity: 'error', line: 0, column: 0, message: `STM did not finish in ${deadline / 1000} seconds, so the page stopped it.` }],
			}
			startWorker()
			settle()
		}, deadline)
		settle = () => {
			clearTimeout(timer)
			settle = undefined
			stm.busy = false
			resolve()
		}
		worker.postMessage({ id: ++requests, source: request.source, theme: request.theme, look: request.look, part: request.part, svgId: 'stm-playground' })
	})
})

let mermaid
let drawings = 0
const loadedTypes = new Set()

async function renderMermaid(request) {
	const id = `mermaid-playground-${++drawings}`
	const started = performance.now()
	try {
		const { svg, diagramType } = await mermaid.render(id, request.source)
		return { svg, type: diagramType, error: '', total: performance.now() - started }
	} catch (error) {
		document.getElementById('d' + id)?.remove()
		document.getElementById(id)?.remove()
		return { svg: '', error: String(error?.message ?? error), total: performance.now() - started }
	}
}

// mermaid.js loads a diagram type's code on its first render, so the first source of a type is drawn twice and the
// second time is the one shown.
const drawMermaid = latestOnly(async request => {
	if (!mermaid) return
	mjs.busy = true
	try {
		mermaid.initialize({ startOnLoad: false, securityLevel: 'strict', theme: request.theme })
		let result = await renderMermaid(request)
		if (result.type && !loadedTypes.has(result.type)) {
			loadedTypes.add(result.type)
			result = await renderMermaid(request)
		}
		Object.assign(mjs, { svg: result.svg, error: result.error, total: result.total })
	} finally {
		mjs.busy = false
	}
})

function draw() {
	const request = { source: source.value, theme: theme.value, look: look.value, part: '' }
	drawStm(request)
	if (!stmOnly.value) drawMermaid(request)
}

// Draws the level that a part of STM's drawing opens. The part is one of the level on the page, so a click while another
// level is being drawn does nothing.
function openLevel(part) {
	if (!stm.busy) drawStm({ source: source.value, theme: theme.value, look: look.value, part })
}

// The page's address holds the source, so a link to it opens the same diagram.
const base64 = bytes => btoa(Array.from(bytes, b => String.fromCharCode(b)).join('')).replaceAll('+', '-').replaceAll('/', '_').replace(/=+$/, '')
const bytesOf = text => Uint8Array.from(atob(text.replaceAll('-', '+').replaceAll('_', '/')), c => c.charCodeAt(0))
const through = async (bytes, stream) => new Uint8Array(await new Response(new Blob([bytes]).stream().pipeThrough(stream)).arrayBuffer())

async function writeAddress() {
	const bytes = new TextEncoder().encode(source.value)
	const packed = typeof CompressionStream === 'undefined'
		? 's=' + base64(bytes)
		: 'z=' + base64(await through(bytes, new CompressionStream('deflate-raw')))
	history.replaceState(null, '', `#${packed}${theme.value === 'default' ? '' : '&theme=' + theme.value}${look.value === 'stm' ? '' : '&look=' + look.value}`)
}

async function readAddress() {
	const params = new URLSearchParams(window.location.hash.slice(1))
	if (themes.includes(params.get('theme'))) theme.value = params.get('theme')
	if (looks.includes(params.get('look'))) look.value = params.get('look')
	try {
		let text
		if (params.has('z')) text = new TextDecoder().decode(await through(bytesOf(params.get('z')), new DecompressionStream('deflate-raw')))
		else if (params.has('s')) text = new TextDecoder().decode(bytesOf(params.get('s')))
		else if (/^[0-9a-f]{64}$/.test(params.get('case') ?? '')) {
			text = await fetch(sourceUrl(params.get('case'))).then(r => (r.ok ? r.text() : undefined))
		}
		if (text !== undefined) {
			source.value = text
			example.value = ''
		}
	} catch {
		// An address that cannot be read leaves the first example in the editor.
	}
}

let typing
watch(source, () => {
	clearTimeout(typing)
	typing = setTimeout(() => {
		draw()
		writeAddress()
	}, 200)
})
watch([theme, look], () => {
	draw()
	writeAddress()
})

function pick(item) {
	// The same source is not drawn again, so a level that was opened goes back up to the top.
	if (item.source === source.value) openLevel('stm-playground-crumb-0')
	example.value = item.file
	source.value = item.source
}

function edited() {
	example.value = ''
}

function indent(event) {
	const area = event.target
	area.setRangeText('  ', area.selectionStart, area.selectionEnd, 'end')
	source.value = area.value
	edited()
}

function show(diagnostic) {
	if (!diagnostic.line) return
	const before = source.value.split('\n').slice(0, diagnostic.line - 1).join('\n').length
	const start = before + (diagnostic.line > 1 ? 1 : 0) + Math.max(0, diagnostic.column - 1)
	editor.value.focus()
	editor.value.setSelectionRange(start, start)
}

function flash(name) {
	copied.value = name
	setTimeout(() => (copied.value = ''), 1500)
}

async function copyLink() {
	await writeAddress()
	await navigator.clipboard.writeText(window.location.href)
	flash('link')
}

async function copySvg() {
	await navigator.clipboard.writeText(stm.result.svg)
	flash('svg')
}

function download() {
	const link = document.createElement('a')
	link.href = URL.createObjectURL(new Blob([stm.result.svg], { type: 'image/svg+xml' }))
	link.download = 'stm.svg'
	link.click()
	URL.revokeObjectURL(link.href)
}

function frames(request) {
	return new Promise((resolve, reject) => {
		frameRequest = { id: ++frameRequests, resolve, reject }
		worker.postMessage({ kind: 'frames', id: frameRequests, ...request, svgId: 'stm-playground', fps })
	})
}

async function downloadApng() {
	if (exporting.busy) return
	Object.assign(exporting, { busy: true, text: 'Drawing the frames' })
	try {
		const result = await frames({ source: source.value, theme: theme.value, look: look.value })
		if (!result.ok) throw new Error(result.message)
		const bytes = await animatedPng({
			...result,
			fps,
			background: dark.value ? '#1b1b1f' : '#ffffff',
			fontUrl: face => withBase(`/playground/fonts/LiberationSans-${face}.ttf`),
			progress: (done, total) => (exporting.text = done < total ? `Frame ${done} of ${total}` : 'Writing the PNG'),
		})
		const link = document.createElement('a')
		link.href = URL.createObjectURL(new Blob([bytes], { type: 'image/png' }))
		link.download = 'stm.png'
		link.click()
		URL.revokeObjectURL(link.href)
		Object.assign(exporting, { busy: false, text: '' })
	} catch (error) {
		Object.assign(exporting, { busy: false, text: `No image: ${error?.message ?? error}` })
	}
}

const report = computed(() => {
	const params = new URLSearchParams()
	params.set('template', 'comparison.yml')
	params.set('title', '[playground] ')
	params.set('case', 'playground')
	params.set('snapshot', `The site's playground, mermaid.js ${mjs.version}`)
	params.set('source', source.value.slice(0, 3000))
	return `${repository}/issues/new?${params}`
})

onMounted(async () => {
	await readAddress()
	startWorker()
	draw()
	try {
		// The font is loaded before mermaid.js measures anything, and playground.css sets it on what mermaid.js adds to
		// the body to measure.
		const [module] = await Promise.all([import('mermaid'), loadFont()])
		mermaid = module.default
		Object.assign(mjs, { state: 'ready', version: __MERMAID_VERSION__ })
		draw()
	} catch (error) {
		Object.assign(mjs, { state: 'failed', error: String(error?.message ?? error) })
	}
})

onBeforeUnmount(() => {
	clearTimeout(typing)
	worker?.terminate()
})
</script>

<template>
	<div class="pg">
		<header class="pg-head">
			<div>
				<h1><span>Playground</span></h1>
				<p>
					Compare Mermaid diagrams in STM and mermaid.js, or draw a mockup or a schema document in STM.
					Nothing you type leaves your browser.
				</p>
			</div>
			<ul class="pg-status">
				<li :class="stm.state">
					<i class="pg-dot stm"></i>
					<template v-if="stm.state === 'loading'">Starting STM</template>
					<template v-else-if="stm.state === 'failed'">STM did not start</template>
					<template v-else>STM started in {{ milliseconds(stm.loaded) }}</template>
				</li>
			<li v-if="!stmOnly" :class="mjs.state">
					<i class="pg-dot mjs"></i>
					<template v-if="mjs.state === 'loading'">Loading mermaid.js</template>
					<template v-else-if="mjs.state === 'failed'">mermaid.js did not load</template>
					<template v-else>mermaid.js {{ mjs.version }}</template>
				</li>
				<li>
					<a :href="repository" target="_blank" rel="noopener">Source on GitHub</a>
				</li>
			</ul>
		</header>

		<div class="pg-bar">
			<div class="pg-examples" role="group" aria-label="Examples">
				<button v-for="item in examples" :key="item.file" :class="{ active: item.file === example }" @click="pick(item)">
					{{ item.name }}
				</button>
			</div>
			<div class="pg-options">
				<label>
					Theme
					<select v-model="theme">
						<option v-for="name in themes" :key="name">{{ name }}</option>
					</select>
				</label>
				<label>
					STM's look
					<select v-model="look">
						<option v-for="name in looks" :key="name">{{ name }}</option>
					</select>
				</label>
				<div v-if="!stmOnly" class="pg-segments" role="group" aria-label="View">
					<button v-for="item in views" :key="item.id" :class="{ active: item.id === view }" @click="view = item.id">
						{{ item.text }}
					</button>
				</div>
				<span v-else class="pg-fact">mermaid.js has no such type.</span>
			</div>
		</div>

		<PlaygroundPresets :active="example" @pick="pick" />

		<div class="pg-main">
			<section class="pg-card pg-source">
				<header>
					<span>Source</span>
					<span v-if="stm.result?.type" class="pg-tag">{{ stm.result.type }}</span>
					<span class="pg-grow"></span>
					<button class="pg-link" @click="copyLink">{{ copied === 'link' ? 'Copied' : 'Copy link' }}</button>
				</header>
				<div class="pg-editor">
					<div ref="gutter" class="pg-gutter" aria-hidden="true">
						<span v-for="n in lines" :key="n" :class="{ bad: errorLines.has(n) }">{{ n }}</span>
					</div>
					<textarea
						ref="editor"
						v-model="source"
						wrap="off"
						spellcheck="false"
						autocapitalize="off"
						autocomplete="off"
						aria-label="Diagram source"
						@input="edited"
						@scroll="gutter.scrollTop = $event.target.scrollTop"
						@keydown.tab.exact.prevent="indent"
					></textarea>
				</div>
				<ul v-if="diagnostics.length" class="pg-diagnostics">
					<li v-for="(d, i) in diagnostics" :key="i" :class="d.severity">
						<button @click="show(d)">
							<strong>{{ d.severity }}</strong>
							<span v-if="d.line">line {{ d.line }}, column {{ d.column }}</span>
							<code>{{ d.message }}</code>
						</button>
					</li>
				</ul>
				<p v-else-if="stm.result?.ok" class="pg-accepted">STM accepts this source.</p>
			</section>

			<div :class="['pg-stage', previewView, { dark }]">
				<section v-if="previewView !== 'overlay'" class="pg-card">
					<header>
						<i class="pg-dot stm"></i>
						<span>STM</span>
						<span class="pg-tag">WebAssembly</span>
						<span class="pg-grow"></span>
						<template v-if="stm.result?.ok">
							<span class="pg-fact" title="Parse, then layout and render, measured inside STM">
								parse {{ milliseconds(stm.result.parse) }}, render {{ milliseconds(stm.result.render) }}
							</span>
							<span class="pg-fact">{{ kilobytes(stm.result.svg) }}</span>
						</template>
					</header>
					<div :class="['pg-canvas', { stale: stm.busy }]">
						<div v-if="stm.state === 'loading' && !stm.result" class="pg-wait">
							<span class="pg-spinner"></span>
							Starting STM in WebAssembly
						</div>
						<p v-else-if="stm.state === 'failed'" class="pg-refused">{{ stm.message }}</p>
						<div v-else-if="stm.result && !stm.result.ok" class="pg-refused">
							<strong>STM refuses this source.</strong>
							<span v-for="(d, i) in diagnostics" :key="i">
								<template v-if="d.line">Line {{ d.line }}, column {{ d.column }}: </template>{{ d.message }}
							</span>
						</div>
						<p v-else-if="nothingDrawn" class="pg-empty">
							STM parses <code>{{ stm.result.type }}</code> sources and does not draw them yet.
						</p>
						<PlaygroundSvg v-else-if="stm.result" :svg="stm.result.svg" :parts="stm.result.parts" @drawn="stmSvg = $event" @open="openLevel" />
					</div>
					<AnimationBar :svg="stmSvg" />
				</section>

				<section v-if="previewView === 'split'" class="pg-card">
					<header>
						<i class="pg-dot mjs"></i>
						<span>mermaid.js</span>
						<span v-if="mjs.version" class="pg-tag">{{ mjs.version }}</span>
						<span class="pg-grow"></span>
						<template v-if="mjs.svg">
							<span class="pg-fact" title="mermaid.render, measured by the page. The first drawing of a diagram type also loads its code, so its time is not the one shown.">{{ milliseconds(mjs.total) }}</span>
							<span class="pg-fact">{{ kilobytes(mjs.svg) }}</span>
						</template>
					</header>
					<div :class="['pg-canvas', { stale: mjs.busy }]">
						<div v-if="mjs.state === 'loading' || (mjs.busy && !mjs.svg && !mjs.error)" class="pg-wait">
							<span class="pg-spinner"></span>
							{{ mjs.state === 'loading' ? 'Loading mermaid.js' : 'mermaid.js is loading this diagram type' }}
						</div>
						<div v-else-if="mjs.error" class="pg-refused">
							<strong>mermaid.js refuses this source.</strong>
							<span>{{ mjs.error }}</span>
						</div>
						<PlaygroundSvg v-else :svg="mjs.svg" />
					</div>
				</section>

				<section v-if="previewView === 'overlay'" class="pg-card">
					<header>
						<i class="pg-dot mjs"></i>
						<span>mermaid.js</span>
						<input
							v-model.number="opacity"
							class="pg-slider"
							type="range"
							min="0"
							max="100"
							:disabled="difference"
							aria-label="How much of STM's drawing shows over mermaid.js's"
						/>
						<i class="pg-dot stm"></i>
						<span>STM</span>
						<span class="pg-grow"></span>
						<label class="pg-check"><input v-model="difference" type="checkbox" /> Difference</label>
					</header>
					<div :class="['pg-canvas', 'pg-layers', { difference }]">
						<p v-if="!stm.result?.ok || nothingDrawn || !mjs.svg" class="pg-empty">
							The overlay needs a drawing from both STM and mermaid.js.
						</p>
						<template v-else>
							<PlaygroundSvg :svg="mjs.svg" />
							<PlaygroundSvg :svg="stm.result.svg" :style="{ opacity: difference ? 1 : opacity / 100 }" />
						</template>
					</div>
				</section>

				<footer class="pg-foot">
					<span v-if="!stmOnly && canvas && !nothingDrawn" :class="['pg-match', { same: canvas.same }]">{{ canvas.text }}</span>
					<span v-if="previewView === 'overlay' && difference" class="pg-legend">Black where the two drawings agree, colour where they differ.</span>
					<span class="pg-grow"></span>
					<template v-if="stm.result?.ok && !nothingDrawn">
						<button class="pg-report" @click="copySvg">{{ copied === 'svg' ? 'Copied' : "Copy STM's SVG" }}</button>
						<button class="pg-report" @click="download">Download STM's SVG</button>
						<span v-if="exporting.text" class="pg-fact">{{ exporting.text }}</span>
						<button
							v-if="animated"
							class="pg-report"
							:disabled="exporting.busy"
							title="An animated PNG that loops, for a chat, a pull request or a README. A viewer that does not play it shows the final state."
							@click="downloadApng"
						>Download animated PNG</button>
					</template>
					<a v-if="!stmOnly" class="pg-report" :href="report" target="_blank" rel="noopener">Report a difference</a>
				</footer>
			</div>
		</div>

		<p class="pg-note">
			Both draw in Liberation Sans, the font of the <a :href="withBase('/compare/')">comparison</a>. The times are this
			browser's. STM runs here on .NET's WebAssembly interpreter, so they are not the times of a native build. The
			<a :href="withBase('/parity')">parity report</a> lists how each diagram type compares.
		</p>
	</div>
</template>
