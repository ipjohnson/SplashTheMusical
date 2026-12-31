import fs from 'node:fs'
import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vitepress'

const repository = 'https://github.com/ipjohnson/SplashTheMusical'
// The mermaid.js the playground page draws with, which package.json pins to the oracle's.
const mermaid = JSON.parse(fs.readFileSync(new URL('../node_modules/mermaid/package.json', import.meta.url), 'utf8'))
const workerName = fs.readFileSync(new URL('../public/playground/_framework/worker-name.txt', import.meta.url), 'utf8')

const base = process.env.SITE_BASE ?? '/SplashTheMusical/'

// <stm-diagram> is the npm package splash-the-musical-viewer as viewers/web/build.sh builds it, over the package
// splash-the-musical of mise run transpiled, which the build installs beside it. mise run site-viewer writes both.
const repositoryRoot = fileURLToPath(new URL('../../', import.meta.url))
const viewerDist = new URL('../../.artifacts/viewer-web/package/dist/', import.meta.url)
const viewer = fileURLToPath(new URL('index.js', viewerDist))
const viewerWorker = fileURLToPath(new URL('serve.js', viewerDist))
const library = fileURLToPath(new URL('../node_modules/splash-the-musical/dist/index.js', viewerDist))
if (!fs.existsSync(viewer)) {
	throw new Error('The site needs .artifacts/viewer-web/package, which mise run site-viewer writes.')
}

export default defineConfig({
	title: 'SplashTheMusical',
	description: 'Parse, generate and render Mermaid diagrams in .NET',
	base,
	head: [
		['link', { rel: 'icon', type: 'image/png', href: `${base}favicon.png` }],
		['link', { rel: 'apple-touch-icon', href: `${base}apple-touch-icon.png` }],
	],
	cleanUrls: true,
	lastUpdated: false,
	srcExclude: ['README.md'],
	vue: {
		template: { compilerOptions: { isCustomElement: tag => tag === 'stm-diagram' } },
	},
	vite: {
		resolve: {
			alias: [
				{ find: /^splash-the-musical-viewer$/, replacement: viewer },
				{ find: /^splash-the-musical-viewer\/worker$/, replacement: viewerWorker },
				{ find: /^splash-the-musical$/, replacement: library },
			],
		},
		server: { fs: { allow: [repositoryRoot] } },
		worker: { format: 'es' },
		define: {
			__MERMAID_VERSION__: JSON.stringify(mermaid.version),
			__PLAYGROUND_WORKER__: JSON.stringify(`/playground/_framework/${workerName}`),
		},
	},
	themeConfig: {
		nav: [
			{ text: 'Guide', link: '/guide/getting-started' },
			{ text: 'Playground', link: '/playground' },
			{ text: 'Comparison', link: '/compare/' },
			{ text: 'Parity report', link: '/parity' },
		],
		sidebar: {
			'/guide/': [
				{
					text: 'Guide',
					items: [
						{ text: 'Getting started', link: '/guide/getting-started' },
						{ text: 'Parsing and diagnostics', link: '/guide/parsing' },
						{ text: 'Generating and writing', link: '/guide/generating' },
						{ text: 'The stm command', link: '/guide/cli' },
						{ text: 'Schema documents', link: '/guide/schema-documents' },
						{ text: 'Limits for untrusted input', link: '/guide/untrusted-input' },
						{ text: 'Layout engines', link: '/guide/layout-engines' },
						{ text: 'Strict styling', link: '/guide/strict-styling' },
						{ text: 'Performance', link: '/guide/performance' },
					],
				},
				{
					text: 'Hosting',
					items: [
						{ text: '.NET', link: '/guide/hosting/dotnet' },
						{ text: 'TypeScript', link: '/guide/hosting/typescript' },
						{ text: 'Dart and Flutter', link: '/guide/hosting/dart' },
					],
				},
				{
					text: 'Drawing',
					items: [
						{ text: 'Looks', link: '/guide/looks' },
						{ text: 'Labels in your own font', link: '/guide/fonts' },
					],
				},
				{
					text: 'Output',
					items: [
						{ text: 'The stylesheet output', link: '/guide/stylesheet-output' },
						{ text: 'SVG for viewers without CSS', link: '/guide/attribute-output' },
						{ text: 'Compact output', link: '/guide/compact-output' },
						{ text: 'Animated diagrams', link: '/guide/animation' },
					],
				},
				{
					text: 'Extending STM',
					items: [
						{ text: 'Extension points', link: '/guide/extending/' },
						{ text: 'Text measurers', link: '/guide/extending/text-measurer' },
						{ text: 'Icons', link: '/guide/extending/icons' },
						{ text: 'Layout engines', link: '/guide/extending/layout-engine' },
						{ text: 'Theme providers', link: '/guide/extending/theme-provider' },
						{ text: 'Looks and colour schemes', link: '/guide/extending/looks' },
						{ text: 'The style cache', link: '/guide/extending/style-cache' },
					],
				},
			],
		},
		socialLinks: [{ icon: 'github', link: repository }],
		search: { provider: 'local' },
		footer: { message: `Released under the MIT License. The source is on <a href="${repository}">GitHub</a>.` },
	},
})
