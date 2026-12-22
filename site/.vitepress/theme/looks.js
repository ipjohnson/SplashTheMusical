// STM's looks in the order of StmLook.All, each with its StmLook.Background, which the SVG does not paint and the page
// paints behind it. SiteDiagramTests in tests/SplashTheMusical.Tests/Site holds this list to StmLook.
export const looks = [
	{ name: 'calm', background: '#f8fafc' },
	{ name: 'calm-dark', background: '#0f172a' },
	{ name: 'paper', background: '#fbf8f2' },
	{ name: 'paper-dark', background: '#1a1815' },
	{ name: 'soft', background: '#fbfaff' },
	{ name: 'soft-dark', background: '#17151f' },
	{ name: 'lift', background: '#f4f6fa' },
	{ name: 'studio', background: '#f5f5ff' },
	{ name: 'midnight', background: '#0b1020' },
	{ name: 'neon', background: '#07060d' },
]

export function lookBackground(name) {
	return looks.find(look => look.name === name)?.background ?? null
}
