// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseTilingOrganization {
	final List<List<CoseNode>> rows = <List<CoseNode>>[];
	final List<double> rowWidth = <double>[];
	final List<double> rowHeight = <double>[];
	double width = 0.0;
	double height = 0.0;
	double verticalPadding = 0.0;
	double horizontalPadding = 0.0;

	CoseTilingOrganization(double verticalPadding, double horizontalPadding) {
		this.verticalPadding = verticalPadding;
		this.horizontalPadding = horizontalPadding;
	}
}
