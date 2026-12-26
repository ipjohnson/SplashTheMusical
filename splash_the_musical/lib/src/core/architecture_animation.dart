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
		List<ArchitectureService> t6672_l = document.services;
		int t6673_n = t6672_l.length;
		for (int t6674_i = 0; t6674_i < t6673_n; t6674_i++) {
			ArchitectureService service = t6672_l[t6674_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(service.id, 0), service.id, ArchitectureAnimation.label(service.title, service.id), null, null, <String>[]));
				member(service.parent, service.id);
			}
		}
		List<ArchitectureJunction> t6675_l = document.junctions;
		int t6676_n = t6675_l.length;
		for (int t6677_i = 0; t6677_i < t6676_n; t6677_i++) {
			ArchitectureJunction junction = t6675_l[t6677_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(junction.id, 0), junction.id, junction.id, null, null, <String>[]));
				member(junction.parent, junction.id);
			}
		}
		List<ArchitectureGroup> t6678_l = document.groups;
		int t6679_n = t6678_l.length;
		for (int t6680_i = 0; t6680_i < t6679_n; t6680_i++) {
			ArchitectureGroup group = t6678_l[t6680_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(group.id, 1), group.id, ArchitectureAnimation.label(group.title, group.id), null, null, <String>[]));
				member(group.parent, group.id);
			}
		}
		List<ArchitectureEdge> t6681_l = document.edges;
		int t6682_n = t6681_l.length;
		for (int t6683_i = 0; t6683_i < t6682_n; t6683_i++) {
			ArchitectureEdge edge = t6681_l[t6683_i];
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
		int t6686_s = element.kind;
		if (t6686_s == 0) {
			ArchitectureServiceDrawing? service = null;
			if ((service = ArchitectureAnimation.service(layout, element.id)) != null) {
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ArchitectureAnimation.bounds(service!.box), ArchitectureAnimation.icon(service!), null);
			}
			List<ArchitectureJunctionDrawing> t6688_l = layout.junctions;
			int t6689_n = t6688_l.length;
			for (int t6690_i = 0; t6690_i < t6689_n; t6690_i++) {
				ArchitectureJunctionDrawing junction = t6688_l[t6690_i];
				{
					if (junction.id == element.id) {
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ArchitectureAnimation.bounds(junction.box), ArchitectureAnimation.bounds(junction.box), null);
					}
				}
			}
			return null;
		} else if (t6686_s == 1) {
			List<ArchitectureGroupDrawing> t6691_l = layout.groups;
			int t6692_n = t6691_l.length;
			for (int t6693_i = 0; t6693_i < t6692_n; t6693_i++) {
				ArchitectureGroupDrawing group = t6691_l[t6693_i];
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
		List<ArchitectureServiceDrawing> t6697_l = layout.services;
		int t6698_n = t6697_l.length;
		for (int t6699_i = 0; t6699_i < t6698_n; t6699_i++) {
			ArchitectureServiceDrawing service = t6697_l[t6699_i];
			{
				if (service.id == id) {
					return service;
				}
			}
		}
		return null;
	}

	static ArchitectureEdgeDrawing? edge(ArchitectureLayout layout, String id) {
		List<ArchitectureEdgeDrawing> t6700_l = layout.edges;
		int t6701_n = t6700_l.length;
		for (int t6702_i = 0; t6702_i < t6701_n; t6702_i++) {
			ArchitectureEdgeDrawing edge = t6700_l[t6702_i];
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
