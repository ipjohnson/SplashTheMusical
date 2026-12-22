// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewBoxDrawingLineRanges {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;

	TreeViewBoxDrawingLineRanges.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t16029_o = text_o;
		int t16030_n = text_n;
		this.text_a = text_a;
		this._text_o = t16029_o;
		this._text_n = t16030_n;
	}

	TreeViewBoxDrawingLineRanges();

	TreeViewBoxDrawingLineRangesEnumerator getEnumerator() {
		return TreeViewBoxDrawingLineRangesEnumerator.ofCharSpan(this.text_a, this._text_o, this._text_n);
	}
}
