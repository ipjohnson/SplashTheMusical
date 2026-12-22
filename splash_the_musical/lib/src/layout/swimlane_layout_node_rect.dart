// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLayoutNodeRect {
	late String nodeId;
	late SwimlaneRect rect;

	SwimlaneLayoutNodeRect(String NodeId, SwimlaneRect Rect) {
		this.nodeId = NodeId;
		this.rect = Rect;
	}

	SwimlaneLayoutNodeRect._copy(SwimlaneLayoutNodeRect other) {
		this.nodeId = other.nodeId;
		this.rect = other.rect;
	}

	SwimlaneLayoutNodeRect copy() {
		return SwimlaneLayoutNodeRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneLayoutNodeRect && this.nodeId == other.nodeId && this.rect == other.rect;
	}

	@override
	int get hashCode => Object.hash(this.nodeId, this.rect);
}
