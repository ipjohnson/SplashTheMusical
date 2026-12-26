// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupCascade {
	final List<(MockupSelector, MockupRule, int, MockupComponent?)> _rules = <(MockupSelector, MockupRule, int, MockupComponent?)>[];
	final Map<String, List<int>> _byId = <String, List<int>>{};
	final Map<String, List<int>> _byClass = <String, List<int>>{};
	final Map<String, List<int>> _byTag = <String, List<int>>{};
	final List<int> _unkeyed = <int>[];
	final List<(int, int, int, MockupRule)> _matches = <(int, int, int, MockupRule)>[];
	final Set<MockupComponent> _used = <MockupComponent>{};
	final Set<MockupDeclaration> _approximated = <MockupDeclaration>{};
	late final void Function(MermaidDiagnostic) _report;
	int _sourceStart = 0;
	late final List<bool> _sourceMatched;
	final Set<MockupDeclaration> _seen = <MockupDeclaration>{};
	final List<(MockupDeclaration, String)> runApproximations = <(MockupDeclaration, String)>[];

	MockupCascade(MockupDocument document, void Function(MermaidDiagnostic)? report) {
		this._report = report ?? ((MermaidDiagnostic _) {
		});
		this.add(MockupPresets.tagRules, null);
		this.add(MockupCascade.presetOf(document).rules, null);
		List<MockupFile> t19460_l = document.libraries;
		int t19461_n = t19460_l.length;
		for (int t19462_i = 0; t19462_i < t19461_n; t19462_i++) {
			MockupFile library_ = t19460_l[t19462_i];
			{
				this.add(library_.rules, null);
				List<MockupComponent> t19463_l = library_.components;
				int t19464_n = t19463_l.length;
				for (int t19465_i = 0; t19465_i < t19464_n; t19465_i++) {
					MockupComponent component = t19463_l[t19465_i];
					{
						if (document.drawing.contains(component)) {
							this.add(component.rules, component);
						}
					}
				}
			}
		}
		this._sourceStart = this._rules.length;
		this.add(document.rules, null);
		List<MockupComponent> t19466_l = document.components;
		int t19467_n = t19466_l.length;
		for (int t19468_i = 0; t19468_i < t19467_n; t19468_i++) {
			MockupComponent component = t19466_l[t19468_i];
			{
				this.add(component.rules, component);
			}
		}
		this._sourceMatched = List<bool>.filled(this._rules.length - this._sourceStart, false);
		for (int i = this._sourceStart; i < this._rules.length; i++) {
			MockupSelector selector = this._rules[i].$1;
			String? moment = null;
			if ((moment = selector.moment) != null) {
				this._report(MockupProblems.warning("Approximated", "'${selector.text}' matches no element, because a picture shows no :${moment!}.", selector.line, selector.column, 0, null));
			}
		}
	}

	List<(MockupSelector, String?)> unmatched() {
		List<(MockupSelector, String?)> unmatched = <(MockupSelector, String?)>[];
		for (int i = 0; i < this._sourceMatched.length; i++) {
			(MockupSelector, MockupRule, int, MockupComponent?) t19470_t = this._rules[this._sourceStart + i];
			MockupSelector? selector = t19470_t.$1;
			MockupComponent? component = t19470_t.$4;
			if (((!this._sourceMatched[i]) && (selector!.moment == null)) && ((component == null) || this._used.contains(component!))) {
				unmatched.add((selector!, (component == null) ? null : component!.name));
			}
		}
		return unmatched;
	}

	MockupNode root(MockupDocument document, bool dark, MockupState? state, Map<String, String>? look) {
		Map<String, String> variables = MockupPresets.variables(MockupCascade.presetOf(document).palette, dark);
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

	static MockupFile presetOf(MockupDocument document) {
		return document.presetFile ?? (MockupPresets.own(document.preset) ?? MockupPresets.own("wireframe")!);
	}

	void add(List<MockupRule> rules, MockupComponent? component) {
		List<MockupRule> t19472_l = rules;
		int t19473_n = t19472_l.length;
		for (int t19474_i = 0; t19474_i < t19473_n; t19474_i++) {
			MockupRule rule = t19472_l[t19474_i];
			{
				List<MockupSelector> t19475_l = rule.selectors;
				int t19476_n = t19475_l.length;
				for (int t19477_i = 0; t19477_i < t19476_n; t19477_i++) {
					MockupSelector selector = t19475_l[t19477_i];
					{
						this.index(selector, this._rules.length);
						this._rules.add((selector, rule, this._rules.length, component));
					}
				}
			}
		}
	}

	void index(MockupSelector selector, int order) {
		if (selector.moment != null) {
			return;
		}
		MockupCompound last = selector.compounds[selector.compounds.length - 1];
		String? id = null;
		if ((id = last.id) != null) {
			MockupCascade.bucket(this._byId, id!).add(order);
		} else if (last.classes.length > 0) {
			MockupCascade.bucket(this._byClass, last.classes[0]).add(order);
		} else {
			String? tag = null;
			if ((tag = last.tag) != null) {
				MockupCascade.bucket(this._byTag, tag!).add(order);
			} else {
				this._unkeyed.add(order);
			}
		}
	}

	static List<int> bucket(Map<String, List<int>> buckets, String key) {
		List<List<int>?> bucket = List<List<int>?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, List<int>>(buckets, key, bucket, null))) {
			bucket[0] = <int>[];
			buckets[key] = bucket[0]!;
		}
		return bucket[0]!;
	}

	void addChildren(MockupNode parent, List<MockupElement> elements, MockupState? state) {
		for (int i = 0; i < elements.length; i++) {
			MockupElement element = elements[i];
			List<MockupNode>? scopes = (element.components == null) ? null : List.of(parent.scopes);
			MockupNode node = MockupNode();
			node.element = element;
			node.parent = parent;
			node.depth = parent.depth + 1;
			node.scopes = scopes ?? parent.scopes;
			node.classes = element.classes;
			node.index = i;
			node.siblings = elements.length;
			node.style = parent.style.inherit();
			if (scopes != null) {
				scopes!.add(node);
				List<MockupComponent> t19480_b = element.components!;
				this._used.addAll(t19480_b);
			}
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
		List<MockupRun> t19483_l = runs;
		int t19484_n = t19483_l.length;
		for (int t19485_i = 0; t19485_i < t19484_n; t19485_i++) {
			MockupRun run = t19483_l[t19485_i];
			{
				count += (run.element == null) ? 0 : 1;
			}
		}
		List<MockupRun> t19486_l = runs;
		int t19487_n = t19486_l.length;
		for (int t19488_i = 0; t19488_i < t19487_n; t19488_i++) {
			MockupRun run = t19486_l[t19488_i];
			{
				MockupElement? element = null;
				if ((element = run.element) == null) {
					continue;
				}
				MockupNode node = MockupNode();
				node.element = element!;
				node.parent = parent;
				node.depth = parent.depth + 1;
				node.scopes = parent.scopes;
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
		String t19491_p;
		return (((((((((((((((((((((((((((((((((((property == "color") || (property == "font-family")) || (property == "font-size")) || (property == "font-weight")) || (property == "font-style")) || (property == "text-decoration")) || (property == "background")) || (property == "background-color")) || (property == "line-height")) || (property == "box-sizing")) || (property == "width")) || (property == "height")) || (property == "min-width")) || (property == "min-height")) || (property == "max-width")) || (property == "max-height")) || (property == "flex")) || (property == "flex-grow")) || (property == "flex-shrink")) || (property == "flex-basis")) || (property == "flex-direction")) || (property == "flex-wrap")) || (property == "justify-content")) || (property == "align-items")) || (property == "align-self")) || (property == "gap")) || (property == "row-gap")) || (property == "column-gap")) || (property == "overflow")) || (property == "table-layout")) || (property == "text-align")) || (property == "text-overflow")) || (property == "list-style")) || (property == "list-style-type")) || (property == "z-index")) || (((((((((t19491_p = StringTrim.trimString(value)) == "0") || (t19491_p == "0px")) || (t19491_p == "none")) || (t19491_p == "normal")) || (t19491_p == "auto")) || (t19491_p == "static")) || (t19491_p == "visible")) || (t19491_p == "transparent"));
	}

	void compute(MockupNode node, List<MockupDeclaration> own) {
		this._matches.clear();
		this.match(node, this._unkeyed);
		List<List<int>?> byId = List<List<int>?>.filled(1, null);
		String? id = null;
		if (((id = node.id) != null) && (dictionaryTryGetValue<String, List<int>>(this._byId, id!, byId, null))) {
			this.match(node, byId[0]!);
		}
		List<String> classes = node.classes;
		for (int i = 0; i < classes.length; i++) {
			List<List<int>?> byClass = List<List<int>?>.filled(1, null);
			if ((classes.indexOf(classes[i]) == i) && (dictionaryTryGetValue<String, List<int>>(this._byClass, classes[i], byClass, null))) {
				this.match(node, byClass[0]!);
			}
		}
		List<List<int>?> byTag = List<List<int>?>.filled(1, null);
		String? tag = null;
		if (((tag = node.tag) != null) && (dictionaryTryGetValue<String, List<int>>(this._byTag, tag!, byTag, null))) {
			this.match(node, byTag[0]!);
		}
		this._matches.sort(((int, int, int, MockupRule) a, (int, int, int, MockupRule) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : ((a.$2 != b.$2) ? b.$2.compareTo(a.$2) : a.$3.compareTo(b.$3)));
		MockupStyle style = node.style;
		bool copied = false;
		for (int pass = 0; pass < 3; pass++) {
			if ((pass == 2) && (node.parent == null)) {
				style.rootFontSize = style.fontSize;
			}
			bool custom = pass == 0;
			for (int i = 0; i <= this._matches.length; i++) {
				List<MockupDeclaration> t19494_l = (i < this._matches.length) ? this._matches[i].$4.declarations : own;
				int t19495_n = t19494_l.length;
				for (int t19496_i = 0; t19496_i < t19495_n; t19496_i++) {
					MockupDeclaration declaration = t19494_l[t19496_i];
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
							(String, String)? t19497_p;
							if ((t19497_p = MockupProperties.applyMockupStyleStringStringOutString(style, declaration.property, value, approximated)) != null) {
								throw MermaidParseException.ofMermaidDiagnostic(MockupProblems.error(t19497_p!.$1, t19497_p!.$2, declaration.line, declaration.column, declaration.length, declaration.file));
							} else if ((approximated[0] != null) && this._approximated.add(declaration)) {
								this._report(MockupProblems.warning("Approximated", approximated[0]!, declaration.line, declaration.column, declaration.length, declaration.file));
							} else if ((node.isRun && (!MockupCascade.runTakes(declaration.property, value))) && this._seen.add(declaration)) {
								this.runApproximations.add((declaration, node.tag!));
							}
						}
					}
				}
			}
		}
	}

	void match(MockupNode node, List<int> orders) {
		List<int> t19498_l = orders;
		int t19499_n = t19498_l.length;
		for (int t19500_i = 0; t19500_i < t19499_n; t19500_i++) {
			int order = t19498_l[t19500_i];
			{
				(MockupSelector, MockupRule, int, MockupComponent?) t19501_t = this._rules[order];
				MockupSelector? selector = t19501_t.$1;
				MockupRule? rule = t19501_t.$2;
				MockupComponent? component = t19501_t.$4;
				int? t19502_p;
				if ((t19502_p = MockupCascade.proximity(selector!, component, node)) == null) {
					continue;
				}
				if (order >= this._sourceStart) {
					this._sourceMatched[order - this._sourceStart] = true;
				}
				this._matches.add((selector!.specificity, t19502_p!, order, rule!));
			}
		}
	}

	static int? proximity(MockupSelector selector, MockupComponent? component, MockupNode node) {
		if (component == null) {
			return selector.matchesMockupNode(node) ? 2147483647 : null;
		}
		for (int i = node.scopes.length - 1; i >= 0; i--) {
			MockupNode scope = node.scopes[i];
			if (scope.element!.components!.contains(component!) && selector.matchesMockupNodeMockupNode(node, scope)) {
				return node.depth - scope.depth;
			}
		}
		return null;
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
			int t19503_s = (comma < 0) ? close : comma;
			int t19504_p = CharSpan.trimCharSpan(rest_a, rest_o + (open + 4), t19503_s - (open + 4));
			int t19505_o = t19504_p ~/ 67108864;
			int t19506_n = t19504_p % 67108864;
			String name = String.fromCharCodes(rest_a, t19505_o, t19505_o + t19506_n);
			List<String?> found = List<String?>.filled(1, null);
			if (dictionaryTryGetValue<String, String>(variables, name, found, null)) {
				(builder..write(found[0]! ?? ""));
			} else if (comma >= 0) {
				int t19507_p = CharSpan.trimCharSpan(rest_a, rest_o + (comma + 1), close - (comma + 1));
				int t19508_o = t19507_p ~/ 67108864;
				int t19509_n = t19507_p % 67108864;
				(builder..write(MockupCascade.substitute(String.fromCharCodes(rest_a, t19508_o, t19508_o + t19509_n), variables, declaration) ?? ""));
			} else {
				throw MockupCascade.problem(declaration, "The custom property '${name}' is not set. Set it in a rule, such as ':root { ${name}: ... }', or give a fallback: var(${name}, ...).");
			}
			int t19510_o = rest_o + (close + 1);
			int t19511_n = rest_n - (close + 1);
			rest_a = rest_a;
			rest_o = t19510_o;
			rest_n = t19511_n;
			open = CharSpan.indexOf(rest_a, rest_o, rest_n, chars("var("), 0, 4);
		}
		return ((builder..write((String.fromCharCodes(rest_a, rest_o, rest_o + rest_n)) ?? ""))).toString();
	}

	static MermaidParseException problem(MockupDeclaration declaration, String message) {
		return MermaidParseException.ofMermaidDiagnostic(MockupProblems.error("InvalidValue", message, declaration.line, declaration.column, declaration.length, declaration.file));
	}
}
