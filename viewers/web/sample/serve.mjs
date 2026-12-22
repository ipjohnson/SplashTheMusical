// Serves a folder of static files on 127.0.0.1, for the sample page and its Chromium test. A module Worker does not
// load from file:, so the page needs an http origin. It serves nothing outside the folder.
//
//   node serve.mjs <folder> [port]
import { createServer } from 'node:http';
import { readFile } from 'node:fs/promises';
import { extname, join, normalize, resolve, sep } from 'node:path';
import { pathToFileURL } from 'node:url';

const types = {
	'.html': 'text/html; charset=utf-8',
	'.js': 'text/javascript; charset=utf-8',
	'.json': 'application/json; charset=utf-8',
	'.css': 'text/css; charset=utf-8',
	'.svg': 'image/svg+xml',
	'.map': 'application/json; charset=utf-8',
};

/** Starts the server and resolves with it and its origin once it listens. */
export function serve(folder, port = 0) {
	const root = resolve(folder);
	const server = createServer(async (request, response) => {
		const path = decodeURIComponent(new URL(request.url ?? '/', 'http://localhost').pathname);
		const file = normalize(join(root, path.endsWith('/') ? path + 'index.html' : path));
		if (file !== root && !file.startsWith(root + sep)) {
			response.writeHead(403).end();
			return;
		}

		try {
			const body = await readFile(file);
			response.writeHead(200, { 'content-type': types[extname(file)] ?? 'application/octet-stream', 'cache-control': 'no-store' });
			response.end(body);
		} catch {
			response.writeHead(404).end();
		}
	});
	return new Promise((done) => {
		server.listen(port, '127.0.0.1', () => {
			const address = server.address();
			done({ server, origin: `http://127.0.0.1:${address.port}` });
		});
	});
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) {
	const [folder, port] = process.argv.slice(2);
	if (!folder) {
		console.error('usage: node serve.mjs <folder> [port]');
		process.exit(1);
	}

	const { origin } = await serve(folder, Number(port ?? 8080));
	console.log(`The sample page is at ${origin}/`);
}
