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
			List<MockupState> t20092_l = document.states;
			int t20093_n = t20092_l.length;
			for (int t20094_i = 0; t20094_i < t20093_n; t20094_i++) {
				MockupState state = t20092_l[t20094_i];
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
		List<MockupFrame> t20095_l = layout.frames;
		int t20096_n = t20095_l.length;
		for (int t20097_i = 0; t20097_i < t20096_n; t20097_i++) {
			MockupFrame frame = t20095_l[t20097_i];
			{
				MockupState? named = null;
				int state = ((named = frame.state) != null) ? ListMembers.findIndex<MockupState>(document.states, (MockupState t20099_e) => t20099_e == named!) : 0;
				int words = 0;
				void visit(MockupNode node, double originX, double originY) {
					if (node.box.hidden || (node.run >= 0)) {
						return;
					}
					(double, double) t20100_t = (node.element == null) ? (originX, originY) : MockupRenderer.origin(node, originX, originY);
					double x = t20100_t.$1;
					double y = t20100_t.$2;
					MockupElement? element = null;
					if ((element = node.element) != null) {
						int? kind = MockupWalk.kindOf(element!);
						if (kind == null) {
							words += MockupWalk.words(MockupAnimation.ownText(element!));
						} else {
							ScopeElement? scoped = null;
							if ((scoped = scope.find(MockupAnimation.idOf(node, frame.prefix))) != null) {
								PwtBox box = node.box;
								ScreenControl t20103_new = ScreenControl(scoped!, kind!, MockupWalk.valueOf(element!, kind!), math.max(0, state), x + (box.boxWidth / 2.0), y + (box.boxHeight / 2.0), box.boxWidth, words);
								t20103_new.password = element!.type == "password";
								t20103_new.primary = element!.classes.contains("primary");
								t20103_new.disabled = element!.classes.contains("disabled");
								t20103_new.placeholder = !((element!.placeholder ?? "").isEmpty);
								controls.add(t20103_new);
							}
						}
						if (element!.tag == "select") {
							return;
						}
					}
					List<MockupNode> t20104_l = node.children;
					int t20105_n = t20104_l.length;
					for (int t20106_i = 0; t20106_i < t20105_n; t20106_i++) {
						MockupNode child = t20104_l[t20106_i];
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
				int? t20110_p;
				if ((((((t20110_p = MockupWalk.kindOf(element)) != null) && (t20110_p! == 0)) || ((t20110_p != null) && (t20110_p! == 1))) && (!((element.value ?? "").isEmpty))) && (!element.classes.contains("disabled"))) {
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
		String t20111_s;
		return (((t20111_s = element.tag) == "input") && element.isToggle) ? 2 : ((t20111_s == "input") ? 0 : ((t20111_s == "textarea") ? 1 : ((t20111_s == "select") ? 3 : ((t20111_s == "button") ? 4 : ((t20111_s == "a") ? 5 : null)))));
	}

	static String? valueOf(MockupElement element, int kind) {
		return ((kind == 0) || (kind == 1)) ? (((element.value ?? "").isEmpty) ? null : element.value!) : ((kind == 2) ? (element.checked_ ? "on" : null) : (((kind == 3) && ((!((element.value ?? "").isEmpty)) || element.children.any((MockupElement option) => option.selected))) ? MockupRenderer.shownText(element) : null));
	}

	static int words(String text) {
		int count = 0;
		bool inWord = false;
		String t20112_l = text;
		int t20113_n = t20112_l.length;
		for (int t20114_i = 0; t20114_i < t20113_n; t20114_i++) {
			int c = t20112_l.codeUnitAt(t20114_i);
			{
				bool letter = !CharIsWhiteSpace.isWhiteSpace(c);
				count += (letter && (!inWord)) ? 1 : 0;
				inWord = letter;
			}
		}
		return count;
	}
}
