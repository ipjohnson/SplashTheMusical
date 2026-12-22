// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'java_script_encoder.dart';

final class JsonWriterOptions {
	JavaScriptEncoder? _encoder = null;
	bool _indented = false;
	int _maxDepth = 0;
	bool _skipValidation = false;

	JsonWriterOptions.ofJavaScriptEncoderBoolIntBool(JavaScriptEncoder? encoder, bool indented, int maxDepth, bool skipValidation) {
		this._encoder = encoder;
		this._indented = indented;
		this._maxDepth = maxDepth;
		this._skipValidation = skipValidation;
	}

	JsonWriterOptions();

	JsonWriterOptions._copy(JsonWriterOptions other) {
		this._encoder = other._encoder;
		this._indented = other._indented;
		this._maxDepth = other._maxDepth;
		this._skipValidation = other._skipValidation;
	}

	JsonWriterOptions copy() {
		return JsonWriterOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JsonWriterOptions && this._encoder == other._encoder && this._indented == other._indented && this._maxDepth == other._maxDepth && this._skipValidation == other._skipValidation;
	}

	@override
	int get hashCode => Object.hash(this._encoder, this._indented, this._maxDepth, this._skipValidation);

	JavaScriptEncoder? get encoder {
		return this._encoder;
	}

	bool get indented {
		return this._indented;
	}

	int get maxDepth {
		return this._maxDepth;
	}

	bool get skipValidation {
		return this._skipValidation;
	}

	JsonWriterOptions withEncoder(JavaScriptEncoder? value) {
		return JsonWriterOptions.ofJavaScriptEncoderBoolIntBool(value, this._indented, this._maxDepth, this._skipValidation);
	}

	JsonWriterOptions withIndented(bool value) {
		return JsonWriterOptions.ofJavaScriptEncoderBoolIntBool(this._encoder, value, this._maxDepth, this._skipValidation);
	}

	JsonWriterOptions withMaxDepth(int value) {
		if (value < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		return JsonWriterOptions.ofJavaScriptEncoderBoolIntBool(this._encoder, this._indented, value, this._skipValidation);
	}

	JsonWriterOptions withSkipValidation(bool value) {
		return JsonWriterOptions.ofJavaScriptEncoderBoolIntBool(this._encoder, this._indented, this._maxDepth, value);
	}
}
