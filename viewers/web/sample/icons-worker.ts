// A host's worker module: the package's serveRenders with a Mermaid that has the host's icon provider.
import { Mockup, createMermaid } from 'splash-the-musical';
import { serveRenders } from 'splash-the-musical-viewer/worker';
import { iconRegistry, type IconifySet } from './icons.ts';
import set from './icons.json';

serveRenders(createMermaid({ icons: iconRegistry(set as IconifySet), modules: [Mockup.module] }));
