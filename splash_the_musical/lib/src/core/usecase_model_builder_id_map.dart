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
		int t16999_p = this._chars.asSpan();
		Uint16List t16996_a = this._chars._items ?? emptyU16;
		int t16997_o = t16999_p ~/ 67108864;
		int t16998_n = t16999_p % 67108864;
		return (t16996_a, t16997_o + this._keys.getItem(index).$1, this._keys.getItem(index).$2);
	}

	int getOrAdd(Uint16List id_a, int id_o, int id_n) {
		int start = this._chars.count;
		this._chars.addRange(id_a, id_o, id_n);
		return this.commit(start);
	}

	int getOrAddGenerated(Uint16List label_a, int label_o, int label_n) {
		int start = this._chars.count;
		Uint16List t17000_a = label_a;
		int t17001_o = label_o;
		int t17002_n = label_n;
		for (int t17003_i = 0; t17003_i < t17002_n; t17003_i++) {
			int c = t17000_a[t17001_o + t17003_i];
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
		int t17007_p = this._chars.asSpan();
		Uint16List t17004_a = this._chars._items ?? emptyU16;
		int t17005_o = t17007_p ~/ 67108864;
		int t17006_n = t17007_p % 67108864;
		Uint16List key_a = t17004_a;
		int key_o = t17005_o + start;
		int key_n = t17006_n - start;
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
			(Uint16List, int, int) t17011_r = this.getItem(index);
			Uint16List t17008_a = t17011_r.$1;
			int t17009_o = t17011_r.$2;
			int t17010_n = t17011_r.$3;
			if (CharSpan.sequenceEqual(t17008_a, t17009_o, t17010_n, key_a, key_o, key_n)) {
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
			(Uint16List, int, int) t17015_r = this.getItem(index);
			Uint16List t17012_a = t17015_r.$1;
			int t17013_o = t17015_r.$2;
			int t17014_n = t17015_r.$3;
			int bucket = HashCodeCombine.hashString(String.fromCharCodes(t17012_a, t17013_o, t17013_o + t17014_n)) & this._mask;
			while (this._buckets![bucket] != 0) {
				bucket = (bucket + 1) & this._mask;
			}
			this._buckets![bucket] = index + 1;
		}
	}
}
