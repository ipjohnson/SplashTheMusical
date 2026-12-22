// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'json_document.dart';
import 'json_element.dart';

final class JsonProperty {
	JsonDocument? _document = null;
	int _row = 0;

	JsonProperty.ofJsonDocumentInt(JsonDocument document, int row) {
		this._document = document;
		this._row = row;
	}

	JsonProperty();

	JsonProperty._copy(JsonProperty other) {
		this._document = other._document;
		this._row = other._row;
	}

	JsonProperty copy() {
		return JsonProperty._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JsonProperty && this._document == other._document && this._row == other._row;
	}

	@override
	int get hashCode => Object.hash(this._document, this._row);

	String get name {
		return this.document().textAt(this._row);
	}

	JsonElement get value {
		return JsonElement.ofJsonDocumentInt(this.document(), this._row + 1);
	}

	JsonDocument document() {
		return this._document ?? (throw StateError("Operation is not valid due to the current state of the object."));
	}
}
