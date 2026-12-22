// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PooledBytes {
	Int32List? _items = null;
	int _count = 0;

	PooledBytes.ofInt(int capacity) {
		this._items = (capacity > 0) ? (Int32List(ArrayPool.rentLength(capacity))) : null;
	}

	PooledBytes();

	PooledBytes._copy(PooledBytes other) {
		this._items = other._items;
		this._count = other._count;
	}

	PooledBytes copy() {
		return PooledBytes._copy(this);
	}

	int get count {
		return this._count;
	}

	int getItem(int index) {
		if ((index.toUnsigned(32)) >= (this._count.toUnsigned(32))) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		return this._items![index];
	}

	void setItem(int index, int value) {
		if ((index.toUnsigned(32)) >= (this._count.toUnsigned(32))) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		this._items![index] = value;
		return;
	}

	int asSpan() {
		bool t20249_t = this._items == null;
		return 0 * 67108864 + (t20249_t ? 0 : this._count);
	}

	void add(int item) {
		if ((this._items == null) || (this._count == this._items!.length)) {
			this.grow(this._count + 1);
		}
		this._items![this._count++] = item;
	}

	void addRange(Int32List items_a, int items_o, int items_n) {
		if ((this._items == null) || ((this._count + items_n) > this._items!.length)) {
			this.grow(this._count + items_n);
		}
		this._items!.setRange(this._count, this._count + items_n, items_a, items_o);
		this._count += items_n;
	}

	void truncate(int count) {
		int t20253_p = this.asSpan();
		Int32List t20250_a = this._items ?? emptyI32;
		int t20251_o = t20253_p ~/ 67108864;
		int t20252_n = t20253_p % 67108864;
		t20250_a.fillRange(t20251_o + count, (t20251_o + count) + (t20252_n - count), 0);
		this._count = count;
	}

	List<int> toList() {
		List<int> list = <int>[];
		int t20257_p = this.asSpan();
		Int32List t20254_a = this._items ?? emptyI32;
		int t20255_o = t20257_p ~/ 67108864;
		int t20256_n = t20257_p % 67108864;
		for (int t20258_i = 0; t20258_i < t20256_n; t20258_i++) {
			list.add(t20254_a[t20255_o + t20258_i]);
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
		Int32List grown = Int32List(ArrayPool.rentLength(math.max(minimum, math.max(16, ((this._items == null) ? 0 : this._items!.length) * 2))));
		if (this._items != null) {
			grown.setRange(0, this._count, this._items!, 0);
			this._items;
		}
		this._items = grown;
	}
}
