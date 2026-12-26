// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseJson {

	static String? check(Uint16List json_a, int json_o, int json_n, ResourceGuard guard) {
		List<JsonProblem?> problem = List<JsonProblem?>.filled(1, null);
		return JsonReader.validate(json_a, json_o, json_n, guard, problem) ? null : "Invalid JSON at position ${problem[0]!.offset}";
	}

	static List<UsecaseJsonRow> rows(String json) {
		JsonNode value = JsonReader.readCharSpanListResourceLimitsCheckpointIntInt(chars(json), 0, json.length, <JsonProblem>[], ResourceLimits.unlimited, Checkpoint(), 1, 1) ?? (throw StateError("The JSON of a usecase json statement is invalid."));
		List<UsecaseJsonRow> rows = <UsecaseJsonRow>[];
		UsecaseJson.visit(value, "", rows);
		return rows;
	}

	static void visit(JsonNode value, String path, List<UsecaseJsonRow> rows) {
		int t16767_s = value.kind;
		if ((t16767_s == 4) && (value.items.length == 0)) {
			rows.add(UsecaseJsonRow.ofStringString(path, "[]"));
			return;
		} else if ((t16767_s == 4) && UsecaseJson.allScalars(value.items)) {
			for (int i = 0; i < value.items.length; i++) {
				rows.add(UsecaseJsonRow.ofStringString((i == 0) ? path : "", UsecaseJson.display(value.items[i])));
			}
			return;
		} else if (t16767_s == 4) {
			for (int i = 0; i < value.items.length; i++) {
				UsecaseJson.visit(value.items[i], "${path}[${i}]", rows);
			}
			return;
		} else if ((t16767_s == 5) && (value.members.length == 0)) {
			rows.add(UsecaseJsonRow.ofStringString(path, "{}"));
			return;
		} else if (t16767_s == 5) {
			Set<String> visited = <String>{};
			List<JsonMember> t16768_l = value.members;
			int t16769_n = t16768_l.length;
			for (int t16770_i = 0; t16770_i < t16769_n; t16770_i++) {
				JsonMember member = t16768_l[t16770_i];
				{
					String key = member.key;
					if (visited.add(key)) {
						UsecaseJson.visit(value.get(key)!, (path.length > 0) ? "${path}.${key}" : key, rows);
					}
				}
			}
			return;
		} else {
			rows.add(UsecaseJsonRow.ofStringString(path, UsecaseJson.display(value)));
			return;
		}
	}

	static bool allScalars(List<JsonNode> items) {
		List<JsonNode> t16771_l = items;
		int t16772_n = t16771_l.length;
		for (int t16773_i = 0; t16773_i < t16772_n; t16773_i++) {
			JsonNode item = t16771_l[t16773_i];
			{
				int t16774_p;
				if (((t16774_p = item.kind) == 4) || (t16774_p == 5)) {
					return false;
				}
			}
		}
		return true;
	}

	static String display(JsonNode value) {
		int t16775_s;
		return ((t16775_s = value.kind) == 0) ? "null" : ((t16775_s == 1) ? (value.boolean_ ? "true" : "false") : ((t16775_s == 2) ? JsNumber.toString_(value.number) : value.text!));
	}
}
