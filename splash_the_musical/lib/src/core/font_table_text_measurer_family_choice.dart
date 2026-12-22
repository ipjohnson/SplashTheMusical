// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FontTableTextMeasurerFamilyChoice {
	late String families;
	int family = 0;

	FontTableTextMeasurerFamilyChoice(String Families, int Family) {
		this.families = Families;
		this.family = Family;
	}

	FontTableTextMeasurerFamilyChoice._copy(FontTableTextMeasurerFamilyChoice other) {
		this.families = other.families;
		this.family = other.family;
	}

	FontTableTextMeasurerFamilyChoice copy() {
		return FontTableTextMeasurerFamilyChoice._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FontTableTextMeasurerFamilyChoice && this.families == other.families && this.family == other.family;
	}

	@override
	int get hashCode => Object.hash(this.families, this.family);
}
