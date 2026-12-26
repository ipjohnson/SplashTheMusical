// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupSelector {
	static final List<String?> Moments = MockupSelector.buildMoments();
	static final List<(String, String)?> Forms = MockupSelector.buildForms();
	final List<MockupCompound> compounds = <MockupCompound>[];
	bool hasScope = false;
	String? moment = null;
	int specificity = 0;
	String text = "";
	int line = 0;
	int column = 0;

	static List<String?> buildMoments() {
		return <String?>["hover", "focus", "focus-visible", "active", "visited"];
	}

	static List<(String, String)?> buildForms() {
		return <(String, String)?>[("A tag, a .class and an #id, and any compound of them", "td  .card  #main  button.primary"), ("A descendant, and a child with '>'", ".board .card  .toolbar > button"), ("A list of selectors, separated by commas", ".card, .panel"), (":root, the canvas, which carries the class of the state", ":root.state-empty .note"), (":scope, in a component's style, the root of each use", ":scope.selected  .state-empty :scope h3"), (":first-child, :last-child, :nth-child(odd) and :nth-child(even)", "tr:nth-child(even) td"), (":not() of one compound selector", ".item:not(.selected)"), ("An input's [type=...], of the types the attribute type takes, and [checked]", "input[type=checkbox][checked]"), ("${MockupSelector.momentList()}: they match nothing", "button:hover")];
	}

	static String momentList() {
		List<String?> names = List<String?>.filled(MockupSelector.Moments.length, null);
		for (int i = 0; i < names.length; i++) {
			names[i] = ":${MockupSelector.Moments[i]!}";
		}
		return MockupProblems.list(names, 0, names.length, "and");
	}

	bool matchesMockupNode(MockupNode node) {
		return this.matchesIntMockupNodeMockupNode(this.compounds.length - 1, node, null);
	}

	bool matchesMockupNodeMockupNode(MockupNode node, MockupNode scope) {
		return this.matchesIntMockupNodeMockupNode(this.compounds.length - 1, node, scope);
	}

	bool matchesIntMockupNodeMockupNode(int index, MockupNode node, MockupNode? scope) {
		bool under = (scope != null) && (!this.hasScope);
		if ((under && (identical(node, scope))) || (!this.compounds[index].matches(node, scope))) {
			return false;
		}
		if (index == 0) {
			return true;
		}
		for (MockupNode? up = node.parent; (up != null) && (!(under && (identical(up!, scope)))); up = up!.parent) {
			if (this.matchesIntMockupNodeMockupNode(index - 1, up!, scope)) {
				return true;
			}
			if (this.compounds[index].child) {
				return false;
			}
		}
		return false;
	}

	static bool tryParse(Uint16List text_a, int text_o, int text_n, List<MockupSelector?> selector, List<String?> error, String? component) {
		selector[0] = MockupSelector();
		error[0] = "";
		Int32List at = Int32List(1);
		at[0] = 0;
		bool child = false;
		while (true) {
			while ((at[0] < text_n) && CssText.isWhitespace(text_a[text_o + at[0]])) {
				at[0]++;
			}
			if ((at[0] < text_n) && (text_a[text_o + at[0]] == 62)) {
				if (child || (selector[0]!.compounds.length == 0)) {
					error[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a selector. '>' stands between two selectors.";
					return false;
				}
				child = true;
				at[0]++;
				continue;
			}
			if (at[0] >= text_n) {
				break;
			}
			MockupCompound compound = MockupCompound();
			compound.child = child;
			Int32List specificity = Int32List(1);
			specificity[0] = 0;
			if (!MockupSelector.readCompound(text_a, text_o, text_n, at, compound, specificity, component, error)) {
				return false;
			}
			selector[0]!.hasScope |= compound.scope || compound.not.any((MockupCompound not) => not.scope);
			selector[0]!.compounds.add(compound);
			selector[0]!.specificity += specificity[0];
			selector[0]!.moment = selector[0]!.moment ?? compound.moment;
			child = false;
		}
		if ((selector[0]!.compounds.length == 0) || child) {
			error[0] = (text_n == 0) ? "A rule needs a selector before its '{'." : "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a selector. '>' stands between two selectors.";
			return false;
		}
		return true;
	}

	static bool readCompound(Uint16List text_a, int text_o, int text_n, Int32List at, MockupCompound compound, Int32List specificity, String? component, List<String?> error) {
		error[0] = "";
		int start = at[0];
		while ((((at[0] < text_n) && (!CssText.isWhitespace(text_a[text_o + at[0]]))) && (text_a[text_o + at[0]] != 62)) && (text_a[text_o + at[0]] != 41)) {
			int mark = text_a[text_o + at[0]];
			if ((mark == 46) || (mark == 35)) {
				int name_p = MockupSelector.name(text_a, text_o, text_n, at[0] + 1);
				Uint16List name_a = text_a;
				int name_o = name_p ~/ 67108864;
				int name_n = name_p % 67108864;
				if ((name_n == 0) || ((mark == 35) && (compound.id != null))) {
					error[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a selector. A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.";
					return false;
				}
				if (mark == 46) {
					compound.classes.add(String.fromCharCodes(name_a, name_o, name_o + name_n));
					specificity[0] += 256;
				} else {
					compound.id = String.fromCharCodes(name_a, name_o, name_o + name_n);
					specificity[0] += 65536;
				}
				at[0] += 1 + name_n;
			} else if (mark == 91) {
				int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at[0], text_n - at[0], 93);
				if ((close < 0) || (!MockupSelector.readAttribute(text_a, text_o + (at[0] + 1), close - 1, compound, error))) {
					error[0] = (error[0]!.length > 0) ? error[0]! : "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' has a '[' without its ']'.";
					return false;
				}
				specificity[0] += 256;
				at[0] += close + 1;
			} else if (mark == 58) {
				int name_p = MockupSelector.name(text_a, text_o, text_n, at[0] + 1);
				Uint16List name_a = text_a;
				int name_o = name_p ~/ 67108864;
				int name_n = name_p % 67108864;
				at[0] += 1 + name_n;
				specificity[0] += 256;
				if (CharSpan.isText(name_a, name_o, name_n, "not") || CharSpan.isText(name_a, name_o, name_n, "nth-child")) {
					int close = ((at[0] < text_n) && (text_a[text_o + at[0]] == 40)) ? SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at[0], text_n - at[0], 41) : (-1);
					if (close < 0) {
						error[0] = "':${String.fromCharCodes(name_a, name_o, name_o + name_n)}' needs its argument in parentheses.";
						return false;
					}
					int t20736_p = CharSpan.trimCharSpan(text_a, text_o + (at[0] + 1), close - 1);
					int t20737_o = t20736_p ~/ 67108864;
					int t20738_n = t20736_p % 67108864;
					Uint16List argument_a = text_a;
					int argument_o = t20737_o;
					int argument_n = t20738_n;
					at[0] += close + 1;
					if (CharSpan.isText(name_a, name_o, name_n, "nth-child")) {
						compound.nth = CharSpan.isText(argument_a, argument_o, argument_n, "odd") ? 1 : (CharSpan.isText(argument_a, argument_o, argument_n, "even") ? 2 : 0);
						if (compound.nth == 0) {
							error[0] = "':nth-child(${String.fromCharCodes(argument_a, argument_o, argument_o + argument_n)})' is not supported. Write :nth-child(odd) or :nth-child(even).";
							return false;
						}
					} else {
						MockupCompound inner = MockupCompound();
						Int32List innerAt = Int32List(1);
						innerAt[0] = 0;
						Int32List innerSpecificity = Int32List(1);
						innerSpecificity[0] = 0;
						if (((argument_n == 0) || (!MockupSelector.readCompound(argument_a, argument_o, argument_n, innerAt, inner, innerSpecificity, component, error))) || (innerAt[0] != argument_n)) {
							error[0] = "':not(${String.fromCharCodes(argument_a, argument_o, argument_o + argument_n)})' is not supported. :not() takes one compound selector, such as :not(.selected).";
							return false;
						}
						compound.not.add(inner);
						specificity[0] += innerSpecificity[0] - 256;
					}
				} else if (CharSpan.isText(name_a, name_o, name_n, "root")) {
					compound.root = true;
				} else if (CharSpan.isText(name_a, name_o, name_n, "first-child")) {
					compound.firstChild = true;
				} else if (CharSpan.isText(name_a, name_o, name_n, "last-child")) {
					compound.lastChild = true;
				} else if (ArrayIndexOf.indexOfStringArrayString(MockupSelector.Moments, String.fromCharCodes(name_a, name_o, name_o + name_n)) >= 0) {
					compound.moment = String.fromCharCodes(name_a, name_o, name_o + name_n);
				} else if (CharSpan.isText(name_a, name_o, name_n, "scope")) {
					if (component == null) {
						error[0] = "':scope' is the root of a component, so it is only for a component's own style, such as ':scope { gap: 8px }' in the 'style' under 'components:' and 'PlanCard:'.";
						return false;
					}
					compound.scope = true;
				} else {
					error[0] = "':${String.fromCharCodes(name_a, name_o, name_o + name_n)}' is not supported. A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.";
					return false;
				}
			} else if ((at[0] == start) && CssText.isNameChar(mark)) {
				int name_p = MockupSelector.name(text_a, text_o, text_n, at[0]);
				Uint16List name_a = text_a;
				int name_o = name_p ~/ 67108864;
				int name_n = name_p % 67108864;
				compound.tag = String.fromCharCodes(name_a, name_o, name_o + name_n);
				specificity[0] += 1;
				at[0] += name_n;
			} else {
				error[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a selector. A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.";
				return false;
			}
		}
		if (at[0] == start) {
			error[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a selector. A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.";
			return false;
		}
		return true;
	}

	static bool readAttribute(Uint16List inner_a, int inner_o, int inner_n, MockupCompound compound, List<String?> error) {
		error[0] = "";
		int equals = SpanIndexOf.indexOfCharSpanChar(inner_a, inner_o, inner_n, 61);
		int t20739_p = CharSpan.trimCharSpan(inner_a, inner_o, (equals < 0) ? inner_n : equals);
		int t20740_o = t20739_p ~/ 67108864;
		int t20741_n = t20739_p % 67108864;
		Uint16List name_a = inner_a;
		int name_o = t20740_o;
		int name_n = t20741_n;
		Uint16List t20745_a;
		int t20746_o;
		int t20747_n;
		if (equals < 0) {
			t20745_a = emptyU16;
			t20746_o = 0;
			t20747_n = 0;
		} else {
			int t20742_p = CharSpan.trimCharSpan(inner_a, inner_o + (equals + 1), inner_n - (equals + 1));
			int t20743_o = t20742_p ~/ 67108864;
			int t20744_n = t20742_p % 67108864;
			t20745_a = inner_a;
			t20746_o = t20743_o;
			t20747_n = t20744_n;
		}
		Uint16List value_a = t20745_a;
		int value_o = t20746_o;
		int value_n = t20747_n;
		int t20748_p = 0;
		if (((value_n >= 2) && (((t20748_p = value_a[value_o]) == 34) || (t20748_p == 39))) && (value_a[value_o + (value_n - 1)] == value_a[value_o])) {
			int t20749_o = value_o + 1;
			int t20750_n = (value_n - 1) - 1;
			value_a = value_a;
			value_o = t20749_o;
			value_n = t20750_n;
		}
		if (CharSpan.isText(name_a, name_o, name_n, "checked") && (equals < 0)) {
			compound.attributes.add(("checked", null));
			return true;
		}
		if (CharSpan.isText(name_a, name_o, name_n, "type") && MockupElement.isInputType(String.fromCharCodes(value_a, value_o, value_o + value_n))) {
			compound.attributes.add(("type", String.fromCharCodes(value_a, value_o, value_o + value_n)));
			return true;
		}
		error[0] = "'[${String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)}]' is not supported. An attribute selector is [checked] or [type=...] with an input's type, such as [type=checkbox].";
		return false;
	}

	static int name(Uint16List text_a, int text_o, int text_n, int start) {
		int end = start;
		while ((end < text_n) && CssText.isNameChar(text_a[text_o + end])) {
			end++;
		}
		return (text_o + start) * 67108864 + (end - start);
	}
}
