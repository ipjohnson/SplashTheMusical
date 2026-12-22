// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanBuilder {
	final KanbanDocument _document = KanbanDocument();

	KanbanBuilder column(String? id, String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		KanbanNode t12943_new = KanbanNode(2, id, text);
		t12943_new.shape = 2;
		this._document.nodes.add(t12943_new);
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
			KanbanMetadata t12944_new = KanbanMetadata();
			t12944_new.assigned = assigned;
			t12944_new.ticket = ticket;
			t12944_new.priority = priority;
			metadata = t12944_new;
		}
		KanbanNode t12945_new = KanbanNode(4, id, text);
		t12945_new.shape = 2;
		t12945_new.metadata = metadata;
		this._document.nodes.add(t12945_new);
		return this;
	}

	KanbanDocument build() {
		return this._document;
	}
}
