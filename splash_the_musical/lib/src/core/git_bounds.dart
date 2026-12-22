// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitBounds {
	bool _any = false;
	double _left = 0.0;
	double _top = 0.0;
	double _right = 0.0;
	double _bottom = 0.0;

	GitBounds();

	GitBounds._copy(GitBounds other) {
		this._any = other._any;
		this._left = other._left;
		this._top = other._top;
		this._right = other._right;
		this._bottom = other._bottom;
	}

	GitBounds copy() {
		return GitBounds._copy(this);
	}

	GitBox? get box {
		return this._any ? (GitBox.ofDoubleDoubleDoubleDouble(this._left, this._top, this._right - this._left, this._bottom - this._top)) : null;
	}

	void add(GitBox? box) {
		if (box == null) {
			return;
		}
		if (!this._any) {
			double t12186_d = box!.x;
			double t12187_d = box!.y;
			double t12188_d = box!.right;
			double t12189_d = box!.bottom;
			this._any = true;
			this._left = t12186_d;
			this._top = t12187_d;
			this._right = t12188_d;
			this._bottom = t12189_d;
			return;
		}
		this._left = math.min(this._left, box!.x);
		this._top = math.min(this._top, box!.y);
		this._right = math.max(this._right, box!.right);
		this._bottom = math.max(this._bottom, box!.bottom);
	}
}
