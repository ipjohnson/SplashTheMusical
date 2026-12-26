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
		List<(double, double)> t12083_l = this.points;
		int t12084_n = t12083_l.length;
		for (int t12085_i = 0; t12085_i < t12084_n; t12085_i++) {
			(double, double) t12086_e = t12083_l[t12085_i];
			double x = t12086_e.$1;
			double y = t12086_e.$2;
			{
				bounds.add(GitBox.ofDoubleDoubleDoubleDouble(x, y, 0.0, 0.0));
			}
		}
		return bounds.box!;
	}
}
