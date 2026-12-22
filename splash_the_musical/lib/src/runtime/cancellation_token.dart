// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'cancellation_token_source.dart';
import 'operation_canceled_exception.dart';

final class CancellationToken {
	CancellationTokenSource? _source = null;

	CancellationToken.ofBool(bool canceled) {
		this._source = canceled ? CancellationTokenSource.canceled() : null;
	}

	CancellationToken.ofCancellationTokenSource(CancellationTokenSource source) {
		this._source = source;
	}

	CancellationToken();

	CancellationToken._copy(CancellationToken other) {
		this._source = other._source;
	}

	CancellationToken copy() {
		return CancellationToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CancellationToken && this._source == other._source;
	}

	@override
	int get hashCode => this._source.hashCode;

	static CancellationToken get none {
		return CancellationToken.ofBool(false);
	}

	bool get isCancellationRequested {
		return (this._source != null) && this._source!.isCancellationRequested;
	}

	bool get canBeCanceled {
		return this._source != null;
	}

	void throwIfCancellationRequested() {
		if (this.isCancellationRequested) {
			throw OperationCanceledException(this);
		}
	}
}
