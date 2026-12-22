// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitTag {
	late String text;
	late List<ShapePoint> points;
	double holeX = 0.0;
	double holeY = 0.0;
	double textX = 0.0;
	double textY = 0.0;
	GitTransform shape = GitTransform();
	GitTransform textTransform = GitTransform();
	GitBox box = GitBox();
	GitBox holeBox = GitBox();
}
