// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanBuilder {
	final KanbanDocument _document = KanbanDocument();

	KanbanBuilder column(String? id, String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		KanbanNode t12835_new = KanbanNode(2, id, text);
		t12835_new.shape = 2;
		this._document.nodes.add(t12835_new);
		return this;
	}

	KanbanBuilder card(String? id, String text, String? assigned, String? ticket, String? priority) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		if (this._document.nodes.length == 0) {
			throw StateError("A card follows a column.");
		}
		KanbanMetadata? metadata = null;
		if (((assigned != null) || (ticket != null)) || (priority != null)) {
			KanbanMetadata t12836_new = KanbanMetadata();
			t12836_new.assigned = assigned;
			t12836_new.ticket = ticket;
			t12836_new.priority = priority;
			metadata = t12836_new;
		}
		KanbanNode t12837_new = KanbanNode(4, id, text);
		t12837_new.shape = 2;
		t12837_new.metadata = metadata;
		this._document.nodes.add(t12837_new);
		return this;
	}

	KanbanDocument build() {
		return this._document;
	}
}
