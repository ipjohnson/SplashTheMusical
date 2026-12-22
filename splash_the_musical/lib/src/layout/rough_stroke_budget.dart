// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughStrokeBudget {
	static const int MinCharsPerStroke = 19;
	int _maxChars = 0;
	bool _light = false;
	void Function(int)? _exceeded = null;
	int _strokes = 0;
	static final RoughStrokeBudget none = RoughStrokeBudget(2147483647, null, false);

	RoughStrokeBudget(int maxChars, void Function(int)? exceeded, bool light) {
		this._maxChars = maxChars;
		this._exceeded = exceeded;
		this._light = light;
	}

	bool get light {
		return this._light;
	}

	void add(double strokes) {
		if ((this._exceeded == null) || (!(strokes > 0.0))) {
			return;
		}
		this._strokes = (strokes >= ((9223372036854775807 - this._strokes).toDouble())) ? 9223372036854775807 : (this._strokes + (strokes.toInt()));
		int charsPerStroke = this._light ? 8 : 19;
		int chars_ = (this._strokes >= (9223372036854775807 ~/ (charsPerStroke))) ? 9223372036854775807 : (this._strokes * (charsPerStroke));
		if (chars_ > (this._maxChars)) {
			this._exceeded!(chars_);
		}
	}

	void path(int length) {
		if ((this._exceeded != null) && (length > this._maxChars)) {
			this._exceeded!(length);
		}
	}
}
