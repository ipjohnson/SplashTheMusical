// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

abstract final class DrillTransition {
	static const double Duration = 0.25;
	static const double LeaveEnd = 0.15;
	static const double EnterBegin = 0.05;
	static const double Shift = 0.25;
	static const double Outline = 1.0;

	static DrillPlan plan(int kind, DiagramLevel before, DiagramLevel after) {
		double width = math.max(after.width - 2.0, 0.0);
		ViewerRect bar = ViewerRect(1.0, 1.0, width, math.max(after.barHeight - 1.0, 0.0));
		ViewerRect body = ViewerRect(1.0, after.barHeight, width, math.max((after.height - after.barHeight) - 1.0, 0.0));
		List<DrillSlide> slides = <DrillSlide>[];
		bool moved = before.focus != after.focus;
		if (((!moved) && (before.page == after.page)) && (before.filter == after.filter)) {
			return DrillPlan(bar, body, slides);
		}
		double shift = after.width * 0.25;
		bool forward = (kind == 0) || (kind == 2);
		double across = (kind == 4) ? 0.0 : (forward ? shift : (-shift));
		slides.add(DrillSlide(1, true, 0.0, -across, 1.0, 0.0, 0.0, 0.15));
		slides.add(DrillSlide(1, false, across, 0.0, 0.0, 1.0, 0.05, 0.25));
		if (moved) {
			slides.add(DrillSlide(0, true, 0.0, 0.0, 1.0, 0.0, 0.0, 0.15));
			slides.add(DrillSlide(0, false, 0.0, 0.0, 0.0, 1.0, 0.05, 0.25));
		}
		return DrillPlan(bar, body, slides);
	}
}
