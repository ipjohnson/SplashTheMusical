import DefaultTheme from 'vitepress/theme'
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

export default {
	extends: DefaultTheme,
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
