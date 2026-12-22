// The control bar's view of a <stm-diagram>: the members of AnimationController that AnimationBar.vue uses, over the
// element's controller and its stm-animationchange event.
export function attachDiagram(element) {
	const controller = element?.controller
	if (!controller?.animation) return null
	const listeners = new Set()
	const changed = () => {
		const state = (controller.animation && { ...controller.animation })
		for (const listener of listeners) listener(state)
	}
	element.addEventListener('stm-animationchange', changed)
	return {
		get state() {
			return (controller.animation && { ...controller.animation })
		},
		subscribe(listener) {
			listeners.add(listener)
			return () => listeners.delete(listener)
		},
		toggle: () => controller.toggle(),
		nextStep: () => controller.nextStep(),
		previousStep: () => controller.previousStep(),
		destroy() {
			element.removeEventListener('stm-animationchange', changed)
			listeners.clear()
		},
	}
}
