import { withBase } from 'vitepress'

let loading

// The oracle draws and measures every text in Liberation Sans, and STM's width tables are that font's.
// scripts/playground.mjs copies it to public/playground/fonts. A page that shows STM's SVGs loads it once.
export function loadFont() {
	loading ??= Promise.all(
		[
			['Regular', 'normal', 'normal'],
			['Bold', 'bold', 'normal'],
			['Italic', 'normal', 'italic'],
			['BoldItalic', 'bold', 'italic'],
		].map(([file, weight, style]) =>
			new FontFace('Liberation Sans', `url(${withBase(`/playground/fonts/LiberationSans-${file}.ttf`)})`, { weight, style }).load()),
	).then(faces => {
		for (const face of faces) document.fonts.add(face)
	})
	return loading
}
