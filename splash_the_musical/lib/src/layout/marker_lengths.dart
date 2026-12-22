// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class MarkerLengths {
	static final List<(String, double)> lengths = <(String, double)>[("arrow_cross", 14.0), ("arrow_point", 15.0), ("arrow_barb", 16.0), ("arrow_barb_neo", 16.0), ("arrow_circle", 18.0), ("arrow_open_head", 14.0), ("arrow_hollow_circle", 17.0), ("arrow_hierarchy", 10.0), ("aggregation", 18.0), ("extension", 18.0), ("composition", 18.0), ("dependency", 13.0), ("lollipop", 14.0), ("only_one", 15.0), ("zero_or_one", 27.0), ("one_or_more", 24.0), ("zero_or_more", 36.0), ("requirement_arrow", 20.0), ("requirement_contains", 20.0)];

	static double of(String? arrowType) {
		List<(String, double)> t1172_l = MarkerLengths.lengths;
		int t1173_n = t1172_l.length;
		for (int t1174_i = 0; t1174_i < t1173_n; t1174_i++) {
			(String, double) t1175_e = t1172_l[t1174_i];
			String type = t1175_e.$1;
			double length = t1175_e.$2;
			{
				if (type! == arrowType) {
					return length;
				}
			}
		}
		return 0.0;
	}
}
