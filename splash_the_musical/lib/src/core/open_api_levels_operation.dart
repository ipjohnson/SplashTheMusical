// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiLevelsOperation {
	late String method;
	late String path;
	late MermaidValue item;
	late MermaidValue value;

	OpenApiLevelsOperation(String Method, String Path, MermaidValue Item, MermaidValue Value) {
		this.method = Method;
		this.path = Path;
		this.item = Item;
		this.value = Value;
	}

	OpenApiLevelsOperation._copy(OpenApiLevelsOperation other) {
		this.method = other.method;
		this.path = other.path;
		this.item = other.item;
		this.value = other.value;
	}

	OpenApiLevelsOperation copy() {
		return OpenApiLevelsOperation._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is OpenApiLevelsOperation && this.method == other.method && this.path == other.path && this.item == other.item && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.method, this.path, this.item, this.value);
}
