// The packs of ../packs, which .NET writes at build time. tsc does not read them: a bundler or node loads each as JSON.
declare module '*.json' {
	const value: { prefix: string; icons: Record<string, unknown>; aliases?: Record<string, unknown> };
	export default value;
}
