// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiLevelsResponse {
	late String code;
	late MermaidValue value;
	String? ref_ = null;

	OpenApiLevelsResponse(String Code, MermaidValue Value, String? Ref) {
		this.code = Code;
		this.value = Value;
		this.ref_ = Ref;
	}

	OpenApiLevelsResponse._copy(OpenApiLevelsResponse other) {
		this.code = other.code;
		this.value = other.value;
		this.ref_ = other.ref_;
	}

	OpenApiLevelsResponse copy() {
		return OpenApiLevelsResponse._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is OpenApiLevelsResponse && this.code == other.code && this.value == other.value && this.ref_ == other.ref_;
	}

	@override
	int get hashCode => Object.hash(this.code, this.value, this.ref_);
}
