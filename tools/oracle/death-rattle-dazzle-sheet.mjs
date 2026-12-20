// Writes a PNG of each case of a page of mise run death-rattle-dazzle-sheet, as DreadSheet in
// tests/SplashTheMusical.Conformance/DeathRattleDazzle writes it.
//
//   node tools/oracle/death-rattle-dazzle-sheet.mjs <page.html> <png folder>
//
// Each <section data-case="<case>"> of the page is drawn in Chromium at two pixels per CSS pixel and written to
// <png folder>/<case>.png, so a case such as flowchart/basic goes to <png folder>/flowchart/basic.png.
import fs from 'node:fs'
import path from 'node:path'
import { pathToFileURL } from 'node:url'
import puppeteer from 'puppeteer'

const [pagePath, folder] = process.argv.slice(2)
if (!pagePath || !folder) {
	console.error('usage: node tools/oracle/death-rattle-dazzle-sheet.mjs <page.html> <png folder>')
	process.exit(2)
}

const browser = await puppeteer.launch({ headless: 'shell' })
try {
	const page = await browser.newPage()
	await page.setViewport({ width: 2000, height: 1200, deviceScaleFactor: 2 })
	await page.goto(pathToFileURL(path.resolve(pagePath)).href, { waitUntil: 'load' })
	await page.evaluate(() => Promise.all([...document.images].map(image => image.decode().catch(() => {}))))
	const sections = await page.$$('section[data-case]')
	for (const section of sections) {
		const name = await section.evaluate(element => element.dataset.case)
		const file = path.join(folder, name + '.png')
		fs.mkdirSync(path.dirname(file), { recursive: true })
		await section.screenshot({ path: file })
	}
	console.log(`wrote ${sections.length} PNGs to ${folder}`)
} finally {
	await browser.close()
}
