// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgValueHandler {
	late SvgWriter _writer;
	int _length = 0;

	SvgValueHandler.ofIntIntSvgWriter(int literalLength, int formattedCount, SvgWriter writer) {
		this._writer = writer;
		this._length = 0;
		writer.valueBuffer(literalLength + (formattedCount * 16));
	}

	SvgValueHandler();

	SvgValueHandler._copy(SvgValueHandler other) {
		this._writer = other._writer;
		this._length = other._length;
	}

	SvgValueHandler copy() {
		return SvgValueHandler._copy(this);
	}

	(Uint16List, int, int) get text {
		return (this._writer.valueChars, 0, this._length);
	}

	void appendLiteral(String text) {
		this.appendFormattedCharSpan(chars(text), 0, text.length);
	}

	void appendFormattedCharSpan(Uint16List text_a, int text_o, int text_n) {
		(Uint16List, int, int) t22296_r = this.room(text_n);
		Uint16List t22293_a = t22296_r.$1;
		int t22294_o = t22296_r.$2;
		int t22295_n = t22296_r.$3;
		t22293_a.setRange(t22294_o, t22294_o + text_n, text_a, text_o);
		this._length += text_n;
	}

	void appendFormattedString(String? text) {
		this.appendFormattedCharSpan(chars(text ?? ""), 0, (text ?? "").length);
	}

	void appendFormattedChar(int c) {
		(Uint16List, int, int) t22300_r = this.room(1);
		Uint16List t22297_a = t22300_r.$1;
		int t22298_o = t22300_r.$2;
		int t22299_n = t22300_r.$3;
		t22297_a[t22298_o] = c;
		this._length++;
	}

	void appendFormattedDouble(double value) {
		(Uint16List, int, int) t22304_r = this.room(32);
		Uint16List t22301_a = t22304_r.$1;
		int t22302_o = t22304_r.$2;
		int t22303_n = t22304_r.$3;
		this._length += JsNumber.format(value, t22301_a, t22302_o, t22303_n);
	}

	void appendFormattedInt(int value) {
		Int32List written = Int32List(1);
		(Uint16List, int, int) t22308_r = this.room(11);
		Uint16List t22305_a = t22308_r.$1;
		int t22306_o = t22308_r.$2;
		int t22307_n = t22308_r.$3;
		NumberFormat.tryFormatIntCharSpanOutInt(value, t22305_a, t22306_o, t22307_n, written);
		this._length += written[0];
	}

	(Uint16List, int, int) room(int count) {
		Uint16List t22309_a = this._writer.valueBuffer(this._length + count);
		return (t22309_a, this._length, t22309_a.length - this._length);
	}
}
