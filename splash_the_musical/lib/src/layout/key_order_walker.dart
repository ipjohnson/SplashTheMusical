// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class KeyOrderWalker {
	late KeyOrder _order;
	Int32List? _array = null;
	int _version = 0;
	int _end = 0;
	int _at = 0;

	KeyOrderWalker.ofKeyOrder(KeyOrder order) {
		this._order = order;
		this._version = order._version;
		this._array = (order._indexed > 0) ? order.toArray() : null;
		this._end = (this._array == null) ? order._length : this._array!.length;
		this._at = -1;
	}

	KeyOrderWalker();

	KeyOrderWalker._copy(KeyOrderWalker other) {
		this._order = other._order;
		this._array = other._array;
		this._version = other._version;
		this._end = other._end;
		this._at = other._at;
	}

	KeyOrderWalker copy() {
		return KeyOrderWalker._copy(this);
	}

	int get current {
		return (this._array == null) ? this._order._keys[this._at] : this._array![this._at];
	}

	KeyOrderWalker getEnumerator() {
		return this.copy();
	}

	bool moveNext() {
		if (this._order._version != this._version) {
			throw StateError("The keys changed during a loop over them.");
		}
		if (this._array != null) {
			return (++this._at) < this._end;
		}
		while ((++this._at) < this._end) {
			if (this._order._counts[this._at] > 0) {
				return true;
			}
		}
		return false;
	}
}
