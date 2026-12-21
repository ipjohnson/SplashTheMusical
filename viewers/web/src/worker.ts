// The Worker StmRenderer.default starts: the core's diagram types and the mockup type, with the core's icons only.
import { Mockup, createMermaid } from 'splash-the-musical';
import { serveRenders } from './serve.ts';

serveRenders(createMermaid({ modules: [Mockup.module] }));
