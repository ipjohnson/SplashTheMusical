// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupWalk {
	static const String PointerId = "pointer";

	static String ringId(String controlId) {
		return "${controlId}~ring-0";
	}

	static bool isControl(String tag) {
		return ((((tag == "input") || (tag == "select")) || (tag == "textarea")) || (tag == "button")) || (tag == "a");
	}

	static ScreenWalk of(MockupDocument document, AnimationScope scope, ResourceLimits limits) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (scope == null) {
			throw ArgumentError("ArgumentNullException: scope");
		}
		Set<String>? names = null;
		if (document.states.length > 0) {
			names = <String>{};
			List<MockupState> t20816_l = document.states;
			int t20817_n = t20816_l.length;
			for (int t20818_i = 0; t20818_i < t20817_n; t20818_i++) {
				MockupState state = t20816_l[t20818_i];
				{
					names!.add(state.name);
				}
			}
		}
		MockupRenderContext context = MockupRenderContext(Checkpoint.start(limits, CancellationToken.none), TextMeasurer.default_, "stm", null, null);
		context.limits = limits;
		context.shown = names;
		MockupLayout layout = MockupLayoutStep.run(document, context);
		List<ScreenControl> controls = <ScreenControl>[];
		List<MockupFrame> t20819_l = layout.frames;
		int t20820_n = t20819_l.length;
		for (int t20821_i = 0; t20821_i < t20820_n; t20821_i++) {
			MockupFrame frame = t20819_l[t20821_i];
			{
				MockupState? named = null;
				int state = ((named = frame.state) != null) ? ListMembers.findIndex<MockupState>(document.states, (MockupState t20823_e) => t20823_e == named!) : 0;
				int words = 0;
				void visit(MockupNode node, double originX, double originY) {
					if (node.box.hidden || (node.run >= 0)) {
						return;
					}
					(double, double) t20824_t = (node.element == null) ? (originX, originY) : MockupRenderer.origin(node, originX, originY);
					double x = t20824_t.$1;
					double y = t20824_t.$2;
					MockupElement? element = null;
					if ((element = node.element) != null) {
						int? kind = MockupWalk.kindOf(element!);
						if (kind == null) {
							words += MockupWalk.words(MockupAnimation.ownText(element!));
						} else {
							ScopeElement? scoped = null;
							if ((scoped = scope.find(MockupAnimation.idOf(node, frame.prefix))) != null) {
								PwtBox box = node.box;
								ScreenControl t20827_new = ScreenControl(scoped!, kind!, MockupWalk.valueOf(element!, kind!), math.max(0, state), x + (box.boxWidth / 2.0), y + (box.boxHeight / 2.0), box.boxWidth, words);
								t20827_new.password = element!.type == "password";
								t20827_new.primary = element!.classes.contains("primary");
								t20827_new.disabled = element!.classes.contains("disabled");
								t20827_new.placeholder = !((element!.placeholder ?? "").isEmpty);
								controls.add(t20827_new);
							}
						}
						if (element!.tag == "select") {
							return;
						}
					}
					List<MockupNode> t20828_l = node.children;
					int t20829_n = t20828_l.length;
					for (int t20830_i = 0; t20830_i < t20829_n; t20830_i++) {
						MockupNode child = t20828_l[t20830_i];
						{
							visit(child, x, y);
						}
					}
				}
				visit(frame.root, 0.0, 0.0);
			}
		}
		return ScreenWalk(controls, layout.canvasWidth, layout.canvasHeight);
	}

	static bool types(MockupDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		String? slug = (document.states.length > 0) ? document.states[0].slug : null;
		bool any(List<MockupElement> children, MockupElement? parent) {
			for (int i = 0; i < children.length; i++) {
				MockupElement element = children[i];
				List<String>? shown = null;
				if (((((slug != null) && ((shown = element.in_) != null)) && (!shown!.contains(slug!))) || ((element.tag == "dialog") && (!element.open))) || ((((parent != null) && (parent!.tag == "details")) && (parent!.open == false)) && (i > 0))) {
					continue;
				}
				int? t20834_p;
				if ((((((t20834_p = MockupWalk.kindOf(element)) != null) && (t20834_p! == 0)) || ((t20834_p != null) && (t20834_p! == 1))) && (!((element.value ?? "").isEmpty))) && (!element.classes.contains("disabled"))) {
					return true;
				}
				if ((element.tag != "select") && any(element.children, element)) {
					return true;
				}
			}
			return false;
		}
		return any(document.drawn, null);
	}

	static int? kindOf(MockupElement element) {
		String t20835_s;
		return (((t20835_s = element.tag) == "input") && element.isToggle) ? 2 : ((t20835_s == "input") ? 0 : ((t20835_s == "textarea") ? 1 : ((t20835_s == "select") ? 3 : ((t20835_s == "button") ? 4 : ((t20835_s == "a") ? 5 : null)))));
	}

	static String? valueOf(MockupElement element, int kind) {
		return ((kind == 0) || (kind == 1)) ? (((element.value ?? "").isEmpty) ? null : element.value!) : ((kind == 2) ? (element.checked_ ? "on" : null) : (((kind == 3) && ((!((element.value ?? "").isEmpty)) || element.children.any((MockupElement option) => option.selected))) ? MockupRenderer.shownText(element) : null));
	}

	static int words(String text) {
		int count = 0;
		bool inWord = false;
		String t20836_l = text;
		int t20837_n = t20836_l.length;
		for (int t20838_i = 0; t20838_i < t20837_n; t20838_i++) {
			int c = t20836_l.codeUnitAt(t20838_i);
			{
				bool letter = !CharIsWhiteSpace.isWhiteSpace(c);
				count += (letter && (!inWord)) ? 1 : 0;
				inWord = letter;
			}
		}
		return count;
	}
}
