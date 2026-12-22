// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class UniqueIds {
	Map<String, List<String?>>? _made = null;
	int _counter = 0;
	int kept = 0;

	UniqueIds(int start, bool keep) {
		this._made = keep ? (<String, List<String?>>{}) : null;
		this._counter = start;
	}

	String next(String prefix) {
		int number = ++this._counter;
		if (this._made == null) {
			return UniqueIds.name(prefix, number);
		}
		List<List<String?>?> names = List<List<String?>?>.filled(1, null);
		if ((!(dictionaryTryGetValue<String, List<String?>>(this._made!, prefix, names, null))) || (names[0]!.length <= number)) {
			int t555_b = math.max(number + 1, ((names[0] == null) ? 8 : names[0]!.length) * 2);
			if (t555_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (names[0] == null) {
				names[0] = List<String?>.filled(t555_b, null);
			} else if (names[0]!.length != t555_b) {
				List<String?> t556_resized = List<String?>.filled(t555_b, null);
				t556_resized.setRange(0, (t555_b < names[0]!.length) ? t555_b : names[0]!.length, names[0]!, 0);
				names[0] = t556_resized;
			}
			this._made![prefix] = names[0]!;
		}
		String? name = null;
		if ((name = names[0]![number]) != null) {
			return name!;
		}
		this.kept++;
		return names[0]![number] = UniqueIds.name(prefix, number);
	}

	static String name(String prefix, int number) {
		int digits_n = 32;
		int digits_o = stack.allocU16(digits_n);
		Uint16List digits_a = stack.u16;
		final digits_ma = digits_a;
		final digits_mo = digits_o;
		try {
			int t558_s = JsNumber.format(number.toDouble(), digits_a, digits_o, digits_n);
			return "${prefix}${String.fromCharCodes(digits_a, digits_o, digits_o + t558_s)}";
		} finally {
			stack.freeU16(digits_ma, digits_mo);
		}
	}

	void restart() {
		this._counter = 0;
	}

	void clear() {
		if (this._made != null) {
			this._made!.clear();
		}
		this.kept = 0;
		this._counter = 0;
	}
}
