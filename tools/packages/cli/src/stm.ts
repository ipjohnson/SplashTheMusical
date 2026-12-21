#!/usr/bin/env node
// The stm command of the npm package splash-the-musical-cli: the node host of the command of
// src/SplashTheMusical.Commands, which InauguralSwim transpiles into splash-the-musical/commands, so .NET's stm and this
// one run the same code. The host gives that command node's files, stdin, stdout and stderr, the icons of
// splash-the-musical-icons, and draws PNGs with @resvg/resvg-js.
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, resolve } from 'node:path';
import { Resvg } from '@resvg/resvg-js';
import type { IIconProvider, RenderedSvg } from 'splash-the-musical';
import { StmCommand, type IStmHost } from 'splash-the-musical/commands';
import { BundledIcons } from 'splash-the-musical-icons';

/** The most pixels a PNG has, RasterImage.MaxPixels of .NET's SplashTheMusical.Raster. */
const maxPixels = 2 ** 26;

class NodeHost implements IStmHost {
	readonly version: string = version();
	readonly icons: IIconProvider | null = BundledIcons.default_;

	readStdin(): string {
		return withoutBom(readFileSync(0, 'utf8'));
	}

	readText(path: string): string {
		return withoutBom(readFileSync(path, 'utf8'));
	}

	readBytes(path: string): Int32Array {
		return Int32Array.from(readFileSync(path));
	}

	writeText(path: string, text: string): void {
		writeFileSync(path, text);
	}

	writeStdout(text: string): void {
		process.stdout.write(text);
	}

	writeStderr(text: string): void {
		process.stderr.write(text);
	}

	jsonMessage(exception: Error): string {
		return exception.message;
	}

	writePng(path: string, svg: string, scale: number, fonts: string[]): string | null {
		// resvg leaves out a font file it cannot read, so each is read first, as .NET's stm reads them.
		for (const font of fonts) {
			readFileSync(font);
		}
		const resvg = new Resvg(svg, {
			fitTo: { mode: 'zoom', value: scale },
			background: '#ffffff',
			font:
				fonts.length > 0
					? { fontFiles: fonts, loadSystemFonts: false, defaultFontFamily: 'Liberation Sans', sansSerifFamily: 'Liberation Sans' }
					: { loadSystemFonts: true },
		});
		const width = Math.max(1, Math.round(resvg.width * scale));
		const height = Math.max(1, Math.round(resvg.height * scale));
		if (width * height > maxPixels) {
			return `The PNG would be ${width} by ${height} pixels, more than ${maxPixels}. Give a smaller scale.`;
		}
		writeFileSync(path, resvg.render().asPng());
		return null;
	}

	writeAnimated(_rendered: RenderedSvg, _name: string, _output: string | null, bundle: boolean): number {
		process.stderr.write(`stm: render ${bundle ? '--bundle' : '--animated'} is not in the npm stm yet. .NET's stm writes it.\n`);
		return 1;
	}

	runCommand(args: string[]): number {
		process.stderr.write(`stm: ${args[0]} is not in the npm stm yet. .NET's stm runs it.\n`);
		return 1;
	}
}

process.exitCode = run(process.argv.slice(2));

function run(args: string[]): number {
	try {
		return StmCommand.run(args, new NodeHost());
	} catch (e) {
		const message = fileError(e);
		if (message === null) {
			throw e;
		}
		process.stderr.write(`stm: ${message}\n`);
		return 1;
	}
}

/** .NET's message of the file error that node threw, or null for an error that is not of a file. */
function fileError(e: unknown): string | null {
	if (!(e instanceof Error)) {
		return null;
	}
	const { code, path } = e as NodeJS.ErrnoException;
	if (typeof code !== 'string' || typeof path !== 'string') {
		return null;
	}
	const full = resolve(path);
	switch (code) {
		case 'ENOENT':
			return existsSync(dirname(full)) ? `Could not find file '${full}'.` : `Could not find a part of the path '${full}'.`;
		case 'ENOTDIR':
			return `Could not find a part of the path '${full}'.`;
		case 'EACCES':
		case 'EPERM':
		case 'EISDIR':
			return `Access to the path '${full}' is denied.`;
		default:
			return e.message;
	}
}

/** The text without the byte order mark it may start with, which .NET's reader drops. */
function withoutBom(text: string): string {
	return text.charCodeAt(0) === 0xfeff ? text.slice(1) : text;
}

function version(): string {
	const manifest = JSON.parse(readFileSync(new URL('../package.json', import.meta.url), 'utf8')) as { version: string };
	return manifest.version;
}
