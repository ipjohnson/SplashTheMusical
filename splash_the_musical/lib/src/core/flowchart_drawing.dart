// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDrawing {
	bool labelTags = false;
	final List<FlowchartClusterDrawing> clusters = <FlowchartClusterDrawing>[];
	final List<FlowchartEdgeDrawing> edges = <FlowchartEdgeDrawing>[];
	final List<FlowchartNodeDrawing> nodes = <FlowchartNodeDrawing>[];
	final List<FlowchartNodeDrawing> backgrounds = <FlowchartNodeDrawing>[];

	ShapeBounds bounds() {
		ShapeBounds bounds = ShapeBounds.none;
		List<FlowchartClusterDrawing> t10283_l = this.clusters;
		int t10284_n = t10283_l.length;
		for (int t10285_i = 0; t10285_i < t10284_n; t10285_i++) {
			FlowchartClusterDrawing cluster = t10283_l[t10285_i];
			{
				List<ShapeElement>? frames = null;
				if ((frames = cluster.rough) != null) {
					List<ShapeElement> t10287_l = frames!;
					int t10288_n = t10287_l.length;
					for (int t10289_i = 0; t10289_i < t10288_n; t10289_i++) {
						ShapeElement frame = t10287_l[t10289_i];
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
		List<FlowchartEdgeDrawing> t10290_l = this.edges;
		int t10291_n = t10290_l.length;
		for (int t10292_i = 0; t10292_i < t10291_n; t10292_i++) {
			FlowchartEdgeDrawing edge = t10290_l[t10292_i];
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
				List<FlowchartTerminalLabel> t10296_l = edge.terminals;
				int t10297_n = t10296_l.length;
				for (int t10298_i = 0; t10298_i < t10297_n; t10298_i++) {
					FlowchartTerminalLabel terminal = t10296_l[t10298_i];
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
		List<FlowchartNodeDrawing> t10299_l = this.nodes;
		int t10300_n = t10299_l.length;
		for (int t10301_i = 0; t10301_i < t10300_n; t10301_i++) {
			FlowchartNodeDrawing node = t10299_l[t10301_i];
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
		List<List<LabelRun>> t10303_l = lines;
		int t10304_n = t10303_l.length;
		for (int t10305_i = 0; t10305_i < t10304_n; t10305_i++) {
			List<LabelRun> line = t10303_l[t10305_i];
			{
				List<LabelRun> t10306_l = line;
				int t10307_n = t10306_l.length;
				for (int t10308_i = 0; t10308_i < t10307_n; t10308_i++) {
					LabelRun run = t10306_l[t10308_i];
					{
						length = CheckedMath.addIntInt(length, run.text.length);
					}
				}
			}
		}
		return length;
	}
}
