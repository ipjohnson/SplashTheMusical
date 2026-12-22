// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieSliceDrawing {
	late String label;
	late String path;
	String? fill = null;
	late String className;
	bool highlighted = false;
	late String percent;
	late String labelTransform;
	late PieBox box;
	PieBisector bisector = PieBisector();

	PieSliceDrawing(String Label, String Path, String? Fill, String ClassName, bool Highlighted, String Percent, String LabelTransform, PieBox Box) {
		this.label = Label;
		this.path = Path;
		this.fill = Fill;
		this.className = ClassName;
		this.highlighted = Highlighted;
		this.percent = Percent;
		this.labelTransform = LabelTransform;
		this.box = Box;
	}

	PieSliceDrawing._copy(PieSliceDrawing other) {
		this.label = other.label;
		this.path = other.path;
		this.fill = other.fill;
		this.className = other.className;
		this.highlighted = other.highlighted;
		this.percent = other.percent;
		this.labelTransform = other.labelTransform;
		this.box = other.box;
		this.bisector = other.bisector;
	}

	PieSliceDrawing copy() {
		return PieSliceDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PieSliceDrawing && this.label == other.label && this.path == other.path && this.fill == other.fill && this.className == other.className && this.highlighted == other.highlighted && this.percent == other.percent && this.labelTransform == other.labelTransform && this.box == other.box && this.bisector == other.bisector;
	}

	@override
	int get hashCode => Object.hash(this.label, this.path, this.fill, this.className, this.highlighted, this.percent, this.labelTransform, this.box, this.bisector);
}
