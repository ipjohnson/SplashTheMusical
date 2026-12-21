// Checks the npm package splash-the-musical-icons that tools/packages/transpiled.sh builds in <folder>, as
// BundledIconsTests checks .NET's BundledIcons: its prefixes, every name of src/SplashTheMusical.IconPacks/Generated/icons.txt,
// the names outside the bundle, the wrapped provider answering first, and each pack read on the first lookup of one of
// its prefixes. It prints each problem and exits with 1 on any.
//
//   node tools/packages/icons/check.mjs <folder>
import { createRequire, syncBuiltinESMExports } from 'node:module';
import { readFileSync } from 'node:fs';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const [folderArg] = process.argv.slice(2);
if (!folderArg) {
	console.error('usage: node tools/packages/icons/check.mjs <folder>');
	process.exit(2);
}
const folder = resolve(folderArg);
const repo = resolve(dirname(fileURLToPath(import.meta.url)), '../../..');

// The files of packs/ that the package reads, in order.
const read = [];
const fs = createRequire(import.meta.url)('node:fs');
const readFile = fs.readFileSync;
fs.readFileSync = function (path, ...rest) {
	const file = path instanceof URL ? fileURLToPath(path) : String(path);
	if (basename(dirname(file)) === 'packs') {
		read.push(basename(file));
	}
	return readFile.call(this, path, ...rest);
};
syncBuiltinESMExports();

const { BundledIcons } = await import(pathToFileURL(join(folder, 'dist/index.js')).href);
const { IconPack, IconRegistry } = await import(pathToFileURL(join(folder, 'node_modules/splash-the-musical/dist/index.js')).href);
const problems = [];
const check = (condition, problem) => condition || problems.push(problem);
const readSoFar = () => read.join(' ');

check(readSoFar() === 'packs.json', `On import it read ${readSoFar()}, not packs.json alone.`);
check(
	BundledIcons.prefixes.join(' ') === 'material-symbols logos fa fas fab',
	`prefixes is ${BundledIcons.prefixes.join(' ')}, not material-symbols logos fa fas fab.`,
);

const icons = BundledIcons.default_;
check(icons.getIcon('mermaid-architecture:database') === IconRegistry.default_.getIcon('mermaid-architecture:database'), 'mermaid-architecture:database is not the icon of IconRegistry.default_.');
check(icons.getIcon('other:car') === null, 'other:car is an icon.');
check(readSoFar() === 'packs.json', `A name outside the packs read ${readSoFar()}.`);
check(icons.getIcon('fas:car') !== null, 'fas:car is not an icon.');
check(icons.getIcon('fa:bell') !== null, 'fa:bell is not an icon.');
check(readSoFar() === 'packs.json fa.json', `After fas:car and fa:bell it read ${readSoFar()}, not packs.json fa.json.`);
check(icons.getIcon('logos:aws') !== null, 'logos:aws is not an icon.');
check(readSoFar() === 'packs.json fa.json logos.json', `After logos:aws it read ${readSoFar()}.`);

for (const name of readFileSync(join(repo, 'src/SplashTheMusical.IconPacks/Generated/icons.txt'), 'utf8').split('\n')) {
	if (name.length === 0) {
		continue;
	}
	const icon = icons.getIcon(name);
	if (icon === null) {
		problems.push(`${name} is in icons.txt, and not an icon.`);
	} else if (icon.removed.length > 0) {
		problems.push(`${name} lost ${icon.removed.length} parts to sanitizing.`);
	}
}

for (const [name, known] of [
	['material-symbols:no-such-icon', false],
	['fa:fa-car', false],
	['car', false],
	['logos:', false],
	[':aws', false],
	['@logos:aws', false],
	['a:logos:aws:x', false],
	['fab-', false],
	['@iconify:logos:aws', true],
	['fab-github', true],
	['material-symbols-inbox-outline', false],
]) {
	check((icons.getIcon(name) !== null) === known, `${name} is ${known ? 'not ' : ''}an icon.`);
}

const host = IconRegistry.default_.with_([
	IconPack.fromIconifyJsonStringString('{ "prefix": "logos", "icons": { "aws-lambda": { "body": "<rect width=\\"7\\" height=\\"7\\"/>" } } }', null),
]);
const wrapped = new BundledIcons(host);
check(wrapped.fallback === host, 'fallback is not the provider given.');
check(wrapped.getIcon('logos:aws-lambda')?.body === '<rect width="7" height="7"/>', "The host's logos:aws-lambda does not win.");
check(wrapped.getIcon('logos:kubernetes') !== null, 'logos:kubernetes is not an icon over a host pack of logos.');

if (problems.length > 0) {
	console.error(problems.join('\n'));
	process.exit(1);
}
console.log(`splash-the-musical-icons: ${BundledIcons.prefixes.length} prefixes, every name of icons.txt an icon`);
