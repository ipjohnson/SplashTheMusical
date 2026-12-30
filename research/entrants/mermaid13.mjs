// mermaid 13.0.0, the stable release of 2026-12-16, with its own layered layout. research/package.json pins it.
import path from 'node:path'
import { createRequire } from 'node:module'
import { repo } from '../lib/paths.mjs'

const research = path.join(repo, 'research')
export default {
	name: 'mermaid13',
	describe: 'mermaid.js 13 with its default layout',
	version: () => createRequire(path.join(research, 'package.json'))('mermaid13/package.json').version,
	bundle: path.join(research, 'node_modules/mermaid13/dist/mermaid.min.js'),
}
