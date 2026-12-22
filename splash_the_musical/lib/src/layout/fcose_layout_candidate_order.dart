// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseLayoutCandidateOrder {
	static final FcoseLayoutCandidateOrder Instance = FcoseLayoutCandidateOrder();

	int compare(FcoseLayoutCandidate x, FcoseLayoutCandidate y) {
		int byColumn = NumberCompare.compareToDoubleDouble(x.column, y.column);
		if (byColumn != 0) {
			return byColumn;
		}
		int byRow = NumberCompare.compareToDoubleDouble(x.row, y.row);
		return (byRow != 0) ? byRow : x.order.compareTo(y.order);
	}
}
