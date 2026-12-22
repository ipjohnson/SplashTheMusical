// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ArchitectureAnimation {

	static ScopeWords get words {
		return ScopeWords("node", "edge", "service, junction, group or edge");
	}

	static AnimationScope scope(ArchitectureDocument document) {
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> members = <String, List<String>>{};
		void member(String? parent, String id) {
			if (parent == null) {
				return;
			}
			List<List<String>?> list = List<List<String>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<String>>(members, parent!, list, null))) {
				members[parent!] = list[0] = <String>[];
			}
			list[0]!.add(id);
		}
		List<ArchitectureService> t6620_l = document.services;
		int t6621_n = t6620_l.length;
		for (int t6622_i = 0; t6622_i < t6621_n; t6622_i++) {
			ArchitectureService service = t6620_l[t6622_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(service.id, 0), service.id, ArchitectureAnimation.label(service.title, service.id), null, null, <String>[]));
				member(service.parent, service.id);
			}
		}
		List<ArchitectureJunction> t6623_l = document.junctions;
		int t6624_n = t6623_l.length;
		for (int t6625_i = 0; t6625_i < t6624_n; t6625_i++) {
			ArchitectureJunction junction = t6623_l[t6625_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(junction.id, 0), junction.id, junction.id, null, null, <String>[]));
				member(junction.parent, junction.id);
			}
		}
		List<ArchitectureGroup> t6626_l = document.groups;
		int t6627_n = t6626_l.length;
		for (int t6628_i = 0; t6628_i < t6627_n; t6628_i++) {
			ArchitectureGroup group = t6626_l[t6628_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(group.id, 1), group.id, ArchitectureAnimation.label(group.title, group.id), null, null, <String>[]));
				member(group.parent, group.id);
			}
		}
		List<ArchitectureEdge> t6629_l = document.edges;
		int t6630_n = t6629_l.length;
		for (int t6631_i = 0; t6631_i < t6630_n; t6631_i++) {
			ArchitectureEdge edge = t6629_l[t6631_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(ArchitectureAnimation.edgeId(edge.lhsId, edge.rhsId), 2), null, edge.title ?? "", edge.lhsId, edge.rhsId, <String>[]));
			}
		}
		Map<String, List<String>> children = <String, List<String>>{};
		for (final MapEntry(key: group, value: ids) in members.entries) {
			{
				dictionaryAdd(children, group, ids);
			}
		}
		return AnimationScope.graph("architecture diagram", elements, children, ArchitectureAnimation.words, false, null, null, null, null);
	}

	static String edgeId(String lhs, String rhs) {
		return "${lhs}-${rhs}";
	}

	static AnimationTarget target(ArchitectureLayout layout, MermaidConfig config, AnimationElement element) {
		if (element.kind != 2) {
			return AnimationTarget.ofStringStringStringDouble(null, ArchitectureLayoutStep.themeString(config, "archGroupBorderColor"), null, 1.0);
		}
		String? stroke = ArchitectureLayoutStep.themeString(config, "archEdgeColor");
		ArchitectureEdgeDrawing? edge = null;
		return AnimationTarget.ofStringStringStringDouble(null, stroke, ((edge = ArchitectureAnimation.edge(layout, element.id)) != null) ? ArchitectureAnimation.pathData(edge!) : null, ArchitectureAnimation.edgeWidth(config));
	}

	static double edgeWidth(MermaidConfig config) {
		Float64List width = Float64List(1);
		return ((doubleTryParse(ArchitectureLayoutStep.themeString(config, "archEdgeWidth"), 167, width)) && (width[0] >= 0.0)) ? width[0] : 3.0;
	}

	static AttentionPlace? place(ArchitectureLayout layout, AnimationElement element) {
		int t6634_s = element.kind;
		if (t6634_s == 0) {
			ArchitectureServiceDrawing? service = null;
			if ((service = ArchitectureAnimation.service(layout, element.id)) != null) {
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ArchitectureAnimation.bounds(service!.box), ArchitectureAnimation.icon(service!), null);
			}
			List<ArchitectureJunctionDrawing> t6636_l = layout.junctions;
			int t6637_n = t6636_l.length;
			for (int t6638_i = 0; t6638_i < t6637_n; t6638_i++) {
				ArchitectureJunctionDrawing junction = t6636_l[t6638_i];
				{
					if (junction.id == element.id) {
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ArchitectureAnimation.bounds(junction.box), ArchitectureAnimation.bounds(junction.box), null);
					}
				}
			}
			return null;
		} else if (t6634_s == 1) {
			List<ArchitectureGroupDrawing> t6639_l = layout.groups;
			int t6640_n = t6639_l.length;
			for (int t6641_i = 0; t6641_i < t6640_n; t6641_i++) {
				ArchitectureGroupDrawing group = t6639_l[t6641_i];
				{
					if (group.id == element.id) {
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ArchitectureAnimation.bounds(group.box), ArchitectureAnimation.bounds(group.box), null);
					}
				}
			}
			return null;
		} else {
			ArchitectureEdgeDrawing? edge = null;
			if ((edge = ArchitectureAnimation.edge(layout, element.id)) == null) {
				return null;
			}
			ShapeBounds box = ArchitectureAnimation.bounds(edge!.box);
			ArchitectureLabel? label = null;
			if (((label = edge!.label) != null) && label!.text.hasText) {
				ShapeBounds labelBox = ArchitectureAnimation.bounds(label!.box);
				double cx = (labelBox.minX + labelBox.maxX) / 2.0;
				double cy = (labelBox.minY + labelBox.maxY) / 2.0;
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box.union(labelBox), ShapeBounds.ofDoubleDoubleDoubleDouble(cx, cy, cx, cy), null);
			}
			PathSampler? sampler = null;
			PathPoint? middle = ((sampler = PathSampler.read(ArchitectureAnimation.pathData(edge!))) != null) ? sampler!.pointAtLength(sampler!.totalLength / 2.0) : null;
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, (middle != null) ? (ShapeBounds.ofDoubleDoubleDoubleDouble(middle!.x, middle!.y, middle!.x, middle!.y)) : box, null);
		}
	}

	static ShapeBounds icon(ArchitectureServiceDrawing service) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(service.x, service.y, service.x + service.iconSize, service.y + service.iconSize);
	}

	static String pathData(ArchitectureEdgeDrawing edge) {
		return "M ${ArchitectureAnimation.n(edge.start.x)},${ArchitectureAnimation.n(edge.start.y)} L ${ArchitectureAnimation.n(edge.middle.x)},${ArchitectureAnimation.n(edge.middle.y)} L${ArchitectureAnimation.n(edge.end.x)},${ArchitectureAnimation.n(edge.end.y)}";
	}

	static ArchitectureServiceDrawing? service(ArchitectureLayout layout, String id) {
		List<ArchitectureServiceDrawing> t6645_l = layout.services;
		int t6646_n = t6645_l.length;
		for (int t6647_i = 0; t6647_i < t6646_n; t6647_i++) {
			ArchitectureServiceDrawing service = t6645_l[t6647_i];
			{
				if (service.id == id) {
					return service;
				}
			}
		}
		return null;
	}

	static ArchitectureEdgeDrawing? edge(ArchitectureLayout layout, String id) {
		List<ArchitectureEdgeDrawing> t6648_l = layout.edges;
		int t6649_n = t6648_l.length;
		for (int t6650_i = 0; t6650_i < t6649_n; t6650_i++) {
			ArchitectureEdgeDrawing edge = t6648_l[t6650_i];
			{
				if (ArchitectureAnimation.edgeId(edge.source, edge.target) == id) {
					return edge;
				}
			}
		}
		return null;
	}

	static String label(String? title, String id) {
		return ((title ?? "").isEmpty) ? id : title!;
	}

	static ShapeBounds bounds(ArchitectureBox box) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.x, box.y, box.right, box.bottom);
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
