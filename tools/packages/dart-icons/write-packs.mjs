// Writes lib/src/packs.dart of the pub package splash_the_musical_icons from the packs folder that tools/packages/transpiled.sh
// has .NET write for the npm package splash-the-musical-icons: each pack's Iconify JSON as a raw string, and the file of
// each prefix as packs.json names it.
//
//   node tools/packages/dart-icons/write-packs.mjs <packs folder> <packs.dart>
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';

const [packs, target] = process.argv.slice(2);
if (!packs || !target) {
	console.error('usage: node tools/packages/dart-icons/write-packs.mjs <packs folder> <packs.dart>');
	process.exit(2);
}

const prefixes = JSON.parse(readFileSync(join(packs, 'packs.json'), 'utf8'));
const files = [...new Set(Object.values(prefixes))].sort();
const quote = (text) => `'${text.replaceAll('\\', '\\\\').replaceAll("'", "\\'")}'`;
const lines = [
	'// Written by tools/packages/dart-icons/write-packs.mjs from the Iconify JSON of SplashTheMusical.IconPacks. Do not edit.',
	'// The icons keep their licences, as THIRD-PARTY-NOTICES.md sets out.',
	'',
	'/// The file of each prefix\'s pack.',
	'const Map<String, String> packOfPrefix = {',
	...Object.entries(prefixes).map(([prefix, file]) => `  ${quote(prefix)}: ${quote(file)},`),
	'};',
	'',
	'/// The Iconify JSON of each pack, by its file.',
	'const Map<String, String> packJson = {',
];
for (const file of files) {
	const json = readFileSync(join(packs, file), 'utf8');
	if (json.includes("'''")) {
		console.error(`${file} holds ''', which a raw Dart string cannot.`);
		process.exit(1);
	}
	lines.push(`  ${quote(file)}: r'''${json}''',`);
}
lines.push('};', '');
mkdirSync(dirname(target), { recursive: true });
writeFileSync(target, lines.join('\n'));
