// Writes what the playground page loads into public/playground: the _framework folder of site/wasm, STM published for
// the browser, and the oracle's font, which both renderers draw in there. The host compresses the files, so the .br
// and .gz copies of the framework are left out.
import fs from 'node:fs'
import path from 'node:path'
import { execFileSync } from 'node:child_process'
import { fileURLToPath } from 'node:url'
import { versionedPlaygroundAssets } from './playground-assets.mjs'

const site = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const root = path.dirname(site)
const published = path.join(root, '.artifacts', 'playground')
const playground = path.join(site, 'public', 'playground')
const target = path.join(playground, '_framework')

execFileSync(
	'dotnet',
	['publish', path.join(site, 'wasm', 'SplashTheMusical.Playground.csproj'), '-c', 'Release', '-o', published],
	{ stdio: 'inherit' },
)

fs.rmSync(target, { recursive: true, force: true })
fs.mkdirSync(target, { recursive: true })
let bytes = 0
for (const file of fs.readdirSync(path.join(published, 'wwwroot', '_framework'))) {
	if (file.endsWith('.br') || file.endsWith('.gz')) continue
	fs.copyFileSync(path.join(published, 'wwwroot', '_framework', file), path.join(target, file))
	bytes += fs.statSync(path.join(target, file)).size
}

// Give the worker and its loader new URLs whenever the worker or the .NET build changes.
const loader = fs.readFileSync(path.join(target, 'dotnet.js'))
const worker = fs.readFileSync(path.join(playground, 'worker.js'), 'utf8')
const { loaderName, workerName, workerSource } = versionedPlaygroundAssets(worker, loader)
fs.writeFileSync(path.join(target, loaderName), loader)
fs.writeFileSync(path.join(target, workerName), workerSource)
fs.writeFileSync(path.join(target, 'worker-name.txt'), workerName)

const fonts = path.join(playground, 'fonts')
fs.rmSync(fonts, { recursive: true, force: true })
fs.mkdirSync(fonts, { recursive: true })
for (const file of fs.readdirSync(path.join(root, 'tools', 'oracle', 'fonts'))) {
	fs.copyFileSync(path.join(root, 'tools', 'oracle', 'fonts', file), path.join(fonts, file))
}

console.log(`Copied ${(bytes / 1024 / 1024).toFixed(1)} MB to ${path.relative(root, target)}`)
