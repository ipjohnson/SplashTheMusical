// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartTitleClearing {
	static const double Gap = 4.0;
	static const double Inset = 8.0;

	static void apply(FlowchartDrawing drawing) {
		List<FlowchartNodeDrawing> t11347_l = drawing.nodes;
		int t11348_n = t11347_l.length;
		for (int t11349_i = 0; t11349_i < t11348_n; t11349_i++) {
			FlowchartNodeDrawing node = t11347_l[t11349_i];
			{
				FlowchartDrawing? subgraph = null;
				if ((subgraph = node.subgraph) != null) {
					FlowchartTitleClearing.apply(subgraph!);
				}
			}
		}
		List<ShapePoint>? points = null;
		List<(double, double)>? spans = null;
		List<FlowchartClusterDrawing> t11351_l = drawing.clusters;
		int t11352_n = t11351_l.length;
		for (int t11353_i = 0; t11353_i < t11352_n; t11353_i++) {
			FlowchartClusterDrawing cluster = t11351_l[t11353_i];
			{
				FlowchartLabelBox label = cluster.label;
				if ((((!label.hasText) || cluster.labelTurned) || (cluster.laneTitle != null)) || (cluster.boundaryTab != null)) {
					continue;
				}
				double half = label.width / 2.0;
				double top = cluster.labelY;
				double bottom = cluster.labelY + label.height;
				ShapeBounds title = ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.labelX - 4.0, top, (cluster.labelX + label.width) + 4.0, bottom);
				if (!FlowchartTitleClearing.reaches(drawing, title)) {
					continue;
				}
				points = points ?? (<ShapePoint>[]);
				spans = spans ?? (<(double, double)>[]);
				spans!.clear();
				ShapeBounds band = ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, top, cluster.x + cluster.width, bottom);
				List<FlowchartEdgeDrawing> t11354_l = drawing.edges;
				int t11355_n = t11354_l.length;
				for (int t11356_i = 0; t11356_i < t11355_n; t11356_i++) {
					FlowchartEdgeDrawing edge = t11354_l[t11356_i];
					{
						if (!FlowchartTitleClearing.overlaps(edge.pathBounds, band)) {
							continue;
						}
						points!.clear();
						FlowchartLabelSeparation.addPathPoints(chars(edge.pathData), 0, edge.pathData.length, points!);
						for (int i = 1; i < points!.length; i++) {
							ShapePoint a = points![i - 1];
							ShapePoint b = points![i];
							if ((math.min(a.y, b.y) < bottom) && (math.max(a.y, b.y) > top)) {
								spans!.add(((math.min(a.x, b.x) - 4.0) - half, (math.max(a.x, b.x) + 4.0) + half));
							}
						}
					}
				}
				double centre = cluster.labelX + half;
				if (!FlowchartTitleClearing.hit(spans!, centre, 4.0)) {
					continue;
				}
				double middle = cluster.x + (cluster.width / 2.0);
				double room = ((cluster.width / 2.0) - 8.0) - half;
				bool found = false;
				double best = 0.0;
				void consider(double c) {
					if (((c - middle).abs() > room) || FlowchartTitleClearing.hit(spans!, c, 0.0)) {
						return;
					}
					double distance = (c - centre).abs();
					double bestDistance = (best - centre).abs();
					if (((!found) || (distance < bestDistance)) || ((distance == bestDistance) && (c < best))) {
						best = c;
						found = true;
					}
				}
				List<(double, double)> t11357_l = spans!;
				int t11358_n = t11357_l.length;
				for (int t11359_i = 0; t11359_i < t11358_n; t11359_i++) {
					(double, double) t11360_e = t11357_l[t11359_i];
					double low = t11360_e.$1;
					double high = t11360_e.$2;
					{
						consider(low);
						consider(high);
					}
				}
				if (found) {
					cluster.labelX = best - half;
				}
			}
		}
	}

	static bool reaches(FlowchartDrawing drawing, ShapeBounds title) {
		List<FlowchartEdgeDrawing> t11361_l = drawing.edges;
		int t11362_n = t11361_l.length;
		for (int t11363_i = 0; t11363_i < t11362_n; t11363_i++) {
			FlowchartEdgeDrawing edge = t11361_l[t11363_i];
			{
				if (FlowchartTitleClearing.overlaps(edge.pathBounds, title)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool overlaps(ShapeBounds a, ShapeBounds b) {
		return (((a.minX < b.maxX) && (a.maxX > b.minX)) && (a.minY < b.maxY)) && (a.maxY > b.minY);
	}

	static bool hit(List<(double, double)> spans, double c, double d) {
		List<(double, double)> t11364_l = spans;
		int t11365_n = t11364_l.length;
		for (int t11366_i = 0; t11366_i < t11365_n; t11366_i++) {
			(double, double) t11367_e = t11364_l[t11366_i];
			double low = t11367_e.$1;
			double high = t11367_e.$2;
			{
				if ((c > (low + d)) && (c < (high - d))) {
					return true;
				}
			}
		}
		return false;
	}
}
