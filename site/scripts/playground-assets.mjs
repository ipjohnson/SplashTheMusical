import { createHash } from 'node:crypto'

// The runtime loader contains the fingerprinted filenames of the WebAssembly assemblies.
export function versionedPlaygroundAssets(worker, loader) {
	const version = createHash('sha256').update(worker).update('\0').update(loader).digest('hex').slice(0, 16)
	const loaderName = `dotnet.${version}.js`
	return {
		loaderName,
		workerName: `worker.${version}.js`,
		workerSource: worker.replace('./_framework/dotnet.js', './' + loaderName),
	}
}
