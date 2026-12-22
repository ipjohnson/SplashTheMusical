// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyDrawing {
	late String markerId;
	int placement = 0;
	String? taskFontSize = null;
	String? taskFontFamily = null;
	late List<JourneyLegendEntry> legend;
	late List<IJourneyPart> parts;
	JourneyTitle? title = null;
	late JourneyActivityLine activityLine;

	JourneyDrawing(String MarkerId, int Placement, String? TaskFontSize, String? TaskFontFamily, List<JourneyLegendEntry> Legend, List<IJourneyPart> Parts, JourneyTitle? Title, JourneyActivityLine ActivityLine) {
		this.markerId = MarkerId;
		this.placement = Placement;
		this.taskFontSize = TaskFontSize;
		this.taskFontFamily = TaskFontFamily;
		this.legend = Legend;
		this.parts = Parts;
		this.title = Title;
		this.activityLine = ActivityLine;
	}

	JourneyDrawing._copy(JourneyDrawing other) {
		this.markerId = other.markerId;
		this.placement = other.placement;
		this.taskFontSize = other.taskFontSize;
		this.taskFontFamily = other.taskFontFamily;
		this.legend = other.legend;
		this.parts = other.parts;
		this.title = other.title;
		this.activityLine = other.activityLine;
	}

	JourneyDrawing copy() {
		return JourneyDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyDrawing && this.markerId == other.markerId && this.placement == other.placement && this.taskFontSize == other.taskFontSize && this.taskFontFamily == other.taskFontFamily && this.legend == other.legend && this.parts == other.parts && this.title == other.title && this.activityLine == other.activityLine;
	}

	@override
	int get hashCode => Object.hash(this.markerId, this.placement, this.taskFontSize, this.taskFontFamily, this.legend, this.parts, this.title, this.activityLine);
}
