// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitShape {
	int kind = 0;
	late String class_;
	double x = 0.0;
	double y = 0.0;
	double size = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;
	String? paint = null;

	GitShape(int Kind, String Class, double X, double Y, double Size, double X2, double Y2) {
		this.kind = Kind;
		this.class_ = Class;
		this.x = X;
		this.y = Y;
		this.size = Size;
		this.x2 = X2;
		this.y2 = Y2;
	}

	GitShape._copy(GitShape other) {
		this.kind = other.kind;
		this.class_ = other.class_;
		this.x = other.x;
		this.y = other.y;
		this.size = other.size;
		this.x2 = other.x2;
		this.y2 = other.y2;
		this.paint = other.paint;
	}

	GitShape copy() {
		return GitShape._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitShape && this.kind == other.kind && this.class_ == other.class_ && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.size == other.size || (this.size.isNaN && other.size.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && (this.y2 == other.y2 || (this.y2.isNaN && other.y2.isNaN)) && this.paint == other.paint;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.class_, this.x, this.y, this.size, this.x2, this.y2, this.paint);

	GitBox get box {
		int t12194_s;
		return ((t12194_s = this.kind) == 0) ? (GitBox.ofDoubleDoubleDoubleDouble(this.x - this.size, this.y - this.size, 2.0 * this.size, 2.0 * this.size)) : ((t12194_s == 1) ? (GitBox.ofDoubleDoubleDoubleDouble(this.x, this.y, this.size, this.size)) : ((t12194_s == 2) ? (GitBox.ofDoubleDoubleDoubleDouble(math.min(this.x, this.x2), math.min(this.y, this.y2), (this.x2 - this.x).abs(), (this.y2 - this.y).abs())) : (GitBox.ofDoubleDoubleDoubleDouble(this.x - this.size, this.y - this.size, 2.0 * this.size, 2.0 * this.size))));
	}
}
