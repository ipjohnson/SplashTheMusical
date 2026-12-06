import fs from 'node:fs'
import { defineConfig } from 'vitepress'

const repository = 'https://github.com/ipjohnson/SplashTheMusical'
// The mermaid.js the playground page draws with, which package.json pins to the oracle's.
const mermaid = JSON.parse(fs.readFileSync(new URL('../node_modules/mermaid/package.json', import.meta.url), 'utf8'))

const base = process.env.SITE_BASE ?? '/SplashTheMusical/'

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
	vite: { define: { __MERMAID_VERSION__: JSON.stringify(mermaid.version) } },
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
						{ text: 'SVG for viewers without CSS', link: '/guide/attribute-output' },
						{ text: 'Looks', link: '/guide/looks' },
						{ text: 'Animated diagrams', link: '/guide/animation' },
					],
				},
			],
		},
		socialLinks: [{ icon: 'github', link: repository }],
		search: { provider: 'local' },
		footer: { message: `Released under the MIT License. The source is on <a href="${repository}">GitHub</a>.` },
	},
})
