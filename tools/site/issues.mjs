// Writes the open comparison issues per case as JSON, from the JSON of
// gh issue list --label comparison --json number,title on standard input.
//
//   gh issue list ... | node issues.mjs <out-file>
import fs from 'node:fs'
import { pathToFileURL } from 'node:url'

// Each issue is its number and its title without the case it starts with.
export function issuesByCase(issues) {
	const byCase = {}
	for (const { number, title } of issues) {
		const match = /^\[([^\]]+)\]\s*(.*)$/s.exec(title ?? '')
		if (match) (byCase[match[1]] ??= []).push({ number, title: match[2].trim() })
	}
	for (const list of Object.values(byCase)) list.sort((a, b) => a.number - b.number)
	return byCase
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) {
	const issues = JSON.parse(fs.readFileSync(0, 'utf8'))
	fs.writeFileSync(process.argv[2], JSON.stringify(issuesByCase(issues)) + '\n')
}
