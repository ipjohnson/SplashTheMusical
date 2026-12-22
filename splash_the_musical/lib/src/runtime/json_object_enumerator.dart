// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'json_document.dart';
import 'json_property.dart';

final class JsonObjectEnumerator {
	JsonDocument? _document = null;
	int _start = 0;
	int _current = 0;

	JsonObjectEnumerator.ofJsonDocumentInt(JsonDocument document, int start) {
		this._document = document;
		this._start = start;
		this._current = -1;
	}

	JsonObjectEnumerator();

	JsonObjectEnumerator._copy(JsonObjectEnumerator other) {
		this._document = other._document;
		this._start = other._start;
		this._current = other._current;
	}

	JsonObjectEnumerator copy() {
		return JsonObjectEnumerator._copy(this);
	}

	JsonProperty get current {
		if (((this._document == null) || (this._current < 0)) || (this._current >= this._document!.endOf(this._start))) {
			throw StateError("Operation is not valid due to the current state of the object.");
		}
		return JsonProperty.ofJsonDocumentInt(this._document!, this._current);
	}

	JsonObjectEnumerator getEnumerator() {
		JsonObjectEnumerator copy = this.copy();
		copy._current = -1;
		return copy;
	}

	bool moveNext() {
		if (this._document == null) {
			return false;
		}
		int end = this._document!.endOf(this._start);
		if (this._current >= end) {
			return false;
		}
		this._current = (this._current < 0) ? (this._start + 1) : (this._document!.endOf(this._current + 1) + 1);
		return this._current < end;
	}
}
