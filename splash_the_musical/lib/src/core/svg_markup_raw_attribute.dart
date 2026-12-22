// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgMarkupRawAttribute {
	late String prefix;
	late String localName;
	late String value;

	SvgMarkupRawAttribute.ofStringStringString(String Prefix, String LocalName, String Value) {
		this.prefix = Prefix;
		this.localName = LocalName;
		this.value = Value;
	}

	SvgMarkupRawAttribute();

	SvgMarkupRawAttribute._copy(SvgMarkupRawAttribute other) {
		this.prefix = other.prefix;
		this.localName = other.localName;
		this.value = other.value;
	}

	SvgMarkupRawAttribute copy() {
		return SvgMarkupRawAttribute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgMarkupRawAttribute && this.prefix == other.prefix && this.localName == other.localName && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.prefix, this.localName, this.value);
}
