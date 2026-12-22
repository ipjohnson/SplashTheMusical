// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class MarkerOffsets {
	static final List<(String, double)> line = <(String, double)>[("aggregation", 17.25), ("extension", 17.25), ("composition", 17.25), ("dependency", 6.0), ("lollipop", 13.5), ("arrow_point", 4.0), ("arrow_barb", 0.0), ("arrow_barb_neo", 5.5)];
	static final List<(String, double)> dash = <(String, double)>[("arrow_point", 4.0), ("arrow_cross", 12.5), ("arrow_circle", 12.5), ("arrow_open_head", 4.0), ("arrow_hollow_circle", 8.0)];

	static double? lineOffset(String? arrowType) {
		return MarkerOffsets.find(MarkerOffsets.line, arrowType);
	}

	static double? dashOffset(String? arrowType) {
		return MarkerOffsets.find(MarkerOffsets.dash, arrowType);
	}

	static double? find(List<(String, double)> offsets, String? arrowType) {
		List<(String, double)> t1176_l = offsets;
		int t1177_n = t1176_l.length;
		for (int t1178_i = 0; t1178_i < t1177_n; t1178_i++) {
			(String, double) t1179_e = t1176_l[t1178_i];
			String type = t1179_e.$1;
			double offset = t1179_e.$2;
			{
				if (type! == arrowType) {
					return offset;
				}
			}
		}
		return null;
	}
}
