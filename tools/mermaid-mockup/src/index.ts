// The entry of the npm package splash-the-musical-mermaid: STM's mockup diagram type for mermaid.js, which a host
// registers with mermaid.registerExternalDiagrams([mockup]). mermaid.js reads only this file until it meets a mockup,
// and then loads diagram.ts, which brings in splash-the-musical.
import type { ExternalDiagramDefinition } from './mermaid.ts';

const id = 'mockup';

/**
 * Whether a diagram is a mockup, as STM's MockupDocument.StartsWithType has it: the keyword, then a space or the end.
 * mermaid.js gives the text without its front matter, directives and comments, which leaves the lines they held.
 */
export function detector(text: string): boolean {
	return /^\s*mockup(?:\s|$)/.test(text);
}

async function loader() {
	const { diagram } = await import('./diagram.ts');
	return { id, diagram };
}

/** The mockup diagram type, for mermaid.registerExternalDiagrams. */
const mockup: ExternalDiagramDefinition = { id, detector, loader };

export default mockup;
