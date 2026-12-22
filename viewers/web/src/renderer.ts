import { StmIcons } from './icons.ts';
import type { IconsReply, RenderReply, StmIconSetText, StmRenderOptions, WorkerReply, WorkerRequest } from './protocol.ts';

let shared: StmRenderer | null = null;

/**
 * The icons of StmRenderer.default, which every <stm-diagram> draws with unless it is given another renderer. Adding a
 * set starts the default Worker.
 */
export const stmIcons: StmIcons = new StmIcons((sets, loaded) => StmRenderer.default.sendIcons(sets, loaded));

/**
 * A Worker that parses, lays out and renders for any number of <stm-diagram> elements, one source at a time in the
 * order they ask. The Worker runs serveRenders.
 */
export class StmRenderer {
	/** The icons of this renderer's Worker. */
	readonly icons: StmIcons;
	readonly #worker: Worker;
	readonly #pending = new Map<number, (reply: WorkerReply) => void>();
	#next = 1;
	#failure: string | null = null;

	/** A renderer of a Worker the host started, such as one whose module calls serveRenders with its own parts. */
	constructor(worker: Worker, icons?: StmIcons) {
		this.#worker = worker;
		this.icons = icons ?? new StmIcons((sets, loaded) => this.sendIcons(sets, loaded));
		worker.addEventListener('message', (event: MessageEvent<WorkerReply>) => {
			const resolve = this.#pending.get(event.data.id);
			if (resolve) {
				this.#pending.delete(event.data.id);
				resolve(event.data);
			}
		});
		worker.addEventListener('error', (event: ErrorEvent) => {
			event.preventDefault();
			this.#fail(`The renderer's Worker failed: ${event.message || 'its module did not load'}.`);
		});
		worker.addEventListener('messageerror', () => this.#fail("The renderer's Worker sent a message the page could not read."));
	}

	/**
	 * The renderer every element uses unless it is given another: the package's worker.js, which draws the core's
	 * diagram types and the mockup type with the core's icons and those of stmIcons. It starts on the first call.
	 */
	static get default(): StmRenderer {
		if (shared === null) {
			shared = new StmRenderer(new Worker(new URL('./worker.js', import.meta.url), { type: 'module' }), stmIcons);
			stmIcons.attach((sets, loaded) => shared!.sendIcons(sets, loaded));
		}

		return shared;
	}

	/** Draws a source in the Worker. A source that does not draw gives a reply with ok false, as does a failed Worker. */
	render(source: string, options?: StmRenderOptions): Promise<RenderReply> {
		const id = this.#next++;
		if (this.#failure !== null) {
			return Promise.resolve({ id, ok: false, message: this.#failure, diagnostics: [] });
		}

		return this.#ask({ kind: 'render', id, source, ...(options === undefined ? {} : { options }) }) as Promise<RenderReply>;
	}

	/** Sends Iconify JSON icon sets to the Worker, as this renderer's icons do. */
	sendIcons(sets: StmIconSetText[], loaded: boolean): Promise<IconsReply> {
		const id = this.#next++;
		if (this.#failure !== null) {
			return Promise.resolve({ kind: 'icons', id, ok: false, message: this.#failure });
		}

		return this.#ask({ kind: 'icons', id, loaded, sets }).then((reply) =>
			'kind' in reply ? reply : { kind: 'icons', id, ok: false, message: reply.ok ? 'The Worker takes no icon sets.' : reply.message },
		);
	}

	/** Stops the Worker. A render asked for after it fails. */
	terminate(): void {
		this.#worker.terminate();
		this.#fail("The renderer's Worker was stopped.");
		if (shared === this) {
			shared = null;
		}
	}

	#ask(request: WorkerRequest): Promise<WorkerReply> {
		return new Promise((resolve) => {
			this.#pending.set(request.id, resolve);
			this.#worker.postMessage(request);
		});
	}

	#fail(message: string): void {
		this.#failure = message;
		for (const [id, resolve] of this.#pending) {
			resolve({ id, ok: false, message, diagnostics: [] });
		}

		this.#pending.clear();
	}
}
