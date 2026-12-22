// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLabelsDelimiterRun {
	int char_ = 0;
	int count = 0;
	int length = 0;
	bool canOpen = false;
	bool canClose = false;
	bool removed = false;

	static FlowchartLabelsDelimiterRun of(int c, int length, int before, int after) {
		bool left = FlowchartLabels.isLeftFlanking(before, after);
		bool right = FlowchartLabels.isRightFlanking(before, after);
		FlowchartLabelsDelimiterRun t10381_new = FlowchartLabelsDelimiterRun();
		t10381_new.char_ = c;
		t10381_new.count = length;
		t10381_new.length = length;
		t10381_new.canOpen = (c == 42) ? left : (left && ((!right) || FlowchartLabels.isMarkdownPunctuation(before)));
		t10381_new.canClose = (c == 42) ? right : (right && ((!left) || FlowchartLabels.isMarkdownPunctuation(after)));
		return t10381_new;
	}
}
