// The parts of mermaid.js's diagram API, packages/mermaid/src/diagram-api/types.ts, that the adapter uses. They are
// declared here so the package depends on splash-the-musical alone, and each is a type mermaid.js's own is assignable
// to, so a host passes the definition to registerExternalDiagrams as it is.

/** The keys of mermaid.js's merged config that the adapter reads itself. STM reads the rest. */
export interface MermaidConfig {
	securityLevel?: string;
}

export interface DiagramDefinition {
	db: object;
	parser: { parse: (text: string) => void | Promise<void> };
	renderer: { draw: (text: string, id: string) => void | Promise<void> };
	styles?: () => string;
	init?: (config: MermaidConfig) => void;
	injectUtils?: (log: { warn: (...message: unknown[]) => void }) => void;
}

/** What mermaid.registerExternalDiagrams takes. */
export interface ExternalDiagramDefinition {
	id: string;
	detector: (text: string) => boolean;
	loader: () => Promise<{ id: string; diagram: DiagramDefinition }>;
}
