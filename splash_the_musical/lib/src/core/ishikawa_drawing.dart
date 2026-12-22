// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaDrawing {
	late String markerId;
	late IshikawaLine spine;
	late IshikawaHead head;
	late List<IshikawaPair> pairs;

	IshikawaDrawing(String MarkerId, IshikawaLine Spine, IshikawaHead Head, List<IshikawaPair> Pairs) {
		this.markerId = MarkerId;
		this.spine = Spine;
		this.head = Head;
		this.pairs = Pairs;
	}

	IshikawaDrawing._copy(IshikawaDrawing other) {
		this.markerId = other.markerId;
		this.spine = other.spine;
		this.head = other.head;
		this.pairs = other.pairs;
	}

	IshikawaDrawing copy() {
		return IshikawaDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaDrawing && this.markerId == other.markerId && this.spine == other.spine && this.head == other.head && this.pairs == other.pairs;
	}

	@override
	int get hashCode => Object.hash(this.markerId, this.spine, this.head, this.pairs);
}
