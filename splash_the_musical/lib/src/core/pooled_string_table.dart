// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PooledStringTable {
	PooledList<String> _strings = PooledList<String>();
	PooledInts _hashes = PooledInts();
	Int32List? _slots = null;
	int _mask = 0;

	PooledStringTable();

	PooledStringTable._copy(PooledStringTable other) {
		this._strings = other._strings.copy();
		this._hashes = other._hashes.copy();
		this._slots = other._slots;
		this._mask = other._mask;
	}

	PooledStringTable copy() {
		return PooledStringTable._copy(this);
	}

	int get count {
		return this._strings.count;
	}

	String getItem(int index) {
		return this._strings.getItem(index);
	}

	bool tryGetIndex(Uint16List text_a, int text_o, int text_n, Int32List index) {
		index[0] = this.find(text_a, text_o, text_n, HashCodeCombine.hashString(String.fromCharCodes(text_a, text_o, text_o + text_n)));
		return index[0] >= 0;
	}

	int getOrAddCharSpan(Uint16List text_a, int text_o, int text_n) {
		int hash = HashCodeCombine.hashString(String.fromCharCodes(text_a, text_o, text_o + text_n));
		int index = this.find(text_a, text_o, text_n, hash);
		return (index >= 0) ? index : this.add(String.fromCharCodes(text_a, text_o, text_o + text_n), hash);
	}

	int getOrAddString(String text) {
		int hash = HashCodeCombine.hashString(text);
		int index = this.find(chars(text), 0, text.length, hash);
		return (index >= 0) ? index : this.add(text, hash);
	}

	void dispose() {
		this._strings.dispose();
		this._hashes.dispose();
		if (this._slots != null) {
			this._slots;
			this._slots = null;
		}
	}

	int find(Uint16List text_a, int text_o, int text_n, int hash) {
		if (this._slots == null) {
			return -1;
		}
		for (int slot = hash & this._mask; ; slot = (slot + 1) & this._mask) {
			int entry = this._slots![slot] - 1;
			if (entry < 0) {
				return -1;
			}
			if ((this._hashes.getItem(entry) == hash) && CharSpan.sequenceEqual(text_a, text_o, text_n, chars(this._strings.getItem(entry)), 0, this._strings.getItem(entry).length)) {
				return entry;
			}
		}
	}

	int add(String text, int hash) {
		int index = this._strings.count;
		this._strings.add(text);
		this._hashes.add(hash);
		if ((this._slots == null) || (((index + 1) * 2) > (this._mask + 1))) {
			this.rehash();
		} else {
			this.place(hash, index);
		}
		return index;
	}

	void rehash() {
		int size = 16;
		while (size < (this._strings.count * 4)) {
			size *= 2;
		}
		if (this._slots != null) {
			this._slots;
		}
		this._slots = Int32List(ArrayPool.rentLength(size));
		this._slots!.fillRange(0, size, 0);
		this._mask = size - 1;
		for (int i = 0; i < this._strings.count; i++) {
			this.place(this._hashes.getItem(i), i);
		}
	}

	void place(int hash, int index) {
		int slot = hash & this._mask;
		while (this._slots![slot] != 0) {
			slot = (slot + 1) & this._mask;
		}
		this._slots![slot] = index + 1;
	}
}
