// Writes the third-party cases of corpus/, the gh-* and ms-* cases, from the manifest corpus/third-party.tsv, then the
// licence files of their repos to corpus/third-party.
//
//   node tools/corpus/third-party.mjs [corpus-dir]
//
// Each row of the manifest names a case, <type>/gh-<owner>-<repo>-<n> or <type>/ms-<owner>-<repo>-<n>, and the file it
// comes from: a repo, a commit, a path and, for a Markdown file, the index from 0 of the ```mermaid, ~~~mermaid or
// :::mermaid fence it is. The file is fetched from raw.githubusercontent.com at the commit. The fence, or the whole
// file when it is not Markdown, is dedented with trailing spaces and blank edge lines removed, and the SHA-256 of that
// text must equal the row's. The run fails, and writes nothing, when a file is gone, a hash differs, a header names
// another type than the row's folder, or a row's licence is not one of the permissive ones below. Each failure names its
// case.
//
// Every gh-* and ms-* case is deleted before the cases are written, and the rest of the corpus is left alone. As with
// corpus.mjs --add, a case whose text is already in the corpus, or is the text of an earlier row, is left out, and so is
// one without a diagram header.
//
// corpus/third-party is then rewritten with the licence file of each repo a written case comes from, at its commit, as
// <owner>/<repo>/<file>, and for an Apache-2.0 repo its NOTICE file when it has one.
import crypto from 'node:crypto'
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { caseFiles, firstLine, normalize, readText, typeOf } from './corpus.mjs'

const here = path.dirname(fileURLToPath(import.meta.url))
const repo = path.join(here, '..', '..')

export const sources = ['gh', 'ms']
// LicenseRef-Public-Domain is a work of the US government with a CC0 1.0 waiver outside the US.
export const permissive = new Set(['MIT', 'Apache-2.0', 'BSD-2-Clause', 'BSD-3-Clause', 'ISC', 'Zlib', 'Unlicense', 'CC0-1.0', 'CC-BY-4.0', 'LicenseRef-Public-Domain'])
export const columns = ['case', 'type', 'repo', 'commit', 'path', 'fence', 'sha256', 'license', 'license_file', 'url']
const noticeFiles = ['NOTICE', 'NOTICE.txt', 'NOTICE.md']

export const sha256 = text => crypto.createHash('sha256').update(text).digest('hex')

// The text the manifest's hashes are taken of: line ends folded to LF, trailing spaces and blank edge lines removed, and
// the common indent cut.
export function dedent(body) {
	const lines = body.replace(/\r\n?/g, '\n').split('\n').map(l => l.trimEnd())
	while (lines.length && !lines[0]) lines.shift()
	while (lines.length && !lines[lines.length - 1]) lines.pop()
	const indents = lines.filter(l => l).map(l => l.length - l.replace(/^[ \t]+/, '').length)
	const cut = indents.length ? Math.min(...indents) : 0
	return lines.map(l => l.slice(cut)).join('\n') + '\n'
}

// The ```mermaid, ~~~mermaid and Azure DevOps :::mermaid blocks of a Markdown file, dedented. A block's lines lose the
// indent of its opening line.
export function fences(text) {
	const lines = text.replace(/\r\n?/g, '\n').split('\n')
	const out = []
	for (let i = 0; i < lines.length; i++) {
		const open = lines[i].match(/^(\s*)(```+|~~~+|:::)\s*mermaid\b.*$/i)
		if (!open) continue
		const [, indent, mark] = open
		const body = []
		let j = i + 1
		for (; j < lines.length; j++) {
			const t = lines[j].trim()
			if (mark === ':::' ? t === ':::' : t.startsWith(mark[0].repeat(3)) && t.replace(new RegExp(`^\\${mark[0]}+`), '') === '') break
			body.push(lines[j].startsWith(indent) ? lines[j].slice(indent.length) : lines[j])
		}
		out.push(dedent(body.join('\n')))
		i = j
	}
	return out
}

export const isMarkdown = file => /\.(md|markdown|mdx)$/i.test(file)
export const rawUrl = (repoName, commit, file) =>
	`https://raw.githubusercontent.com/${repoName}/${commit}/${file.split('/').map(encodeURIComponent).join('/')}`
export const isThirdParty = file => sources.some(s => file.startsWith(s + '-'))

export function readManifest(file) {
	const lines = fs.readFileSync(file, 'utf8').split('\n').filter(l => l)
	const header = lines[0].split('\t')
	if (header.join('\t') !== columns.join('\t')) throw new Error(`${file}: the header is not ${columns.join(', ')}`)
	return lines.slice(1).map(line => Object.fromEntries(line.split('\t').map((v, i) => [columns[i], v])))
}

// A row's problem with its own fields, or undefined.
function rowProblem(row) {
	const [type, name] = row.case.split('/')
	if (!name || type !== row.type || !isThirdParty(name)) return `the case is not ${row.type}/<gh or ms>-<name>`
	if (!permissive.has(row.license)) return `the licence ${row.license} is not one of ${[...permissive].join(', ')}`
	if (!row.license_file) return 'no licence file'
	if (isMarkdown(row.path) ? !/^\d+$/.test(row.fence) : row.fence !== '') return `the fence ${row.fence || 'is missing'}`
	return undefined
}

// Fetches a URL's text, or null when it is not found. Network failures, rate limits and server errors are retried.
export async function fetchText(url) {
	for (let attempt = 0; ; attempt++) {
		let status
		try {
			const response = await fetch(url)
			if (response.ok) return Buffer.from(await response.arrayBuffer())
			if (response.status === 404) return null
			status = `HTTP ${response.status}`
		} catch (e) {
			status = e.message
		}
		if (attempt === 4) throw new Error(`${url}: ${status}`)
		await new Promise(resolve => setTimeout(resolve, 1000 * 2 ** attempt))
	}
}

async function inParallel(items, work, width = 16) {
	let next = 0
	await Promise.all(Array.from({ length: Math.min(width, items.length) }, async () => {
		while (next < items.length) {
			const i = next++
			await work(items[i], i)
		}
	}))
}

/**
 * Writes the cases and licence files of a manifest to a corpus folder, and returns the counts. Throws with one line per
 * failing case, before it writes anything, when a row fails. fetch takes a URL and returns its bytes, or null for a
 * missing file.
 */
export async function importThirdParty({ manifest, corpus, fetch = fetchText }) {
	const rows = readManifest(manifest)
	const problems = []
	const bodies = new Array(rows.length)
	await inParallel(rows, async (row, i) => {
		const own = rowProblem(row)
		if (own) {
			problems.push(`${row.case}: ${own}`)
			return
		}
		let bytes
		try {
			bytes = await fetch(rawUrl(row.repo, row.commit, row.path))
		} catch (e) {
			problems.push(`${row.case}: ${e.message}`)
			return
		}
		if (bytes === null) {
			problems.push(`${row.case}: ${row.repo}@${row.commit} has no ${row.path}`)
			return
		}
		const text = new TextDecoder().decode(bytes)
		const body = isMarkdown(row.path) ? fences(text)[Number(row.fence)] : dedent(text)
		if (body === undefined) {
			problems.push(`${row.case}: ${row.path} has no fence ${row.fence}`)
			return
		}
		if (sha256(body) !== row.sha256) {
			problems.push(`${row.case}: the text of ${row.url} has the SHA-256 ${sha256(body)}, not ${row.sha256}`)
			return
		}
		const type = typeOf(firstLine(body))
		if (type !== undefined && type !== row.type) {
			problems.push(`${row.case}: the header is of ${type}`)
			return
		}
		bodies[i] = body
	})

	if (problems.length) throw new Error(problems.sort().join('\n'))

	const seen = new Set(caseFiles(corpus)
		.filter(([, file]) => !isThirdParty(file))
		.map(([type, file]) => normalize(readText(path.join(corpus, type, file)))))
	const counts = { written: 0, duplicate: 0, header: 0, licenses: 0, notices: 0 }
	const kept = []
	for (const [i, row] of rows.entries()) {
		if (typeOf(firstLine(bodies[i])) === undefined) {
			console.log(`skip ${row.case}: no diagram header`)
			counts.header++
			continue
		}
		const key = normalize(bodies[i])
		if (seen.has(key)) {
			counts.duplicate++
			continue
		}
		seen.add(key)
		kept.push([row, bodies[i]])
	}

	// Every licence and NOTICE file is fetched before anything is written, so a failure leaves the corpus as it was.
	const repos = new Map(kept.map(([row]) => [`${row.repo}@${row.commit}`, row]))
	const files = new Map()
	await inParallel([...repos.values()], async row => {
		const add = (file, bytes) => {
			const key = `${row.repo}/${path.posix.basename(file)}`
			const same = files.get(key)
			if (same && !same.equals(bytes)) problems.push(`${row.repo}: ${file} differs between its commits`)
			files.set(key, bytes)
		}
		try {
			const license = await fetch(rawUrl(row.repo, row.commit, row.license_file))
			if (license === null) {
				problems.push(`${row.repo}: ${row.commit} has no ${row.license_file}`)
				return
			}
			add(row.license_file, license)
			if (row.license !== 'Apache-2.0') return
			for (const name of noticeFiles) {
				const notice = await fetch(rawUrl(row.repo, row.commit, name))
				if (notice === null) continue
				add(name, notice)
				break
			}
		} catch (e) {
			problems.push(`${row.repo}: ${e.message}`)
		}
	})
	if (problems.length) throw new Error(problems.sort().join('\n'))

	for (const [type, file] of caseFiles(corpus))
		if (isThirdParty(file)) fs.rmSync(path.join(corpus, type, file))
	for (const [row, body] of kept) {
		fs.mkdirSync(path.join(corpus, row.type), { recursive: true })
		fs.writeFileSync(path.join(corpus, row.case + '.mmd'), body)
		counts.written++
	}

	const licenses = path.join(corpus, 'third-party')
	fs.rmSync(licenses, { recursive: true, force: true })
	for (const [key, bytes] of [...files].sort(([a], [b]) => (a < b ? -1 : a > b ? 1 : 0))) {
		fs.mkdirSync(path.join(licenses, path.posix.dirname(key)), { recursive: true })
		fs.writeFileSync(path.join(licenses, key), bytes)
		counts[noticeFiles.includes(path.posix.basename(key)) ? 'notices' : 'licenses']++
	}
	return counts
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
	const corpus = path.resolve(process.argv[2] ?? path.join(repo, 'corpus'))
	try {
		const c = await importThirdParty({ manifest: path.join(corpus, 'third-party.tsv'), corpus })
		console.log(`${c.written} cases written, ${c.duplicate} already in the corpus and ${c.header} without a diagram header left out. `
			+ `${c.licenses} licence and ${c.notices} NOTICE files written`)
	} catch (e) {
		console.error(e.message)
		process.exit(1)
	}
}
