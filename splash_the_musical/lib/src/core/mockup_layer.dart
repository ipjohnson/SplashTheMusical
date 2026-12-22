// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupLayer {
	late final MockupNode node;
	double x = 0.0;
	double y = 0.0;
	MockupClip? clips = null;

	MockupLayer(MockupNode node, double x, double y, MockupClip? clips) {
		this.node = node;
		this.x = x;
		this.y = y;
		this.clips = clips;
	}

	int get z {
		return this.node.style.zIndex ?? 0;
	}
}
