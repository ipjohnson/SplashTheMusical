// Writes a copy of a package.json at a version, with the dependencies given set to their specs, for build.sh.
//
//   node manifest.mjs <in> <out> <version|-> [<name>=<spec>...]
import { readFileSync, writeFileSync } from 'node:fs';

const [input, output, version, ...specs] = process.argv.slice(2);
if (!input || !output || !version) {
	console.error('usage: node manifest.mjs <in> <out> <version|-> [<name>=<spec>...]');
	process.exit(1);
}

const manifest = JSON.parse(readFileSync(input, 'utf8'));
if (version !== '-') manifest.version = version;
for (const spec of specs) {
	const at = spec.indexOf('=');
	const name = spec.slice(0, at);
	if (!(name in (manifest.dependencies ?? {}))) {
		console.error(`${input} has no dependency ${name}.`);
		process.exit(1);
	}
	manifest.dependencies[name] = spec.slice(at + 1);
}
writeFileSync(output, JSON.stringify(manifest, null, 2) + '\n');
