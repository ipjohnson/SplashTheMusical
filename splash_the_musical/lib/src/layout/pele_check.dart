// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleCheck {
	static const int Interval = 256;
	void Function()? _callback = null;
	int _ticks = 0;

	PeleCheck(void Function()? callback) {
		this._callback = callback;
	}

	void tick() {
		if (this._callback != null) {
			this._ticks++;
			if (this._ticks >= 256) {
				this._ticks = 0;
				this._callback!();
			}
		}
	}

	void now() {
		if (this._callback != null) {
			this._ticks = 0;
			this._callback!();
		}
	}
}
