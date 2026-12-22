// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyBuilder {
	final SankeyDocument _document = SankeyDocument();

	SankeyBuilder link(String source, String target, double value) {
		if (source == null) {
			throw ArgumentError("ArgumentNullException: source");
		}
		if (target == null) {
			throw ArgumentError("ArgumentNullException: target");
		}
		this._document.links.add(SankeyLink.ofStringStringDouble(source, target, value));
		return this;
	}

	SankeyDocument build() {
		return this._document;
	}
}
