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
		} catch (t17276_e) {
			if (t17276_e is VennException) {
				VennException e = t17276_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else if (t17276_e is MermaidFormatException) {
				MermaidFormatException e = t17276_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else if (t17276_e is RoughPathException) {
				RoughPathException e = t17276_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
	}

	static Set<String> removed(List<VennLayoutStepRenderSet> renderSets) {
		Set<String> removed = <String>{};
		List<VennLayoutStepRenderSet> t17277_l = renderSets;
		int t17278_n = t17277_l.length;
		for (int t17279_i = 0; t17279_i < t17278_n; t17279_i++) {
			VennLayoutStepRenderSet set = t17277_l[t17279_i];
			{
				if ((set.size == 0.0) && (set.sets.length == 1)) {
					removed.add(set.sets[0]);
				}
			}
		}
		return removed;
	}

	static bool namesAny(List<String> sets, Set<String> removed) {
		List<String> t17280_l = sets;
		int t17281_n = t17280_l.length;
		for (int t17282_i = 0; t17282_i < t17281_n; t17282_i++) {
			String set = t17280_l[t17282_i];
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
		List<VennSubset> t17283_l = document.subsets;
		int t17284_n = t17283_l.length;
		for (int t17285_i = 0; t17285_i < t17284_n; t17285_i++) {
			VennSubset subset = t17283_l[t17285_i];
			{
				List<String?> sets = List<String?>.of(subset.sets, growable: false);
				ArraySort.sortTSpanComparison<String>(sets, 0, sets.length, (String t17286_a, String t17287_b) => StringCompareOrdinal.compareOrdinalStringString(t17286_a, t17287_b));
				subsets.add(VennLayoutStepRenderSet(sets.cast<String>(), subset.size ?? (10.0 / ((subset.sets.length * subset.sets.length).toDouble())), subset.label));
			}
		}
		Set<String> existing = <String>{};
		Map<String, double> sizes = <String, double>{};
		List<VennLayoutStepRenderSet> t17288_l = subsets;
		int t17289_n = t17288_l.length;
		for (int t17290_i = 0; t17290_i < t17289_n; t17290_i++) {
			VennLayoutStepRenderSet subset = t17288_l[t17290_i];
			{
				existing.add(StringJoin.joinCharIEnumerable(124, subset.sets));
				if (subset.sets.length == 1) {
					sizes[subset.sets[0]] = subset.size;
				}
			}
		}
		List<VennLayoutStepRenderSet> synthetic = <VennLayoutStepRenderSet>[];
		List<VennLayoutStepRenderSet> t17291_l = subsets;
		int t17292_n = t17291_l.length;
		for (int t17293_i = 0; t17293_i < t17292_n; t17293_i++) {
			VennLayoutStepRenderSet subset = t17291_l[t17293_i];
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
