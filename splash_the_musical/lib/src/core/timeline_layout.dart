// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineLayout extends DiagramLayout {
	List<TimelinePart> parts = <TimelinePart>[];
	bool hasMarker = false;
	(String, String)? gradient = null;
	(String, String)? dropShadow = null;
	TimelineTitle? title = null;
	int titleAt = 0;

	TimelineLayout(double width, double? height, SvgViewBox? viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}

	List<TimelineNode> get nodes {
		List<TimelineNode> nodes = <TimelineNode>[];
		List<TimelinePart> t15921_l = this.parts;
		int t15922_n = t15921_l.length;
		for (int t15923_i = 0; t15923_i < t15922_n; t15923_i++) {
			TimelinePart part_ = t15921_l[t15923_i];
			{
				TimelineNode? node = null;
				if ((node = part_ is TimelineNode ? part_ as TimelineNode : null) != null) {
					nodes.add(node!);
				}
			}
		}
		return nodes;
	}
}
