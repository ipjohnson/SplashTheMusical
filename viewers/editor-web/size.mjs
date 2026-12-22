// Measures the bytes splash-the-musical-editor adds to a page. It bundles a page that makes an editor with stmEditor
// and pairs it with an <stm-diagram> three times with esbuild, minified: whole, with splash-the-musical left out, and
// with CodeMirror and Lezer left out too. Each gives its minified and gzipped bytes, and the first gives the minified
// bytes of each package in it. It runs in the host project of build.sh, and writes the tables to the file it is given.
//
//   node size.mjs <out.md>
import { writeFileSync } from 'node:fs';
import { gzipSync } from 'node:zlib';
import { build } from 'esbuild';

const [output] = process.argv.slice(2);
if (!output) {
	console.error('usage: node size.mjs <out.md>');
	process.exit(1);
}

const page = `import { stmEditor } from 'splash-the-musical-editor';
stmEditor({ parent: document.body, diagram: document.querySelector('stm-diagram') });
`;
const codeMirror = ['@codemirror/*', '@lezer/*', 'crelt', 'style-mod', 'w3c-keyname'];

async function bundle(external) {
	const result = await build({
		stdin: { contents: page, resolveDir: process.cwd(), loader: 'js' },
		bundle: true,
		minify: true,
		format: 'esm',
		target: 'es2022',
		platform: 'browser',
		write: false,
		metafile: true,
		external,
		logLevel: 'warning',
	});
	const code = result.outputFiles[0].contents;
	return { minified: code.length, gzipped: gzipSync(code, { level: 9 }).length, metafile: result.metafile };
}

const kb = (bytes) => `${(bytes / 1024).toFixed(1)} KB`;
const whole = await bundle([]);
const withoutStm = await bundle(['splash-the-musical']);
const own = await bundle(['splash-the-musical', ...codeMirror]);

const packages = new Map();
for (const out of Object.values(whole.metafile.outputs)) {
	for (const [path, { bytesInOutput }] of Object.entries(out.inputs)) {
		const at = path.lastIndexOf('node_modules/');
		let name = '(page)';
		if (at >= 0) {
			const parts = path.slice(at + 'node_modules/'.length).split('/');
			name = parts[0].startsWith('@') ? `${parts[0]}/${parts[1]}` : parts[0];
		}
		packages.set(name, (packages.get(name) ?? 0) + bytesInOutput);
	}
}

const lines = [
	'| Bundle | Minified | Gzipped |',
	'|---|---:|---:|',
	`| The page, whole | ${kb(whole.minified)} | ${kb(whole.gzipped)} |`,
	`| Without splash-the-musical | ${kb(withoutStm.minified)} | ${kb(withoutStm.gzipped)} |`,
	`| Without splash-the-musical, CodeMirror and Lezer | ${kb(own.minified)} | ${kb(own.gzipped)} |`,
	'',
	'| Package | Minified in the whole page |',
	'|---|---:|',
	...[...packages].sort((a, b) => b[1] - a[1]).map(([name, bytes]) => `| ${name} | ${kb(bytes)} |`),
	'',
];
writeFileSync(output, lines.join('\n'));
console.log(lines.join('\n'));
