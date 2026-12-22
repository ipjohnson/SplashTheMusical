// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaLayoutStepEntry {
	late String text;
	int depth = 0;
	int parentIndex = 0;
	int childCount = 0;
	late IshikawaNode node;

	IshikawaLayoutStepEntry.ofStringIntIntIntIshikawaNode(String Text, int Depth, int ParentIndex, int ChildCount, IshikawaNode Node) {
		this.text = Text;
		this.depth = Depth;
		this.parentIndex = ParentIndex;
		this.childCount = ChildCount;
		this.node = Node;
	}

	IshikawaLayoutStepEntry();

	IshikawaLayoutStepEntry._copy(IshikawaLayoutStepEntry other) {
		this.text = other.text;
		this.depth = other.depth;
		this.parentIndex = other.parentIndex;
		this.childCount = other.childCount;
		this.node = other.node;
	}

	IshikawaLayoutStepEntry copy() {
		return IshikawaLayoutStepEntry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaLayoutStepEntry && this.text == other.text && this.depth == other.depth && this.parentIndex == other.parentIndex && this.childCount == other.childCount && this.node == other.node;
	}

	@override
	int get hashCode => Object.hash(this.text, this.depth, this.parentIndex, this.childCount, this.node);
}
