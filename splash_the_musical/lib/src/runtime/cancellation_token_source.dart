// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'cancellation_token.dart';
import 'time_provider.dart';
import 'time_span.dart';

final class CancellationTokenSource {
	CancellationToken _first = CancellationToken();
	CancellationToken _second = CancellationToken();
	bool _canceled = false;
	int _delayTicks = -1;
	int _start = 0;

	CancellationTokenSource.of() {
		this.initOf();
	}

	CancellationTokenSource.ofTimeSpan(TimeSpan delay) {
		this.initOf();
		this.cancelAfterTimeSpan(delay);
	}

	CancellationTokenSource.ofCancellationTokenCancellationToken(CancellationToken first, CancellationToken second) {
		this._first = first;
		this._second = second;
	}

	CancellationToken get token {
		return CancellationToken.ofCancellationTokenSource(this);
	}

	bool get isCancellationRequested {
		if (this._canceled) {
			return true;
		}
		int delayTicks = this._delayTicks;
		if ((this._first.isCancellationRequested || this._second.isCancellationRequested) || ((delayTicks != (-1)) && (TimeProvider.system.getElapsedTimeLong(this._start).ticks >= delayTicks))) {
			this._canceled = true;
			return true;
		}
		return false;
	}

	static CancellationTokenSource createLinkedTokenSourceCancellationToken(CancellationToken token) {
		return CancellationTokenSource.ofCancellationTokenCancellationToken(token, CancellationToken.none);
	}

	static CancellationTokenSource createLinkedTokenSourceCancellationTokenCancellationToken(CancellationToken token1, CancellationToken token2) {
		return CancellationTokenSource.ofCancellationTokenCancellationToken(token1, token2);
	}

	void cancel() {
		this._canceled = true;
	}

	void cancelAfterTimeSpan(TimeSpan delay) {
		int milliseconds = delay.totalMilliseconds.toInt();
		if ((milliseconds < (-1)) || (milliseconds > 4294967294)) {
			throw ArgumentError("ArgumentOutOfRangeException: delay");
		}
		this.delay(milliseconds);
	}

	void cancelAfterInt(int millisecondsDelay) {
		if (millisecondsDelay < (-1)) {
			throw ArgumentError("ArgumentOutOfRangeException: millisecondsDelay");
		}
		this.delay(millisecondsDelay);
	}

	void dispose() {
	}

	static CancellationTokenSource canceled() {
		CancellationTokenSource source = CancellationTokenSource.of();
		source.cancel();
		return source;
	}

	void delay(int milliseconds) {
		if (this._canceled) {
			return;
		}
		this._start = TimeProvider.system.getTimestamp();
		this._delayTicks = (milliseconds == (-1)) ? (-1) : TimeSpan.fromMillisecondsLong(milliseconds).ticks;
	}

	void initOf() {
		this._first = CancellationToken.none;
		this._second = CancellationToken.none;
	}
}
