// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupCascade {
	final List<(MockupSelector, MockupRule, int)> _rules = <(MockupSelector, MockupRule, int)>[];
	final List<(int, int, MockupRule)> _matches = <(int, int, MockupRule)>[];
	final Set<MockupDeclaration> _approximated = <MockupDeclaration>{};
	late final void Function(MermaidDiagnostic) _report;
	int _sourceStart = 0;
	late final List<bool> _sourceMatched;
	final Set<MockupDeclaration> _seen = <MockupDeclaration>{};
	final List<(MockupDeclaration, String)> runApproximations = <(MockupDeclaration, String)>[];

	MockupCascade(MockupDocument document, void Function(MermaidDiagnostic)? report) {
		this._report = report ?? ((MermaidDiagnostic _) {
		});
		this.add(MockupPresets.tagRules);
		this.add(MockupPresets.rules(document.preset));
		this._sourceStart = this._rules.length;
		this.add(document.rules);
		this._sourceMatched = List<bool>.filled(this._rules.length - this._sourceStart, false);
		List<MockupRule> t19236_l = document.rules;
		int t19237_n = t19236_l.length;
		for (int t19238_i = 0; t19238_i < t19237_n; t19238_i++) {
			MockupRule rule = t19236_l[t19238_i];
			{
				List<MockupSelector> t19239_l = rule.selectors;
				int t19240_n = t19239_l.length;
				for (int t19241_i = 0; t19241_i < t19240_n; t19241_i++) {
					MockupSelector selector = t19239_l[t19241_i];
					{
						String? moment = null;
						if ((moment = selector.moment) != null) {
							this._report(MockupProblems.warning("Approximated", "'${selector.text}' matches no element, because a picture shows no :${moment!}.", selector.line, selector.column, 0));
						}
					}
				}
			}
		}
	}

	List<MockupSelector> unmatched() {
		List<MockupSelector> unmatched = <MockupSelector>[];
		for (int i = 0; i < this._sourceMatched.length; i++) {
			if ((!this._sourceMatched[i]) && (this._rules[this._sourceStart + i].$1.moment == null)) {
				unmatched.add(this._rules[this._sourceStart + i].$1);
			}
		}
		return unmatched;
	}

	MockupNode root(MockupDocument document, bool dark, MockupState? state, Map<String, String>? look) {
		Map<String, String> variables = MockupPresets.variables(document.preset, dark);
		if (look != null) {
			for (final MapEntry(key: name, value: value) in look!.entries) {
				{
					variables[name] = value;
				}
			}
		}
		MockupStyle style = MockupStyle();
		style.variables = variables;
		List<String> classes = dark ? (<String>["dark"]) : (<String>[]);
		if (state != null) {
			classes.add(state!.class_);
		}
		MockupNode root = MockupNode();
		root.style = style;
		root.classes = classes;
		this.compute(root, <MockupDeclaration>[]);
		this.addChildren(root, document.drawn, state);
		return root;
	}

	void add(List<MockupRule> rules) {
		List<MockupRule> t19244_l = rules;
		int t19245_n = t19244_l.length;
		for (int t19246_i = 0; t19246_i < t19245_n; t19246_i++) {
			MockupRule rule = t19244_l[t19246_i];
			{
				List<MockupSelector> t19247_l = rule.selectors;
				int t19248_n = t19247_l.length;
				for (int t19249_i = 0; t19249_i < t19248_n; t19249_i++) {
					MockupSelector selector = t19247_l[t19249_i];
					{
						this._rules.add((selector, rule, this._rules.length));
					}
				}
			}
		}
	}

	void addChildren(MockupNode parent, List<MockupElement> elements, MockupState? state) {
		for (int i = 0; i < elements.length; i++) {
			MockupElement element = elements[i];
			MockupNode node = MockupNode();
			node.element = element;
			node.parent = parent;
			node.classes = element.classes;
			node.index = i;
			node.siblings = elements.length;
			node.style = parent.style.inherit();
			this.compute(node, element.style);
			List<String>? shown = null;
			if (((state != null) && ((shown = element.in_) != null)) && (!shown!.contains(state!.slug))) {
				node.style.displayNone = true;
			}
			if (((element.tag == "dialog") && (!element.open)) || (((parent.tag == "details") && (!parent.element!.open)) && (i > 0))) {
				node.style.displayNone = true;
			}
			parent.children.add(node);
			List<MockupRun>? runs = null;
			if ((runs = element.runs) != null) {
				this.addRuns(node, runs!);
			}
			if (element.tag != "select") {
				this.addChildren(node, element.children, state);
			}
		}
	}

	void addRuns(MockupNode parent, List<MockupRun> runs) {
		int count = 0;
		List<MockupRun> t19252_l = runs;
		int t19253_n = t19252_l.length;
		for (int t19254_i = 0; t19254_i < t19253_n; t19254_i++) {
			MockupRun run = t19252_l[t19254_i];
			{
				count += (run.element == null) ? 0 : 1;
			}
		}
		List<MockupRun> t19255_l = runs;
		int t19256_n = t19255_l.length;
		for (int t19257_i = 0; t19257_i < t19256_n; t19257_i++) {
			MockupRun run = t19255_l[t19257_i];
			{
				MockupElement? element = null;
				if ((element = run.element) == null) {
					continue;
				}
				MockupNode node = MockupNode();
				node.element = element!;
				node.parent = parent;
				node.classes = element!.classes;
				node.index = parent.inlines.length;
				node.siblings = count;
				node.style = parent.style.inherit();
				node.isRun = true;
				this.compute(node, <MockupDeclaration>[]);
				parent.inlines.add(node);
				List<MockupRun>? inner = null;
				if ((inner = element!.runs) != null) {
					this.addRuns(node, inner!);
				}
			}
		}
	}

	static bool runTakes(String property, String value) {
		String t19260_p;
		return (((((((((((((((((((((((((((((((((((property == "color") || (property == "font-family")) || (property == "font-size")) || (property == "font-weight")) || (property == "font-style")) || (property == "text-decoration")) || (property == "background")) || (property == "background-color")) || (property == "line-height")) || (property == "box-sizing")) || (property == "width")) || (property == "height")) || (property == "min-width")) || (property == "min-height")) || (property == "max-width")) || (property == "max-height")) || (property == "flex")) || (property == "flex-grow")) || (property == "flex-shrink")) || (property == "flex-basis")) || (property == "flex-direction")) || (property == "flex-wrap")) || (property == "justify-content")) || (property == "align-items")) || (property == "align-self")) || (property == "gap")) || (property == "row-gap")) || (property == "column-gap")) || (property == "overflow")) || (property == "table-layout")) || (property == "text-align")) || (property == "text-overflow")) || (property == "list-style")) || (property == "list-style-type")) || (property == "z-index")) || (((((((((t19260_p = StringTrim.trimString(value)) == "0") || (t19260_p == "0px")) || (t19260_p == "none")) || (t19260_p == "normal")) || (t19260_p == "auto")) || (t19260_p == "static")) || (t19260_p == "visible")) || (t19260_p == "transparent"));
	}

	void compute(MockupNode node, List<MockupDeclaration> own) {
		this._matches.clear();
		List<(MockupSelector, MockupRule, int)> t19261_l = this._rules;
		int t19262_n = t19261_l.length;
		for (int t19263_i = 0; t19263_i < t19262_n; t19263_i++) {
			(MockupSelector, MockupRule, int) t19264_e = t19261_l[t19263_i];
			MockupSelector selector = t19264_e.$1;
			MockupRule rule = t19264_e.$2;
			int order = t19264_e.$3;
			{
				if (selector!.matchesMockupNode(node)) {
					if (order >= this._sourceStart) {
						this._sourceMatched[order - this._sourceStart] = true;
					}
					this._matches.add((selector!.specificity, order, rule!));
				}
			}
		}
		this._matches.sort(((int, int, MockupRule) a, (int, int, MockupRule) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
		MockupStyle style = node.style;
		bool copied = false;
		for (int pass = 0; pass < 3; pass++) {
			if ((pass == 2) && (node.parent == null)) {
				style.rootFontSize = style.fontSize;
			}
			bool custom = pass == 0;
			for (int i = 0; i <= this._matches.length; i++) {
				List<MockupDeclaration> t19265_l = (i < this._matches.length) ? this._matches[i].$3.declarations : own;
				int t19266_n = t19265_l.length;
				for (int t19267_i = 0; t19267_i < t19266_n; t19267_i++) {
					MockupDeclaration declaration = t19265_l[t19267_i];
					{
						if ((declaration.property.startsWith("--") != custom) || ((!custom) && ((declaration.property == "font-size") != (pass == 1)))) {
							continue;
						}
						String value = MockupCascade.substitute(declaration.value, style.variables, declaration);
						if (custom) {
							if (!copied) {
								style.variables = Map<String, String>.of(style.variables);
								copied = true;
							}
							style.variables[declaration.property] = value;
						} else {
							List<String?> approximated = List<String?>.filled(1, null);
							(String, String)? t19268_p;
							if ((t19268_p = MockupProperties.applyMockupStyleStringStringOutString(style, declaration.property, value, approximated)) != null) {
								throw MermaidParseException.ofMermaidDiagnostic(MockupProblems.error(t19268_p!.$1, t19268_p!.$2, declaration.line, declaration.column, declaration.length));
							} else if ((approximated[0] != null) && this._approximated.add(declaration)) {
								this._report(MockupProblems.warning("Approximated", approximated[0]!, declaration.line, declaration.column, declaration.length));
							} else if ((node.isRun && (!MockupCascade.runTakes(declaration.property, value))) && this._seen.add(declaration)) {
								this.runApproximations.add((declaration, node.tag!));
							}
						}
					}
				}
			}
		}
	}

	static String substitute(String value, Map<String, String> variables, MockupDeclaration declaration) {
		int open = value.indexOf("var(");
		if (open < 0) {
			return value;
		}
		StringBuffer builder = StringBuffer();
		Uint16List rest_a = chars(value);
		int rest_o = 0;
		int rest_n = rest_a.length;
		while (open >= 0) {
			(builder..write((String.fromCharCodes(rest_a, rest_o, rest_o + open)) ?? ""));
			int depth = 0;
			int close = -1;
			int comma = -1;
			for (int i = open + 3; (i < rest_n) && (close < 0); i++) {
				depth += (rest_a[rest_o + i] == 40) ? 1 : ((rest_a[rest_o + i] == 41) ? (-1) : 0);
				if (depth == 0) {
					close = i;
				} else if (((rest_a[rest_o + i] == 44) && (depth == 1)) && (comma < 0)) {
					comma = i;
				}
			}
			if (close < 0) {
				throw MockupCascade.problem(declaration, "'${value}' has a var( without its ')'.");
			}
			int t19269_s = (comma < 0) ? close : comma;
			int t19270_p = CharSpan.trimCharSpan(rest_a, rest_o + (open + 4), t19269_s - (open + 4));
			int t19271_o = t19270_p ~/ 67108864;
			int t19272_n = t19270_p % 67108864;
			String name = String.fromCharCodes(rest_a, t19271_o, t19271_o + t19272_n);
			List<String?> found = List<String?>.filled(1, null);
			if (dictionaryTryGetValue<String, String>(variables, name, found, null)) {
				(builder..write(found[0]! ?? ""));
			} else if (comma >= 0) {
				int t19273_p = CharSpan.trimCharSpan(rest_a, rest_o + (comma + 1), close - (comma + 1));
				int t19274_o = t19273_p ~/ 67108864;
				int t19275_n = t19273_p % 67108864;
				(builder..write(MockupCascade.substitute(String.fromCharCodes(rest_a, t19274_o, t19274_o + t19275_n), variables, declaration) ?? ""));
			} else {
				throw MockupCascade.problem(declaration, "The custom property '${name}' is not set. Set it in a rule, such as ':root { ${name}: ... }', or give a fallback: var(${name}, ...).");
			}
			int t19276_o = rest_o + (close + 1);
			int t19277_n = rest_n - (close + 1);
			rest_a = rest_a;
			rest_o = t19276_o;
			rest_n = t19277_n;
			open = CharSpan.indexOf(rest_a, rest_o, rest_n, chars("var("), 0, 4);
		}
		return ((builder..write((String.fromCharCodes(rest_a, rest_o, rest_o + rest_n)) ?? ""))).toString();
	}

	static MermaidParseException problem(MockupDeclaration declaration, String message) {
		return MermaidParseException.ofMermaidDiagnostic(MockupProblems.error("InvalidValue", message, declaration.line, declaration.column, declaration.length));
	}
}
