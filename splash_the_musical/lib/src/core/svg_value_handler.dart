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
		(Uint16List, int, int) t21350_r = this.room(text_n);
		Uint16List t21347_a = t21350_r.$1;
		int t21348_o = t21350_r.$2;
		int t21349_n = t21350_r.$3;
		t21347_a.setRange(t21348_o, t21348_o + text_n, text_a, text_o);
		this._length += text_n;
	}

	void appendFormattedString(String? text) {
		this.appendFormattedCharSpan(chars(text ?? ""), 0, (text ?? "").length);
	}

	void appendFormattedChar(int c) {
		(Uint16List, int, int) t21354_r = this.room(1);
		Uint16List t21351_a = t21354_r.$1;
		int t21352_o = t21354_r.$2;
		int t21353_n = t21354_r.$3;
		t21351_a[t21352_o] = c;
		this._length++;
	}

	void appendFormattedDouble(double value) {
		(Uint16List, int, int) t21358_r = this.room(32);
		Uint16List t21355_a = t21358_r.$1;
		int t21356_o = t21358_r.$2;
		int t21357_n = t21358_r.$3;
		this._length += JsNumber.format(value, t21355_a, t21356_o, t21357_n);
	}

	void appendFormattedInt(int value) {
		Int32List written = Int32List(1);
		(Uint16List, int, int) t21362_r = this.room(11);
		Uint16List t21359_a = t21362_r.$1;
		int t21360_o = t21362_r.$2;
		int t21361_n = t21362_r.$3;
		NumberFormat.tryFormatIntCharSpanOutInt(value, t21359_a, t21360_o, t21361_n, written);
		this._length += written[0];
	}

	(Uint16List, int, int) room(int count) {
		Uint16List t21363_a = this._writer.valueBuffer(this._length + count);
		return (t21363_a, this._length, t21363_a.length - this._length);
	}
}
