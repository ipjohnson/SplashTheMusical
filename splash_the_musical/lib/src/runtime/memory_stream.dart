// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;
import 'dart:typed_data';

final class MemoryStream {
	late Int32List _buffer;
	int _length = 0;
	int _position = 0;
	bool _expandable = false;
	bool _exposable = false;
	bool _open = true;

	MemoryStream.of() {
		this.initOfInt(0);
	}

	MemoryStream.ofInt(int capacity) {
		this.initOfInt(capacity);
	}

	MemoryStream.ofByteArray(Int32List buffer) {
		if (buffer == null) {
			throw ArgumentError("ArgumentNullException: buffer");
		}
		this._buffer = buffer;
		this._length = buffer.length;
		this._expandable = false;
		this._exposable = false;
	}

	bool get canRead {
		return this._open;
	}

	bool get canSeek {
		return this._open;
	}

	bool get canWrite {
		return this._open;
	}

	int get length {
		this.ensureOpen();
		return this._length;
	}

	int get position {
		this.ensureOpen();
		return this._position;
	}

	set position(int value) {
		if (value < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		this.ensureOpen();
		if (value > 2147483647) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		this._position = value.toSigned(32);
	}

	int get capacity {
		this.ensureOpen();
		return this._buffer.length;
	}

	Int32List getBuffer() {
		if (!this._exposable) {
			throw Exception("UnauthorizedAccessException: The stream's buffer is not given.");
		}
		return this._buffer;
	}

	Int32List toArray() {
		Int32List copy = Int32List(this._length);
		copy.setRange(0, this._length, this._buffer, 0);
		return copy;
	}

	void write(Int32List buffer, int offset, int count) {
		MemoryStream.checkRange(buffer, offset, count);
		this.ensureOpen();
		int end = (this._position + count).toSigned(32);
		if (end < 0) {
			throw Exception("IOException: The stream is longer than the largest stream.");
		}
		if (end > this._length) {
			bool mustZero = this._position > this._length;
			if ((end > this._buffer.length) && this.grow(end)) {
				mustZero = false;
			}
			if (mustZero) {
				this._buffer.fillRange(this._length, end, 0);
			}
			this._length = end;
		}
		this._buffer.setRange(this._position, this._position + count, buffer, offset);
		this._position = end;
	}

	void writeByte(int value) {
		this.ensureOpen();
		if (this._position >= this._length) {
			int end = (this._position + 1).toSigned(32);
			bool mustZero = this._position > this._length;
			if ((end > this._buffer.length) && this.grow(end)) {
				mustZero = false;
			}
			if (mustZero) {
				this._buffer.fillRange(this._length, this._position, 0);
			}
			this._length = end;
		}
		this._buffer[this._position] = value;
		this._position++;
	}

	int read(Int32List buffer, int offset, int count) {
		MemoryStream.checkRange(buffer, offset, count);
		this.ensureOpen();
		int read = math.min(this._length - this._position, count);
		if (read <= 0) {
			return 0;
		}
		buffer.setRange(offset, offset + read, this._buffer, this._position);
		this._position += read;
		return read;
	}

	int readByte() {
		this.ensureOpen();
		if (this._position >= this._length) {
			return -1;
		}
		int value = this._buffer[this._position];
		this._position++;
		return value;
	}

	void copyTo(MemoryStream destination) {
		if (destination == null) {
			throw ArgumentError("ArgumentNullException: destination");
		}
		this.ensureOpen();
		destination.ensureOpen();
		int start = this._position;
		int count = this._length - start;
		if (count <= 0) {
			return;
		}
		this._position = this._length;
		destination.write(this._buffer, start, count);
	}

	void flush() {
	}

	void dispose() {
		this._open = false;
	}

	void ensureOpen() {
		if (!this._open) {
			throw StateError("ObjectDisposedException: MemoryStream");
		}
	}

	static void checkRange(Int32List buffer, int offset, int count) {
		if (buffer == null) {
			throw ArgumentError("ArgumentNullException: buffer");
		}
		if (offset < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: offset");
		}
		if ((count < 0) || ((buffer.length - offset) < count)) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
	}

	bool grow(int needed) {
		if (!this._expandable) {
			throw Exception("NotSupportedException: The stream is not expandable.");
		}
		int size = math.max(needed, 256);
		int doubled = (this._buffer.length) * 2;
		if (doubled > 2147483591) {
			size = math.max(needed, 2147483591);
		} else if ((size) < doubled) {
			size = doubled.toSigned(32);
		}
		Int32List grown = Int32List(size);
		grown.setRange(0, this._length, this._buffer, 0);
		this._buffer = grown;
		return true;
	}

	void initOfInt(int capacity) {
		if (capacity < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: capacity");
		}
		this._buffer = Int32List(capacity);
		this._expandable = true;
		this._exposable = true;
	}
}
