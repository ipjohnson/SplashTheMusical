import type { RenderReply, RenderRequest } from './protocol.ts';

let shared: StmRenderer | null = null;

/**
 * A Worker that parses, lays out and renders for any number of <stm-diagram> elements, one source at a time in the
 * order they ask. The Worker runs serveRenders.
 */
export class StmRenderer {
	readonly #worker: Worker;
	readonly #pending = new Map<number, (reply: RenderReply) => void>();
	#next = 1;
	#failure: string | null = null;

	/** A renderer of a Worker the host started, such as one whose module calls serveRenders with its icons. */
	constructor(worker: Worker) {
		this.#worker = worker;
		worker.addEventListener('message', (event: MessageEvent<RenderReply>) => {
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
	 * diagram types and the mockup type with the core's icons. It starts on the first call.
	 */
	static get default(): StmRenderer {
		shared ??= new StmRenderer(new Worker(new URL('./worker.js', import.meta.url), { type: 'module' }));
		return shared;
	}

	/** Draws a source in the Worker. A source that does not draw gives a reply with ok false, as does a failed Worker. */
	render(source: string): Promise<RenderReply> {
		const id = this.#next++;
		if (this.#failure !== null) {
			return Promise.resolve({ id, ok: false, message: this.#failure, diagnostics: [] });
		}

		return new Promise((resolve) => {
			this.#pending.set(id, resolve);
			const request: RenderRequest = { id, source };
			this.#worker.postMessage(request);
		});
	}

	/** Stops the Worker. A render asked for after it fails. */
	terminate(): void {
		this.#worker.terminate();
		this.#fail("The renderer's Worker was stopped.");
		if (shared === this) {
			shared = null;
		}
	}

	#fail(message: string): void {
		this.#failure = message;
		for (const [id, resolve] of this.#pending) {
			resolve({ id, ok: false, message, diagnostics: [] });
		}

		this.#pending.clear();
	}
}
