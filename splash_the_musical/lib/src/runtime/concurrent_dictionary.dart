// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dictionary_get.dart';
import 'dictionary_remove.dart';
import 'exceptions.dart';
import 'key_comparer.dart';
import 'list_add_range.dart';

final class ConcurrentDictionary<TKey, TValue> {
	Map<TKey, TValue>? _map = null;
	late final bool Function(TKey, TKey) _equals;
	late final int Function(TKey) _hash;
	final Map<int, List<TKey>> _keys = <int, List<TKey>>{};
	final Map<int, List<TValue>> _values = <int, List<TValue>>{};
	int _count = 0;

	ConcurrentDictionary.ofDictionary(Map<TKey, TValue> map) {
		this._map = map;
		this._equals = (TKey x, TKey y) => false;
		this._hash = (TKey key) => 0;
	}

	ConcurrentDictionary.ofKeyComparer(KeyComparer<TKey> comparer) {
		this._map = null;
		this._equals = (TKey x, TKey y) => comparer.equals(x, y);
		this._hash = (TKey key) => comparer.getHashCode(key);
	}

	ConcurrentDictionary.ofFuncFunc(bool Function(TKey, TKey) equals, int Function(TKey) hash) {
		this._map = null;
		this._equals = equals;
		this._hash = hash;
	}

	int get count {
		return (this._map == null) ? this._count : this._map!.length;
	}

	bool get isEmpty {
		return this.count == 0;
	}

	TValue getItem(TKey key) {
		if (!this.containsKey(key)) {
			throw KeyNotFoundException("The given key was not present in the dictionary.");
		}
		return this.get(key);
	}

	void setItem(TKey key, TValue value) {
		this.put(key, value);
	}

	bool containsKey(TKey key) {
		return (this._map == null) ? (this.slot(key) >= 0) : this._map!.containsKey(key);
	}

	bool tryGetValue(TKey key, List<TValue?> value, TValue? absent) {
		if (!this.containsKey(key)) {
			value[0] = absent;
			return false;
		}
		value[0] = this.get(key);
		return true;
	}

	bool tryAdd(TKey key, TValue value) {
		if (this.containsKey(key)) {
			return false;
		}
		this.put(key, value);
		return true;
	}

	bool tryRemove(TKey key, List<TValue?> value, TValue? absent) {
		if (!this.containsKey(key)) {
			value[0] = absent;
			return false;
		}
		value[0] = this.get(key);
		this.delete(key);
		return true;
	}

	TValue getOrAddTKeyFunc(TKey key, TValue Function(TKey) valueFactory) {
		if (this.containsKey(key)) {
			return this.get(key);
		}
		TValue made = valueFactory(key);
		this.put(key, made);
		return made;
	}

	TValue getOrAddTKeyTValue(TKey key, TValue value) {
		if (this.containsKey(key)) {
			return this.get(key);
		}
		this.put(key, value);
		return value;
	}

	TValue addOrUpdateTKeyFuncFunc(TKey key, TValue Function(TKey) addValueFactory, TValue Function(TKey, TValue) updateValueFactory) {
		TValue made = this.containsKey(key) ? updateValueFactory(key, this.get(key)) : addValueFactory(key);
		this.put(key, made);
		return made;
	}

	TValue addOrUpdateTKeyTValueFunc(TKey key, TValue addValue, TValue Function(TKey, TValue) updateValueFactory) {
		TValue made = this.containsKey(key) ? updateValueFactory(key, this.get(key)) : addValue;
		this.put(key, made);
		return made;
	}

	void clear() {
		if (this._map != null) {
			this._map!.clear();
		}
		this._keys.clear();
		this._values.clear();
		this._count = 0;
	}

	List<TKey> keyItems() {
		if (this._map != null) {
			return <TKey>[...(this._map!.keys)];
		}
		List<TKey> keys = <TKey>[];
		for (final List<TKey> bucket in this._keys.values) {
			listAddRange(keys, bucket);
		}
		return keys;
	}

	List<TValue> valueItems() {
		if (this._map != null) {
			return <TValue>[...(this._map!.values)];
		}
		List<TValue> values = <TValue>[];
		for (final List<TValue> bucket in this._values.values) {
			listAddRange(values, bucket);
		}
		return values;
	}

	TValue get(TKey key) {
		return (this._map == null) ? (dictionaryGet<int, List<TValue>>(this._values, this._hash(key)))[this.slot(key)] : (dictionaryGet<TKey, TValue>(this._map!, key));
	}

	void put(TKey key, TValue value) {
		if (this._map != null) {
			this._map![key] = value;
			return;
		}
		int hash = this._hash(key);
		int at = this.slot(key);
		if (at >= 0) {
			(dictionaryGet<int, List<TValue>>(this._values, hash))[at] = value;
			return;
		}
		if (!this._keys.containsKey(hash)) {
			this._keys[hash] = <TKey>[];
			this._values[hash] = <TValue>[];
		}
		(dictionaryGet<int, List<TKey>>(this._keys, hash)).add(key);
		(dictionaryGet<int, List<TValue>>(this._values, hash)).add(value);
		this._count++;
	}

	void delete(TKey key) {
		if (this._map != null) {
			dictionaryRemove(this._map!, key);
			return;
		}
		int hash = this._hash(key);
		int at = this.slot(key);
		(dictionaryGet<int, List<TKey>>(this._keys, hash)).removeAt(at);
		(dictionaryGet<int, List<TValue>>(this._values, hash)).removeAt(at);
		if ((dictionaryGet<int, List<TKey>>(this._keys, hash)).length == 0) {
			dictionaryRemove(this._keys, hash);
			dictionaryRemove(this._values, hash);
		}
		this._count--;
	}

	int slot(TKey key) {
		int hash = this._hash(key);
		if (!this._keys.containsKey(hash)) {
			return -1;
		}
		List<TKey> bucket = dictionaryGet<int, List<TKey>>(this._keys, hash);
		for (int i = 0; i < bucket.length; i++) {
			if (this._equals(bucket[i], key)) {
				return i;
			}
		}
		return -1;
	}
}
