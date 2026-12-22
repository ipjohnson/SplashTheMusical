// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class VennLayoutStep {
	static const double ReferenceWidth = 1600.0;
	static final List<String?> PaletteNames = VennLayoutStep.buildPaletteNames();
	static final List<String?> Category10 = VennLayoutStep.buildCategory10();

	static List<String?> buildPaletteNames() {
		return <String?>["venn1", "venn2", "venn3", "venn4", "venn5", "venn6", "venn7", "venn8"];
	}

	static List<String?> buildCategory10() {
		return <String?>["#1f77b4", "#ff7f0e", "#2ca02c", "#d62728", "#9467bd", "#8c564b", "#e377c2", "#7f7f7f", "#bcbd22", "#17becf"];
	}

	static VennLayout run(VennDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		try {
			return (VennLayoutStepStep(document, context)).run();
		} catch (t17109_e) {
			if (t17109_e is VennException) {
				VennException e = t17109_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else if (t17109_e is MermaidFormatException) {
				MermaidFormatException e = t17109_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else if (t17109_e is RoughPathException) {
				RoughPathException e = t17109_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
	}

	static Set<String> removed(List<VennLayoutStepRenderSet> renderSets) {
		Set<String> removed = <String>{};
		List<VennLayoutStepRenderSet> t17110_l = renderSets;
		int t17111_n = t17110_l.length;
		for (int t17112_i = 0; t17112_i < t17111_n; t17112_i++) {
			VennLayoutStepRenderSet set = t17110_l[t17112_i];
			{
				if ((set.size == 0.0) && (set.sets.length == 1)) {
					removed.add(set.sets[0]);
				}
			}
		}
		return removed;
	}

	static bool namesAny(List<String> sets, Set<String> removed) {
		List<String> t17113_l = sets;
		int t17114_n = t17113_l.length;
		for (int t17115_i = 0; t17115_i < t17114_n; t17115_i++) {
			String set = t17113_l[t17115_i];
			{
				if (removed.contains(set)) {
					return true;
				}
			}
		}
		return false;
	}

	static List<VennLayoutStepRenderSet> renderSets(VennDocument document) {
		List<VennLayoutStepRenderSet> subsets = <VennLayoutStepRenderSet>[];
		List<VennSubset> t17116_l = document.subsets;
		int t17117_n = t17116_l.length;
		for (int t17118_i = 0; t17118_i < t17117_n; t17118_i++) {
			VennSubset subset = t17116_l[t17118_i];
			{
				List<String?> sets = List<String?>.of(subset.sets, growable: false);
				ArraySort.sortTSpanComparison<String>(sets, 0, sets.length, (String t17119_a, String t17120_b) => StringCompareOrdinal.compareOrdinalStringString(t17119_a, t17120_b));
				subsets.add(VennLayoutStepRenderSet(sets.cast<String>(), subset.size ?? (10.0 / ((subset.sets.length * subset.sets.length).toDouble())), subset.label));
			}
		}
		Set<String> existing = <String>{};
		Map<String, double> sizes = <String, double>{};
		List<VennLayoutStepRenderSet> t17121_l = subsets;
		int t17122_n = t17121_l.length;
		for (int t17123_i = 0; t17123_i < t17122_n; t17123_i++) {
			VennLayoutStepRenderSet subset = t17121_l[t17123_i];
			{
				existing.add(StringJoin.joinCharIEnumerable(124, subset.sets));
				if (subset.sets.length == 1) {
					sizes[subset.sets[0]] = subset.size;
				}
			}
		}
		List<VennLayoutStepRenderSet> synthetic = <VennLayoutStepRenderSet>[];
		List<VennLayoutStepRenderSet> t17124_l = subsets;
		int t17125_n = t17124_l.length;
		for (int t17126_i = 0; t17126_i < t17125_n; t17126_i++) {
			VennLayoutStepRenderSet subset = t17124_l[t17126_i];
			{
				if (subset.sets.length < 3) {
					continue;
				}
				List<String> members = subset.sets;
				for (int i = 0; i < (members.length - 1); i++) {
					for (int j = i + 1; j < members.length; j++) {
						if (existing.add("${members[i]}|${members[j]}")) {
							Float64List a = Float64List(1);
							Float64List b = Float64List(1);
							double size = ((dictionaryTryGetValue<String, double>(sizes, members[i], a, 0.0)) && (dictionaryTryGetValue<String, double>(sizes, members[j], b, 0.0))) ? (math.min(a[0], b[0]) / 4.0) : 2.5;
							synthetic.add(VennLayoutStepRenderSet(<String>[members[i], members[j]], size, ""));
						}
					}
				}
			}
		}
		listAddRange(subsets, synthetic);
		return subsets;
	}
}
