// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PooledChars {
	Uint16List? _items = null;
	int _count = 0;

	PooledChars.ofInt(int capacity) {
		this._items = (capacity > 0) ? (Uint16List(ArrayPool.rentLength(capacity))) : null;
	}

	PooledChars();

	PooledChars._copy(PooledChars other) {
		this._items = other._items;
		this._count = other._count;
	}

	PooledChars copy() {
		return PooledChars._copy(this);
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
		bool t20259_t = this._items == null;
		return 0 * 67108864 + (t20259_t ? 0 : this._count);
	}

	void add(int item) {
		if ((this._items == null) || (this._count == this._items!.length)) {
			this.grow(this._count + 1);
		}
		this._items![this._count++] = item;
	}

	void addRange(Uint16List items_a, int items_o, int items_n) {
		if ((this._items == null) || ((this._count + items_n) > this._items!.length)) {
			this.grow(this._count + items_n);
		}
		this._items!.setRange(this._count, this._count + items_n, items_a, items_o);
		this._count += items_n;
	}

	void truncate(int count) {
		int t20263_p = this.asSpan();
		Uint16List t20260_a = this._items ?? emptyU16;
		int t20261_o = t20263_p ~/ 67108864;
		int t20262_n = t20263_p % 67108864;
		t20260_a.fillRange(t20261_o + count, (t20261_o + count) + (t20262_n - count), 0);
		this._count = count;
	}

	List<int> toList() {
		List<int> list = <int>[];
		int t20267_p = this.asSpan();
		Uint16List t20264_a = this._items ?? emptyU16;
		int t20265_o = t20267_p ~/ 67108864;
		int t20266_n = t20267_p % 67108864;
		for (int t20268_i = 0; t20268_i < t20266_n; t20268_i++) {
			list.add(t20264_a[t20265_o + t20268_i]);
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
		Uint16List grown = Uint16List(ArrayPool.rentLength(math.max(minimum, math.max(16, ((this._items == null) ? 0 : this._items!.length) * 2))));
		if (this._items != null) {
			grown.setRange(0, this._count, this._items!, 0);
			this._items;
		}
		this._items = grown;
	}
}
