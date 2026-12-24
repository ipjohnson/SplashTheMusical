// The host's icon provider: an IconRegistry of the core's icons and the Iconify icon set the page bundles. STM fetches
// nothing, so the host chooses the icons and how they reach the Worker. This one is bundled into icons-worker.js.
import { IconPack, IconRegistry, mermaidIcon, type MermaidIcon } from 'splash-the-musical';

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
			mermaidIcon(icon.body, {
				width: icon.width ?? set.width,
				height: icon.height ?? set.height,
				left: icon.left ?? set.left,
				top: icon.top ?? set.top,
				rotate: icon.rotate,
				horizontalFlip: icon.hFlip,
				verticalFlip: icon.vFlip,
			}),
		]);
	}

	return IconRegistry.default_.withPacks([new IconPack(set.prefix, icons)]);
}
