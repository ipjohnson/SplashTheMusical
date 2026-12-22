// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartEdgeAnimations {
	static final Float64List AnimationPattern = Float64List.fromList([9.0, 5.0]);

	static EdgeAnimations? of(FlowchartLayout layout) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		List<FlowchartEdgeDrawing> edges = <FlowchartEdgeDrawing>[];
		FlowchartEdgeAnimations.collect(layout.root, edges);
		List<EdgeFlow> flows = <EdgeFlow>[];
		List<EdgeStep> steps = <EdgeStep>[];
		double stepDuration = 0.0;
		int stepCount = 0;
		List<(FlowchartEdgeDrawing, int)> sorted = <(FlowchartEdgeDrawing, int)>[];
		for (int i = 0; i < edges.length; i++) {
			sorted.add((edges[i], i));
		}
		sorted.sort(((FlowchartEdgeDrawing, int) a, (FlowchartEdgeDrawing, int) b) => (a.$1.index != b.$1.index) ? a.$1.index.compareTo(b.$1.index) : a.$2.compareTo(b.$2));
		List<(FlowchartEdgeDrawing, int)> t9704_l = sorted;
		int t9705_n = t9704_l.length;
		for (int t9706_i = 0; t9706_i < t9705_n; t9706_i++) {
			(FlowchartEdgeDrawing, int) t9707_e = t9704_l[t9706_i];
			FlowchartEdgeDrawing edge = t9707_e.$1;
			{
				EdgeFlow? flow = null;
				if ((flow = FlowchartEdgeAnimations.flow(edge!)) != null) {
					flows.add(flow!);
				}
				FlowchartEdgeStep? step = null;
				if (((step = edge!.step) != null) && (step!.motionPath.length > 0)) {
					steps.add(EdgeStep(edge!.id, step!.step));
					stepDuration = step!.duration;
					stepCount = math.max(stepCount, step!.count);
				}
			}
		}
		return ((flows.length == 0) && (steps.length == 0)) ? null : (EdgeAnimations(flows, steps, TimeSpan.fromSecondsDouble(stepDuration), stepCount));
	}

	static bool mayAnimate(FlowchartDocument document) {
		bool animates(List<String>? styles) {
			if (styles == null) {
				return false;
			}
			List<String> t9710_l = styles!;
			int t9711_n = t9710_l.length;
			for (int t9712_i = 0; t9712_i < t9711_n; t9712_i++) {
				String style = t9710_l[t9712_i];
				{
					if (StringIgnoreCase.containsIgnoreCase(style, "animation")) {
						return true;
					}
				}
			}
			return false;
		}
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		return (document.edges.any((FlowchartEdge e) => (((e.animate ?? false) || (e.animation != null)) || (e.step != null)) || animates(e.styles)) || animates(document.defaultEdgeStyles)) || document.classes.any((FlowchartClass c) => animates(c.styles));
	}

	static void collect(FlowchartDrawing drawing, List<FlowchartEdgeDrawing> edges) {
		listAddRange(edges, drawing.edges);
		List<FlowchartNodeDrawing> t9713_l = drawing.nodes;
		int t9714_n = t9713_l.length;
		for (int t9715_i = 0; t9715_i < t9714_n; t9715_i++) {
			FlowchartNodeDrawing node = t9713_l[t9715_i];
			{
				FlowchartDrawing? subgraph = null;
				if ((subgraph = node.subgraph) != null) {
					FlowchartEdgeAnimations.collect(subgraph!, edges);
				}
			}
		}
	}

	static EdgeFlow? flow(FlowchartEdgeDrawing edge) {
		List<String?> classes = StringSplit.splitStringCharBoolBool(edge.classes, 32, true, false);
		double? classSeconds = (SpanIndexOf.indexOfStringSpanString(classes, 0, classes.length, "edge-animation-fast") >= 0) ? 20.0 : ((SpanIndexOf.indexOfStringSpanString(classes, 0, classes.length, "edge-animation-slow") >= 0) ? 50.0 : null);
		String? animation = null;
		String? dasharray = null;
		String? dashoffset = null;
		if (StringTrim.trimStringChar(edge.pathStyle, 59).length > 0) {
			List<CssDeclaration?> t9717_a = FlowchartStyles.declarations(edge.pathStyle, false, false);
			int t9718_o = 0;
			int t9719_n = t9717_a.length;
			for (int t9720_i = 0; t9720_i < t9719_n; t9720_i++) {
				CssDeclaration? declaration = t9717_a[t9718_o + t9720_i];
				{
					String? t9721_s = (declaration == null) ? null : declaration!.property;
					if (t9721_s == "animation") {
						animation = declaration!.value;
					} else if (t9721_s == "stroke-dasharray") {
						dasharray = declaration!.value;
					} else if (t9721_s == "stroke-dashoffset") {
						dashoffset = declaration!.value;
					}
				}
			}
		}
		Float64List? pattern = (classSeconds != null) ? FlowchartEdgeAnimations.AnimationPattern : ((dasharray != null) ? FlowchartEdgeAnimations.lengths(dasharray!) : ((SpanIndexOf.indexOfStringSpanString(classes, 0, classes.length, "edge-pattern-dotted") >= 0) ? (Float64List.fromList([2.0])) : ((SpanIndexOf.indexOfStringSpanString(classes, 0, classes.length, "edge-pattern-dashed") >= 0) ? (Float64List.fromList([3.0])) : null)));
		double t9723_p = 0.0;
		Float64List? t9722_p = null;
		double offset = (dashoffset != null) ? ((((t9722_p = FlowchartEdgeAnimations.lengths(dashoffset!)) != null) && ((t9722_p!.length == 1) && ((identical(t9723_p = t9722_p![0], t9723_p)) || true))) ? t9723_p : 0.0) : ((classSeconds != null) ? 900.0 : 0.0);
		(String?, double) t9724_t = (animation != null) ? FlowchartEdgeAnimations.shorthand(animation!) : ((classSeconds != null) ? ("dash", classSeconds!) : (null, 0.0));
		String? name = t9724_t.$1;
		double seconds = t9724_t.$2;
		if (((((name != "dash") || (seconds <= 0.0)) || (offset == 0.0)) || (pattern == null)) || (FlowchartEdgeAnimations.sum(pattern!) <= 0.0)) {
			return null;
		}
		return EdgeFlow(edge.id, pattern!, offset, offset / seconds, TimeSpan.fromSecondsDouble(seconds));
	}

	static (String?, double) shorthand(String value) {
		List<String?> parts = value.split(String.fromCharCode(32));
		if (parts.length < 2) {
			return (null, 0.0);
		}
		String? duration = parts[0];
		(String, double) t9725_t = duration!.endsWith("ms") ? (duration!.substring(0, duration!.length - 2), 0.001) : (duration!.endsWith(String.fromCharCode(115)) ? (duration!.substring(0, duration!.length - 1), 1.0) : (duration!, double.nan));
		String? number = t9725_t.$1;
		double scale = t9725_t.$2;
		Float64List amount = Float64List(1);
		return ((doubleTryParse(number!, 167, amount)) && (amount[0] * scale).isFinite) ? (parts[parts.length - 1]!, amount[0] * scale) : (null, 0.0);
	}

	static Float64List? lengths(String value) {
		List<double> lengths = <double>[];
		List<String?> t9727_a = StringSplit.splitStringCharArrayBoolBool(value, Uint16List.fromList([44, 32]), true, false);
		int t9728_o = 0;
		int t9729_n = t9727_a.length;
		for (int t9730_i = 0; t9730_i < t9729_n; t9730_i++) {
			String part_ = t9727_a[t9728_o + t9730_i]!;
			{
				String number = part_.endsWith("px") ? part_.substring(0, part_.length - 2) : part_;
				Float64List length = Float64List(1);
				if ((!(doubleTryParse(number, 167, length))) || (!length[0].isFinite)) {
					return null;
				}
				lengths.add(length[0]);
			}
		}
		return (lengths.length == 0) ? null : (Float64List.fromList(<double>[...lengths]));
	}

	static double sum(Float64List values) {
		double sum = 0.0;
		Float64List t9731_a = values;
		int t9732_o = 0;
		int t9733_n = values.length;
		for (int t9734_i = 0; t9734_i < t9733_n; t9734_i++) {
			double value = t9731_a[t9732_o + t9734_i];
			{
				sum += value;
			}
		}
		return sum;
	}
}
