// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FontSpec {
	late String family;
	double size = 0.0;
	int weight = 0;
	int style = 0;

	FontSpec.ofStringDoubleIntFontStyle(String Family, double Size, int Weight, int Style) {
		this.family = Family;
		this.size = Size;
		this.weight = Weight;
		this.style = Style;
	}

	FontSpec();

	FontSpec._copy(FontSpec other) {
		this.family = other.family;
		this.size = other.size;
		this.weight = other.weight;
		this.style = other.style;
	}

	FontSpec copy() {
		return FontSpec._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FontSpec && this.family == other.family && (this.size == other.size || (this.size.isNaN && other.size.isNaN)) && this.weight == other.weight && this.style == other.style;
	}

	@override
	int get hashCode => Object.hash(this.family, this.size, this.weight, this.style);
}
