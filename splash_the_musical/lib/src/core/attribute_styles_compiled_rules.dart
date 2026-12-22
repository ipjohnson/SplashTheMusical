// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttributeStylesCompiledRules {
	final Map<String, List<AttributeStylesCandidate>> _byId = <String, List<AttributeStylesCandidate>>{};
	final Map<String, List<AttributeStylesCandidate>> _byClass = <String, List<AttributeStylesCandidate>>{};
	final Map<String, List<AttributeStylesCandidate>> _byType = <String, List<AttributeStylesCandidate>>{};
	final List<AttributeStylesCandidate> _bySvgId = <AttributeStylesCandidate>[];
	final List<AttributeStylesCandidate> _universal = <AttributeStylesCandidate>[];
	final List<AttributeStylesCandidate> _root = <AttributeStylesCandidate>[];
	late final Map<String, List<AttributeStylesCandidate>> _byIdSpan;
	late final Map<String, List<AttributeStylesCandidate>> _byClassSpan;
	static final AttributeStylesCompiledRules empty = AttributeStylesCompiledRules();
	int order = 0;

	AttributeStylesCompiledRules() {
		this._byIdSpan = this._byId;
		this._byClassSpan = this._byClass;
	}

	static AttributeStylesCompiledRules compile(List<CssRule> rules, int order) {
		AttributeStylesCompiledRules compiled = AttributeStylesCompiledRules();
		compiled.add(rules, order);
		return compiled;
	}

	void cascade(AttributeStyles styles, CssElement element) {
		if (element.parent == null) {
			styles.apply(this._root, element);
			return;
		}
		if (element.hasId) {
			List<List<AttributeStylesCandidate>?> byId = List<List<AttributeStylesCandidate>?>.filled(1, null);
			bool t20639_b = this._byId.length > 0;
			if (t20639_b) {
				(Uint16List, int, int) t20638_r = element.id;
				Uint16List t20635_a = t20638_r.$1;
				int t20636_o = t20638_r.$2;
				int t20637_n = t20638_r.$3;
				t20639_b = dictionaryTryGetValue<String, List<AttributeStylesCandidate>>(this._byIdSpan, String.fromCharCodes(t20635_a, t20636_o, t20636_o + t20637_n), byId, null);
			}
			if (t20639_b) {
				styles.apply(byId[0]!, element);
			}
			if (this._bySvgId.length > 0) {
				styles.apply(this._bySvgId, element);
			}
		}
		if (this._byClass.length > 0) {
			for (int i = 0; i < element.classCount; i++) {
				List<List<AttributeStylesCandidate>?> byClass = List<List<AttributeStylesCandidate>?>.filled(1, null);
				(Uint16List, int, int) t20643_r = element.class_(i);
				Uint16List t20640_a = t20643_r.$1;
				int t20641_o = t20643_r.$2;
				int t20642_n = t20643_r.$3;
				if (dictionaryTryGetValue<String, List<AttributeStylesCandidate>>(this._byClassSpan, String.fromCharCodes(t20640_a, t20641_o, t20641_o + t20642_n), byClass, null)) {
					styles.apply(byClass[0]!, element);
				}
			}
		}
		List<List<AttributeStylesCandidate>?> byType = List<List<AttributeStylesCandidate>?>.filled(1, null);
		if (dictionaryTryGetValue<String, List<AttributeStylesCandidate>>(this._byType, element.name, byType, null)) {
			styles.apply(byType[0]!, element);
		}
		styles.apply(this._universal, element);
	}

	void add(List<CssRule> rules, int order) {
		void add(Map<String, List<AttributeStylesCandidate>> lists, String key, AttributeStylesCandidate candidate) {
			List<List<AttributeStylesCandidate>?> list = List<List<AttributeStylesCandidate>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<AttributeStylesCandidate>>(lists, key, list, null))) {
				lists[key] = list[0] = <AttributeStylesCandidate>[];
			}
			list[0]!.add(candidate);
		}
		List<CssRule> t20644_l = rules;
		int t20645_n = t20644_l.length;
		for (int t20646_i = 0; t20646_i < t20645_n; t20646_i++) {
			CssRule rule = t20644_l[t20646_i];
			{
				CssStyleRule? style = null;
				if ((style = rule is CssStyleRule ? rule as CssStyleRule : null) == null) {
					continue;
				}
				order++;
				if (style!.declarations.length == 0) {
					continue;
				}
				List<CssSelector> t20647_l = style!.selectors;
				int t20648_n = t20647_l.length;
				for (int t20649_i = 0; t20649_i < t20648_n; t20649_i++) {
					CssSelector selector = t20647_l[t20649_i];
					{
						CompiledSelector compiled = CompiledSelector.compile(selector);
						AttributeStylesCandidate candidate = AttributeStylesCandidate.ofCompiledSelectorCssStyleRuleInt(compiled, style!, order);
						CssCompound? subject = null;
						if ((subject = compiled.subject) == null) {
							this._root.add(candidate);
						} else if (subject!.never) {
							continue;
						} else if (subject!.ids.length > 0) {
							add(this._byId, subject!.ids[0]!, candidate);
						} else if (subject!.svgIdSuffixes.length > 0) {
							this._bySvgId.add(candidate);
						} else if (subject!.classes.length > 0) {
							add(this._byClass, subject!.classes[0]!, candidate);
						} else {
							String? type = null;
							if ((type = subject!.type) != null) {
								add(this._byType, type!, candidate);
							} else {
								this._universal.add(candidate);
							}
						}
					}
				}
			}
		}
		this.order = order;
	}
}
