// The few statistics the analysis reports. None of them fits a weight.

// Wilson's 95% interval of a share k of n.
export function wilson(k, n) {
	if (n === 0) return [0, 1]
	const z = 1.96, p = k / n
	const mid = (p + z * z / (2 * n)) / (1 + z * z / n)
	const half = z * Math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
	return [Math.max(0, mid - half), Math.min(1, mid + half)]
}

// The two-sided exact sign test: the chance of a split at least this uneven when each side is as likely.
export function signTest(k, n) {
	if (n === 0) return 1
	const lo = Math.min(k, n - k)
	let c = 1, sum = 0
	for (let i = 0; i <= lo; i++) {
		sum += c
		c = c * (n - i) / (i + 1)
	}
	return Math.min(1, 2 * sum / 2 ** n)
}

export const pct = (k, n) => n ? `${Math.round(100 * k / n)}%` : '-'
export const range = (k, n) => {
	const [lo, hi] = wilson(k, n)
	return `${Math.round(lo * 100)}-${Math.round(hi * 100)}%`
}

// Under this many picks a share is reported with the words "not enough picks".
export const Enough = 20
