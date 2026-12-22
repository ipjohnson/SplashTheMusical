// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDrawing {
	final List<FlowchartClusterDrawing> clusters = <FlowchartClusterDrawing>[];
	final List<FlowchartEdgeDrawing> edges = <FlowchartEdgeDrawing>[];
	final List<FlowchartNodeDrawing> nodes = <FlowchartNodeDrawing>[];
	final List<FlowchartNodeDrawing> backgrounds = <FlowchartNodeDrawing>[];

	ShapeBounds bounds() {
		ShapeBounds bounds = ShapeBounds.none;
		List<FlowchartClusterDrawing> t10411_l = this.clusters;
		int t10412_n = t10411_l.length;
		for (int t10413_i = 0; t10413_i < t10412_n; t10413_i++) {
			FlowchartClusterDrawing cluster = t10411_l[t10413_i];
			{
				List<ShapeElement>? frames = null;
				if ((frames = cluster.rough) != null) {
					List<ShapeElement> t10415_l = frames!;
					int t10416_n = t10415_l.length;
					for (int t10417_i = 0; t10417_i < t10416_n; t10417_i++) {
						ShapeElement frame = t10415_l[t10417_i];
						{
							bounds = bounds.union(frame.bounds());
						}
					}
				} else if ((cluster.width > 0.0) && (cluster.height > 0.0)) {
					bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, cluster.y, cluster.x + cluster.width, cluster.y + cluster.height));
				}
				if (cluster.label.hasText) {
					bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.labelX, cluster.labelY, cluster.labelX + cluster.label.width, cluster.labelY + cluster.label.height));
				}
			}
		}
		List<FlowchartEdgeDrawing> t10418_l = this.edges;
		int t10419_n = t10418_l.length;
		for (int t10420_i = 0; t10420_i < t10419_n; t10420_i++) {
			FlowchartEdgeDrawing edge = t10418_l[t10420_i];
			{
				bounds = bounds.union(edge.pathBounds);
				FlowchartLabelBox? label = null;
				if (((label = edge.label) != null) && (label!.hasText == true)) {
					double x = edge.labelX - (label!.width / 2.0);
					double y = edge.labelY - (label!.height / 2.0);
					bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + label!.width, y + label!.height));
				}
				FlowchartStepBadge? badge = null;
				if ((badge = edge.badge) != null) {
					double R = 9.0;
					bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(badge!.x - 9.0, badge!.y - 9.0, badge!.x + 9.0, badge!.y + 9.0));
				}
				List<FlowchartTerminalLabel> t10424_l = edge.terminals;
				int t10425_n = t10424_l.length;
				for (int t10426_i = 0; t10426_i < t10425_n; t10426_i++) {
					FlowchartTerminalLabel terminal = t10424_l[t10426_i];
					{
						if (!terminal.label.hasText) {
							continue;
						}
						FlowchartLabelBox box = terminal.label;
						double x = terminal.x - (box.width / 2.0);
						double y = terminal.y - (box.height / 2.0);
						double width = box.html ? math.max((FlowchartDrawing.textLength(box.lines) * 9).toDouble(), box.width) : box.width;
						bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + width, y + box.height));
					}
				}
			}
		}
		List<FlowchartNodeDrawing> t10427_l = this.nodes;
		int t10428_n = t10427_l.length;
		for (int t10429_i = 0; t10429_i < t10428_n; t10429_i++) {
			FlowchartNodeDrawing node = t10427_l[t10429_i];
			{
				FlowchartDrawing? subgraph = null;
				ShapeBounds inner = ((subgraph = node.subgraph) != null) ? subgraph!.bounds() : ((node.geometry == null) ? ShapeBounds.none : node.geometry!.bounds);
				bounds = bounds.union(inner.offset(ShapePoint.ofDoubleDouble(node.x, node.y)));
			}
		}
		return bounds;
	}

	static int textLength(List<List<LabelRun>> lines) {
		int length = 0;
		List<List<LabelRun>> t10431_l = lines;
		int t10432_n = t10431_l.length;
		for (int t10433_i = 0; t10433_i < t10432_n; t10433_i++) {
			List<LabelRun> line = t10431_l[t10433_i];
			{
				List<LabelRun> t10434_l = line;
				int t10435_n = t10434_l.length;
				for (int t10436_i = 0; t10436_i < t10435_n; t10436_i++) {
					LabelRun run = t10434_l[t10436_i];
					{
						length = CheckedMath.addIntInt(length, run.text.length);
					}
				}
			}
		}
		return length;
	}
}
