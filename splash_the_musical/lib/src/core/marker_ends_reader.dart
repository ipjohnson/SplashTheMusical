// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MarkerEndsReader {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;
	bool failed = false;

	MarkerEndsReader.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t21992_o = text_o;
		int t21993_n = text_n;
		this.text_a = text_a;
		this._text_o = t21992_o;
		this._text_n = t21993_n;
	}

	MarkerEndsReader();

	MarkerEndsReader._copy(MarkerEndsReader other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
		this.failed = other.failed;
	}

	MarkerEndsReader copy() {
		return MarkerEndsReader._copy(this);
	}

	bool more() {
		this.skip();
		return (this._at < this._text_n) && (!this.failed);
	}

	bool next(Uint16List command) {
		if (!this.more()) {
			return false;
		}
		int t21994_p = 0;
		if (CharIsAscii.isAsciiLetter(this.text_a[this._text_o + this._at]) && (!(((((t21994_p = this.text_a[this._text_o + this._at]) == 101) || (t21994_p == 69)) || (t21994_p == 78)) || (t21994_p == 73)))) {
			command[0] = this.text_a[this._text_o + (this._at++)];
		} else {
			int t21995_p;
			if ((((t21995_p = command[0]) == 0) || (t21995_p == 90)) || (t21995_p == 122)) {
				return false;
			}
		}
		return true;
	}

	double number() {
		this.skip();
		if (this.failed) {
			return double.nan;
		}
		int start = this._at;
		int t21996_p = 0;
		if ((this._at < this._text_n) && (((t21996_p = this.text_a[this._text_o + this._at]) == 45) || (t21996_p == 43))) {
			this._at++;
		}
		bool dot = false;
		while ((this._at < this._text_n) && (CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this._at]) || ((this.text_a[this._text_o + this._at] == 46) && (!dot)))) {
			dot |= this.text_a[this._text_o + this._at] == 46;
			this._at++;
		}
		int t21997_p = 0;
		if ((this._at < this._text_n) && (((t21997_p = this.text_a[this._text_o + this._at]) == 101) || (t21997_p == 69))) {
			this._at++;
			int t21998_p = 0;
			if ((this._at < this._text_n) && (((t21998_p = this.text_a[this._text_o + this._at]) == 45) || (t21998_p == 43))) {
				this._at++;
			}
			while ((this._at < this._text_n) && CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this._at])) {
				this._at++;
			}
		}
		Float64List number = Float64List(1);
		if ((!(doubleTryParseSpan(this.text_a, this._text_o + start, this._at - start, 167, number))) || (!number[0].isFinite)) {
			this.failed = true;
			return double.nan;
		}
		return number[0];
	}

	void skip() {
		while ((this._at < this._text_n) && (CharIsWhiteSpace.isWhiteSpace(this.text_a[this._text_o + this._at]) || (this.text_a[this._text_o + this._at] == 44))) {
			this._at++;
		}
	}
}
