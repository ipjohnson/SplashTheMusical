// The root of the npm package splash-the-musical-viewer. Importing it defines <stm-diagram>.
import { defineStmDiagram } from './stm-diagram.ts';

export {
	StmDiagramController,
	StmDiagramElement,
	dedent,
	defineStmDiagram,
	type StmPoint,
	type StmRenderErrorEventDetail,
	type StmRenderEventDetail,
} from './stm-diagram.ts';
export { StmRenderer } from './renderer.ts';
export type { RenderDone, RenderFailed, RenderReply, RenderRequest, StmDiagnostic } from './protocol.ts';

defineStmDiagram();
