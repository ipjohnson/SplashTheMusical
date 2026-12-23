import { inBrowser, onContentUpdated } from 'vitepress'
import DefaultTheme from 'vitepress/theme'
import { watchCodeGroups } from './code-groups.js'
import CompareOverview from './CompareOverview.vue'
import CompareType from './CompareType.vue'
import CompareCase from './CompareCase.vue'
import Playground from './Playground.vue'
import AnimatedDiagram from './AnimatedDiagram.vue'
import LookDiagram from './LookDiagram.vue'
import StmDiagram from './StmDiagram.vue'
import './compare.css'
import './playground.css'
import './animation.css'
import './code-groups.css'

export default {
	extends: DefaultTheme,
	// VitePress sets its code-group handler up before the theme's setup, so this runs after its reset of each group in dev.
	setup() {
		if (inBrowser) {
			watchCodeGroups(window, onContentUpdated)
		}
	},
	enhanceApp({ app }) {
		app.component('CompareOverview', CompareOverview)
		app.component('CompareType', CompareType)
		app.component('CompareCase', CompareCase)
		app.component('Playground', Playground)
		app.component('AnimatedDiagram', AnimatedDiagram)
		app.component('LookDiagram', LookDiagram)
		app.component('StmDiagram', StmDiagram)
	},
}
