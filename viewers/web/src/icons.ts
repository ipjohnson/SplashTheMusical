// The page's side of a renderer's icons. A host adds Iconify JSON icon sets it has, or gives a loader that is asked for
// the sets a diagram names. The sets go to the Worker, which reads them as IconPack.FromIconifyJson does in .NET.
import type { IconsReply, StmIconSetText, StmMissingIcon } from './protocol.ts';

/** An Iconify JSON icon set: the object, or its text. */
export type StmIconSet = string | { prefix: string; icons: Record<string, unknown>; aliases?: Record<string, unknown> };

/**
 * Loads the icons of one prefix that a diagram names and no set has. It answers an Iconify JSON icon set that holds
 * some or all of the names, or null when it has none of them. The set is used under the prefix asked for, whatever
 * prefix it names itself.
 */
export type StmIconLoader = (prefix: string, names: readonly string[]) => Promise<StmIconSet | null | undefined> | StmIconSet | null | undefined;

/** Sends sets to a renderer's Worker. */
export type StmIconSender = (sets: StmIconSetText[], loaded: boolean) => Promise<IconsReply>;

/** The detail of the event error of StmIcons. */
export interface StmIconsErrorDetail {
	message: string;
}

/**
 * The icons of one StmRenderer. Sets given to add are looked up first, then the Worker's own icons, then what the
 * loaders gave, each loader asked in the order of use. It fires change when a set or a loader is added, which makes
 * each <stm-diagram> that lacked an icon draw again, and error when a set cannot be read or a loader fails.
 */
export class StmIcons extends EventTarget {
	#send: StmIconSender;
	readonly #added: StmIconSetText[] = [];
	readonly #loaders: StmIconLoader[] = [];
	readonly #urls = new Set<string>();
	// The icons a loader gave, and the ones no loader has, each as prefix:name.
	#have = new Set<string>();
	#unknown = new Set<string>();
	#queue: Promise<unknown> = Promise.resolve();

	constructor(send: StmIconSender) {
		super();
		this.#send = send;
	}

	/** Adds Iconify JSON icon sets, such as the icons.json of an @iconify-json package, each under its own prefix. */
	async add(...sets: StmIconSet[]): Promise<void> {
		const texts = sets.map((set) => ({ json: typeof set === 'string' ? set : JSON.stringify(set), prefix: null }));
		this.#added.push(...texts);
		await this.#post(texts, false);
		this.#changed();
	}

	/** Adds a loader, asked after the ones added before it for each icon a diagram names that no set has. */
	use(loader: StmIconLoader): void {
		this.#loaders.push(loader);
		this.#changed();
	}

	/**
	 * Adds a loader that fetches a URL. `{prefix}` in it is the prefix asked for, and `{names}` the names, separated by
	 * commas. A URL without `{prefix}` is one icon set, fetched once. The same URL is added once.
	 */
	useUrl(url: string): void {
		if (!this.#urls.has(url)) {
			this.#urls.add(url);
			this.use(urlLoader(url));
		}
	}

	/**
	 * Loads the icons a drawing lacked. It answers null when there is nothing to load, and otherwise a promise of
	 * whether the Worker now has an icon the drawing lacked, so drawing it again shows more.
	 */
	resolve(missing: readonly StmMissingIcon[]): Promise<boolean> | null {
		const wanted = missing.filter((icon) => !this.#unknown.has(key(icon)));
		if (wanted.length === 0 || (this.#loaders.length === 0 && !wanted.some((icon) => this.#have.has(key(icon))))) {
			return null;
		}

		const result = this.#queue.then(() => this.#load(wanted));
		this.#queue = result.catch(() => undefined);
		return result;
	}

	/** Gives the icons another Worker, which gets the sets added so far. */
	attach(send: StmIconSender): void {
		this.#send = send;
		this.#have = new Set();
		this.#unknown = new Set();
		if (this.#added.length > 0) {
			void this.#post(this.#added, false);
		}
	}

	async #load(wanted: StmMissingIcon[]): Promise<boolean> {
		let arrived = false;
		const byPrefix = new Map<string, string[]>();
		for (const icon of wanted) {
			if (this.#have.has(key(icon))) {
				arrived = true;
			} else if (!this.#unknown.has(key(icon))) {
				byPrefix.set(icon.prefix, [...(byPrefix.get(icon.prefix) ?? []), icon.name]);
			}
		}

		for (const [prefix, names] of byPrefix) {
			let remaining = names;
			for (const loader of this.#loaders) {
				if (remaining.length === 0) {
					break;
				}

				const found = await this.#ask(loader, prefix, remaining);
				if (found.length > 0) {
					arrived = true;
					for (const name of found) {
						this.#have.add(`${prefix}:${name}`);
					}

					remaining = remaining.filter((name) => !found.includes(name));
				}
			}

			for (const name of remaining) {
				this.#unknown.add(`${prefix}:${name}`);
			}
		}

		return arrived;
	}

	// The names of those asked for that the loader's set holds, after the set went to the Worker.
	async #ask(loader: StmIconLoader, prefix: string, names: string[]): Promise<string[]> {
		try {
			const set = await loader(prefix, names);
			if (set === null || set === undefined) {
				return [];
			}

			const value = typeof set === 'string' ? (JSON.parse(set) as Exclude<StmIconSet, string>) : set;
			const found = names.filter((name) => Object.hasOwn(value.icons ?? {}, name) || Object.hasOwn(value.aliases ?? {}, name));
			if (found.length === 0) {
				return [];
			}

			const ok = await this.#post([{ json: typeof set === 'string' ? set : JSON.stringify(set), prefix }], true);
			return ok ? found : [];
		} catch (error) {
			this.#error(`The icons of ${prefix} did not load: ${error instanceof Error ? error.message : String(error)}`);
			return [];
		}
	}

	async #post(sets: StmIconSetText[], loaded: boolean): Promise<boolean> {
		const reply = await this.#send(sets, loaded);
		if (!reply.ok) {
			this.#error(reply.message);
		}

		return reply.ok;
	}

	#changed(): void {
		this.#unknown = new Set();
		this.dispatchEvent(new Event('change'));
	}

	#error(message: string): void {
		const detail: StmIconsErrorDetail = { message };
		this.dispatchEvent(new CustomEvent('error', { detail }));
	}
}

function key(icon: StmMissingIcon): string {
	return `${icon.prefix}:${icon.name}`;
}

function urlLoader(template: string): StmIconLoader {
	if (!template.includes('{prefix}')) {
		let whole: Promise<string | null> | null = null;
		return async (prefix) => {
			whole ??= fetchText(template);
			const text = await whole;
			return text !== null && (JSON.parse(text) as { prefix?: unknown }).prefix === prefix ? text : null;
		};
	}

	return (prefix, names) =>
		fetchText(template.replaceAll('{prefix}', encodeURIComponent(prefix)).replaceAll('{names}', names.map((name) => encodeURIComponent(name)).join(',')));
}

async function fetchText(url: string): Promise<string | null> {
	const response = await fetch(url);
	if (response.status === 404) {
		return null;
	}

	if (!response.ok) {
		throw new Error(`${url} answered ${response.status}.`);
	}

	return response.text();
}
