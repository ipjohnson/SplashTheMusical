// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class BinaryPrimitives {

	static int readInt16LittleEndian(Int32List source_a, int source_o, int source_n) {
		BinaryPrimitives.require(source_a, source_o, source_n, 2);
		return (source_a[source_o] | ((source_a[source_o + 1] << 8).toSigned(32))).toSigned(16);
	}

	static int readInt16BigEndian(Int32List source_a, int source_o, int source_n) {
		BinaryPrimitives.require(source_a, source_o, source_n, 2);
		return (((source_a[source_o] << 8).toSigned(32)) | source_a[source_o + 1]).toSigned(16);
	}

	static int readUInt16LittleEndian(Int32List source_a, int source_o, int source_n) {
		BinaryPrimitives.require(source_a, source_o, source_n, 2);
		return (source_a[source_o] | (source_a[source_o + 1] << 8)) & 0xFFFF;
	}

	static int readUInt16BigEndian(Int32List source_a, int source_o, int source_n) {
		BinaryPrimitives.require(source_a, source_o, source_n, 2);
		return ((source_a[source_o] << 8) | source_a[source_o + 1]) & 0xFFFF;
	}

	static int readUInt32LittleEndian(Int32List source_a, int source_o, int source_n) {
		BinaryPrimitives.require(source_a, source_o, source_n, 4);
		return (((source_a[source_o] | ((source_a[source_o + 1] << 8).toSigned(32))) | ((source_a[source_o + 2] << 16).toSigned(32))) | ((source_a[source_o + 3] << 24).toSigned(32))).toUnsigned(32);
	}

	static int readUInt32BigEndian(Int32List source_a, int source_o, int source_n) {
		BinaryPrimitives.require(source_a, source_o, source_n, 4);
		return (((((source_a[source_o] << 24).toSigned(32)) | ((source_a[source_o + 1] << 16).toSigned(32))) | ((source_a[source_o + 2] << 8).toSigned(32))) | source_a[source_o + 3]).toUnsigned(32);
	}

	static void require(Int32List source_a, int source_o, int source_n, int size) {
		if (source_n < size) {
			throw ArgumentError("ArgumentOutOfRangeException: source");
		}
	}
}
