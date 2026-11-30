// The per-case caches of facts.mjs, raster.mjs and same-picture.mjs, and the pool their cases run through. A cached
// result is reused only while the hash of every input it was made from is unchanged, so a run that reuses it writes
// what a run without the cache writes.
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import crypto from 'node:crypto'
import { fileURLToPath } from 'node:url'

const root = path.dirname(fileURLToPath(import.meta.url))

export const sha256 = (...parts) => {
	const hash = crypto.createHash('sha256')
	for (const part of parts) hash.update(part)
	return hash.digest('hex')
}

const filesIn = dir => fs.readdirSync(dir, { recursive: true, withFileTypes: true })
	.filter(e => e.isFile())
	.map(e => path.join(e.parentPath, e.name))
	.sort()

// What every oracle result depends on besides its case: the pinned packages, which pin Chromium, the oracle's scripts and
// the bundled fonts. The runner's fallback fonts are not in it, so a cache must not move between runner images.
export const oracleKey = () => sha256(
	fs.readFileSync(path.join(root, 'package-lock.json')),
	...fs.readdirSync(root).filter(f => f.endsWith('.mjs') && !f.endsWith('.test.mjs')).sort()
		.flatMap(f => [f, fs.readFileSync(path.join(root, f))]),
	...filesIn(path.join(root, 'fonts')).map(f => fs.readFileSync(f)),
)

// A folder of JSON entries by case name. An entry holds the key it was made under, and reading it under another key
// gives undefined. prune deletes the entries of cases a run did not touch, so the folder holds only the current corpus.
export function caseCache(dir) {
	if (!dir) return { get: () => undefined, set: () => {}, prune: () => 0, hits: 0, misses: 0 }
	const touched = new Set()
	const file = name => path.join(dir, name + '.json')
	const cache = {
		hits: 0,
		misses: 0,
		get(name, key) {
			touched.add(name)
			const f = file(name)
			if (fs.existsSync(f)) {
				const entry = JSON.parse(fs.readFileSync(f, 'utf8'))
				if (entry.key === key) {
					cache.hits++
					return entry.value
				}
			}
			cache.misses++
			return undefined
		},
		set(name, key, value) {
			touched.add(name)
			fs.mkdirSync(path.dirname(file(name)), { recursive: true })
			fs.writeFileSync(file(name), JSON.stringify({ key, value }))
		},
		prune() {
			if (!fs.existsSync(dir)) return 0
			let pruned = 0
			for (const f of filesIn(dir)) {
				const name = path.relative(dir, f).split(path.sep).join('/').replace(/\.json$/, '')
				if (!touched.has(name)) {
					fs.rmSync(f)
					pruned++
				}
			}
			return pruned
		},
	}
	return cache
}

// The number of pages a run draws on at once: ORACLE_PAGES, or one per core.
export const pageCount = () => Math.max(1, Number(process.env.ORACLE_PAGES) || os.availableParallelism())

// Runs work(item, worker) on every item with each worker taking the next item when it is free, and returns the results
// in the items' order. A worker is one of the objects in workers, such as a page.
export async function pool(items, workers, work) {
	const results = new Array(items.length)
	let next = 0
	await Promise.all(workers.map(async worker => {
		while (next < items.length) {
			const i = next++
			results[i] = await work(items[i], worker)
		}
	}))
	return results
}
