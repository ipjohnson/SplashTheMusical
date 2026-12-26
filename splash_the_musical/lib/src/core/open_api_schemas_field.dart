// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiSchemasField {
	late String name;
	late MermaidValue schema;

	OpenApiSchemasField(String Name, MermaidValue Schema) {
		this.name = Name;
		this.schema = Schema;
	}

	OpenApiSchemasField._copy(OpenApiSchemasField other) {
		this.name = other.name;
		this.schema = other.schema;
	}

	OpenApiSchemasField copy() {
		return OpenApiSchemasField._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is OpenApiSchemasField && this.name == other.name && this.schema == other.schema;
	}

	@override
	int get hashCode => Object.hash(this.name, this.schema);
}
