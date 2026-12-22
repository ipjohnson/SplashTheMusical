// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureLabel {
	late FlowchartLabelBox text;
	late String transform;
	late String baseline;
	late String anchor;
	late ArchitectureBox box;

	ArchitectureLabel(FlowchartLabelBox Text, String Transform, String Baseline, String Anchor, ArchitectureBox Box) {
		this.text = Text;
		this.transform = Transform;
		this.baseline = Baseline;
		this.anchor = Anchor;
		this.box = Box;
	}

	ArchitectureLabel._copy(ArchitectureLabel other) {
		this.text = other.text;
		this.transform = other.transform;
		this.baseline = other.baseline;
		this.anchor = other.anchor;
		this.box = other.box;
	}

	ArchitectureLabel copy() {
		return ArchitectureLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ArchitectureLabel && this.text == other.text && this.transform == other.transform && this.baseline == other.baseline && this.anchor == other.anchor && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.text, this.transform, this.baseline, this.anchor, this.box);
}
