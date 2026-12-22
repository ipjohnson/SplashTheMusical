// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Position {

	static void run(LayoutGraph g) {
		g = Util.asNonCompoundGraph(g);
		List<Int32List?> layering = Util.buildLayerMatrix(g, g.scratch.takeMatrix());
		Position.positionY(g, layering);
		Float64List xs = BrandesKopf.positionX(g, layering);
		List<Int32List?> t771_a = layering;
		int t772_o = 0;
		int t773_n = layering.length;
		for (int t774_i = 0; t774_i < t773_n; t774_i++) {
			Int32List layer = t771_a[t772_o + t774_i]!;
			{
				Int32List t775_a = layer;
				int t776_o = 0;
				int t777_n = layer.length;
				for (int t778_i = 0; t778_i < t777_n; t778_i++) {
					int v = t775_a[t776_o + t778_i];
					{
						g.check.tick();
						g.node(v).x = xs[v];
					}
				}
			}
		}
		g.scratch.giveMatrix(layering);
	}

	static void positionY(LayoutGraph g, List<Int32List?> layering) {
		double rankSep = g.label.rankSep;
		double prevY = 0.0;
		List<Int32List?> t779_a = layering;
		int t780_o = 0;
		int t781_n = layering.length;
		for (int t782_i = 0; t782_i < t781_n; t782_i++) {
			Int32List layer = t779_a[t780_o + t782_i]!;
			{
				double maxHeight = double.nan;
				Int32List t783_a = layer;
				int t784_o = 0;
				int t785_n = layer.length;
				for (int t786_i = 0; t786_i < t785_n; t786_i++) {
					int v = t783_a[t784_o + t786_i];
					{
						g.check.tick();
						double height = g.node(v).height;
						if (maxHeight.isNaN || (height > maxHeight)) {
							maxHeight = height;
						}
					}
				}
				Int32List t787_a = layer;
				int t788_o = 0;
				int t789_n = layer.length;
				for (int t790_i = 0; t790_i < t789_n; t790_i++) {
					int v = t787_a[t788_o + t790_i];
					{
						g.node(v).y = prevY + (maxHeight / 2.0);
					}
				}
				prevY += maxHeight + rankSep;
			}
		}
	}
}
