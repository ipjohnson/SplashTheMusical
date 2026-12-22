// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class JsObject<T> {
	final List<String> _keys = <String>[];
	final Map<String, T> _values = <String, T>{};

	List<String> get keys {
		return this._keys;
	}

	int get count {
		return this._keys.length;
	}

	T getItem(String key) {
		return dictionaryGet<String, T>(this._values, key);
	}

	void setItem(String key, T value) {
		if (!this._values.containsKey(key)) {
			this.insert(key);
		}
		this._values[key] = value;
	}

	bool tryGetValue(String key, List<T?> value) {
		return dictionaryTryGetValue<String, T>(this._values, key, value, null);
	}

	bool hasOwn(String key) {
		return this._values.containsKey(key);
	}

	bool in_(String key) {
		return this._values.containsKey(key) || JsKeys.isInherited(key);
	}

	void insert(String key) {
		int index = JsKeys.arrayIndex(key);
		if (index < 0) {
			this._keys.add(key);
			return;
		}
		int at = 0;
		int t2963_p;
		while (((at < this._keys.length) && ((t2963_p = JsKeys.arrayIndex(this._keys[at])) >= 0)) && (t2963_p < index)) {
			at++;
		}
		this._keys.insert(at, key);
	}
}
