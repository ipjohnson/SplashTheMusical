// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ConfigValues {

	static void addOrderedDictionaryStringNullableBool(Map<String, MermaidValue> entries, String key, bool? value) {
		if (value != null) {
			entries[key] = MermaidValue.fromBoolean(value!);
		}
	}

	static void addOrderedDictionaryStringNullableDouble(Map<String, MermaidValue> entries, String key, double? value) {
		if (value != null) {
			entries[key] = MermaidValue.fromNumber(value!);
		}
	}

	static void addOrderedDictionaryStringString(Map<String, MermaidValue> entries, String key, String? value) {
		if (value != null) {
			entries[key] = MermaidValue.fromString(value!);
		}
	}

	static void addOrderedDictionaryStringMermaidValue(Map<String, MermaidValue> entries, String key, MermaidValue? value) {
		if (value != null) {
			entries[key] = value!;
		}
	}

	static void addOrderedDictionaryStringIReadOnlyList(Map<String, MermaidValue> entries, String key, List<String>? value) {
		if (value != null) {
			List<MermaidValue> items = <MermaidValue>[];
			List<String> t5950_l = value!;
			int t5951_n = t5950_l.length;
			for (int t5952_i = 0; t5952_i < t5951_n; t5952_i++) {
				String item = t5950_l[t5952_i];
				{
					items.add(MermaidValue.fromString(item));
				}
			}
			entries[key] = MermaidValue.fromItems(items);
		}
	}

	static void addOrderedDictionaryStringIReadOnlyDictionary(Map<String, MermaidValue> entries, String key, Map<String, String>? value) {
		if (value == null) {
			return;
		}
		Map<String, MermaidValue> map = <String, MermaidValue>{};
		for (final MapEntry(key: name, value: text) in value!.entries) {
			{
				map[name] = MermaidValue.fromString(text);
			}
		}
		entries[key] = MermaidValue.fromEntries(map);
	}

	static bool? readBoolean(MermaidValue? value) {
		return ((value != null) && (value!.kind == 1)) ? value!.boolean_ : null;
	}

	static double? readNumber(MermaidValue? value) {
		if ((value != null) && (value!.kind == 2)) {
			return value!.number;
		}
		Float64List number = Float64List(1);
		return ((((value != null) && (value!.kind == 3)) && (doubleTryParse(value!.string, 167, number))) && number[0].isFinite) ? number[0] : null;
	}

	static String? readString(MermaidValue? value) {
		return ((value != null) && (value!.kind == 3)) ? value!.string : null;
	}

	static MermaidValue? readValue(MermaidValue? value) {
		return ((value != null) && (!(value!.kind == 0))) ? value! : null;
	}

	static List<String>? readStringList(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 4))) {
			return null;
		}
		List<String?> list = List<String?>.filled(value!.items.length, null);
		for (int i = 0; i < list.length; i++) {
			if (value!.items[i].kind != 3) {
				return null;
			}
			list[i] = value!.items[i].string;
		}
		return list.cast<String>();
	}

	static Map<String, String>? readStringMap(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 5))) {
			return null;
		}
		Map<String, String> map = <String, String>{};
		for (final MapEntry(key: key, value: item) in value!.entries.entries) {
			{
				if (item.kind != 3) {
					return null;
				}
				map[key] = item.string;
			}
		}
		return map;
	}

	static void addObject(Map<String, MermaidValue> entries, String key, MermaidValue value) {
		if (value.entries.length > 0) {
			entries[key] = value;
		}
	}
}
