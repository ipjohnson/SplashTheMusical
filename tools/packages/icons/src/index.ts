// The npm package splash-the-musical-icons: BundledIcons of .NET's SplashTheMusical.IconPacks in node. Its packs are the
// Iconify JSON that tools/packages/transpiled.sh has .NET inflate from IconBundle.g.cs, so both hold the same icons.
// packs.json names the file of each prefix.
import { readFileSync } from 'node:fs';
import { IconPack, IconRegistry, type IIconProvider, type MermaidIcon } from 'splash-the-musical';

const packFiles = new Map<string, string>(
	Object.entries(JSON.parse(readFileSync(new URL('../packs/packs.json', import.meta.url), 'utf8')) as Record<string, string>),
);

/** The packs read so far, by file, shared by every BundledIcons. */
const packs = new Map<string, IconPack>();

/**
 * The icons of the bundle, under the prefixes {@link BundledIcons.prefixes} names: Material Symbols' 600 most popular
 * icons, filled and outline, under `material-symbols`; the cloud logos of SVG Logos under `logos`; common Font Awesome
 * solid icons under `fa` and `fas`; and common Font Awesome brands under `fab`. A name is looked up in the provider
 * this one wraps first, so a host's pack of the same prefix wins. Each pack is read on the first lookup of one of its
 * prefixes, once per process.
 */
export class BundledIcons implements IIconProvider {
	/** The bundle over IconRegistry.default_, which holds mermaid's architecture icons. */
	static readonly default_: BundledIcons = new BundledIcons();

	/** The prefixes of the bundle's packs. */
	static readonly prefixes: readonly string[] = [...packFiles.keys()];

	/** The provider a name is looked up in before the bundle. */
	readonly fallback: IIconProvider;

	/** The bundle over the fallback, IconRegistry.default_ when it is left out. */
	constructor(fallback: IIconProvider | null = null) {
		this.fallback = fallback ?? IconRegistry.default_;
	}

	getIcon(name: string): MermaidIcon | null {
		return this.fallback.getIcon(name) ?? bundled(name);
	}
}

function bundled(name: string): MermaidIcon | null {
	const parts = split(name);
	const file = parts === null ? undefined : packFiles.get(parts[0]);
	if (parts === null || file === undefined) {
		return null;
	}
	let pack = packs.get(file);
	if (pack === undefined) {
		pack = IconPack.fromIconifyJsonStringString(readFileSync(new URL(`../packs/${file}`, import.meta.url), 'utf8'), null);
		packs.set(file, pack);
	}
	return pack.getIcon(parts[1]);
}

/** The prefix and the name, as IconRegistry splits them: `prefix:name`, `@provider:prefix:name` or `prefix-name`. */
function split(value: string): [string, string] | null {
	const provider = value.startsWith('@');
	const parts = value.split(':');
	if (parts.length > 3 || (provider && parts.length < 3)) {
		return null;
	}
	if (parts.length > 1) {
		const prefix = parts[parts.length - 2]!;
		const name = parts[parts.length - 1]!;
		return prefix.length > 0 && name.length > 0 ? [prefix, name] : null;
	}
	const dash = value.indexOf('-');
	return dash > 0 && dash < value.length - 1 ? [value.slice(0, dash), value.slice(dash + 1)] : null;
}
