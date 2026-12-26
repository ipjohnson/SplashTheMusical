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
		int t22667_o = text_o;
		int t22668_n = text_n;
		this.rest_a = text_a;
		this._rest_o = t22667_o;
		this._rest_n = t22668_n;
		int t22669_o = 0;
		int t22670_n = 0;
		this.current_a = emptyU16;
		this.current_o = t22669_o;
		this.current_n = t22670_n;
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
				int t22671_o = this._rest_o;
				int t22672_n = i;
				this.current_a = this.rest_a;
				this.current_o = t22671_o;
				this.current_n = t22672_n;
				int t22673_o = this._rest_o + (i + length);
				int t22674_n = this._rest_n - (i + length);
				this.rest_a = this.rest_a;
				this._rest_o = t22673_o;
				this._rest_n = t22674_n;
				return true;
			}
		}
		int t22675_o = this._rest_o;
		int t22676_n = this._rest_n;
		this.current_a = this.rest_a;
		this.current_o = t22675_o;
		this.current_n = t22676_n;
		this._done = true;
		return true;
	}
}
