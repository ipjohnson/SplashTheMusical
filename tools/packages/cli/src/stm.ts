#!/usr/bin/env node
// The stm command of the npm package splash-the-musical-cli: the render, parse and format commands of .NET's stm, over
// the package splash-the-musical, with PNG output from @resvg/resvg-js.
import { readFileSync, writeFileSync } from 'node:fs';
import { Resvg } from '@resvg/resvg-js';
import {
	AnimationOptions,
	Mermaid,
	MermaidCompatibility,
	MermaidOptions,
	MermaidParseException,
	MermaidThemes,
	Mockup,
	RenderOptions,
	SvgOutput,
	createMermaid,
	mermaidValue,
	renderDocument,
	tryParse,
	write,
	type MermaidValue,
} from 'splash-the-musical';

const usage = `usage: stm render [input] [-o output] [--look name] [--theme name] [--config file] [--attributes] [--ending name] [--state name]
       stm render [input] -o file.png [--png] [--scale n] [--font file]... [--look name] [--theme name] [--config file] [--ending name]
       stm parse [input]
       stm format [input] [-o output]
       stm version

render  parses the diagram and writes its SVG, or its PNG
parse   prints the diagnostics of the diagram, and exits with 1 when it does not parse. Of a .mockup file it
        prints the source in its canonical form, and the diagnostics to stderr
format  parses the diagram and writes it back as Mermaid text
version prints the STM version and the mermaid.js version it was verified against

input is a .mmd file or a .mockup file, or stdin when it is missing or -. Output goes to stdout unless -o names a
file.
--look names a look: mermaid, the default, or calm, calm-dark, paper, paper-dark, soft, soft-dark,
lift, studio, midnight or neon.
--theme names a mermaid theme, such as dark. --config names a JSON file with mermaid's site config, as
mermaid.initialize takes it. --theme overrides its theme. --attributes writes the styles as presentation
attributes instead of a stylesheet, for viewers without CSS, such as flutter_svg.
render writes a PNG instead of the SVG when -o ends in .png or --png is given, drawn by resvg. It draws the
attribute output. --scale gives the pixels per unit of the SVG, 2 by default. --font names a font file the text
is drawn in, once per face, and without it the text is drawn in the system's fonts. .NET's stm draws its PNG in
Liberation Sans, the font STM measures text with.
--ending names the ending of the animation block that plays, instead of the first.
--state names the state of a .mockup file that render draws. Without it, render draws every state in a row.
`;

interface Options {
	input: string | null;
	output: string | null;
	look: string | null;
	theme: string | null;
	config: string | null;
	attributes: boolean;
	ending: string | null;
	state: string | null;
	png: boolean;
	scale: number | null;
	fonts: string[];
}

class UsageError extends Error {}

process.exitCode = run(process.argv.slice(2));

/** 0 on success, 1 when the diagram or a file is refused, and 2 on a usage error. */
function run(args: string[]): number {
	const command = args[0];
	if (command === undefined) {
		return usageError(null);
	}
	if (command === '-h' || command === '--help' || command === 'help') {
		process.stdout.write(usage);
		return 0;
	}
	if (command === 'version') {
		if (args.length > 1) {
			return usageError('version takes no arguments');
		}
		process.stdout.write(`stm ${version()}\nmermaid.js ${MermaidCompatibility.MermaidJsVersion}\n`);
		return 0;
	}
	if (command !== 'render' && command !== 'parse' && command !== 'format') {
		return usageError(`unknown command '${command}'`);
	}
	let options: Options;
	try {
		options = parseOptions(command, args.slice(1));
	} catch (e) {
		if (e instanceof UsageError) {
			return usageError(e.message);
		}
		throw e;
	}
	try {
		return execute(command, options);
	} catch (e) {
		if (e instanceof MermaidParseException || e instanceof SyntaxError || isFileError(e)) {
			process.stderr.write(`stm: ${(e as Error).message}\n`);
			return 1;
		}
		throw e;
	}
}

function parseOptions(command: string, args: string[]): Options {
	const options: Options = {
		input: null,
		output: null,
		look: null,
		theme: null,
		config: null,
		attributes: false,
		ending: null,
		state: null,
		png: false,
		scale: null,
		fonts: [],
	};
	const value = (i: number, name: string): string => {
		const next = args[i + 1];
		if (next === undefined) {
			throw new UsageError(`${name} needs a value`);
		}
		return next;
	};
	const once = <T>(current: T | null, name: string): void => {
		if (current !== null && current !== false) {
			throw new UsageError(`${name} is given twice`);
		}
	};
	const rendering = command === 'render';
	for (let i = 0; i < args.length; i++) {
		const arg = args[i]!;
		if ((arg === '-o' || arg === '--output') && command !== 'parse') {
			once(options.output, arg);
			options.output = value(i++, arg);
		} else if (arg === '--look' && rendering) {
			once(options.look, arg);
			options.look = value(i++, arg);
		} else if (arg === '--theme' && rendering) {
			once(options.theme, arg);
			options.theme = value(i++, arg);
		} else if (arg === '--config' && rendering) {
			once(options.config, arg);
			options.config = value(i++, arg);
		} else if (arg === '--attributes' && rendering) {
			once(options.attributes, arg);
			options.attributes = true;
		} else if (arg === '--ending' && rendering) {
			once(options.ending, arg);
			options.ending = value(i++, arg);
		} else if (arg === '--state' && rendering) {
			once(options.state, arg);
			options.state = value(i++, arg);
		} else if (arg === '--png' && rendering) {
			once(options.png, arg);
			options.png = true;
		} else if (arg === '--scale' && rendering) {
			once(options.scale, arg);
			const scale = Number(value(i++, arg));
			if (!(scale > 0) || !Number.isFinite(scale)) {
				throw new UsageError(`--scale takes a positive number, not '${args[i]}'`);
			}
			options.scale = scale;
		} else if (arg === '--font' && rendering) {
			options.fonts.push(value(i++, arg));
		} else if (arg.startsWith('-') && arg !== '-') {
			throw new UsageError(`unknown option '${arg}' for ${command}`);
		} else if (options.input === null) {
			options.input = arg;
		} else {
			throw new UsageError(`${command} takes one input, and '${arg}' is a second`);
		}
	}
	options.png = options.png || (options.output?.toLowerCase().endsWith('.png') ?? false);
	if (options.png && (options.output === null || options.output === '-')) {
		throw new UsageError('a PNG needs -o file.png');
	}
	if (!options.png && (options.scale !== null || options.fonts.length > 0)) {
		throw new UsageError('--scale and --font apply to a PNG only');
	}
	return options;
}

function execute(command: string, options: Options): number {
	let site: MermaidValue | null = null;
	if (options.config !== null || options.theme !== null) {
		const config = siteConfig(options.config, options.theme);
		if (config === null) {
			return 1;
		}
		site = config;
	}
	if (options.look !== null && !Mermaid.coreLooks.some((look) => look.name === options.look)) {
		process.stderr.write(`stm: no look is named '${options.look}'\n`);
		return 1;
	}

	const source = options.input === null || options.input === '-' ? readFileSync(0, 'utf8') : readFileSync(options.input, 'utf8');
	const mockup = options.input?.toLowerCase().endsWith('.mockup') ?? false;
	const mermaidOptions = new MermaidOptions();
	mermaidOptions.siteConfig = site;
	mermaidOptions.look = options.look;
	mermaidOptions.output = options.attributes || options.png ? SvgOutput.attributes : SvgOutput.stylesheet;
	const animation = new AnimationOptions();
	animation.ending = options.ending;
	mermaidOptions.animation = animation;
	const mermaid = createMermaid({ options: mermaidOptions, ...(mockup ? { modules: [Mockup.module] } : {}) });

	const { document, diagnostics } = tryParse(source, undefined, mermaid);
	const report = command === 'parse' && !mockup ? process.stdout : process.stderr;
	for (const diagnostic of diagnostics) {
		report.write(`${diagnostic.toString()}\n`);
	}
	if (document === null) {
		return 1;
	}
	if (command === 'parse') {
		if (mockup) {
			process.stdout.write(write(document, undefined, mermaid));
		}
		return 0;
	}

	const name = options.input ?? '<stdin>';
	if (options.ending !== null) {
		const endings = document.animation?.endings ?? [];
		if (!endings.some((ending) => ending.name === options.ending)) {
			process.stderr.write(
				endings.length === 0
					? `stm: ${name} has no endings, so --ending does not apply\n`
					: `stm: ${name} has no ending named '${options.ending}': its endings are ${endings.map((e) => `'${e.name}'`).join(', ')}\n`,
			);
			return 1;
		}
	}
	if (options.state !== null && !mockup) {
		process.stderr.write(`stm: ${name} is not a .mockup file, so --state does not apply\n`);
		return 1;
	}

	if (command === 'render') {
		let renderOptions: RenderOptions | undefined;
		if (options.state !== null) {
			renderOptions = new RenderOptions();
			renderOptions.state = options.state;
		}
		const svg = renderDocument(document, renderOptions, mermaid).svg;
		if (options.png) {
			writeFileSync(options.output!, png(svg, options));
			return 0;
		}
		output(`${svg}\n`, options.output);
		return 0;
	}
	output(write(document, undefined, mermaid), options.output);
	return 0;
}

function png(svg: string, options: Options): Buffer {
	const resvg = new Resvg(svg, {
		fitTo: { mode: 'zoom', value: options.scale ?? 2 },
		background: '#ffffff',
		font:
			options.fonts.length > 0
				? { fontFiles: options.fonts, loadSystemFonts: false, defaultFontFamily: 'Liberation Sans', sansSerifFamily: 'Liberation Sans' }
				: { loadSystemFonts: true },
	});
	return resvg.render().asPng();
}

function siteConfig(path: string | null, theme: string | null): MermaidValue | null {
	const entries: Record<string, unknown> = {};
	if (path !== null) {
		const json: unknown = JSON.parse(readFileSync(path, 'utf8'));
		if (json === null || typeof json !== 'object' || Array.isArray(json)) {
			process.stderr.write(`stm: ${path} is not a JSON object\n`);
			return null;
		}
		Object.assign(entries, json);
	}
	if (theme !== null) {
		if (!MermaidThemes.default_.hasTheme(theme)) {
			process.stderr.write(`stm: no theme is named '${theme}'\n`);
			return null;
		}
		entries['theme'] = theme;
	}
	return mermaidValue(entries);
}

function output(text: string, path: string | null): void {
	if (path === null || path === '-') {
		process.stdout.write(text);
	} else {
		writeFileSync(path, text);
	}
}

function usageError(message: string | null): number {
	process.stderr.write(message === null ? usage : `stm: ${message}\n${usage}`);
	return 2;
}

function version(): string {
	const manifest = JSON.parse(readFileSync(new URL('../package.json', import.meta.url), 'utf8')) as { version: string };
	return manifest.version;
}

function isFileError(e: unknown): boolean {
	return e instanceof Error && typeof (e as NodeJS.ErrnoException).code === 'string' && typeof (e as NodeJS.ErrnoException).syscall === 'string';
}
