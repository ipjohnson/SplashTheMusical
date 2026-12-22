// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitArrow {
	late List<(double, double)> points;
	double radius = 0.0;
	int sweep1 = 0;
	int sweep2 = 0;
	int color = 0;
	late String from;
	late String to;

	GitBox get box {
		GitBounds bounds = GitBounds();
		List<(double, double)> t12190_l = this.points;
		int t12191_n = t12190_l.length;
		for (int t12192_i = 0; t12192_i < t12191_n; t12192_i++) {
			(double, double) t12193_e = t12190_l[t12192_i];
			double x = t12193_e.$1;
			double y = t12193_e.$2;
			{
				bounds.add(GitBox.ofDoubleDoubleDoubleDouble(x, y, 0.0, 0.0));
			}
		}
		return bounds.box!;
	}
}
