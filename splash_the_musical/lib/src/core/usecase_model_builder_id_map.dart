// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderIdMap {
	PooledChars _chars = PooledChars();
	PooledList<(int, int)> _keys = PooledList<(int, int)>();
	Int32List? _buckets = null;
	int _mask = 0;

	UsecaseModelBuilderIdMap();

	UsecaseModelBuilderIdMap._copy(UsecaseModelBuilderIdMap other) {
		this._chars = other._chars.copy();
		this._keys = other._keys.copy();
		this._buckets = other._buckets;
		this._mask = other._mask;
	}

	UsecaseModelBuilderIdMap copy() {
		return UsecaseModelBuilderIdMap._copy(this);
	}

	(Uint16List, int, int) getItem(int index) {
		int t16832_p = this._chars.asSpan();
		Uint16List t16829_a = this._chars._items ?? emptyU16;
		int t16830_o = t16832_p ~/ 67108864;
		int t16831_n = t16832_p % 67108864;
		return (t16829_a, t16830_o + this._keys.getItem(index).$1, this._keys.getItem(index).$2);
	}

	int getOrAdd(Uint16List id_a, int id_o, int id_n) {
		int start = this._chars.count;
		this._chars.addRange(id_a, id_o, id_n);
		return this.commit(start);
	}

	int getOrAddGenerated(Uint16List label_a, int label_o, int label_n) {
		int start = this._chars.count;
		Uint16List t16833_a = label_a;
		int t16834_o = label_o;
		int t16835_n = label_n;
		for (int t16836_i = 0; t16836_i < t16835_n; t16836_i++) {
			int c = t16833_a[t16834_o + t16836_i];
			{
				this._chars.add(UsecaseLexer.isWordChar(c) ? c : 95);
			}
		}
		return this.commit(start);
	}

	int indexOf(Uint16List id_a, int id_o, int id_n) {
		return this.find(id_a, id_o, id_n, Int32List(1));
	}

	void dispose() {
		this._chars.dispose();
		this._keys.dispose();
		if (this._buckets != null) {
			this._buckets;
			this._buckets = null;
		}
	}

	int commit(int start) {
		int t16840_p = this._chars.asSpan();
		Uint16List t16837_a = this._chars._items ?? emptyU16;
		int t16838_o = t16840_p ~/ 67108864;
		int t16839_n = t16840_p % 67108864;
		Uint16List key_a = t16837_a;
		int key_o = t16838_o + start;
		int key_n = t16839_n - start;
		Int32List bucket = Int32List(1);
		int index = this.find(key_a, key_o, key_n, bucket);
		if (index >= 0) {
			this._chars.truncate(start);
			return index;
		}
		index = this._keys.count;
		this._keys.add((start, key_n));
		if ((this._buckets == null) || ((this._keys.count * 2) > (this._mask + 1))) {
			this.rehash();
		} else {
			this._buckets![bucket[0]] = index + 1;
		}
		return index;
	}

	int find(Uint16List key_a, int key_o, int key_n, Int32List bucket) {
		bucket[0] = -1;
		if (this._buckets == null) {
			return -1;
		}
		bucket[0] = HashCodeCombine.hashString(String.fromCharCodes(key_a, key_o, key_o + key_n)) & this._mask;
		while (this._buckets![bucket[0]] != 0) {
			int index = this._buckets![bucket[0]] - 1;
			(Uint16List, int, int) t16844_r = this.getItem(index);
			Uint16List t16841_a = t16844_r.$1;
			int t16842_o = t16844_r.$2;
			int t16843_n = t16844_r.$3;
			if (CharSpan.sequenceEqual(t16841_a, t16842_o, t16843_n, key_a, key_o, key_n)) {
				return index;
			}
			bucket[0] = (bucket[0] + 1) & this._mask;
		}
		return -1;
	}

	void rehash() {
		int size = 16;
		while (size < (this._keys.count * 4)) {
			size *= 2;
		}
		if (this._buckets != null) {
			this._buckets;
		}
		this._buckets = Int32List(ArrayPool.rentLength(size));
		this._buckets!.fillRange(0, size, 0);
		this._mask = size - 1;
		for (int index = 0; index < this._keys.count; index++) {
			(Uint16List, int, int) t16848_r = this.getItem(index);
			Uint16List t16845_a = t16848_r.$1;
			int t16846_o = t16848_r.$2;
			int t16847_n = t16848_r.$3;
			int bucket = HashCodeCombine.hashString(String.fromCharCodes(t16845_a, t16846_o, t16846_o + t16847_n)) & this._mask;
			while (this._buckets![bucket] != 0) {
				bucket = (bucket + 1) & this._mask;
			}
			this._buckets![bucket] = index + 1;
		}
	}
}
