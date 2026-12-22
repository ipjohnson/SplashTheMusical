// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlReturnGeometry {
	double fromX = 0.0;
	double toX = 0.0;
	double y = 0.0;
	late String label;
	bool isReverse = false;
	bool isSelf = false;
	String? number = null;
	late String from;
	late String to;

	ZenUmlReturnGeometry(double FromX, double ToX, double Y, String Label, bool IsReverse, bool IsSelf, String? Number, String From, String To) {
		this.fromX = FromX;
		this.toX = ToX;
		this.y = Y;
		this.label = Label;
		this.isReverse = IsReverse;
		this.isSelf = IsSelf;
		this.number = Number;
		this.from = From;
		this.to = To;
	}

	ZenUmlReturnGeometry._copy(ZenUmlReturnGeometry other) {
		this.fromX = other.fromX;
		this.toX = other.toX;
		this.y = other.y;
		this.label = other.label;
		this.isReverse = other.isReverse;
		this.isSelf = other.isSelf;
		this.number = other.number;
		this.from = other.from;
		this.to = other.to;
	}

	ZenUmlReturnGeometry copy() {
		return ZenUmlReturnGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlReturnGeometry && (this.fromX == other.fromX || (this.fromX.isNaN && other.fromX.isNaN)) && (this.toX == other.toX || (this.toX.isNaN && other.toX.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.label == other.label && this.isReverse == other.isReverse && this.isSelf == other.isSelf && this.number == other.number && this.from == other.from && this.to == other.to;
	}

	@override
	int get hashCode => Object.hash(this.fromX, this.toX, this.y, this.label, this.isReverse, this.isSelf, this.number, this.from, this.to);
}
