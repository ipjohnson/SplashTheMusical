// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieBuilder {
	final PieDocument _document = PieDocument();

	PieBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	PieBuilder section(String label, double value) {
		if (label == null) {
			throw ArgumentError("ArgumentNullException: label");
		}
		this._document.sections.add(PieSection(label, value));
		return this;
	}

	PieBuilder showData() {
		this._document.showData = true;
		return this;
	}

	PieDocument build() {
		return this._document;
	}
}
