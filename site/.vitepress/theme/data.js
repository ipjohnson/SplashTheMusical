import { withBase } from 'vitepress'

export const repository = 'https://github.com/ipjohnson/SplashTheMusical'

const cache = new Map()

// Reads a file of the comparison data. A missing file reads as undefined.
export function load(file) {
	if (!cache.has(file)) {
		cache.set(file, fetch(withBase('/data/' + file)).then(r => (r.ok ? r.json() : undefined)).catch(() => undefined))
	}
	return cache.get(file)
}

export const imageUrl = hash => hash && withBase(`/data/images/${hash.slice(0, 2)}/${hash}.png`)
export const sourceUrl = hash => hash && withBase(`/data/sources/${hash.slice(0, 2)}/${hash}.txt`)
export const caseUrl = name => withBase('/compare/case?name=' + encodeURIComponent(name))
export const typeUrl = type => withBase('/compare/' + type)
export const absolute = url => new URL(url, window.location.href).href

export const formatScore = score => (score === null || score === undefined ? 'no score' : score.toFixed(4))

// An entry of a snapshot taken before scores.txt had the worst region has no worst and no region.
export const hasWorst = entry => entry.worst !== null && entry.worst !== undefined

export const passRule = history =>
	`A case passes when its similarity is at least ${history.threshold}. The least similar block of the raster is shown, and it does not decide the outcome.`

// The worst region's score, such as "Least similar 32 by 32 block: 0.4100".
export const worstText = entry => {
	const side = entry.region?.side ?? 32
	return `Least similar ${side} by ${side} block: ${formatScore(entry.worst)}`
}

// The style that places a mark over an entry's region on an image of the raster, from the image's natural size.
export const regionStyle = (region, width, height) => {
	const share = (part, whole) => `${(100 * part) / whole}%`
	return {
		left: share(region.x, width),
		top: share(region.y, height),
		width: share(Math.min(region.side, width - region.x), width),
		height: share(Math.min(region.side, height - region.y), height),
	}
}
// An entry of a snapshot without the label report has no labels. An empty list means every label reads as mermaid.js's.
export const hasLabels = entry => Array.isArray(entry.labels)
export const labelsDiffer = entry => hasLabels(entry) && entry.labels.length > 0

// The page of a ledger's issue, written as #N or owner/repo#N.
// The open comparison issues of a case, each with its number and title. Data written before the titles were kept
// holds the numbers alone.
export const openIssuesOf = (issues, name) =>
	(issues?.[name] ?? []).map(issue => (typeof issue === 'number' ? { number: issue, title: '' } : issue))

export const issueLink = issue => {
	const hash = issue.indexOf('#')
	return hash === 0 ? `${repository}/issues/${issue.slice(1)}` : `https://github.com/${issue.slice(0, hash)}/issues/${issue.slice(hash + 1)}`
}

export const percent = (part, whole) => (whole ? ((100 * part) / whole).toFixed(1) + '%' : '-')

// The last entry of each case that is still in the corpus.
export const latest = history =>
	Object.entries(history?.cases ?? {})
		.map(([name, entries]) => ({ name, ...entries.at(-1) }))
		.filter(c => !c.removed)

// The GitHub link that opens the comparison issue form with the case filled in.
export function issueUrl({ name, entry, snapshot, history, source }) {
	const params = new URLSearchParams()
	params.set('template', 'comparison.yml')
	params.set('title', `[${name}] `)
	params.set('case', name)
	params.set('snapshot', snapshot ? `${snapshot.id} (${repository}/commit/${snapshot.commit}), mermaid.js ${snapshot.mermaid}` : entry.snapshot)
	const worst = hasWorst(entry) ? `, ${worstText(entry).toLowerCase()}` : ''
	params.set('score', `${formatScore(entry.score)} against a threshold of ${history.threshold}${worst}, outcome ${entry.outcome}`)
	const images = [
		entry.oracle ? `mermaid.js:\n![mermaid.js](${absolute(imageUrl(entry.oracle))})` : 'mermaid.js: no drawing',
		entry.stm ? `STM:\n![STM](${absolute(imageUrl(entry.stm))})` : 'STM: no drawing',
		`Comparison page: ${absolute(caseUrl(name))}`,
	]
	params.set('images', images.join('\n\n'))
	const limit = 3000
	const text = source ?? ''
	params.set('source', text.length > limit
		? text.slice(0, limit) + `\n%% The source is cut here. The full source is at ${absolute(sourceUrl(entry.source))}`
		: text)
	return `${repository}/issues/new?${params}`
}
