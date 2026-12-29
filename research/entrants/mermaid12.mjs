// mermaid 12, the version tools/oracle pins, with its dagre layout.
import path from 'node:path'
import { createRequire } from 'node:module'
import { repo } from '../lib/paths.mjs'

const oracle = path.join(repo, 'tools/oracle')
export default {
	name: 'mermaid12',
	describe: 'mermaid.js as tools/oracle pins it, laid out with dagre',
	version: () => createRequire(path.join(oracle, 'package.json'))('mermaid/package.json').version,
	bundle: path.join(oracle, 'node_modules/mermaid/dist/mermaid.min.js'),
}
