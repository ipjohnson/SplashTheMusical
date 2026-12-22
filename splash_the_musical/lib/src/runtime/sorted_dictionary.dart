// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'exceptions.dart';

final class SortedDictionary<TKey, TValue> {
	late final int Function(TKey, TKey) _compare;
	final List<TKey> _keys = <TKey>[];
	final List<TValue> _values = <TValue>[];

	SortedDictionary(int Function(TKey, TKey) compare) {
		this._compare = compare;
	}

	int get count {
		return this._keys.length;
	}

	TValue getItem(TKey key) {
		int at = this.find(key);
		if (at < 0) {
			throw KeyNotFoundException("The given key was not present in the dictionary.");
		}
		return this._values[at];
	}

	void setItem(TKey key, TValue value) {
		int at = this.find(key);
		if (at >= 0) {
			this._values[at] = value;
			return;
		}
		this._keys.insert(~at, key);
		this._values.insert(~at, value);
	}

	void add(TKey key, TValue value) {
		int at = this.find(key);
		if (at >= 0) {
			throw ArgumentError("An item with the same key has already been added.");
		}
		this._keys.insert(~at, key);
		this._values.insert(~at, value);
	}

	bool tryAdd(TKey key, TValue value) {
		int at = this.find(key);
		if (at >= 0) {
			return false;
		}
		this._keys.insert(~at, key);
		this._values.insert(~at, value);
		return true;
	}

	bool containsKey(TKey key) {
		return this.find(key) >= 0;
	}

	bool tryGetValue(TKey key, List<TValue?> value, TValue? absent) {
		int at = this.find(key);
		if (at < 0) {
			value[0] = absent;
			return false;
		}
		value[0] = this._values[at];
		return true;
	}

	bool remove(TKey key) {
		int at = this.find(key);
		if (at < 0) {
			return false;
		}
		this._keys.removeAt(at);
		this._values.removeAt(at);
		return true;
	}

	void clear() {
		this._keys.clear();
		this._values.clear();
	}

	TKey keyAt(int index) {
		return this._keys[index];
	}

	TValue valueAt(int index) {
		return this._values[index];
	}

	List<TKey> get keyItems {
		return this._keys;
	}

	List<TValue> get valueItems {
		return this._values;
	}

	int find(TKey key) {
		int low = 0;
		int high = this._keys.length - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int order = this._compare(this._keys[middle], key);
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
