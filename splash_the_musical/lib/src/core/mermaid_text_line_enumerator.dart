// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidTextLineEnumerator {
	late Uint16List rest_a;
	int _rest_o = 0;
	int _rest_n = 0;
	bool _done = false;
	late Uint16List current_a;
	int current_o = 0;
	int current_n = 0;

	MermaidTextLineEnumerator.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t21721_o = text_o;
		int t21722_n = text_n;
		this.rest_a = text_a;
		this._rest_o = t21721_o;
		this._rest_n = t21722_n;
		int t21723_o = 0;
		int t21724_n = 0;
		this.current_a = emptyU16;
		this.current_o = t21723_o;
		this.current_n = t21724_n;
	}

	MermaidTextLineEnumerator();

	MermaidTextLineEnumerator._copy(MermaidTextLineEnumerator other) {
		this.rest_a = other.rest_a;
		this._rest_o = other._rest_o;
		this._rest_n = other._rest_n;
		this._done = other._done;
		this.current_a = other.current_a;
		this.current_o = other.current_o;
		this.current_n = other.current_n;
	}

	MermaidTextLineEnumerator copy() {
		return MermaidTextLineEnumerator._copy(this);
	}

	MermaidTextLineEnumerator getEnumerator() {
		return this.copy();
	}

	bool moveNext() {
		if (this._done) {
			return false;
		}
		for (int i = SpanIndexOf.indexOfCharSpanChar(this.rest_a, this._rest_o, this._rest_n, 60); i >= 0; i = MermaidText.next(this.rest_a, this._rest_o, this._rest_n, i + 1)) {
			int length = MermaidText.breakLength(this.rest_a, this._rest_o + i, this._rest_n - i);
			if (length > 0) {
				int t21725_o = this._rest_o;
				int t21726_n = i;
				this.current_a = this.rest_a;
				this.current_o = t21725_o;
				this.current_n = t21726_n;
				int t21727_o = this._rest_o + (i + length);
				int t21728_n = this._rest_n - (i + length);
				this.rest_a = this.rest_a;
				this._rest_o = t21727_o;
				this._rest_n = t21728_n;
				return true;
			}
		}
		int t21729_o = this._rest_o;
		int t21730_n = this._rest_n;
		this.current_a = this.rest_a;
		this.current_o = t21729_o;
		this.current_n = t21730_n;
		this._done = true;
		return true;
	}
}
