import { test } from 'node:test'
import assert from 'node:assert/strict'
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { spawnSync } from 'node:child_process'
import { fileURLToPath } from 'node:url'
import { compareOutcomes, formatChange, parseOutcomes } from './l4-compare.mjs'

const script = path.join(path.dirname(fileURLToPath(import.meta.url)), 'l4-compare.mjs')

const outcomes = (...lines) => parseOutcomes(['# L4 outcomes of pie. Refresh with: mise run raster', ...lines], 'pie.txt')

// Two folders of <type>.txt files as raster.mjs writes them, keyed by file name.
function folders(committed, written) {
	const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'stm-l4-compare-'))
	for (const [sub, files] of [['committed', committed], ['written', written]]) {
		fs.mkdirSync(path.join(dir, sub))
		for (const [file, lines] of Object.entries(files)) {
			fs.writeFileSync(path.join(dir, sub, file), [`# L4 outcomes of ${file.slice(0, -4)}. Refresh with: mise run raster`, ...lines].join('\n') + '\n')
		}
	}
	return dir
}

function run(dir) {
	const result = spawnSync(process.execPath, [script, path.join(dir, 'committed'), path.join(dir, 'written')], { encoding: 'utf8' })
	fs.rmSync(dir, { recursive: true, force: true })
	return result
}

test('reads each case and outcome and skips the comment line', () => {
	assert.deepEqual([...outcomes('pie/a\tpass', 'pie/b\tfail', 'pie/c\tn/a', 'pie/d\treport', '')], [
		['pie/a', 'pass'], ['pie/b', 'fail'], ['pie/c', 'n/a'], ['pie/d', 'report'],
	])
})

test('reports a line without a known outcome and a case listed twice', () => {
	const problems = []
	parseOutcomes(['pie/a\tgood', 'pie/b', 'pie/c\tpass', 'pie/c\tfail'], 'pie.txt', new Map(), problems)
	assert.deepEqual(problems, [
		'pie.txt:1: pie/a\tgood is not a case, a tab and pass, fail, n/a or report',
		'pie.txt:2: pie/b is not a case, a tab and pass, fail, n/a or report',
		'pie.txt:4: pie/c is listed twice',
	])
})

test('a lower outcome is worse and a higher one better, in case name order', () => {
	const changes = compareOutcomes(
		outcomes('pie/a\tpass', 'pie/b\tfail', 'pie/c\tpass', 'pie/d\treport', 'pie/e\tn/a', 'pie/f\tfail', 'pie/g\tpass'),
		outcomes('pie/a\tfail', 'pie/b\tpass', 'pie/c\treport', 'pie/d\tfail', 'pie/e\tfail', 'pie/f\tn/a', 'pie/g\tpass'),
	)
	assert.deepEqual(changes.map(formatChange), [
		'worse\tpie/a\tpass -> fail',
		'better\tpie/b\tfail -> pass',
		'worse\tpie/c\tpass -> report',
		'worse\tpie/d\treport -> fail',
		'worse\tpie/e\tn/a -> fail',
		'better\tpie/f\tfail -> n/a',
	])
})

test('pass and n/a rank alike, and a case in one map only is new or removed', () => {
	const changes = compareOutcomes(outcomes('pie/a\tpass', 'pie/gone\tfail'), outcomes('pie/a\tn/a', 'pie/added\tfail'))
	assert.deepEqual(changes.map(formatChange), ['changed\tpie/a\tpass -> n/a', 'new\tpie/added\tfail', 'removed\tpie/gone\tfail'])
})

test('passes when the committed files are stale but no case is worse', () => {
	const result = run(folders(
		{ 'pie.txt': ['pie/a\tfail', 'pie/b\tpass', 'pie/gone\tpass'], 'gone.txt': ['gone/a\tpass'] },
		{ 'pie.txt': ['pie/a\tpass', 'pie/b\tpass', 'pie/new\tfail'], 'mindmap.txt': ['mindmap/a\tfail'] },
	))
	assert.equal(result.status, 0, result.stderr)
	assert.equal(result.stdout, [
		'better\tpie/a\tfail -> pass',
		'new\tmindmap/a\tfail',
		'new\tpie/new\tfail',
		'removed\tgone/a\tpass',
		'removed\tpie/gone\tpass',
		'L4 outcomes against the committed ones: 0 worse, 1 better, 0 changed, 2 new, 2 removed',
		'',
	].join('\n'))
})

test('fails and names each worse case with both outcomes', () => {
	const result = run(folders(
		{ 'pie.txt': ['pie/a\tpass', 'pie/b\tfail'] },
		{ 'pie.txt': ['pie/a\tfail', 'pie/b\tpass'] },
	))
	assert.equal(result.status, 1)
	assert.match(result.stdout, /^worse\tpie\/a\tpass -> fail\nbetter\tpie\/b\tfail -> pass\n/)
	assert.match(result.stderr, /1 case is worse than /)
})

test('passes when both folders are the same', () => {
	const result = run(folders({ 'pie.txt': ['pie/a\tpass'] }, { 'pie.txt': ['pie/a\tpass'] }))
	assert.equal(result.status, 0, result.stderr)
	assert.equal(result.stdout, 'L4 outcomes against the committed ones: 0 worse, 0 better, 0 changed, 0 new, 0 removed\n')
})

test('fails on a bad line in either folder', () => {
	const result = run(folders({ 'pie.txt': ['pie/a\tpass'] }, { 'pie.txt': ['pie/a\tgood'] }))
	assert.equal(result.status, 1)
	assert.match(result.stderr, /pie\.txt:2: pie\/a\tgood is not a case, a tab and pass, fail, n\/a or report/)
})
