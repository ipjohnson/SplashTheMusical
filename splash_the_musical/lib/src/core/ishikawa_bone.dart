// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaBone {
	late IshikawaLine line;
	late IshikawaText label;
	late IshikawaNode node;

	IshikawaBone(IshikawaLine Line, IshikawaText Label) {
		this.line = Line;
		this.label = Label;
	}

	IshikawaBone._copy(IshikawaBone other) {
		this.line = other.line;
		this.label = other.label;
		this.node = other.node;
	}

	IshikawaBone copy() {
		return IshikawaBone._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaBone && this.line == other.line && this.label == other.label && this.node == other.node;
	}

	@override
	int get hashCode => Object.hash(this.line, this.label, this.node);

	IshikawaBox get extent {
		return IshikawaBox.of(this.line).union(this.label.box);
	}
}
