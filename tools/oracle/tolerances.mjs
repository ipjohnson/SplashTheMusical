// The L4 tolerances of a type, from corpus/tolerances/<type>.json, which raster.mjs judges by and tools/site/snapshot.mjs
// shows. corpus/tolerances/README.md describes the file.
import fs from 'node:fs'
import path from 'node:path'

// The starting threshold of section 7 of the parity plan, for a type whose tolerance file has no raster key.
export const startThreshold = 0.9

// The starting floor of the worst region's similarity, for a type whose tolerance file has no rasterFloor key. A
// different word in one label scores under it in each case raster.test.mjs plants one in, while the mean stays at or
// over startThreshold.
export const startFloor = 0.6

export function rasterTolerance(corpusDir, type) {
	const file = path.join(corpusDir, 'tolerances', type + '.json')
	const json = fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : {}
	return {
		threshold: json.raster ?? startThreshold,
		floor: json.rasterFloor ?? startFloor,
		reportOnly: json.rasterReportOnly === true,
	}
}
