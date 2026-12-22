// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'concurrent_dictionary.dart';

final class ConditionalWeakTable<TKey, TValue> {
	late final ConcurrentDictionary<TKey, TValue> _entries;

	ConditionalWeakTable(bool Function(TKey, TKey) same, int Function(TKey) identity) {
		this._entries = ConcurrentDictionary<TKey, TValue>.ofFuncFunc(same, identity);
	}

	TValue getValue(TKey key, TValue Function(TKey) createValueCallback) {
		return this._entries.getOrAddTKeyFunc(key, createValueCallback);
	}

	bool tryGetValue(TKey key, List<TValue?> value, TValue? absent) {
		return this._entries.tryGetValue(key, value, absent);
	}

	void add(TKey key, TValue value) {
		if (!this._entries.tryAdd(key, value)) {
			throw ArgumentError("An item with the same key has already been added.");
		}
	}

	bool tryAdd(TKey key, TValue value) {
		return this._entries.tryAdd(key, value);
	}

	void addOrUpdate(TKey key, TValue value) {
		this._entries.setItem(key, value);
	}

	bool remove(TKey key) {
		if (!this._entries.containsKey(key)) {
			return false;
		}
		List<TValue?> held = List<TValue?>.filled(1, null);
		held[0] = this._entries.getItem(key);
		return this._entries.tryRemove(key, held, (held[0] as TValue));
	}

	void clear() {
		this._entries.clear();
	}
}
