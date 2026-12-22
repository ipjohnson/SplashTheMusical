// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Checkpoint {
	TimeProvider? _clock = null;
	TimeSpan _deadline = TimeSpan();
	int _startTimestamp = 0;
	CancellationToken cancellationToken = CancellationToken();

	Checkpoint.ofTimeProviderTimeSpanLongCancellationToken(TimeProvider? clock, TimeSpan deadline, int startTimestamp, CancellationToken cancellationToken) {
		this._clock = clock;
		this._deadline = deadline;
		this._startTimestamp = startTimestamp;
		this.cancellationToken = cancellationToken;
	}

	Checkpoint();

	Checkpoint._copy(Checkpoint other) {
		this._clock = other._clock;
		this._deadline = other._deadline;
		this._startTimestamp = other._startTimestamp;
		this.cancellationToken = other.cancellationToken;
	}

	Checkpoint copy() {
		return Checkpoint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Checkpoint && this._clock == other._clock && this._deadline == other._deadline && this._startTimestamp == other._startTimestamp && this.cancellationToken == other.cancellationToken;
	}

	@override
	int get hashCode => Object.hash(this._clock, this._deadline, this._startTimestamp, this.cancellationToken);

	bool get isActive {
		return this.cancellationToken.canBeCanceled || (this._clock != null);
	}

	static Checkpoint start(ResourceLimits limits, CancellationToken cancellationToken) {
		if (limits == null) {
			throw ArgumentError("ArgumentNullException: limits");
		}
		TimeSpan? t5853_p;
		return ((t5853_p = limits.renderDeadline) != null) ? (Checkpoint.ofTimeProviderTimeSpanLongCancellationToken(limits.timeProvider, t5853_p!, limits.timeProvider.getTimestamp(), cancellationToken)) : (Checkpoint.ofTimeProviderTimeSpanLongCancellationToken(null, TimeSpan(), 0, cancellationToken));
	}

	void check(int line, int column) {
		if (this.cancellationToken.isCancellationRequested) {
			Checkpoint.throwCancelled(this.cancellationToken);
		}
		if (this._clock != null) {
			TimeSpan elapsed = this._clock!.getElapsedTimeLong(this._startTimestamp);
			if (TimeSpan.greaterThan(elapsed, this._deadline)) {
				Checkpoint.throwPastDeadline(elapsed, this._deadline, line, column);
			}
		}
	}

	CancellationTokenSource? deadlineSource() {
		if (this._clock == null) {
			return null;
		}
		TimeSpan remaining = TimeSpan.subtraction(this._deadline, this._clock!.getElapsedTimeLong(this._startTimestamp));
		CancellationTokenSource source = CancellationTokenSource.createLinkedTokenSourceCancellationToken(this.cancellationToken);
		if (TimeSpan.lessThanOrEqual(remaining, TimeSpan.zero)) {
			source.cancel();
		} else if (remaining.totalMilliseconds < 2147483647.0) {
			source.cancelAfterTimeSpan(remaining);
		}
		return source;
	}

	void throwDeadline() {
		TimeSpan elapsed = (this._clock == null) ? this._deadline : this._clock!.getElapsedTimeLong(this._startTimestamp);
		Checkpoint.throwPastDeadline(TimeSpan.greaterThan(elapsed, this._deadline) ? elapsed : this._deadline, this._deadline, 0, 0);
	}

	static void throwCancelled(CancellationToken cancellationToken) {
		throw OperationCanceledException(cancellationToken);
	}

	static void throwPastDeadline(TimeSpan elapsed, TimeSpan deadline, int line, int column) {
		throw MermaidResourceLimitException("RenderDeadline", elapsed.totalMilliseconds.toInt(), deadline.totalMilliseconds.toInt(), line, column);
	}
}
