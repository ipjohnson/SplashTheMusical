// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyAnimation {
	static const String LinkPrefix = "link:";

	static ScopeWords get words {
		return ScopeWords("node", "flow", "node or flow");
	}

	static String linkId(int index) {
		return "link:${(index + 1).toString()}";
	}

	static AnimationScope scope(SankeyDocument document) {
		SankeyDb db = SankeyDb.from(document);
		List<ScopeElement> elements = <ScopeElement>[];
		List<String> t14570_l = db.nodes;
		int t14571_n = t14570_l.length;
		for (int t14572_i = 0; t14572_i < t14571_n; t14572_i++) {
			String id = t14570_l[t14572_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), id, id, null, null, <String>[]));
			}
		}
		List<(ScopeElement, double)> values = <(ScopeElement, double)>[];
		List<ScopeElement> valuedFn(double? value) {
			List<ScopeElement> valued = <ScopeElement>[];
			List<(ScopeElement, double)> t14573_l = values;
			int t14574_n = t14573_l.length;
			for (int t14575_i = 0; t14575_i < t14574_n; t14575_i++) {
				(ScopeElement, double) t14576_e = t14573_l[t14575_i];
				ScopeElement flow = t14576_e.$1;
				double flowValue = t14576_e.$2;
				{
					if ((value != null) && (flowValue == value!)) {
						valued.add(flow!);
					}
				}
			}
			return valued;
		}
		for (int i = 0; i < db.links.length; i++) {
			SankeyDbLink link = db.links[i];
			ScopeElement flow = ScopeElement(AnimationElement.ofStringAnimationElementKind(SankeyAnimation.linkId(i), 2), null, JsNumber.toString_(link.value), db.nodes[link.source], db.nodes[link.target], <String>[]);
			elements.add(flow);
			if (link.value.isFinite) {
				values.add((flow, link.value));
			}
		}
		double? lowest = null;
		double? biggest = null;
		List<(ScopeElement, double)> t14577_l = values;
		int t14578_n = t14577_l.length;
		for (int t14579_i = 0; t14579_i < t14578_n; t14579_i++) {
			(ScopeElement, double) t14580_e = t14577_l[t14579_i];
			double flowValue = t14580_e.$2;
			{
				double? t14581_p;
				lowest = (((t14581_p = lowest) != null) && (t14581_p! <= flowValue)) ? t14581_p! : flowValue;
				double? t14582_p;
				biggest = (((t14582_p = biggest) != null) && (t14582_p! >= flowValue)) ? t14582_p! : flowValue;
			}
		}
		List<ScopeElement> t14583_arg = elements;
		Map<String, List<String>> t14584_arg = <String, List<String>>{};
		ScopeWords t14585_arg = SankeyAnimation.words;
		List<ScopeElement> t14586_arg = valuedFn(lowest);
		List<ScopeElement> t14587_arg = valuedFn(biggest);
		return AnimationScope.graph("sankey diagram", t14583_arg, t14584_arg, t14585_arg, false, null, null, t14587_arg, t14586_arg);
	}

	static AnimationTarget target(SankeyLayout layout, AnimationElement element) {
		SankeyLinkDrawing? link = null;
		if ((link = SankeyAnimation.link(layout, element)) != null) {
			String? paint = null;
			String? stroke = (((paint = link!.stroke) != null) && SvgValues.isAllowedPaint(chars(paint!), 0, paint!.length)) ? paint! : link!.startColor;
			return AnimationTarget.ofStringStringStringDouble(null, stroke, link!.path, link!.strokeWidth);
		}
		SankeyNodeDrawing? node = null;
		return ((node = SankeyAnimation.node(layout, element)) != null) ? (AnimationTarget.ofStringStringStringDouble(node!.fill, node!.fill, null, 1.0)) : (AnimationTarget());
	}

	static AttentionPlace? place(SankeyLayout layout, AnimationElement element) {
		SankeyLinkDrawing? link = null;
		if ((link = SankeyAnimation.link(layout, element)) != null) {
			ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(link!.box.x, link!.box.y - (link!.strokeWidth / 2.0), link!.box.x + link!.box.width, (link!.box.y + link!.box.height) + (link!.strokeWidth / 2.0));
			PathSampler? sampler = null;
			PathPoint? t14594_p = null;
			ShapeBounds anchor = ((((sampler = PathSampler.read(link!.path)) != null) && (sampler!.totalLength > 0.0)) && ((t14594_p = sampler!.pointAtLength(sampler!.totalLength / 2.0)) != null)) ? (ShapeBounds.ofDoubleDoubleDoubleDouble(t14594_p!.x, t14594_p!.y, t14594_p!.x, t14594_p!.y)) : box;
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, anchor, null);
		}
		for (int i = 0; i < layout.nodes.length; i++) {
			SankeyNodeDrawing node = layout.nodes[i];
			if ((node.id == element.id) && (element.kind == 0)) {
				ShapeBounds rect = SankeyAnimation.box(node);
				SankeyBox label = layout.labels[i].box;
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(rect.union(ShapeBounds.ofDoubleDoubleDoubleDouble(label.x, label.y, label.x + label.width, label.y + label.height)), rect, null);
			}
		}
		return null;
	}

	static ShapeBounds box(SankeyNodeDrawing node) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(node.x0, node.y0, node.x1, node.y1);
	}

	static SankeyLinkDrawing? link(SankeyLayout layout, AnimationElement element) {
		Int32List number = Int32List(1);
		if (((((element.kind != 2) || (!element.id.startsWith("link:"))) || (!IntParse.tryParseCharSpanIntOutInt(chars(element.id), "link:".length, element.id.length - "link:".length, 0, number))) || (number[0] < 1)) || (number[0] > layout.links.length)) {
			return null;
		}
		return layout.links[number[0] - 1];
	}

	static SankeyNodeDrawing? node(SankeyLayout layout, AnimationElement element) {
		if (element.kind != 0) {
			return null;
		}
		List<SankeyNodeDrawing> t14595_l = layout.nodes;
		int t14596_n = t14595_l.length;
		for (int t14597_i = 0; t14597_i < t14596_n; t14597_i++) {
			SankeyNodeDrawing node = t14595_l[t14597_i];
			{
				if (node.id == element.id) {
					return node;
				}
			}
		}
		return null;
	}
}
