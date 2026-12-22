// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewBoxDrawingLineRangesEnumerator {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _next = 0;
	bool _done = false;
	(int, int) current = (0, 0);

	TreeViewBoxDrawingLineRangesEnumerator.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t16031_o = text_o;
		int t16032_n = text_n;
		this.text_a = text_a;
		this._text_o = t16031_o;
		this._text_n = t16032_n;
	}

	TreeViewBoxDrawingLineRangesEnumerator();

	TreeViewBoxDrawingLineRangesEnumerator._copy(TreeViewBoxDrawingLineRangesEnumerator other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._next = other._next;
		this._done = other._done;
		this.current = other.current;
	}

	TreeViewBoxDrawingLineRangesEnumerator copy() {
		return TreeViewBoxDrawingLineRangesEnumerator._copy(this);
	}

	bool moveNext() {
		if (this._done) {
			return false;
		}
		int start = this._next;
		int newline = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + start, this._text_n - start, 10);
		if (newline < 0) {
			this.current = (start, this._text_n);
			this._done = true;
			return true;
		}
		this.current = (start, start + newline);
		this._next = (start + newline) + 1;
		return true;
	}
}
