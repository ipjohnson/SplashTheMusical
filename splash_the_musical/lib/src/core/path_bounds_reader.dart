// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PathBoundsReader {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;
	bool failed = false;

	PathBoundsReader.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t21207_o = text_o;
		int t21208_n = text_n;
		this.text_a = text_a;
		this._text_o = t21207_o;
		this._text_n = t21208_n;
	}

	PathBoundsReader();

	PathBoundsReader._copy(PathBoundsReader other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
		this.failed = other.failed;
	}

	PathBoundsReader copy() {
		return PathBoundsReader._copy(this);
	}

	bool next(Uint16List command) {
		this.skip();
		if ((this._at >= this._text_n) || this.failed) {
			return false;
		}
		if (this.notFinite()) {
			this.failed = true;
			return false;
		}
		int t21209_p = 0;
		if (CharIsAscii.isAsciiLetter(this.text_a[this._text_o + this._at]) && (!(((t21209_p = this.text_a[this._text_o + this._at]) == 101) || (t21209_p == 69)))) {
			command[0] = this.text_a[this._text_o + (this._at++)];
		} else if (command[0] == 0) {
			throw FormatException("Path data starts without a command");
		}
		return true;
	}

	double number() {
		this.skip();
		if (this.failed || this.notFinite()) {
			this.failed = true;
			return double.nan;
		}
		int start = this._at;
		int t21210_p = 0;
		if ((this._at < this._text_n) && (((t21210_p = this.text_a[this._text_o + this._at]) == 45) || (t21210_p == 43))) {
			this._at++;
		}
		while ((this._at < this._text_n) && (CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this._at]) || (this.text_a[this._text_o + this._at] == 46))) {
			this._at++;
		}
		int t21211_p = 0;
		if ((this._at < this._text_n) && (((t21211_p = this.text_a[this._text_o + this._at]) == 101) || (t21211_p == 69))) {
			this._at++;
			int t21212_p = 0;
			if ((this._at < this._text_n) && (((t21212_p = this.text_a[this._text_o + this._at]) == 45) || (t21212_p == 43))) {
				this._at++;
			}
			while ((this._at < this._text_n) && CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this._at])) {
				this._at++;
			}
		}
		Uint16List number_a = this.text_a;
		int number_o = this._text_o + start;
		int number_n = this._at - start;
		Float64List value = Float64List(1);
		return JsNumberParse.tryExact(number_a, number_o, number_n, value) ? value[0] : (doubleParseSpan(number_a, number_o, number_n, 167));
	}

	bool notFinite() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t21213_p = 0;
		if ((rest_n > 0) && (((t21213_p = rest_a[rest_o]) == 45) || (t21213_p == 43))) {
			int t21214_o = rest_o + 1;
			int t21215_n = rest_n - 1;
			rest_a = rest_a;
			rest_o = t21214_o;
			rest_n = t21215_n;
		}
		return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("NaN"), 0, 3) || CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("Infinity"), 0, 8);
	}

	void skip() {
		while ((this._at < this._text_n) && (CharIsWhiteSpace.isWhiteSpace(this.text_a[this._text_o + this._at]) || (this.text_a[this._text_o + this._at] == 44))) {
			this._at++;
		}
	}
}
