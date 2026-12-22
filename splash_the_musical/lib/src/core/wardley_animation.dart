// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class WardleyAnimation {
	static const String EvolvePrefix = "evolve:";

	static ScopeWords get words {
		return ScopeWords("component", "link", "component, link or evolve");
	}

	static String linkId(int number) {
		return "link-${number.toString()}";
	}

	static String evolveId(String nodeId) {
		return "evolve:${nodeId}";
	}

	static AnimationScope scope(WardleyDocument document) {
		WardleyData data = WardleyData.build(document);
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, String> labels = <String, String>{};
		List<WardleyDataNode> t17374_l = data.nodes;
		int t17375_n = t17374_l.length;
		for (int t17376_i = 0; t17376_i < t17375_n; t17376_i++) {
			WardleyDataNode node = t17374_l[t17376_i];
			{
				labels[node.id] = node.label;
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, 0), node.id, node.label, null, null, <String>[]));
			}
		}
		List<WardleyDataLink> links = WardleyLayoutStep.drawnLinks(data);
		for (int i = 0; i < links.length; i++) {
			WardleyDataLink link = links[i];
			elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(WardleyAnimation.linkId(i + 1), 2), null, link.label ?? "", link.source, link.target, <String>[]));
		}
		List<WardleyDataTrend> t17377_l = data.trends;
		int t17378_n = t17377_l.length;
		for (int t17379_i = 0; t17379_i < t17378_n; t17379_i++) {
			WardleyDataTrend trend = t17377_l[t17379_i];
			{
				List<String?> label = List<String?>.filled(1, null);
				if (dictionaryTryGetValue<String, String>(labels, trend.nodeId, label, null)) {
					String id = WardleyAnimation.evolveId(trend.nodeId);
					elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 2), id, "${label[0]!} evolves", trend.nodeId, trend.nodeId, <String>[]));
				}
			}
		}
		return AnimationScope.graph("Wardley map", elements, <String, List<String>>{}, WardleyAnimation.words, false, null, null, null, null);
	}

	static List<IWardleyShape> shapes(WardleyGroup group) {
		List<IWardleyShape> shapes = <IWardleyShape>[];
		WardleyAnimation.addShapes(group, shapes);
		return shapes;
	}

	static void addShapes(WardleyGroup group, List<IWardleyShape> shapes) {
		List<IWardleyShape> t17380_l = group.children;
		int t17381_n = t17380_l.length;
		for (int t17382_i = 0; t17382_i < t17381_n; t17382_i++) {
			IWardleyShape child = t17380_l[t17382_i];
			{
				shapes.add(child);
				WardleyGroup? inner = null;
				if ((inner = child is WardleyGroup ? child as WardleyGroup : null) != null) {
					WardleyAnimation.addShapes(inner!, shapes);
				}
			}
		}
	}

	static WardleyLine? line(WardleyLayout layout, String id) {
		List<IWardleyShape> t17383_l = WardleyAnimation.shapes(layout.map);
		int t17384_n = t17383_l.length;
		for (int t17385_i = 0; t17385_i < t17384_n; t17385_i++) {
			IWardleyShape shape = t17383_l[t17385_i];
			{
				WardleyLine? line = null;
				if (((line = shape is WardleyLine ? shape as WardleyLine : null) != null) && (line!.owner == id)) {
					return line!;
				}
			}
		}
		return null;
	}

	static String? pathData(WardleyLine line) {
		return (((line.x1.isFinite && line.y1.isFinite) && line.x2.isFinite) && line.y2.isFinite) ? "M ${WardleyAnimation.n(line.x1)} ${WardleyAnimation.n(line.y1)} L ${WardleyAnimation.n(line.x2)} ${WardleyAnimation.n(line.y2)}" : null;
	}

	static AnimationTarget target(WardleyLayout layout, AnimationElement element) {
		WardleyLine? line = null;
		String? path = null;
		return (((element.kind == 2) && ((line = WardleyAnimation.line(layout, element.id)) != null)) && ((path = WardleyAnimation.pathData(line!)) != null)) ? (AnimationTarget.ofStringStringStringDouble(null, line!.stroke, path!, line!.strokeWidth)) : (AnimationTarget());
	}

	static AttentionPlace? place(WardleyLayout layout, AnimationElement element) {
		if (element.kind == 2) {
			WardleyLine? line = null;
			if (((line = WardleyAnimation.line(layout, element.id)) == null) || (WardleyAnimation.pathData(line!) == null)) {
				return null;
			}
			double x = (line!.x1 + line!.x2) / 2.0;
			double y = (line!.y1 + line!.y2) / 2.0;
			ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(line!.x1, line!.x2), math.min(line!.y1, line!.y2), math.max(line!.x1, line!.x2), math.max(line!.y1, line!.y2));
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
		}
		WardleyGroup? node = null;
		return ((((node = WardleyAnimation.node(layout, element.id)) != null) && (node!.extent != null)) && (node!.mark != null)) ? (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(node!.extent!, node!.mark!, null)) : null;
	}

	static WardleyGroup? node(WardleyLayout layout, String id) {
		List<IWardleyShape> t17390_l = WardleyAnimation.shapes(layout.map);
		int t17391_n = t17390_l.length;
		for (int t17392_i = 0; t17392_i < t17391_n; t17392_i++) {
			IWardleyShape shape = t17390_l[t17392_i];
			{
				WardleyGroup? group = null;
				if (((group = shape is WardleyGroup ? shape as WardleyGroup : null) != null) && (group!.nodeId == id)) {
					return group!;
				}
			}
		}
		return null;
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
