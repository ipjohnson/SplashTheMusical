// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class CurveNames {
	static final List<(String, int)> all = <(String, int)>[("basis", 0), ("bumpX", 1), ("bumpY", 2), ("cardinal", 3), ("catmullRom", 4), ("linear", 5), ("monotoneX", 6), ("monotoneY", 7), ("natural", 8), ("step", 9), ("stepAfter", 10), ("stepBefore", 11), ("rounded", 12)];

	static bool tryParse(String? name, Int32List curve) {
		List<(String, int)> t1180_l = CurveNames.all;
		int t1181_n = t1180_l.length;
		for (int t1182_i = 0; t1182_i < t1181_n; t1182_i++) {
			(String, int) t1183_e = t1180_l[t1182_i];
			String text = t1183_e.$1;
			int value = t1183_e.$2;
			{
				if (text! == name) {
					curve[0] = value;
					return true;
				}
			}
		}
		curve[0] = 0;
		return false;
	}

	static int parse(String? name) {
		Int32List curve = Int32List(1);
		return CurveNames.tryParse(name, curve) ? curve[0] : 0;
	}

	static String name(int curve) {
		return CurveNames.all[curve].$1;
	}
}
