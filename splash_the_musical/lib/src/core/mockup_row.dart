// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupRow {
	List<String> fields = <String>[];
	List<String?> values = <String?>[];
	int number = 1;
	int? seed = null;

	bool tryGet(Uint16List field_a, int field_o, int field_n, List<String?> value) {
		int? t19327_p;
		if ((t19327_p = this.seed) != null) {
			value[0] = CharSpan.sequenceEqual(field_a, field_o, field_n, chars("id"), 0, 2) ? this.number.toString() : MockupMadeUp.field(field_a, field_o, field_n, this.number, t19327_p!);
			return true;
		}
		for (int i = 0; i < this.fields.length; i++) {
			if (CharSpan.sequenceEqual(field_a, field_o, field_n, chars(this.fields[i]), 0, this.fields[i].length)) {
				value[0] = this.values[i];
				return true;
			}
		}
		value[0] = null;
		return false;
	}
}
