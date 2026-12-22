// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FontData {
	late Int32List data_a;
	int _data_o = 0;
	int _data_n = 0;
	late String table;

	FontData.ofStringByteSpan(String table, Int32List data_a, int data_o, int data_n) {
		int t21648_o = data_o;
		int t21649_n = data_n;
		this.data_a = data_a;
		this._data_o = t21648_o;
		this._data_n = t21649_n;
		this.table = table;
	}

	FontData();

	int get length {
		return this._data_n;
	}

	int get span {
		return this._data_o * 67108864 + this._data_n;
	}

	int u16(int offset) {
		int t21650_s = this.check(offset, 2);
		return BinaryPrimitives.readUInt16BigEndian(this.data_a, this._data_o + t21650_s, this._data_n - t21650_s);
	}

	int s16(int offset) {
		int t21651_s = this.check(offset, 2);
		return BinaryPrimitives.readInt16BigEndian(this.data_a, this._data_o + t21651_s, this._data_n - t21651_s);
	}

	int u32(int offset) {
		int t21652_s = this.check(offset, 4);
		return BinaryPrimitives.readUInt32BigEndian(this.data_a, this._data_o + t21652_s, this._data_n - t21652_s);
	}

	FontData from(int offset) {
		if ((offset < 0) || (offset > (this._data_n))) {
			throw this.truncated(offset);
		}
		return FontData.ofStringByteSpan(this.table, this.data_a, this._data_o + (offset.toSigned(32)), this._data_n - (offset.toSigned(32)));
	}

	void require(int offset, int count, int size) {
		if (((offset < 0) || (count < 0)) || ((offset + (count * size)) > (this._data_n))) {
			throw this.truncated(offset + (count * size));
		}
	}

	InvalidDataException invalid(String problem) {
		return InvalidDataException("The font's ${this.table} table ${problem}.");
	}

	int check(int offset, int size) {
		if ((offset < 0) || (offset > (this._data_n - size))) {
			throw this.truncated(offset + (size));
		}
		return offset.toSigned(32);
	}

	InvalidDataException truncated(int offset) {
		return InvalidDataException("The font's ${this.table} table is ${this._data_n} bytes long, and a value it names ends at byte ${offset}.");
	}
}
