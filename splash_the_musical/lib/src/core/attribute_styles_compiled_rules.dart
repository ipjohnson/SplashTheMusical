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
			bool t21585_b = this._byId.length > 0;
			if (t21585_b) {
				(Uint16List, int, int) t21584_r = element.id;
				Uint16List t21581_a = t21584_r.$1;
				int t21582_o = t21584_r.$2;
				int t21583_n = t21584_r.$3;
				t21585_b = dictionaryTryGetValue<String, List<AttributeStylesCandidate>>(this._byIdSpan, String.fromCharCodes(t21581_a, t21582_o, t21582_o + t21583_n), byId, null);
			}
			if (t21585_b) {
				styles.apply(byId[0]!, element);
			}
			if (this._bySvgId.length > 0) {
				styles.apply(this._bySvgId, element);
			}
		}
		if (this._byClass.length > 0) {
			for (int i = 0; i < element.classCount; i++) {
				List<List<AttributeStylesCandidate>?> byClass = List<List<AttributeStylesCandidate>?>.filled(1, null);
				(Uint16List, int, int) t21589_r = element.class_(i);
				Uint16List t21586_a = t21589_r.$1;
				int t21587_o = t21589_r.$2;
				int t21588_n = t21589_r.$3;
				if (dictionaryTryGetValue<String, List<AttributeStylesCandidate>>(this._byClassSpan, String.fromCharCodes(t21586_a, t21587_o, t21587_o + t21588_n), byClass, null)) {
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
		List<CssRule> t21590_l = rules;
		int t21591_n = t21590_l.length;
		for (int t21592_i = 0; t21592_i < t21591_n; t21592_i++) {
			CssRule rule = t21590_l[t21592_i];
			{
				CssStyleRule? style = null;
				if ((style = rule is CssStyleRule ? rule as CssStyleRule : null) == null) {
					continue;
				}
				order++;
				if (style!.declarations.length == 0) {
					continue;
				}
				List<CssSelector> t21593_l = style!.selectors;
				int t21594_n = t21593_l.length;
				for (int t21595_i = 0; t21595_i < t21594_n; t21595_i++) {
					CssSelector selector = t21593_l[t21595_i];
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
