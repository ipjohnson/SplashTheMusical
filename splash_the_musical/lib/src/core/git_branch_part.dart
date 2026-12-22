// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitBranchPart {
	late String name;
	double color = 0.0;
	double x1 = 0.0;
	double y1 = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;
	GitBox background = GitBox();
	double radius = 0.0;
	(double, double)? backgroundMove = null;
	bool neo = false;
	double labelX = 0.0;
	double labelY = 0.0;
	late List<String> rows;
	GitBox labelBox = GitBox();

	GitBox get lineBox {
		return GitBox.ofDoubleDoubleDoubleDouble(math.min(this.x1, this.x2), math.min(this.y1, this.y2), (this.x2 - this.x1).abs(), (this.y2 - this.y1).abs());
	}
}
