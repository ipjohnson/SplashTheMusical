// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DagreEdgeInput {
	late String v;
	late String w;
	String? name = null;
	double minLen = 0.0;
	double weight = 0.0;
	double width = 0.0;
	double height = 0.0;
	double labelOffset = 0.0;
	late String labelPos;

	DagreEdgeInput(String V, String W, String? Name, double MinLen, double Weight, double Width, double Height, double LabelOffset, String LabelPos) {
		this.v = V;
		this.w = W;
		this.name = Name;
		this.minLen = MinLen;
		this.weight = Weight;
		this.width = Width;
		this.height = Height;
		this.labelOffset = LabelOffset;
		this.labelPos = LabelPos;
	}

	DagreEdgeInput._copy(DagreEdgeInput other) {
		this.v = other.v;
		this.w = other.w;
		this.name = other.name;
		this.minLen = other.minLen;
		this.weight = other.weight;
		this.width = other.width;
		this.height = other.height;
		this.labelOffset = other.labelOffset;
		this.labelPos = other.labelPos;
	}

	DagreEdgeInput copy() {
		return DagreEdgeInput._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DagreEdgeInput && this.v == other.v && this.w == other.w && this.name == other.name && (this.minLen == other.minLen || (this.minLen.isNaN && other.minLen.isNaN)) && (this.weight == other.weight || (this.weight.isNaN && other.weight.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.labelOffset == other.labelOffset || (this.labelOffset.isNaN && other.labelOffset.isNaN)) && this.labelPos == other.labelPos;
	}

	@override
	int get hashCode => Object.hash(this.v, this.w, this.name, this.minLen, this.weight, this.width, this.height, this.labelOffset, this.labelPos);
}
