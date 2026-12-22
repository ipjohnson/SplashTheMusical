// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class HandleMap {
	Int32List _values = Int32List.fromList([]);
	Int32List _generations = Int32List.fromList([]);
	int _generation = 0;

	int get capacity {
		return this._values.length;
	}

	HandleMap start(int count) {
		if (this._values.length < count) {
			int size = math.max(count, this._values.length * 2);
			this._values = Int32List(size);
			this._generations = Int32List(size);
			this._generation = 0;
		}
		if (this._generation == 2147483647) {
			this._generations.fillRange(0, this._generations.length, 0);
			this._generation = 0;
		}
		this._generation++;
		return this;
	}

	int getItem(int v) {
		return (this._generations[v] == this._generation) ? this._values[v] : (-1);
	}

	void setItem(int v, int value) {
		this._values[v] = value;
		this._generations[v] = this._generation;
	}
}
