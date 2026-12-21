// Renders each source of the file the first argument names through the package's renderSvg, and prints each SVG as a
// line, with each line feed written as \n, as AppProbe.Lines does in .NET. With the second argument attributes, it
// renders the attribute output. A line of the file is a source with each
// backslash written as \\ and each line feed as \n, as AppProbeTests.WritesTheFilesWhenAsked writes it.
import { readFileSync } from 'node:fs';
import { RenderOptions, SvgOutput, renderSvg } from 'splash-the-musical';

const text = readFileSync(process.argv[2], 'utf8');
const options = new RenderOptions();
if (process.argv[3] === 'attributes') {
	options.output = SvgOutput.attributes;
}
for (const line of text.split('\n')) {
	if (line.length === 0) {
		continue;
	}
	const source = line.replace(/\\(.)/g, (_, c) => (c === 'n' ? '\n' : c));
	process.stdout.write(renderSvg(source, options).replaceAll('\n', '\\n') + '\n');
}
