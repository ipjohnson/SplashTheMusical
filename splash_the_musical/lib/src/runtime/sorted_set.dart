// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

final class SortedSet<T> {
	late final int Function(T, T) _compare;
	final List<T> _items = <T>[];

	SortedSet(int Function(T, T) compare) {
		this._compare = compare;
	}

	int get count {
		return this._items.length;
	}

	bool add(T item) {
		int at = this.find(item);
		if (at >= 0) {
			return false;
		}
		this._items.insert(~at, item);
		return true;
	}

	bool remove(T item) {
		int at = this.find(item);
		if (at < 0) {
			return false;
		}
		this._items.removeAt(at);
		return true;
	}

	bool contains(T item) {
		return this.find(item) >= 0;
	}

	void clear() {
		this._items.clear();
	}

	T at(int index) {
		return this._items[index];
	}

	List<T> get items {
		return this._items;
	}

	int find(T item) {
		int low = 0;
		int high = this._items.length - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int order = this._compare(this._items[middle], item);
			if (order == 0) {
				return middle;
			}
			if (order < 0) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}
}
