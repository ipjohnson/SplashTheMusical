// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LayoutCheck {
	static const int Interval = 1024;
	void Function()? _check = null;
	void Function(int)? _nodesAfterNormalize = null;
	int _ticks = 0;
	static final LayoutCheck none = LayoutCheck(null, null);

	LayoutCheck(void Function()? check, void Function(int)? nodesAfterNormalize) {
		this._check = check;
		this._nodesAfterNormalize = nodesAfterNormalize;
	}

	void tick() {
		if ((this._check != null) && ((++this._ticks) >= 1024)) {
			this._ticks = 0;
			this._check!();
		}
	}

	void now() {
		if (this._check != null) {
			this._ticks = 0;
			this._check!();
		}
	}

	void nodesAfterNormalize(int count) {
		if (this._nodesAfterNormalize != null) {
			this._nodesAfterNormalize!(count);
		}
	}
}
