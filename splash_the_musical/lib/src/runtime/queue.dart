// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

final class Queue<T> {
	List<T> _ring = <T>[];
	int _head = 0;
	int _count = 0;

	int get count {
		return this._count;
	}

	void enqueue(T item) {
		if (this._count == this._ring.length) {
			this.grow(item);
		}
		this._ring[(this._head + this._count).remainder(this._ring.length)] = item;
		this._count++;
	}

	T dequeue() {
		if (this._count == 0) {
			throw StateError("Queue empty.");
		}
		T item = this._ring[this._head];
		this._head = (this._head + 1).remainder(this._ring.length);
		this._count--;
		return item;
	}

	T peek() {
		if (this._count == 0) {
			throw StateError("Queue empty.");
		}
		return this._ring[this._head];
	}

	bool tryDequeue(List<T?> result, T? absent) {
		if (this._count == 0) {
			result[0] = absent;
			return false;
		}
		result[0] = this.dequeue();
		return true;
	}

	void clear() {
		this._head = 0;
		this._count = 0;
	}

	T at(int index) {
		return this._ring[(this._head + index).remainder(this._ring.length)];
	}

	void grow(T filler) {
		List<T> grown = <T>[];
		for (int i = 0; i < this._count; i++) {
			grown.add(this._ring[(this._head + i).remainder(this._ring.length)]);
		}
		int size = (this._ring.length < 4) ? 4 : (this._ring.length * 2);
		while (grown.length < size) {
			grown.add(filler);
		}
		this._ring = grown;
		this._head = 0;
	}
}
