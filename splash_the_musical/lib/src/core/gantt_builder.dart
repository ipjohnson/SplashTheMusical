// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttBuilder {
	final GanttDocument _document = GanttDocument();

	GanttBuilder title(String title) {
		this._document.diagramTitle = title;
		return this;
	}

	GanttBuilder dateFormat(String format) {
		this._document.dateFormat = format;
		return this;
	}

	GanttBuilder section(String name) {
		this._document.statements.add(GanttSection(name));
		return this;
	}

	GanttBuilder task(String name, String? start, String end, String? id, String? tags) {
		if (end == null) {
			throw ArgumentError("ArgumentNullException: end");
		}
		if ((end ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: end");
		}
		if ((id != null) && (start == null)) {
			throw ArgumentError("ArgumentException: A task with an id needs a start.");
		}
		List<String> items = <String>[];
		if (!((tags ?? "").isEmpty)) {
			items.add(tags!);
		}
		if (id != null) {
			items.add(id!);
		}
		if (start != null) {
			items.add(start!);
		}
		items.add(end);
		this._document.statements.add(GanttTask(name, StringJoin.joinStringIEnumerable(", ", items)));
		return this;
	}

	GanttDocument build() {
		return this._document;
	}
}
