// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class OrderScratchArena<T> {
	final List<T> _items = <T>[];
	int _used = 0;

	T? next() {
		return (this._used < this._items.length) ? this._items[this._used++] : null;
	}

	T add(T item) {
		this._items.add(item);
		this._used++;
		return item;
	}

	void restart() {
		this._used = 0;
	}
}
