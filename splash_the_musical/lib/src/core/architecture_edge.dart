// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureEdge {
	late String lhsId;
	int lhsDir = 0;
	bool lhsInto = false;
	bool lhsGroup = false;
	late String rhsId;
	int rhsDir = 0;
	bool rhsInto = false;
	bool rhsGroup = false;
	String? title = null;

	ArchitectureEdge(String lhsId, int lhsDir, String rhsId, int rhsDir) {
		this.lhsId = lhsId;
		this.lhsDir = lhsDir;
		this.rhsId = rhsId;
		this.rhsDir = rhsDir;
	}
}
