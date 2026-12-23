import assert from 'node:assert/strict'
import { test } from 'node:test'
import { applyLanguage, storageKey, storedLanguage, watchCodeGroups } from '../../site/.vitepress/theme/code-groups.js'

// The parts of VitePress's code-group markup the script reads: .vp-code-group > .tabs > (input + label[data-title])
// and .vp-code-group > .blocks > div.
function group(titles) {
	const tabs = { inputs: [], labels: [] }
	const blocks = titles.map((_, i) => {
		const names = new Set(i === 0 ? ['active'] : [])
		return { classList: { toggle: (name, on) => (on ? names.add(name) : names.delete(name)), contains: name => names.has(name) } }
	})
	const tabsElement = { querySelector: selector => tabs.labels.find(l => selector === `label[for="${l.for}"]`) ?? null }
	titles.forEach((title, i) => {
		const id = `tab-${title}-${Math.random()}`
		tabs.inputs.push({ id, checked: i === 0, parentElement: tabsElement, matches: selector => selector === '.vp-code-group input' })
		tabs.labels.push({ for: id, dataset: { title }, textContent: title })
	})
	return {
		inputs: tabs.inputs,
		blocks,
		querySelectorAll: selector => (selector === ':scope > .tabs > input' ? tabs.inputs : []),
		querySelector: selector => (selector === ':scope > .blocks' ? { children: blocks } : null),
		active: () => blocks.findIndex(b => b.classList.contains('active')),
		checked: () => tabs.inputs.findIndex(i => i.checked),
	}
}

function page(...groups) {
	return { querySelectorAll: selector => (selector === '.vp-code-group' ? groups : []) }
}

function storage(entries = {}) {
	const map = new Map(Object.entries(entries))
	return { getItem: key => map.get(key) ?? null, setItem: (key, value) => map.set(key, value) }
}

test('every group switches to the language, and a group without it stays on its first tab', () => {
	const languages = group(['C#', 'TypeScript', 'Dart'])
	const csharpOnly = group(['C#'])
	const otherOrder = group(['Dart', 'TypeScript'])

	applyLanguage(page(languages, csharpOnly, otherOrder), 'TypeScript')

	assert.deepEqual([languages.checked(), languages.active()], [1, 1])
	assert.deepEqual([csharpOnly.checked(), csharpOnly.active()], [0, 0])
	assert.deepEqual([otherOrder.checked(), otherOrder.active()], [1, 1])
})

test('no stored language puts every group on its first tab', () => {
	const languages = group(['C#', 'TypeScript', 'Dart'])
	languages.inputs[2].checked = true

	applyLanguage(page(languages), storedLanguage(storage()))

	assert.deepEqual([languages.checked(), languages.active()], [0, 0])
})

test('a stored value that is no language, or a storage that throws, is no choice', () => {
	assert.equal(storedLanguage(storage({ [storageKey]: 'npm' })), null)
	assert.equal(storedLanguage({ getItem: () => { throw new Error('denied') } }), null)
	assert.equal(storedLanguage(storage({ [storageKey]: 'Dart' })), 'Dart')
})

test('picking a language tab stores it and switches every group, and each content update applies it', () => {
	const first = group(['C#', 'TypeScript', 'Dart'])
	const second = group(['C#', 'TypeScript'])
	const listeners = {}
	let onUpdate
	const window = {
		document: page(first, second),
		localStorage: storage(),
		addEventListener: (name, listener) => (listeners[name] = listener),
	}
	watchCodeGroups(window, fn => (onUpdate = fn))

	first.inputs[1].checked = true
	listeners.change({ target: first.inputs[1] })

	assert.equal(window.localStorage.getItem(storageKey), 'TypeScript')
	assert.deepEqual([second.checked(), second.active()], [1, 1])

	const next = group(['C#', 'TypeScript', 'Dart'])
	window.document = page(next)
	onUpdate()

	assert.deepEqual([next.checked(), next.active()], [1, 1])
})

test('a tab that is no language changes no choice', () => {
	const tools = group(['npm', 'pnpm'])
	const languages = group(['C#', 'TypeScript'])
	const listeners = {}
	const window = { document: page(tools, languages), localStorage: storage({ [storageKey]: 'TypeScript' }), addEventListener: (name, listener) => (listeners[name] = listener) }
	watchCodeGroups(window, () => {})

	listeners.change({ target: tools.inputs[1] })

	assert.equal(window.localStorage.getItem(storageKey), 'TypeScript')
})
