// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'linked_list_node.dart';

final class LinkedList<T> {
	LinkedListNode<T>? _first = null;
	LinkedListNode<T>? _last = null;
	int _count = 0;
	LinkedListNode<T>? _cursor = null;
	int _cursorIndex = 0;

	LinkedList.of() {
	}

	LinkedList.ofIEnumerable(List<T> collection) {
		List<T> t22105_l = collection;
		int t22106_n = t22105_l.length;
		for (int t22107_i = 0; t22107_i < t22106_n; t22107_i++) {
			T item = t22105_l[t22107_i];
			this.addLast(item);
		}
	}

	int get count {
		return this._count;
	}

	LinkedListNode<T>? get first {
		return this._first;
	}

	LinkedListNode<T>? get last {
		return this._last;
	}

	LinkedListNode<T> addFirst(T value) {
		LinkedListNode<T> node = LinkedListNode<T>(value);
		this.insert(node, null, this._first);
		return node;
	}

	LinkedListNode<T> addLast(T value) {
		LinkedListNode<T> node = LinkedListNode<T>(value);
		this.insert(node, this._last, null);
		return node;
	}

	LinkedListNode<T> addBefore(LinkedListNode<T> node, T value) {
		this.owns(node);
		LinkedListNode<T> added = LinkedListNode<T>(value);
		this.insert(added, node.previous, node);
		return added;
	}

	LinkedListNode<T> addAfter(LinkedListNode<T> node, T value) {
		this.owns(node);
		LinkedListNode<T> added = LinkedListNode<T>(value);
		this.insert(added, node, node.next);
		return added;
	}

	void remove(LinkedListNode<T> node) {
		this.owns(node);
		this.unlink(node);
	}

	void removeFirst() {
		if (this._first == null) {
			throw StateError("The LinkedList is empty.");
		}
		this.unlink(this._first!);
	}

	void removeLast() {
		if (this._last == null) {
			throw StateError("The LinkedList is empty.");
		}
		this.unlink(this._last!);
	}

	void clear() {
		LinkedListNode<T>? node = this._first;
		while (node != null) {
			LinkedListNode<T>? next = node!.next;
			node!.link(null, null, null);
			node = next;
		}
		this._first = null;
		this._last = null;
		this._count = 0;
		this._cursor = null;
	}

	T at(int index) {
		if ((this._cursor == null) || (index < this._cursorIndex)) {
			this._cursor = this._first;
			this._cursorIndex = 0;
		}
		while (this._cursorIndex < index) {
			this._cursor = this._cursor!.next;
			this._cursorIndex++;
		}
		return this._cursor!.value;
	}

	void owns(LinkedListNode<T> node) {
		if (node.list != this) {
			throw StateError("The LinkedList node does not belong to current LinkedList.");
		}
	}

	void insert(LinkedListNode<T> node, LinkedListNode<T>? previous, LinkedListNode<T>? next) {
		node.link(this, previous, next);
		if (previous == null) {
			this._first = node;
		} else {
			previous!.linkNext(node);
		}
		if (next == null) {
			this._last = node;
		} else {
			next!.linkPrevious(node);
		}
		this._count++;
		this._cursor = null;
	}

	void unlink(LinkedListNode<T> node) {
		LinkedListNode<T>? previous = node.previous;
		LinkedListNode<T>? next = node.next;
		if (previous == null) {
			this._first = next;
		} else {
			previous!.linkNext(next);
		}
		if (next == null) {
			this._last = previous;
		} else {
			next!.linkPrevious(previous);
		}
		node.link(null, null, null);
		this._count--;
		this._cursor = null;
	}
}
