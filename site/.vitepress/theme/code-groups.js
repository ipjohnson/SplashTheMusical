// Holds every ::: code-group of the site on the language the reader picked last. A tab whose title is one of
// `languages` sets the choice, which localStorage keeps, and each page applies it when its content mounts, on the first
// load and after each client-side route change. A group without that language stays on its first tab.

export const languages = ['C#', 'TypeScript', 'Dart']

export const storageKey = 'stm-code-language'

export function storedLanguage(storage) {
	try {
		const language = storage.getItem(storageKey)
		return languages.includes(language) ? language : null
	} catch {
		return null
	}
}

export function storeLanguage(storage, language) {
	try {
		storage.setItem(storageKey, language)
	} catch {
		// A browser that refuses storage keeps the choice for this page only.
	}
}

export function titleOf(input) {
	const label = input.parentElement?.querySelector(`label[for="${input.id}"]`)
	return label?.dataset.title ?? label?.textContent ?? ''
}

// Checks the tab of `language` in each group under `root`, or the group's first tab when it has none, and shows its
// block as VitePress's own click handler does.
export function applyLanguage(root, language) {
	for (const group of root.querySelectorAll('.vp-code-group')) {
		const inputs = [...group.querySelectorAll(':scope > .tabs > input')]
		const blocks = group.querySelector(':scope > .blocks')
		if (inputs.length === 0 || !blocks) {
			continue
		}

		const index = Math.max(0, inputs.findIndex(input => titleOf(input) === language))
		inputs.forEach((input, i) => (input.checked = i === index))
		;[...blocks.children].forEach((block, i) => block.classList.toggle('active', i === index))
	}
}

export function watchCodeGroups(window, onContentUpdated) {
	const apply = () => applyLanguage(window.document, storedLanguage(window.localStorage))
	window.addEventListener('change', event => {
		const input = event.target
		if (!input.matches?.('.vp-code-group input')) {
			return
		}

		const language = titleOf(input)
		if (languages.includes(language)) {
			storeLanguage(window.localStorage, language)
			apply()
		}
	})
	onContentUpdated(apply)
}
