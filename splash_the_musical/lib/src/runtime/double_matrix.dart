// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

final class DoubleMatrix {
	late final Float64List _values;
	int _rows = 0;
	int _columns = 0;

	DoubleMatrix(int rows, int columns) {
		if ((rows < 0) || (columns < 0)) {
			throw Exception("OverflowException");
		}
		this._rows = rows;
		this._columns = columns;
		this._values = Float64List(rows * columns);
	}

	double getItem(int row, int column) {
		return this._values[this.at(row, column)];
	}

	void setItem(int row, int column, double value) {
		this._values[this.at(row, column)] = value;
	}

	int get length {
		return this._values.length;
	}

	int get rank {
		return 2;
	}

	int getLength(int dimension) {
		return (dimension == 0) ? this._rows : ((dimension == 1) ? this._columns : (throw RangeError("IndexOutOfRangeException")));
	}

	int at(int row, int column) {
		if ((((row < 0) || (row >= this._rows)) || (column < 0)) || (column >= this._columns)) {
			throw RangeError("IndexOutOfRangeException");
		}
		return (row * this._columns) + column;
	}
}
