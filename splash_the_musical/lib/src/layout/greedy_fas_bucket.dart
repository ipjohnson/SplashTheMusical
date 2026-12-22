// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class GreedyFasBucket {
	final GreedyFasEntry _sentinel = GreedyFasEntry(-1);

	GreedyFasBucket() {
		this._sentinel.next = this._sentinel;
		this._sentinel.prev = this._sentinel;
	}

	GreedyFasEntry? dequeue() {
		GreedyFasEntry entry = this._sentinel.prev!;
		if (entry == this._sentinel) {
			return null;
		}
		GreedyFasBucket.unlink(entry);
		return entry;
	}

	void enqueue(GreedyFasEntry entry) {
		if ((entry.prev != null) && (entry.next != null)) {
			GreedyFasBucket.unlink(entry);
		}
		entry.next = this._sentinel.next;
		this._sentinel.next!.prev = entry;
		this._sentinel.next = entry;
		entry.prev = this._sentinel;
	}

	static void unlink(GreedyFasEntry entry) {
		entry.prev!.next = entry.next;
		entry.next!.prev = entry.prev!;
		entry.next = null;
		entry.prev = null;
	}
}
