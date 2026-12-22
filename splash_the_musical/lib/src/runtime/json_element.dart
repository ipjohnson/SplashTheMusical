// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'json_array_enumerator.dart';
import 'json_document.dart';
import 'json_object_enumerator.dart';

final class JsonElement {
	JsonDocument? _document = null;
	int _row = 0;

	JsonElement.ofJsonDocumentInt(JsonDocument document, int row) {
		this._document = document;
		this._row = row;
	}

	JsonElement();

	JsonElement._copy(JsonElement other) {
		this._document = other._document;
		this._row = other._row;
	}

	JsonElement copy() {
		return JsonElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JsonElement && this._document == other._document && this._row == other._row;
	}

	@override
	int get hashCode => Object.hash(this._document, this._row);

	int get valueKind {
		return (this._document == null) ? 0 : this._document!.kindAt(this._row);
	}

	String? getString() {
		int kind = this.kindOf();
		if (kind == 7) {
			return null;
		}
		JsonElement.require(3, kind);
		return this._document!.textAt(this._row);
	}

	double getDouble() {
		JsonElement.require(4, this.kindOf());
		return this._document!.numberAt(this._row);
	}

	JsonObjectEnumerator enumerateObject() {
		JsonElement.require(1, this.kindOf());
		return JsonObjectEnumerator.ofJsonDocumentInt(this._document!, this._row);
	}

	JsonArrayEnumerator enumerateArray() {
		JsonElement.require(2, this.kindOf());
		return JsonArrayEnumerator.ofJsonDocumentInt(this._document!, this._row);
	}

	int kindOf() {
		if (this._document == null) {
			throw StateError("Operation is not valid due to the current state of the object.");
		}
		return this._document!.kindAt(this._row);
	}

	static void require(int wanted, int kind) {
		if (kind != wanted) {
			throw StateError("The requested operation requires an element of type '${JsonElement.kindName(wanted)}', but the target element has type '${JsonElement.kindName(kind)}'.");
		}
	}

	static String kindName(int kind) {
		if (kind == 1) {
			return "Object";
		} else if (kind == 2) {
			return "Array";
		} else if (kind == 3) {
			return "String";
		} else if (kind == 4) {
			return "Number";
		} else if (kind == 5) {
			return "True";
		} else if (kind == 6) {
			return "False";
		} else if (kind == 7) {
			return "Null";
		} else {
			return "Undefined";
		}
	}
}
