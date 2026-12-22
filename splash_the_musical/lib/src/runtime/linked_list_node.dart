// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'linked_list.dart';

final class LinkedListNode<T> {
	LinkedList<T>? _list = null;
	LinkedListNode<T>? _next = null;
	LinkedListNode<T>? _previous = null;
	late T value;

	LinkedListNode(T value) {
		this.value = value;
	}

	LinkedList<T>? get list {
		return this._list;
	}

	LinkedListNode<T>? get next {
		return this._next;
	}

	LinkedListNode<T>? get previous {
		return this._previous;
	}

	void link(LinkedList<T>? list, LinkedListNode<T>? previous, LinkedListNode<T>? next) {
		this._list = list;
		this._previous = previous;
		this._next = next;
	}

	void linkNext(LinkedListNode<T>? next) {
		this._next = next;
	}

	void linkPrevious(LinkedListNode<T>? previous) {
		this._previous = previous;
	}
}
