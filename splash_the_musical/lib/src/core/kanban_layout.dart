// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanLayout extends DiagramLayout {
	late final List<KanbanSectionDrawing> sections;
	late final List<KanbanCardDrawing> cards;
	String look = "classic";
	double fontSize = 16.0;
	double cardsTop = 0.0;
	double titleExtra = 0.0;
	double padding = 0.0;

	KanbanLayout(double width, double? height, List<KanbanSectionDrawing> sections, List<KanbanCardDrawing> cards) : super(width, height) {
		this.sections = sections;
		this.cards = cards;
	}
}
