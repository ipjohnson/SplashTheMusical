// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

final class JsonDocumentOptions {
	int _commentHandling = 0;
	int _maxDepth = 0;
	bool allowTrailingCommas = false;

	JsonDocumentOptions();

	JsonDocumentOptions._copy(JsonDocumentOptions other) {
		this._commentHandling = other._commentHandling;
		this._maxDepth = other._maxDepth;
		this.allowTrailingCommas = other.allowTrailingCommas;
	}

	JsonDocumentOptions copy() {
		return JsonDocumentOptions._copy(this);
	}

	int get commentHandling {
		return this._commentHandling;
	}

	set commentHandling(int value) {
		if (value > 1) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		this._commentHandling = value;
	}

	int get maxDepth {
		return this._maxDepth;
	}

	set maxDepth(int value) {
		if (value < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		this._maxDepth = value;
	}
}
