// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LevelTones {

	static int ofMethod(String method) {
		String t19131_s;
		return ((t19131_s = InvariantCase.toUpperInvariantString(method)) == "GET") ? 1 : ((t19131_s == "POST") ? 2 : ((t19131_s == "PUT") ? 3 : ((t19131_s == "PATCH") ? 4 : ((t19131_s == "DELETE") ? 5 : 0))));
	}

	static int ofStatus(String status) {
		int t19132_s = 0;
		return (status.length == 3) ? (((t19132_s = status.codeUnitAt(0)) == 50) ? 2 : ((t19132_s == 51) ? 7 : ((t19132_s == 52) ? 6 : ((t19132_s == 53) ? 5 : 0)))) : 0;
	}
}
