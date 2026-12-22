// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class CoseBilkentLayout {

	static (List<CosePositionedNode?>, List<CosePositionedEdge?>) execute(List<CoseLayoutNode> nodes, List<CoseLayoutEdge> edges, CoseRandom random, LayoutCheck? check) {
		if (nodes == null) {
			throw ArgumentError("ArgumentNullException: nodes");
		}
		if (edges == null) {
			throw ArgumentError("ArgumentNullException: edges");
		}
		Map<String, int> index = <String, int>{};
		List<CoseInputNode?> inputs = List<CoseInputNode?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			CoseLayoutNode node = nodes[i];
			if (!dictionaryTryAdd(index, node.id, i)) {
				throw ArgumentError("ArgumentException");
			}
			CoseInputNode input = CoseInputNode.ofDoubleDoubleDoubleDouble(node.width, node.height, node.x ?? 0.0, node.y ?? 0.0);
			input.id = node.id;
			inputs[i] = input;
		}
		List<(int, int)?> ends = List<(int, int)?>.filled(edges.length, null);
		Set<(int, int)> pairs = <(int, int)>{};
		for (int i = 0; i < edges.length; i++) {
			CoseLayoutEdge edge = edges[i];
			Int32List source = Int32List(1);
			Int32List target = Int32List(1);
			if ((!(dictionaryTryGetValue<String, int>(index, edge.start, source, 0))) || (!(dictionaryTryGetValue<String, int>(index, edge.end, target, 0)))) {
				throw ArgumentError("ArgumentException");
			}
			if ((source[0] == target[0]) || (!pairs.add((math.min(source[0], target[0]), math.max(source[0], target[0]))))) {
				throw Exception("NotSupportedException");
			}
			ends[i] = (source[0], target[0]);
		}
		List<(double, double)?> centers = CoseLayout.run(inputs.cast<CoseInputNode>(), ends.cast<(int, int)>(), CoseOptions.mermaid, random, check);
		List<CosePositionedNode?> positioned = List<CosePositionedNode?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			(double, double) t1_t = centers[i]!;
			double center_1 = t1_t.$1;
			double center_2 = t1_t.$2;
			positioned[i] = CosePositionedNode.ofStringDoubleDouble(nodes[i].id, center_1, center_2);
		}
		List<CosePositionedEdge?> routed = List<CosePositionedEdge?>.filled(edges.length, null);
		for (int i = 0; i < edges.length; i++) {
			(double, double) t2_t = centers[ends[i]!.$1]!;
			double sx = t2_t.$1;
			double sy = t2_t.$2;
			(double, double) t3_t = centers[ends[i]!.$2]!;
			double tx = t3_t.$1;
			double ty = t3_t.$2;
			(double, double) t4_t = CoseBilkentLayout.straightEnd(sx, sy, tx, ty);
			double endX = t4_t.$1;
			double endY = t4_t.$2;
			(double, double) t5_t = CoseBilkentLayout.straightEnd(tx, ty, sx, sy);
			double startX = t5_t.$1;
			double startY = t5_t.$2;
			routed[i] = CosePositionedEdge.ofStringStringStringDoubleDoubleDoubleDoubleDoubleDouble(edges[i].id, edges[i].start, edges[i].end, startX, startY, (((startX + endX) + startX) + endX) / 4.0, (((startY + endY) + startY) + endY) / 4.0, endX, endY);
		}
		return (positioned, routed);
	}

	static (double, double) straightEnd(double fromX, double fromY, double centerX, double centerY) {
		double radius = 15.0;
		double dispX = (centerX - fromX) / 15.0;
		double dispY = (centerY - fromY) / 15.0;
		double len = math.sqrt((dispX * dispX) + (dispY * dispY));
		double newLength = len - 1.0;
		double intersectX = double.nan;
		double intersectY = double.nan;
		if (!(newLength < 0.0)) {
			double lenProportion = newLength / len;
			intersectX = ((centerX - fromX) * lenProportion) + fromX;
			intersectY = ((centerY - fromY) * lenProportion) + fromY;
		}
		double x = intersectX - fromX;
		double y = intersectY - fromY;
		double length = math.sqrt((x * x) + (y * y));
		double lenRatio = (length - 0.0) / length;
		if (lenRatio < 0.0) {
			lenRatio = 1E-05;
		}
		return (fromX + (lenRatio * x), fromY + (lenRatio * y));
	}
}
