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
		List<CssCompound?> t21831_a = this.negations;
		int t21832_o = 0;
		int t21833_n = this.negations.length;
		for (int t21834_i = 0; t21834_i < t21833_n; t21834_i++) {
			CssCompound negation = t21831_a[t21832_o + t21834_i]!;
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
		List<String?> t21835_a = this.ids;
		int t21836_o = 0;
		int t21837_n = this.ids.length;
		for (int t21838_i = 0; t21838_i < t21837_n; t21838_i++) {
			String id = t21835_a[t21836_o + t21838_i]!;
			{
				bool t21843_b = !element.hasId;
				if (!t21843_b) {
					(Uint16List, int, int) t21842_r = element.id;
					Uint16List t21839_a = t21842_r.$1;
					int t21840_o = t21842_r.$2;
					int t21841_n = t21842_r.$3;
					t21843_b = !CharSpan.sequenceEqual(t21839_a, t21840_o, t21841_n, chars(id), 0, id.length);
				}
				if (t21843_b) {
					return false;
				}
			}
		}
		List<String?> t21844_a = this.svgIdSuffixes;
		int t21845_o = 0;
		int t21846_n = this.svgIdSuffixes.length;
		for (int t21847_i = 0; t21847_i < t21846_n; t21847_i++) {
			String suffix = t21844_a[t21845_o + t21847_i]!;
			{
				(Uint16List, int, int) elementId_r = element.id;
				Uint16List elementId_a = elementId_r.$1;
				int elementId_o = elementId_r.$2;
				int elementId_n = elementId_r.$3;
				bool t21852_b = (!element.hasId) || (!CharSpan.endsWithCharSpanCharSpan(elementId_a, elementId_o, elementId_n, chars(suffix), 0, suffix.length));
				if (!t21852_b) {
					(Uint16List, int, int) t21851_r = element.rootId;
					Uint16List t21848_a = t21851_r.$1;
					int t21849_o = t21851_r.$2;
					int t21850_n = t21851_r.$3;
					t21852_b = !CharSpan.sequenceEqual(elementId_a, elementId_o, elementId_n - suffix.length, t21848_a, t21849_o, t21850_n);
				}
				if (t21852_b) {
					return false;
				}
			}
		}
		List<String?> t21853_a = this.classes;
		int t21854_o = 0;
		int t21855_n = this.classes.length;
		for (int t21856_i = 0; t21856_i < t21855_n; t21856_i++) {
			String name = t21853_a[t21854_o + t21856_i]!;
			{
				if (!element.hasClass(name)) {
					return false;
				}
			}
		}
		List<(String, int, String?)?> t21857_l = this.attributes;
		int t21858_n = t21857_l.length;
		for (int t21859_i = 0; t21859_i < t21858_n; t21859_i++) {
			(String, int, String?) t21860_e = t21857_l[t21859_i]!;
			String name = t21860_e.$1;
			int op = t21860_e.$2;
			String? value = t21860_e.$3;
			{
				List<Uint16List?> actual_a = List<Uint16List?>.filled(1, null);
				Int32List actual_o = Int32List(1);
				Int32List actual_n = Int32List(1);
				if (((!element.tryAttribute(name!, actual_a, actual_o, actual_n)) || ((op == 61) && (!CharSpan.sequenceEqual(actual_a[0]!, actual_o[0], actual_n[0], chars(value ?? ""), 0, (value ?? "").length)))) || ((op == 36) && ((value!.length == 0) || (!CharSpan.endsWithCharSpanCharSpan(actual_a[0]!, actual_o[0], actual_n[0], chars(value!), 0, value!.length))))) {
					return false;
				}
			}
		}
		List<(int, int)?> t21861_l = this.nthOfType;
		int t21862_n = t21861_l.length;
		for (int t21863_i = 0; t21863_i < t21862_n; t21863_i++) {
			(int, int) t21864_e = t21861_l[t21863_i]!;
			int a = t21864_e.$1;
			int b = t21864_e.$2;
			{
				int offset = element.typeIndex - b;
				if ((a == 0) ? (offset != 0) : (((offset.remainder(a)) != 0) || ((offset ~/ a) < 0))) {
					return false;
				}
			}
		}
		List<CssCompound?> t21865_a = this.negations;
		int t21866_o = 0;
		int t21867_n = this.negations.length;
		for (int t21868_i = 0; t21868_i < t21867_n; t21868_i++) {
			CssCompound negation = t21865_a[t21866_o + t21868_i]!;
			{
				if (negation.matches(element)) {
					return false;
				}
			}
		}
		return true;
	}
}
