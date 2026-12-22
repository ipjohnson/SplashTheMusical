// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseJson {
	static final SearchValues HexDigits = SearchValues(chars("0123456789ABCDEFabcdef"), 0, 22);

	static String? check(Uint16List json_a, int json_o, int json_n, ResourceGuard guard) {
		UsecaseJsonReader reader = UsecaseJsonReader.ofCharSpanResourceGuardBool(json_a, json_o, json_n, guard.copy(), false);
		return reader.readDocument(List<Object?>.filled(1, null)) ? null : "Invalid JSON at position ${reader.at}";
	}

	static List<UsecaseJsonRow> rows(String json) {
		UsecaseJsonReader reader = UsecaseJsonReader.ofCharSpanResourceGuardBool(chars(json), 0, json.length, ResourceGuard.startCharSpanResourceLimits(chars(json), 0, json.length, ResourceLimits.unlimited), true);
		List<Object?> value = List<Object?>.filled(1, null);
		if (!reader.readDocument(value)) {
			throw StateError("The JSON of a usecase json statement is invalid.");
		}
		List<UsecaseJsonRow> rows = <UsecaseJsonRow>[];
		UsecaseJson.visit(value[0]!, "", rows);
		return rows;
	}

	static void visit(Object? value, String path, List<UsecaseJsonRow> rows) {
		UsecaseJsonJsonArray? array = null;
		UsecaseJsonJsonArray? array_2 = null;
		UsecaseJsonJsonArray? array_3 = null;
		UsecaseJsonJsonObject? json = null;
		UsecaseJsonJsonObject? json_2 = null;
		Object? t16598_s = value;
		if (((array = t16598_s is UsecaseJsonJsonArray ? t16598_s as UsecaseJsonJsonArray : null) != null) && (array!.items.length == 0)) {
			rows.add(UsecaseJsonRow.ofStringString(path, "[]"));
			return;
		} else if (((array_2 = t16598_s is UsecaseJsonJsonArray ? t16598_s as UsecaseJsonJsonArray : null) != null) && array_2!.items.every((Object? item) => (!(item is UsecaseJsonJsonArray)) && (!(item is UsecaseJsonJsonObject)))) {
			for (int i = 0; i < array_2!.items.length; i++) {
				rows.add(UsecaseJsonRow.ofStringString((i == 0) ? path : "", UsecaseJson.display(array_2!.items[i])));
			}
			return;
		} else if ((array_3 = t16598_s is UsecaseJsonJsonArray ? t16598_s as UsecaseJsonJsonArray : null) != null) {
			for (int i = 0; i < array_3!.items.length; i++) {
				UsecaseJson.visit(array_3!.items[i], "${path}[${i}]", rows);
			}
			return;
		} else if (((json = t16598_s is UsecaseJsonJsonObject ? t16598_s as UsecaseJsonJsonObject : null) != null) && (json!.members.length == 0)) {
			rows.add(UsecaseJsonRow.ofStringString(path, "{}"));
			return;
		} else if ((json_2 = t16598_s is UsecaseJsonJsonObject ? t16598_s as UsecaseJsonJsonObject : null) != null) {
			List<(String, Object?)> members = json_2!.members;
			Set<String> visited = <String>{};
			List<(String, Object?)> t16599_l = members;
			int t16600_n = t16599_l.length;
			for (int t16601_i = 0; t16601_i < t16600_n; t16601_i++) {
				(String, Object?) pair = t16599_l[t16601_i];
				{
					String key = pair.$1;
					if (visited.add(key)) {
						int last = ListMembers.findLastIndex<(String, Object?)>(members, ((String, Object?) m) => m.$1 == key);
						UsecaseJson.visit((last == (-1)) ? null : members[last].$2, (path.length > 0) ? "${path}.${key}" : key, rows);
					}
				}
			}
			return;
		} else {
			rows.add(UsecaseJsonRow.ofStringString(path, UsecaseJson.display(value)));
			return;
		}
	}

	static String display(Object? value) {
		return (value == null) ? "null" : ((value is bool) ? ((value as bool) ? "true" : "false") : ((value is double) ? JsNumber.toString_(value as double) : (value! as String)));
	}
}
