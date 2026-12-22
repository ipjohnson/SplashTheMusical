// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErAttributes {
	final List<ErAttribute> items = <ErAttribute>[];

	ErAttributes attribute(String type, String name, String? keys, String? comment) {
		ErAttribute attribute = ErAttribute(type, name);
		attribute.comment = comment;
		if (keys != null) {
			List<String?> t8825_a = StringSplit.splitStringCharBoolBool(keys!, 44, true, true);
			int t8826_o = 0;
			int t8827_n = t8825_a.length;
			for (int t8828_i = 0; t8828_i < t8827_n; t8828_i++) {
				String key = t8825_a[t8826_o + t8828_i]!;
				{
					attribute.keys.add(key);
				}
			}
		}
		this.items.add(attribute);
		return this;
	}
}
