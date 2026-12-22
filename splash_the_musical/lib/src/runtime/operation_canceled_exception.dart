// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'cancellation_token.dart';

final class OperationCanceledException implements Exception {
	final String message;
	CancellationToken cancellationToken = CancellationToken();

	OperationCanceledException(CancellationToken token) : message = "The operation was canceled." {
		this.cancellationToken = token;
	}
}
