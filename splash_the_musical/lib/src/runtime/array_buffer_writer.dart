// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;
import 'dart:typed_data';

final class ArrayBufferWriter {
	Int32List Buffer = Int32List(0);
	int _index = 0;

	ArrayBufferWriter.of() {
	}

	ArrayBufferWriter.ofInt(int initialCapacity) {
		if (initialCapacity <= 0) {
			throw ArgumentError("The initial capacity is not positive.");
		}
		this.Buffer = Int32List(initialCapacity);
	}

	int get writtenSpan {
		return 0 * 67108864 + this._index;
	}

	int get writtenCount {
		return this._index;
	}

	int get capacity {
		return this.Buffer.length;
	}

	int get freeCapacity {
		return this.Buffer.length - this._index;
	}

	void clear() {
		this.Buffer.fillRange(0, this._index, 0);
		this._index = 0;
	}

	void resetWrittenCount() {
		this._index = 0;
	}

	void advance(int count) {
		if (count < 0) {
			throw ArgumentError("The count is negative.");
		}
		if (this._index > (this.Buffer.length - count)) {
			throw StateError("Cannot advance past the end of the buffer, which has a size of ${this.Buffer.length}.");
		}
		this._index += count;
	}

	int getSpan(int sizeHint) {
		this.grow(sizeHint);
		return this._index * 67108864 + (this.Buffer.length - this._index);
	}

	void write(Int32List value_a, int value_o, int value_n) {
		int written = 0;
		while (true) {
			this.grow(0);
			int size = math.min(this.Buffer.length - this._index, value_n - written);
			this.Buffer.setRange(this._index, this._index + size, value_a, value_o + written);
			this._index += size;
			written += size;
			if (written == value_n) {
				return;
			}
		}
	}

	void grow(int sizeHint) {
		if (sizeHint < 0) {
			throw ArgumentError("The size hint is negative.");
		}
		int needed = (sizeHint == 0) ? 1 : sizeHint;
		if (needed <= (this.Buffer.length - this._index)) {
			return;
		}
		int length = this.Buffer.length;
		int growBy = math.max(needed, length);
		if (length == 0) {
			growBy = math.max(growBy, 256);
		}
		int size = length + growBy;
		if (growBy > (2147483647 - length)) {
			if (needed > (2147483591 - this._index)) {
				throw StateError("Cannot grow the buffer past 2147483591 bytes.");
			}
			size = 2147483591;
		}
		if (size < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: newSize");
		}
		if (this.Buffer.length != size) {
			Int32List t22071_resized = Int32List(size);
			t22071_resized.setRange(0, (size < this.Buffer.length) ? size : this.Buffer.length, this.Buffer, 0);
			this.Buffer = t22071_resized;
		}
	}
}
