// The steps of tools/packages/transpiled.sh that read and write JSON, YAML and the export lists.
//
//   node tools/packages/transpiled.mjs config <out> <version>   writes <out>/swim.json
//   node tools/packages/transpiled.mjs finish <out> <version>   completes the packages swim build wrote in <out>/ts and <out>/dart
//   node tools/packages/transpiled.mjs icons <out> <version> <spec>   writes <out>/icons/package.json at the version,
//                                                                     depending on splash-the-musical by the spec, such as
//                                                                     file:<tarball>
//   node tools/packages/transpiled.mjs cli <out> <version> <spec> <icons spec>   writes <out>/cli/package.json at the
//                                                                                version, depending on splash-the-musical
//                                                                                and splash-the-musical-icons by the specs
//
// finish copies the entry files of tools/packages/ts and tools/packages/dart into the packages, writes the export lists
// of the public types, adds what InauguralSwim's manifests leave out, and copies the licence, the notices and the READMEs.
// It fails when a public type of docs/api/SplashTheMusical.txt is missing from a target and DotNetOnly does not name it,
// and when DotNetOnly names a type that a target holds.
import { copyFileSync, cpSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const repo = resolve(here, '../..');
const repository = 'https://github.com/ipjohnson/SplashTheMusical';
const description =
	'Parses, writes and renders Mermaid diagrams as SVG, transpiled by InauguralSwim from the .NET library SplashTheMusical.';

// The public types of the core that no target holds, each with its cause.
const DotNetOnly = new Map([
	['Services', 'Services.cs registers STM in a .NET container, and swim.json leaves it out.'],
	['MermaidRendererExtensions', 'Its one method writes to an IBufferWriter<byte>, and it is [DotNetOnly].'],
]);

// The public types whose members the npm package exports one by one from a file of tools/packages/ts, a subpath of the
// package, in place of the class in the root.
const TsSubpaths = new Map([['SchemaModules', 'schema-modules']]);

const [command, outArg, version] = process.argv.slice(2);
if (!outArg || !version || !['config', 'finish', 'icons', 'cli'].includes(command)) {
	console.error('usage: node tools/packages/transpiled.mjs config|finish|icons|cli <out> <version> [spec] [icons spec]');
	process.exit(2);
}
const out = resolve(outArg);

if (command === 'config') {
	writeConfig();
} else if (command === 'finish') {
	finish();
} else {
	const dependencies = { 'splash-the-musical': process.argv[5] ?? version };
	if (command === 'cli') {
		dependencies['splash-the-musical-icons'] = process.argv[6] ?? version;
	}
	writeManifest(command, dependencies);
}

// The package.json of tools/packages/<folder> at the version, with the dependencies at the specs given. A spec of a file
// gets an override of splash-the-musical, so a tarball that depends on it at the version takes the same file.
function writeManifest(folder, dependencies) {
	const manifest = JSON.parse(readFileSync(join(here, folder, 'package.json'), 'utf8'));
	manifest.version = version;
	Object.assign(manifest.dependencies, dependencies);
	if (Object.values(dependencies).some((spec) => spec.startsWith('file:'))) {
		manifest.overrides = { 'splash-the-musical': '$splash-the-musical' };
	}
	writeFileSync(join(out, folder, 'package.json'), JSON.stringify(manifest, null, 2) + '\n');
}

function writeConfig() {
	const config = {
		units: [
			{ name: 'layout', folders: [join(repo, 'src/SplashTheMusical.Layout')] },
			{
				name: 'core',
				uses: ['layout'],
				folders: [join(repo, 'src/SplashTheMusical')],
				exclude: ['**/Platform/**', '**/SplashTheMusical/Services.cs'],
			},
			// The stm command, which the npm package splash-the-musical-cli runs over its node host as
			// splash-the-musical/commands.
			{ name: 'commands', uses: ['layout', 'core'], folders: [join(repo, 'src/SplashTheMusical.Commands')] },
			{ name: 'viewer', uses: ['core'], folders: [join(repo, 'src/SplashTheMusical.Viewer')] },
		],
		targets: {
			ts: { out: join(out, 'ts'), name: 'splash-the-musical', version },
			dart: { out: join(out, 'dart'), name: 'splash_the_musical', version },
		},
	};
	mkdirSync(out, { recursive: true });
	writeFileSync(join(out, 'swim.json'), JSON.stringify(config, null, 2) + '\n');
}

function finish() {
	const ts = join(out, 'ts');
	const dart = join(out, 'dart');
	const types = publicTypes();
	const tsExports = typeScriptExports(join(ts, 'src/core.ts'));
	const dartTypes = dartDeclarations(join(dart, 'lib/src/core'));
	const problems = [];
	const values = [];
	const typeOnly = [];
	const shown = [];
	for (const name of types) {
		const cause = DotNetOnly.get(name);
		const inTs = tsExports.get(name);
		const inDart = dartTypes.has(name);
		if (cause !== undefined) {
			if (inTs !== undefined || inDart) {
				problems.push(`${name} is in DotNetOnly, but a target holds it. Remove it from DotNetOnly.`);
			}
			continue;
		}
		if (inTs === undefined) {
			problems.push(`${name} is public in docs/api/SplashTheMusical.txt, and src/core.ts does not export it.`);
		} else if (!TsSubpaths.has(name)) {
			(inTs === 'type' ? typeOnly : values).push(name);
		}
		if (inDart) {
			shown.push(name);
		} else {
			problems.push(`${name} is public in docs/api/SplashTheMusical.txt, and lib/src/core declares no type of that name.`);
		}
	}
	for (const name of DotNetOnly.keys()) {
		if (!types.includes(name)) {
			problems.push(`${name} is in DotNetOnly, but docs/api/SplashTheMusical.txt has no public type of that name.`);
		}
	}
	if (problems.length > 0) {
		console.error(problems.join('\n'));
		process.exit(1);
	}

	const header = '// Written by tools/packages/transpiled.sh from docs/api/SplashTheMusical.txt. Do not edit.\n';
	writeFileSync(
		join(ts, 'src/public.ts'),
		header +
			`export {\n${values.map((n) => `\t${n},\n`).join('')}} from './core.ts';\n` +
			`export type {\n${typeOnly.map((n) => `\t${n},\n`).join('')}} from './core.ts';\n`,
	);
	copyFileSync(join(here, 'ts/index.ts'), join(ts, 'src/index.ts'));
	for (const subpath of TsSubpaths.values()) {
		copyFileSync(join(here, `ts/${subpath}.ts`), join(ts, `src/${subpath}.ts`));
	}
	writeFileSync(
		join(dart, 'lib/src/public.dart'),
		header + `export '../core.dart'\n\tshow\n${shown.map((n, i) => `\t\t${n}${i === shown.length - 1 ? ';' : ','}\n`).join('')}`,
	);
	copyFileSync(join(here, 'dart/splash_the_musical.dart'), join(dart, 'lib/splash_the_musical.dart'));
	cpSync(join(here, 'dart/example'), join(dart, 'example'), { recursive: true });

	const manifest = JSON.parse(readFileSync(join(ts, 'package.json'), 'utf8'));
	manifest.description = description;
	manifest.keywords = ['mermaid', 'diagram', 'svg', 'flowchart'];
	manifest.license = 'MIT';
	manifest.homepage = repository;
	manifest.repository = { type: 'git', url: `git+${repository}.git` };
	manifest.bugs = { url: `${repository}/issues` };
	manifest.exports = { '.': { types: './dist/index.d.ts', default: './dist/index.js' }, ...manifest.exports };
	for (const subpath of TsSubpaths.values()) {
		manifest.exports[`./${subpath}`] = { types: `./dist/${subpath}.d.ts`, default: `./dist/${subpath}.js` };
	}
	manifest.files = ['dist', 'README.md', 'LICENSE', 'THIRD-PARTY-NOTICES.md'];
	writeFileSync(join(ts, 'package.json'), JSON.stringify(manifest, null, 2) + '\n');

	const pubspec = readFileSync(join(dart, 'pubspec.yaml'), 'utf8').split('\n');
	const at = pubspec.findIndex((line) => line.startsWith('version:'));
	if (at < 0) {
		console.error(`${join(dart, 'pubspec.yaml')} has no line version:.`);
		process.exit(1);
	}
	pubspec.splice(
		at + 1,
		0,
		`description: ${description}`,
		`homepage: ${repository}`,
		`repository: ${repository}`,
		`issue_tracker: ${repository}/issues`,
		'topics: [mermaid, diagram, svg, flowchart]',
	);
	pubspec[0] = '# Written by tools/packages/transpiled.sh from the pubspec InauguralSwim writes. Do not edit.';
	writeFileSync(join(dart, 'pubspec.yaml'), pubspec.join('\n'));
	writeFileSync(
		join(dart, 'CHANGELOG.md'),
		`## ${version}\n\nThe release notes of ${version} are at ${repository}/releases/tag/v${version}.\n`,
	);

	for (const [folder, readme] of [
		[ts, 'ts/README.md'],
		[dart, 'dart/README.md'],
	]) {
		copyFileSync(join(here, readme), join(folder, 'README.md'));
		copyFileSync(join(repo, 'LICENSE'), join(folder, 'LICENSE'));
		copyFileSync(join(repo, 'THIRD-PARTY-NOTICES.md'), join(folder, 'THIRD-PARTY-NOTICES.md'));
	}
	console.log(`The entries export ${shown.length} public types, and ${DotNetOnly.size} are .NET's alone.`);
}

// The names of the public types of the core, a nested type with its outer type's name before its own, as swim names it.
function publicTypes() {
	const names = [];
	for (const line of readFileSync(join(repo, 'docs/api/SplashTheMusical.txt'), 'utf8').split('\n')) {
		const match = /^public (?:[a-z]+ )*?(?:record struct|record class|class|struct|interface|enum|record|delegate \S+) ([A-Za-z0-9_.]+)/.exec(line);
		if (match) {
			names.push(match[1].replaceAll('.', ''));
		}
	}
	return names;
}

// Each name src/core.ts exports, with 'type' for one of export type and 'value' for the others. swim writes types that
// depend on each other in a cycle to one file, and exports them on one line.
function typeScriptExports(file) {
	const exports = new Map();
	for (const line of readFileSync(file, 'utf8').split('\n')) {
		const match = /^export (type )?\{ ([A-Za-z0-9_]+(?:, [A-Za-z0-9_]+)*) \}/.exec(line);
		for (const name of match?.[2].split(', ') ?? []) {
			exports.set(name, match[1] ? 'type' : 'value');
		}
	}
	return exports;
}

// The names of the classes, enums, mixins and typedefs the parts of lib/src/core declare.
function dartDeclarations(folder) {
	const names = new Set();
	if (!existsSync(folder)) {
		return names;
	}
	const declaration = /^(?:(?:abstract|base|final|interface|sealed|mixin) )*(?:class|enum|mixin|typedef|extension type) ([A-Za-z0-9_$]+)/;
	for (const file of readdirSync(folder)) {
		if (!file.endsWith('.dart')) {
			continue;
		}
		for (const line of readFileSync(join(folder, file), 'utf8').split('\n')) {
			const match = declaration.exec(line);
			if (match) {
				names.add(match[1]);
			}
		}
	}
	return names;
}
