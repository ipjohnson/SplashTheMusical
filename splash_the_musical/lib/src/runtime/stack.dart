// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

final class Stack<T> {
	final List<T> _items = <T>[];
	int _count = 0;

	int get count {
		return this._count;
	}

	void push(T item) {
		if (this._count == this._items.length) {
			this._items.add(item);
		} else {
			this._items[this._count] = item;
		}
		this._count++;
	}

	T pop() {
		if (this._count == 0) {
			throw StateError("Stack empty.");
		}
		this._count--;
		return this._items[this._count];
	}

	T peek() {
		if (this._count == 0) {
			throw StateError("Stack empty.");
		}
		return this._items[this._count - 1];
	}

	bool tryPop(List<T?> result, T? absent) {
		if (this._count == 0) {
			result[0] = absent;
			return false;
		}
		this._count--;
		result[0] = this._items[this._count];
		return true;
	}

	bool tryPeek(List<T?> result, T? absent) {
		if (this._count == 0) {
			result[0] = absent;
			return false;
		}
		result[0] = this._items[this._count - 1];
		return true;
	}

	void clear() {
		this._count = 0;
	}

	T at(int index) {
		return this._items[(this._count - 1) - index];
	}
}
