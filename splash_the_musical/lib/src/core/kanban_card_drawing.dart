// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanCardDrawing {
	late String id;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late KanbanLabel title;
	late KanbanLabel ticket;
	bool ticketLinked = false;
	late KanbanLabel assigned;
	KanbanPriorityLine? priority = null;
	String column = "";
	double stack_ = 0.0;

	KanbanCardDrawing(String Id, double X, double Y, double Width, double Height, KanbanLabel Title, KanbanLabel Ticket, bool TicketLinked, KanbanLabel Assigned, KanbanPriorityLine? Priority) {
		this.id = Id;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.title = Title;
		this.ticket = Ticket;
		this.ticketLinked = TicketLinked;
		this.assigned = Assigned;
		this.priority = Priority;
	}

	KanbanCardDrawing._copy(KanbanCardDrawing other) {
		this.id = other.id;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.title = other.title;
		this.ticket = other.ticket;
		this.ticketLinked = other.ticketLinked;
		this.assigned = other.assigned;
		this.priority = other.priority;
		this.column = other.column;
		this.stack_ = other.stack_;
	}

	KanbanCardDrawing copy() {
		return KanbanCardDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is KanbanCardDrawing && this.id == other.id && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.title == other.title && this.ticket == other.ticket && this.ticketLinked == other.ticketLinked && this.assigned == other.assigned && this.priority == other.priority && this.column == other.column && (this.stack_ == other.stack_ || (this.stack_.isNaN && other.stack_.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.id, this.x, this.y, this.width, this.height, this.title, this.ticket, this.ticketLinked, this.assigned, this.priority, this.column, this.stack_);
}
