// Renders the case and state of each line of the file $1, tests/SplashTheMusical.Tests/Transpile/mockup-probe.txt, from
// the case's source in the folder $2, corpus/mockup, through MockupProbe as tsc compiles InauguralSwim's TypeScript, and
// prints the probe's line. The .NET test MockupProbeTests chooses the cases and states, since a mockup's states are not
// in the public API.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { MockupProbe } from './dist/mockupprobe.js';

const [expected, corpus] = process.argv.slice(2);
for (const line of readFileSync(expected, 'utf8').split('\n')) {
	if (line === '') {
		continue;
	}
	const [name, state] = line.split('\t', 2);
	const source = readFileSync(join(corpus, `${name}.mockup`), 'utf8');
	console.log(MockupProbe.line(name, source, state === '' ? null : state));
}
