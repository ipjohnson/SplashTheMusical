// The host's icon provider: an IconRegistry of the core's icons and the Iconify icon set the page bundles. STM fetches
// nothing, so the host chooses the icons and how they reach the Worker. This one is bundled into icons-worker.js.
import { IconPack, IconRegistry, MermaidIcon } from 'splash-the-musical';

/** An Iconify JSON icon set's fields that this provider reads. Aliases are left out. */
export interface IconifySet {
	prefix: string;
	width?: number;
	height?: number;
	left?: number;
	top?: number;
	icons: Record<string, { body: string; width?: number; height?: number; left?: number; top?: number; rotate?: number; hFlip?: boolean; vFlip?: boolean }>;
}

/** The core's icons and the set's, with Iconify's defaults as IconPack.FromIconifyJson takes them in .NET. */
export function iconRegistry(set: IconifySet): IconRegistry {
	const icons: [string, MermaidIcon][] = [];
	for (const [name, icon] of Object.entries(set.icons)) {
		icons.push([
			name,
			new MermaidIcon().ofStringDoubleDoubleDoubleDoubleIntBoolBool(
				icon.body,
				icon.width ?? set.width ?? 16,
				icon.height ?? set.height ?? 16,
				icon.left ?? set.left ?? 0,
				icon.top ?? set.top ?? 0,
				icon.rotate ?? 0,
				icon.hFlip ?? false,
				icon.vFlip ?? false,
			),
		]);
	}

	return IconRegistry.default_.with_([new IconPack(set.prefix, icons)]);
}
