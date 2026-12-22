// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PooledBufferWriter {
	static const int InitialCapacity = 4096;
	static const int MinimumGrowth = 256;
	late Int32List _buffer;
	int _written = 0;
	BufferSink? sink = null;

	PooledBufferWriter(int initialCapacity) {
		this._buffer = (initialCapacity > 0) ? (Int32List(initialCapacity)) : (Int32List.fromList([]));
	}

	int get writtenSpan {
		return 0 * 67108864 + this._written;
	}

	int get writtenCount {
		return this._written;
	}

	int get capacity {
		return this._buffer.length;
	}

	void advance(int count) {
		if ((count < 0) || (count > (this._buffer.length - this._written))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		this._written += count;
	}

	int getSpan(int sizeHint) {
		this.grow(sizeHint);
		return this._written * 67108864 + (this._buffer.length - this._written);
	}

	void write(Int32List value_a, int value_o, int value_n) {
		this.grow(0);
		if (value_n <= (this._buffer.length - this._written)) {
			this._buffer.setRange(this._written, this._written + value_n, value_a, value_o);
			this._written += value_n;
			return;
		}
		while (true) {
			int size = math.min(this._buffer.length - this._written, value_n);
			this._buffer.setRange(this._written, this._written + size, value_a, value_o);
			this._written += size;
			int t21067_o = value_o + size;
			int t21068_n = value_n - size;
			value_a = value_a;
			value_o = t21067_o;
			value_n = t21068_n;
			if (value_n == 0) {
				return;
			}
			this.grow(0);
		}
	}

	void flush() {
		if ((this.sink != null) && (this._written > 0)) {
			this.sink!.write(this._buffer, this._written);
			this._written = 0;
		}
	}

	void reset() {
		this._written = 0;
	}

	void trim() {
		this._written = 0;
		if (this._buffer.length != 4096) {
			this._buffer = Int32List(4096);
		}
	}

	void grow(int sizeHint) {
		int needed = math.max(sizeHint, 1);
		if ((this._buffer.length - this._written) >= needed) {
			return;
		}
		this.flush();
		if ((this._buffer.length - this._written) >= needed) {
			return;
		}
		int length = math.max(this._buffer.length * 2, this._written + needed);
		Int32List larger = Int32List((this._buffer.length == 0) ? math.max(length, 256) : length);
		larger.setRange(0, this._written, this._buffer, 0);
		this._buffer = larger;
	}
}
