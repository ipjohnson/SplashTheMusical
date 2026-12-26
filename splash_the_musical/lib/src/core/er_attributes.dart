// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErAttributes {
	final List<ErAttribute> items = <ErAttribute>[];

	ErAttributes attribute(String type, String name, String? keys, String? comment) {
		ErAttribute attribute = ErAttribute(type, name);
		attribute.comment = comment;
		if (keys != null) {
			List<String?> t8691_a = StringSplit.splitStringCharBoolBool(keys!, 44, true, true);
			int t8692_o = 0;
			int t8693_n = t8691_a.length;
			for (int t8694_i = 0; t8694_i < t8693_n; t8694_i++) {
				String key = t8691_a[t8692_o + t8694_i]!;
				{
					attribute.keys.add(key);
				}
			}
		}
		this.items.add(attribute);
		return this;
	}
}
