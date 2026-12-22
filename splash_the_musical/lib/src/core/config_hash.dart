// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ConfigHash {

	static int of(MermaidValue? value) {
		if (value == null) {
			return 0;
		}
		HashCode hash = HashCode();
		ConfigHash.add(hash, value!);
		return hash.toHashCode();
	}

	static void add(HashCode hash, MermaidValue value) {
		hash.add(value.kind);
		int t5945_s = value.kind;
		if (t5945_s == 1) {
			hash.add(value.boolean_ ? 1 : 0);
		} else if (t5945_s == 2) {
			hash.add(HashCodeCombine.hashDouble(value.number));
		} else if (t5945_s == 3) {
			hash.add(HashCodeCombine.hashString(value.string));
		} else if (t5945_s == 4) {
			hash.add(value.items.length);
			List<MermaidValue> t5946_l = value.items;
			int t5947_n = t5946_l.length;
			for (int t5948_i = 0; t5948_i < t5947_n; t5948_i++) {
				MermaidValue item = t5946_l[t5948_i];
				{
					ConfigHash.add(hash, item);
				}
			}
		} else if (t5945_s == 5) {
			hash.add(value.entries.length);
			for (final MapEntry(key: key, value: item) in value.entries.entries) {
				{
					hash.add(HashCodeCombine.hashString(key));
					ConfigHash.add(hash, item);
				}
			}
		}
	}
}
