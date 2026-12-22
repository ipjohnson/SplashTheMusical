// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaBranch {
	late IshikawaLine line;
	late IshikawaBox labelBox;
	late IshikawaText label;
	late List<IshikawaBone> bones;
	late IshikawaNode node;

	IshikawaBranch(IshikawaLine Line, IshikawaBox LabelBox, IshikawaText Label, List<IshikawaBone> Bones) {
		this.line = Line;
		this.labelBox = LabelBox;
		this.label = Label;
		this.bones = Bones;
	}

	IshikawaBranch._copy(IshikawaBranch other) {
		this.line = other.line;
		this.labelBox = other.labelBox;
		this.label = other.label;
		this.bones = other.bones;
		this.node = other.node;
	}

	IshikawaBranch copy() {
		return IshikawaBranch._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaBranch && this.line == other.line && this.labelBox == other.labelBox && this.label == other.label && this.bones == other.bones && this.node == other.node;
	}

	@override
	int get hashCode => Object.hash(this.line, this.labelBox, this.label, this.bones, this.node);

	IshikawaBox get extent {
		return IshikawaBox.of(this.line).union(this.labelBox).union(this.label.box);
	}
}
