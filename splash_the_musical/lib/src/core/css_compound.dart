// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssCompound {
	String? type = null;
	List<String?> ids = <String?>[];
	List<String?> svgIdSuffixes = <String?>[];
	List<String?> classes = <String?>[];
	List<(String, int, String?)?> attributes = <(String, int, String?)?>[];
	List<CssCompound?> negations = <CssCompound?>[];
	List<(int, int)?> nthOfType = <(int, int)?>[];
	bool never = false;

	int get specificity {
		int specificity = (((this.ids.length + this.svgIdSuffixes.length) << 16) + ((((this.classes.length + this.attributes.length) + this.nthOfType.length) + (this.never ? 1 : 0)) << 8)) + ((this.type == null) ? 0 : 1);
		List<CssCompound?> t20885_a = this.negations;
		int t20886_o = 0;
		int t20887_n = this.negations.length;
		for (int t20888_i = 0; t20888_i < t20887_n; t20888_i++) {
			CssCompound negation = t20885_a[t20886_o + t20888_i]!;
			{
				specificity += negation.specificity;
			}
		}
		return specificity;
	}

	bool matches(CssElement element) {
		if (this.never || ((this.type != null) && (!(this.type! == element.name)))) {
			return false;
		}
		List<String?> t20889_a = this.ids;
		int t20890_o = 0;
		int t20891_n = this.ids.length;
		for (int t20892_i = 0; t20892_i < t20891_n; t20892_i++) {
			String id = t20889_a[t20890_o + t20892_i]!;
			{
				bool t20897_b = !element.hasId;
				if (!t20897_b) {
					(Uint16List, int, int) t20896_r = element.id;
					Uint16List t20893_a = t20896_r.$1;
					int t20894_o = t20896_r.$2;
					int t20895_n = t20896_r.$3;
					t20897_b = !CharSpan.sequenceEqual(t20893_a, t20894_o, t20895_n, chars(id), 0, id.length);
				}
				if (t20897_b) {
					return false;
				}
			}
		}
		List<String?> t20898_a = this.svgIdSuffixes;
		int t20899_o = 0;
		int t20900_n = this.svgIdSuffixes.length;
		for (int t20901_i = 0; t20901_i < t20900_n; t20901_i++) {
			String suffix = t20898_a[t20899_o + t20901_i]!;
			{
				(Uint16List, int, int) elementId_r = element.id;
				Uint16List elementId_a = elementId_r.$1;
				int elementId_o = elementId_r.$2;
				int elementId_n = elementId_r.$3;
				bool t20906_b = (!element.hasId) || (!CharSpan.endsWithCharSpanCharSpan(elementId_a, elementId_o, elementId_n, chars(suffix), 0, suffix.length));
				if (!t20906_b) {
					(Uint16List, int, int) t20905_r = element.rootId;
					Uint16List t20902_a = t20905_r.$1;
					int t20903_o = t20905_r.$2;
					int t20904_n = t20905_r.$3;
					t20906_b = !CharSpan.sequenceEqual(elementId_a, elementId_o, elementId_n - suffix.length, t20902_a, t20903_o, t20904_n);
				}
				if (t20906_b) {
					return false;
				}
			}
		}
		List<String?> t20907_a = this.classes;
		int t20908_o = 0;
		int t20909_n = this.classes.length;
		for (int t20910_i = 0; t20910_i < t20909_n; t20910_i++) {
			String name = t20907_a[t20908_o + t20910_i]!;
			{
				if (!element.hasClass(name)) {
					return false;
				}
			}
		}
		List<(String, int, String?)?> t20911_l = this.attributes;
		int t20912_n = t20911_l.length;
		for (int t20913_i = 0; t20913_i < t20912_n; t20913_i++) {
			(String, int, String?) t20914_e = t20911_l[t20913_i]!;
			String name = t20914_e.$1;
			int op = t20914_e.$2;
			String? value = t20914_e.$3;
			{
				List<Uint16List?> actual_a = List<Uint16List?>.filled(1, null);
				Int32List actual_o = Int32List(1);
				Int32List actual_n = Int32List(1);
				if (((!element.tryAttribute(name!, actual_a, actual_o, actual_n)) || ((op == 61) && (!CharSpan.sequenceEqual(actual_a[0]!, actual_o[0], actual_n[0], chars(value ?? ""), 0, (value ?? "").length)))) || ((op == 36) && ((value!.length == 0) || (!CharSpan.endsWithCharSpanCharSpan(actual_a[0]!, actual_o[0], actual_n[0], chars(value!), 0, value!.length))))) {
					return false;
				}
			}
		}
		List<(int, int)?> t20915_l = this.nthOfType;
		int t20916_n = t20915_l.length;
		for (int t20917_i = 0; t20917_i < t20916_n; t20917_i++) {
			(int, int) t20918_e = t20915_l[t20917_i]!;
			int a = t20918_e.$1;
			int b = t20918_e.$2;
			{
				int offset = element.typeIndex - b;
				if ((a == 0) ? (offset != 0) : (((offset.remainder(a)) != 0) || ((offset ~/ a) < 0))) {
					return false;
				}
			}
		}
		List<CssCompound?> t20919_a = this.negations;
		int t20920_o = 0;
		int t20921_n = this.negations.length;
		for (int t20922_i = 0; t20922_i < t20921_n; t20922_i++) {
			CssCompound negation = t20919_a[t20920_o + t20922_i]!;
			{
				if (negation.matches(element)) {
					return false;
				}
			}
		}
		return true;
	}
}
