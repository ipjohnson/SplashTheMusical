// The root of the npm package splash-the-musical-editor: STM's language, lint marks, themes and the pairing of an
// editor with an <stm-diagram>, on CodeMirror 6.
export { stmEditor, stmSetup, type StmEditorOptions, type StmSetupOptions } from './editor.ts';
export { stm, stmLanguage, stmTagOf, stmTags } from './language.ts';
export { stmLintDiagnostics, stmLintSource, stmLinter, type StmSourceCheck } from './lint.ts';
export { StmDiagramSync, StmSyncDelay, stmDiagramSync, type StmDiagramSyncOptions, type StmDiagramTarget, type StmEditorHost } from './pairing.ts';
export { diagnosticRange, kindName, severityName, type StmKindName, type StmSeverity, type StmSourceDiagnostic } from './source.ts';
export { stmDarkHighlightStyle, stmDarkTheme, stmLightHighlightStyle, stmLightTheme } from './theme.ts';
