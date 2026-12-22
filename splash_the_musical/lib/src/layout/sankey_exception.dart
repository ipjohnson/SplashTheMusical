// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SankeyException implements Exception {
	final String message;
	static const String CircularLink = "circular link";
	static const String InvalidArrayLength = "Invalid array length";
	static const String EmptyColumn = "Cannot read properties of undefined (reading 'length')";

	SankeyException(String message) : message = message {
	}
}
