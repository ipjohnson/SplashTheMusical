// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MessageOverlay {
	late final String id;
	AnimationElement owner = AnimationElement();
	int kind = 0;
	AnimationToken token = AnimationToken("", null);
	double radius = AnimationDot.default_.radius;
	String? fill = null;
	String path = "";
	(double, double) start = (0.0, 0.0);
	double width = 0.0;
	double opacity = 1.0;
	String? stroke = null;
	(double, double, double, double) box = (0.0, 0.0, 0.0, 0.0);
	bool beside = false;

	MessageOverlay(String id, AnimationElement owner, int kind) {
		this.id = id;
		this.owner = owner;
		this.kind = kind;
	}
}
