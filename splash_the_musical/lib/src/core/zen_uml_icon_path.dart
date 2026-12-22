// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlIconPath {
	late String d;
	double? strokeWidth = null;

	ZenUmlIconPath(String D, double? StrokeWidth) {
		this.d = D;
		this.strokeWidth = StrokeWidth;
	}

	ZenUmlIconPath._copy(ZenUmlIconPath other) {
		this.d = other.d;
		this.strokeWidth = other.strokeWidth;
	}

	ZenUmlIconPath copy() {
		return ZenUmlIconPath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlIconPath && this.d == other.d && (this.strokeWidth == other.strokeWidth || ((this.strokeWidth?.isNaN ?? false) && (other.strokeWidth?.isNaN ?? false)));
	}

	@override
	int get hashCode => Object.hash(this.d, this.strokeWidth);
}
