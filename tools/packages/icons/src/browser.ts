// The subpath splash-the-musical-icons/browser: the packs for a web page, with no node module. A bundler such as Vite,
// webpack or esbuild makes each pack a file of its own, loaded on the first use of one of its prefixes. bundledIcons
// is a loader for <stm-diagram>: stmIcons.use(bundledIcons) of the npm package splash-the-musical-viewer.

/** An Iconify JSON icon set of the bundle. */
export interface BundledIconSet {
	prefix: string;
	icons: Record<string, unknown>;
	aliases?: Record<string, unknown>;
}

const files: Record<string, () => Promise<{ default: BundledIconSet }>> = {
	'material-symbols.json': () => import('../packs/material-symbols.json', { with: { type: 'json' } }),
	'logos.json': () => import('../packs/logos.json', { with: { type: 'json' } }),
	'fa.json': () => import('../packs/fa.json', { with: { type: 'json' } }),
	'fab.json': () => import('../packs/fab.json', { with: { type: 'json' } }),
};

/** The file of each prefix, as packs/packs.json names them. */
const packFiles: Record<string, string> = {
	'material-symbols': 'material-symbols.json',
	logos: 'logos.json',
	fa: 'fa.json',
	fas: 'fa.json',
	fab: 'fab.json',
};

/** The prefixes of the bundle's packs. */
export const bundledPrefixes: readonly string[] = Object.keys(packFiles);

/** The packs asked for so far, by file. */
const packs = new Map<string, Promise<BundledIconSet>>();

/**
 * The pack of a prefix of the bundle, or null for another prefix: Material Symbols' 600 most popular icons, filled and
 * outline, under `material-symbols`; the cloud logos of SVG Logos under `logos`; common Font Awesome solid icons under
 * `fa` and `fas`; and common Font Awesome brands under `fab`. Each pack is loaded once.
 */
export function bundledIcons(prefix: string): Promise<BundledIconSet | null> {
	const file = Object.hasOwn(packFiles, prefix) ? packFiles[prefix]! : null;
	if (file === null) {
		return Promise.resolve(null);
	}

	let pack = packs.get(file);
	if (pack === undefined) {
		pack = files[file]!().then((module) => module.default);
		packs.set(file, pack);
	}

	return pack;
}
