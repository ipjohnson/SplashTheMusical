// The metrics, faults and perturbations: every .mjs file of their folders, by name. A new one is a new file.
import fs from 'node:fs'
import path from 'node:path'
import { derive } from './facts.mjs'
import { research } from './paths.mjs'

async function load(folder) {
	const dir = path.join(research, folder)
	const found = []
	for (const file of fs.readdirSync(dir).sort()) {
		if (file.endsWith('.mjs')) found.push((await import(path.join(dir, file))).default)
	}
	return found
}

export const metrics = await load('metrics')
export const faults = await load('faults')
export const perturbations = await load('perturbations')

// Every metric's value and blamed elements for one drawing. A metric that does not apply has the value null.
export function measure(f) {
	const d = f.graph ? derive(f) : null
	const out = {}
	for (const m of metrics) out[m.name] = d ? m.measure(f, d) : { value: null, blame: [] }
	return out
}

const valuesOf = new WeakMap(), faultsOf = new WeakMap()

// Memoised per facts object, which nothing changes once seal or finish has returned it.
export function values(f) {
	if (!valuesOf.has(f)) valuesOf.set(f, allValues(f))
	return valuesOf.get(f)
}

export function check(f) {
	if (!faultsOf.has(f)) faultsOf.set(f, allFaults(f))
	return faultsOf.get(f)
}

// One metric's value, for a caller that needs no other.
export function valueOf(f, name) {
	if (!f.graph) return null
	const v = metrics.find(m => m.name === name).measure(f, derive(f)).value
	return v === null || Number.isNaN(v) ? null : v
}

function allValues(f) {
	const all = measure(f)
	return Object.fromEntries(Object.entries(all).map(([k, v]) => [k, v.value === null || Number.isNaN(v.value) ? null : Math.round(v.value * 1e4) / 1e4]))
}

// Every fault of one drawing: { fault, kind, index, at, detail }.
function allFaults(f) {
	const d = f.graph ? derive(f) : null
	const out = []
	for (const rule of faults) {
		if (rule.graphOnly && !d) continue
		for (const found of rule.check(f, d)) out.push({ fault: rule.name, ...found })
	}
	return out
}
