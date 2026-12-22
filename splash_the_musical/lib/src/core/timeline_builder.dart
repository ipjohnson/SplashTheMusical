// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineBuilder {
	final TimelineDocument _document = TimelineDocument();
	TimelineSection? _section = null;

	TimelineBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	TimelineBuilder direction(int direction) {
		this._document.direction = direction;
		return this;
	}

	TimelineBuilder section(String text) {
		this._section = TimelineSection(text);
		this._document.sections.add(this._section!);
		return this;
	}

	TimelineBuilder period(String text, List<String?> events) {
		if (events == null) {
			throw ArgumentError("ArgumentNullException: events");
		}
		TimelinePeriod t15751_new = TimelinePeriod(text);
		t15751_new.events = <String>[...events.cast<String>()];
		((this._section == null) ? this._document.periods : this._section!.periods).add(t15751_new);
		return this;
	}

	TimelineDocument build() {
		return this._document;
	}
}
