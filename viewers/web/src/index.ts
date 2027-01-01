// The root of the npm package splash-the-musical-viewer. Importing it defines <stm-diagram>.
import { defineStmDiagram } from './stm-diagram.ts';

export {
	StmDiagramController,
	StmDiagramElement,
	dedent,
	defineStmDiagram,
	type StmClickEventDetail,
	type StmGroupsChangeEventDetail,
	type StmLevelChangeEventDetail,
	type StmPoint,
	type StmRenderErrorEventDetail,
	type StmRenderEventDetail,
} from './stm-diagram.ts';
export { StmRenderer, stmIcons } from './renderer.ts';
export { type StmDrillKind, type StmDrillMove } from './drill.ts';
export { StmIcons, type StmIconLoader, type StmIconSet, type StmIconsErrorDetail } from './icons.ts';
export { stepCaption, type StmAnimationEnding, type StmAnimationMetadata, type StmAnimationState, type StmAnimationStep } from './player.ts';
export type {
	RenderDone,
	RenderFailed,
	RenderReply,
	RenderRequest,
	StmBox,
	StmDiagnostic,
	StmGroup,
	StmLevel,
	StmLevelCrumb,
	StmLevelFilter,
	StmLevelRow,
	StmMissingIcon,
	StmOutline,
	StmOutlineMark,
	StmOutlineRow,
	StmRenderOptions,
} from './protocol.ts';

defineStmDiagram();
