// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CompiledSelector {
	late final List<CssCompound?> compounds;
	late final Uint16List combinators;
	bool isRoot = false;
	int specificity = 0;

	CompiledSelector(List<CssCompound?> compounds, Uint16List combinators, bool isRoot) {
		this.compounds = compounds;
		this.combinators = combinators;
		this.isRoot = isRoot;
		int specificity = 65536;
		List<CssCompound?> t20923_a = compounds;
		int t20924_o = 0;
		int t20925_n = compounds.length;
		for (int t20926_i = 0; t20926_i < t20925_n; t20926_i++) {
			CssCompound compound = t20923_a[t20924_o + t20926_i]!;
			{
				specificity += compound.specificity;
			}
		}
		this.specificity = specificity;
	}

	CssCompound? get subject {
		return this.isRoot ? null : this.compounds[this.compounds.length - 1]!;
	}

	static CompiledSelector compile(CssSelector selector) {
		if (selector.isRoot) {
			return CompiledSelector(<CssCompound?>[], Uint16List.fromList([]), true);
		}
		String text = selector.text;
		List<CssCompound> compounds = <CssCompound>[];
		List<int> combinators = <int>[];
		Int32List at = Int32List(1);
		at[0] = 0;
		while (true) {
			compounds.add(CompiledSelector.readCompound(text, at, false));
			int spaces = at[0];
			CompiledSelector.skipSpaces(text, at);
			if (at[0] == text.length) {
				break;
			}
			int t20927_p;
			int combinator = ((((t20927_p = text.codeUnitAt(at[0])) == 62) || (t20927_p == 43)) || (t20927_p == 126)) ? text.codeUnitAt(at[0]++) : ((at[0] > spaces) ? 32 : (throw CompiledSelector.unsupported(text)));
			CompiledSelector.skipSpaces(text, at);
			combinators.add(combinator);
		}
		return CompiledSelector(List<CssCompound?>.of(<CssCompound?>[...compounds], growable: false), ListMembers.toCharArray(<int>[...combinators]), false);
	}

	bool matchesCssElement(CssElement element) {
		return this.isRoot ? (element.parent == null) : this.matchesIntCssElement(this.compounds.length - 1, element);
	}

	bool matchesIntCssElement(int index, CssElement element) {
		if ((element.parent == null) || (!this.compounds[index]!.matches(element))) {
			return false;
		}
		if (index == 0) {
			return true;
		}
		int t20928_s = this.combinators[index - 1];
		if (t20928_s == 62) {
			CssElement? parent = null;
			return ((parent = element.parent!) != null) && this.matchesIntCssElement(index - 1, parent!);
		} else if (t20928_s == 43) {
			CssElement? previous = null;
			return ((previous = element.previousSibling(1)) != null) && this.matchesIntCssElement(index - 1, previous!);
		} else if (t20928_s == 126) {
			CssElement? sibling = null;
			for (int steps = 1; (sibling = element.previousSibling(steps)) != null; steps++) {
				if (this.matchesIntCssElement(index - 1, sibling!)) {
					return true;
				}
			}
			return false;
		} else {
			for (CssElement? ancestor = element.parent!; ancestor != null; ancestor = ancestor!.parent) {
				if (this.matchesIntCssElement(index - 1, ancestor!)) {
					return true;
				}
			}
			return false;
		}
	}

	static CssCompound readCompound(String text, Int32List at, bool negated) {
		String? type = null;
		List<String>? ids = null;
		List<String>? svgIdSuffixes = null;
		List<String>? classes = null;
		List<(String, int, String?)>? attributes = null;
		List<CssCompound>? negations = null;
		List<(int, int)>? nth = null;
		bool never = false;
		int start = at[0];
		if ((at[0] < text.length) && (text.codeUnitAt(at[0]) == 42)) {
			at[0]++;
		} else if ((at[0] < text.length) && CssText.isNameChar(text.codeUnitAt(at[0]))) {
			type = CompiledSelector.readName(text, at);
		}
		while (at[0] < text.length) {
			int c = text.codeUnitAt(at[0]);
			if (c == 46) {
				at[0]++;
				(classes = classes ?? (<String>[])).add(CompiledSelector.readName(text, at));
			} else if (c == 35) {
				at[0]++;
				if ((at[0] < text.length) && (text.codeUnitAt(at[0]) == "\u0001".codeUnitAt(0))) {
					at[0]++;
					(svgIdSuffixes = svgIdSuffixes ?? (<String>[])).add(CompiledSelector.readName(text, at));
				} else {
					(ids = ids ?? (<String>[])).add(CompiledSelector.readName(text, at));
				}
			} else if ((c == 91) && (!negated)) {
				int end = text.indexOf(String.fromCharCode(93), at[0]);
				(attributes = attributes ?? (<(String, int, String?)>[])).add(CompiledSelector.readAttribute(chars(text), at[0] + 1, (end - at[0]) - 1));
				at[0] = end + 1;
			} else if ((c == 58) && (!negated)) {
				at[0]++;
				String name = CompiledSelector.readName(text, at);
				if (name == "root") {
					never = true;
				} else if (name == "first-of-type") {
					(nth = nth ?? (<(int, int)>[])).add((0, 1));
				} else if ((((name == "not") || (name == "nth-of-type")) && (at[0] < text.length)) && (text.codeUnitAt(at[0]) == 40)) {
					int end = text.indexOf(String.fromCharCode(41), at[0]);
					String argument = text.substring(at[0] + 1, end);
					if (name == "not") {
						Int32List inner = Int32List(1);
						inner[0] = 0;
						CssCompound negation = CompiledSelector.readCompound(argument, inner, true);
						if (inner[0] != argument.length) {
							throw CompiledSelector.unsupported(text);
						}
						(negations = negations ?? (<CssCompound>[])).add(negation);
					} else {
						(nth = nth ?? (<(int, int)>[])).add(CompiledSelector.readNth(argument) ?? (throw CompiledSelector.unsupported(text)));
					}
					at[0] = end + 1;
				} else {
					throw CompiledSelector.unsupported(text);
				}
			} else {
				break;
			}
		}
		if (at[0] == start) {
			throw CompiledSelector.unsupported(text);
		}
		CssCompound t20932_new = CssCompound();
		t20932_new.type = type;
		t20932_new.ids = (ids == null) ? (<String?>[]) : (List<String?>.of(<String?>[...ids!], growable: false));
		t20932_new.svgIdSuffixes = (svgIdSuffixes == null) ? (<String?>[]) : (List<String?>.of(<String?>[...svgIdSuffixes!], growable: false));
		t20932_new.classes = (classes == null) ? (<String?>[]) : (List<String?>.of(<String?>[...classes!], growable: false));
		t20932_new.attributes = (attributes == null) ? (<(String, int, String?)?>[]) : (List<(String, int, String?)?>.of(<(String, int, String?)?>[...attributes!], growable: false));
		t20932_new.negations = (negations == null) ? (<CssCompound?>[]) : (List<CssCompound?>.of(<CssCompound?>[...negations!], growable: false));
		t20932_new.nthOfType = (nth == null) ? (<(int, int)?>[]) : (List<(int, int)?>.of(<(int, int)?>[...nth!], growable: false));
		t20932_new.never = never;
		return t20932_new;
	}

	static String readName(String text, Int32List at) {
		int start = at[0];
		while ((at[0] < text.length) && CssText.isNameChar(text.codeUnitAt(at[0]))) {
			at[0]++;
		}
		return (at[0] > start) ? text.substring(start, at[0]) : (throw CompiledSelector.unsupported(text));
	}

	static (String, int, String?) readAttribute(Uint16List attribute_a, int attribute_o, int attribute_n) {
		int equals = SpanIndexOf.indexOfCharSpanChar(attribute_a, attribute_o, attribute_n, 61);
		if (equals < 0) {
			return (String.fromCharCodes(attribute_a, attribute_o, attribute_o + attribute_n), 0, null);
		}
		bool suffix = (equals > 0) && (attribute_a[attribute_o + (equals - 1)] == 36);
		int t20933_s = suffix ? (equals - 1) : equals;
		Uint16List name_a = attribute_a;
		int name_o = attribute_o;
		int name_n = t20933_s;
		return (String.fromCharCodes(name_a, name_o, name_o + name_n), suffix ? 36 : 61, String.fromCharCodes(attribute_a, attribute_o + (equals + 2), (attribute_o + (equals + 2)) + ((attribute_n - 1) - (equals + 2))));
	}

	static (int, int)? readNth(String argument) {
		int n = argument.indexOf(String.fromCharCode(110));
		if (n < 0) {
			Int32List only = Int32List(1);
			return IntParse.tryParseStringIntOutInt(argument, 4, only) ? (0, only[0]) : null;
		}
		String before = argument.substring(0, n);
		String after = argument.substring(n + 1, argument.length);
		Int32List a = Int32List(1);
		if ((before == "") || (before == "+")) {
			a[0] = 1;
		} else if (before == "-") {
			a[0] = -1;
		} else if (!IntParse.tryParseStringIntOutInt(before, 4, a)) {
			return null;
		}
		if (after.length == 0) {
			return (a[0], 0);
		}
		Int32List b = Int32List(1);
		int t20934_p;
		return ((((t20934_p = after.codeUnitAt(0)) == 43) || (t20934_p == 45)) && IntParse.tryParseStringIntOutInt(after, 4, b)) ? (a[0], b[0]) : null;
	}

	static void skipSpaces(String text, Int32List at) {
		while ((at[0] < text.length) && CssText.isWhitespace(text.codeUnitAt(at[0]))) {
			at[0]++;
		}
	}

	static ArgumentError unsupported(String text) {
		return ArgumentError("ArgumentException");
	}
}
