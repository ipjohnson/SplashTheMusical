// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewLine extends TreeViewPart {
	double x1 = 0.0;
	double y1 = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;

	TreeViewLine(double x1, double y1, double x2, double y2) {
		this.x1 = x1;
		this.y1 = y1;
		this.x2 = x2;
		this.y2 = y2;
	}

	bool equals(Object? obj) {
		TreeViewLine? other = null;
		return (((((other = obj is TreeViewLine ? obj as TreeViewLine : null) != null) && DoubleTests.equals(this.x1, other!.x1)) && DoubleTests.equals(this.y1, other!.y1)) && DoubleTests.equals(this.x2, other!.x2)) && DoubleTests.equals(this.y2, other!.y2);
	}

	@override
	bool operator ==(Object other) => equals(other);

	int getHashCode() {
		return HashCodeCombine.combineIntIntIntInt(HashCodeCombine.hashDouble(this.x1), HashCodeCombine.hashDouble(this.y1), HashCodeCombine.hashDouble(this.x2), HashCodeCombine.hashDouble(this.y2));
	}

	@override
	int get hashCode => getHashCode();
}
