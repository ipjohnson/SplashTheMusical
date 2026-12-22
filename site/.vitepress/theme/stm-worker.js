// The Worker the site's <stm-diagram>s draw with: the core's diagram types and the mockup type, as the package's own
// worker serves them, with the site's looks beside StmLook's ten. site-looks.json holds them: splash in the home page's
// colours of home.css for dark pages, from StmLook.Neon's design, and splash-light in VitePress's light colours and
// brand indigo, from StmLook.Calm's. SiteDiagramTests makes each with ToLook, as this does, so a colour the look
// checks refuse fails the test before it stops every live diagram.
import { LookPaint, LookPalette, LookShadow, LookSheen, Mockup, StmLook } from 'splash-the-musical'
import { serveRenders } from 'splash-the-musical-viewer/worker'
import siteLooks from './site-looks.json'

function paint([fill, stroke]) {
	return new LookPaint().ofStringString(fill, stroke)
}

function design(look) {
	const palette = new LookPalette()
	for (const [key, value] of Object.entries(look.palette)) {
		palette[key] = Array.isArray(value) ? paint(value) : value
	}

	const made = StmLook[look.from].design.copy()
	made.name = look.name
	made.palette = palette
	made.dark = look.dark
	made.shadow = null
	made.sheen = null
	if (look.shadow) {
		const s = look.shadow
		made.shadow = new LookShadow(s.offsetX, s.offsetY, s.blur, s.color, s.opacity)
		made.shadow.activeColor = s.activeColor
		made.shadow.activeOpacity = s.activeOpacity
		made.shadow.activeBlur = s.activeBlur
	}
	if (look.sheen) {
		made.sheen = new LookSheen(look.sheen.top, look.sheen.bottom)
		made.sheen.color = look.sheen.color
		made.sheen.bottomColor = look.sheen.bottomColor
	}
	return made.toLook()
}

serveRenders({ modules: [Mockup.module], looks: siteLooks.map(design) })
