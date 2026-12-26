// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PooledList<T> {
	List<T?>? _items = null;
	int _count = 0;

	PooledList.ofInt(int capacity) {
		this._items = (capacity > 0) ? (List<T?>.filled(ArrayPool.rentLength(capacity), null)) : null;
	}

	PooledList();

	PooledList._copy(PooledList<T> other) {
		this._items = other._items;
		this._count = other._count;
	}

	PooledList<T> copy() {
		return PooledList<T>._copy(this);
	}

	int get count {
		return this._count;
	}

	T getItem(int index) {
		if ((index.toUnsigned(32)) >= (this._count.toUnsigned(32))) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		return (this._items![index] as T);
	}

	void setItem(int index, T value) {
		if ((index.toUnsigned(32)) >= (this._count.toUnsigned(32))) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		this._items![index] = value;
		return;
	}

	int asSpan() {
		bool t21152_t = this._items == null;
		return 0 * 67108864 + (t21152_t ? 0 : this._count);
	}

	void add(T item) {
		if ((this._items == null) || (this._count == this._items!.length)) {
			this.grow(this._count + 1);
		}
		this._items![this._count++] = copyValue(item);
	}

	void addRange(List<T?> items_a, int items_o, int items_n) {
		if ((this._items == null) || ((this._count + items_n) > this._items!.length)) {
			this.grow(this._count + items_n);
		}
		copyValues(items_a, items_o, this._items!, this._count, items_n);
		this._count += items_n;
	}

	void truncate(int count) {
		int t21156_p = this.asSpan();
		List<T?> t21153_a = this._items ?? List<T?>.empty();
		int t21154_o = t21156_p ~/ 67108864;
		int t21155_n = t21156_p % 67108864;
		t21153_a.fillRange(t21154_o + count, (t21154_o + count) + (t21155_n - count), null);
		this._count = count;
	}

	List<T> toList() {
		List<T> list = <T>[];
		int t21160_p = this.asSpan();
		List<T?> t21157_a = this._items ?? List<T?>.empty();
		int t21158_o = t21160_p ~/ 67108864;
		int t21159_n = t21160_p % 67108864;
		for (int t21161_i = 0; t21161_i < t21159_n; t21161_i++) {
			list.add(copyValue((t21157_a[t21158_o + t21161_i] as T)));
		}
		return list;
	}

	void dispose() {
		if (this._items != null) {
			this._items;
			this._items = null;
		}
		this._count = 0;
	}

	void grow(int minimum) {
		List<T?> grown = List<T?>.filled(ArrayPool.rentLength(math.max(minimum, math.max(16, ((this._items == null) ? 0 : this._items!.length) * 2))), null);
		if (this._items != null) {
			copyValues(this._items!, 0, grown, 0, this._count);
			this._items;
		}
		this._items = grown;
	}
}
