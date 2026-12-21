// The Worker StmRenderer.default starts: the core's diagram types and the mockup type, with the core's icons and the
// sets the page's StmIcons adds.
import { Mockup } from 'splash-the-musical';
import { serveRenders } from './serve.ts';

serveRenders({ modules: [Mockup.module] });
