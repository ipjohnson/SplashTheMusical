// The labels L4 must not compare by their text, because mermaid.js draws random characters in them by design.
//
// gitGraph is the only type that does. mermaid.js gives a commit without an id `<seq>-<7 random hex digits>`
// (gitGraphAst.ts's commit), and the oracle seeds Math.random per case, while STM draws seven digits that depend only on
// the sequence number (GitData.GeneratedId). sameGeneratedIds rewrites those seven digits to fixedDigits in an SVG, so
// both sides draw the same label text over their own label background. mermaid.js's other random ids are element ids,
// which it does not draw.

export const fixedDigits = '0000000'

// The words and strings of one line of a gitGraph, up to a %% comment. A string is { string } with its quotes removed.
function tokens(line) {
	const out = []
	let i = 0
	while (i < line.length) {
		const c = line[i]
		if (c === ' ' || c === '\t') {
			i++
		} else if (c === '%' && line[i + 1] === '%') {
			break
		} else if (c === '"' || c === "'") {
			const end = line.indexOf(c, i + 1)
			const stop = end < 0 ? line.length : end
			out.push({ string: line.slice(i + 1, stop) })
			i = stop + 1
		} else {
			let j = i
			while (j < line.length && !' \t"\''.includes(line[j])) j++
			out.push(line.slice(i, j))
			i = j
		}
	}
	return out
}

// From a gitGraph source, the sequence numbers of the commits whose labels show a generated id, and the ids the source
// gives. Each commit, merge and cherry-pick takes the next sequence number. Only a commit without a non-empty id draws
// a generated id: a merge draws only an id it is given, and a cherry-pick draws none (gitGraphRenderer.ts's
// drawCommitLabel).
export function generatedCommits(source) {
	let text = source.replace(/\r\n?/g, '\n')
	const front = /^\s*---[ \t]*\n[\s\S]*?\n---[ \t]*(\n|$)/.exec(text)
	if (front) text = text.slice(front[0].length)
	text = text.replace(/accDescr\s*\{[\s\S]*?\}/g, '')
	const seqs = new Set()
	const given = new Set()
	let seq = 0
	for (const line of text.split('\n')) {
		const words = tokens(line)
		const keyword = words[0]
		if (keyword !== 'commit' && keyword !== 'merge' && keyword !== 'cherry-pick') continue
		let id = ''
		for (let i = 1; i < words.length - 1; i++) {
			if (words[i] === 'id:' && typeof words[i + 1] === 'object') id = words[i + 1].string
		}
		if (keyword === 'commit' && id === '') seqs.add(seq)
		if (keyword !== 'cherry-pick' && id !== '') given.add(id)
		seq++
	}
	return { seqs, given }
}

const commitLabel = /(<text\b[^>]*\bclass="(?:[^"]*\s)?commit-label(?:\s[^"]*)?"[^>]*>\s*)(\d+)-([0-9a-f]{7})(\s*<\/text>)/g

// An SVG of a case of a type with the digits of each generated id it draws set to fixedDigits. A label is generated
// when the source's commit of its sequence number has no id and the source gives no commit its text.
export function sameGeneratedIds(type, source, svg) {
	if (type !== 'git' || svg === undefined) return svg
	const { seqs, given } = generatedCommits(source)
	if (!seqs.size) return svg
	return svg.replace(commitLabel, (all, open, seq, digits, close) =>
		seqs.has(Number(seq)) && !given.has(`${seq}-${digits}`) ? `${open}${seq}-${fixedDigits}${close}` : all)
}
