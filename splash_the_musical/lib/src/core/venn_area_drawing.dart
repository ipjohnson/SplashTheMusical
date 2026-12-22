// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennAreaDrawing {
	late List<String> sets;
	late String className;
	late VennPath path;
	String? pathStyleClass = null;
	late String label;
	double labelX = 0.0;
	double labelY = 0.0;
	String? labelStyleClass = null;
	RoughDrawable? rough = null;
	String? fill = null;
	String? fillOpacity = null;

	VennAreaDrawing(List<String> Sets, String ClassName, VennPath Path, String? PathStyleClass, String Label, double LabelX, double LabelY, String? LabelStyleClass) {
		this.sets = Sets;
		this.className = ClassName;
		this.path = Path;
		this.pathStyleClass = PathStyleClass;
		this.label = Label;
		this.labelX = LabelX;
		this.labelY = LabelY;
		this.labelStyleClass = LabelStyleClass;
	}

	VennAreaDrawing._copy(VennAreaDrawing other) {
		this.sets = other.sets;
		this.className = other.className;
		this.path = other.path;
		this.pathStyleClass = other.pathStyleClass;
		this.label = other.label;
		this.labelX = other.labelX;
		this.labelY = other.labelY;
		this.labelStyleClass = other.labelStyleClass;
		this.rough = other.rough;
		this.fill = other.fill;
		this.fillOpacity = other.fillOpacity;
	}

	VennAreaDrawing copy() {
		return VennAreaDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennAreaDrawing && this.sets == other.sets && this.className == other.className && this.path == other.path && this.pathStyleClass == other.pathStyleClass && this.label == other.label && (this.labelX == other.labelX || (this.labelX.isNaN && other.labelX.isNaN)) && (this.labelY == other.labelY || (this.labelY.isNaN && other.labelY.isNaN)) && this.labelStyleClass == other.labelStyleClass && this.rough == other.rough && this.fill == other.fill && this.fillOpacity == other.fillOpacity;
	}

	@override
	int get hashCode => Object.hash(this.sets, this.className, this.path, this.pathStyleClass, this.label, this.labelX, this.labelY, this.labelStyleClass, this.rough, this.fill, this.fillOpacity);
}
