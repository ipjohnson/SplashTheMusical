// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureEdgeDrawing {
	late String source;
	late String target;
	late ArchitecturePoint start;
	late ArchitecturePoint middle;
	late ArchitecturePoint end;
	ArchitectureArrow? sourceArrow = null;
	ArchitectureArrow? targetArrow = null;
	ArchitectureLabel? label = null;

	ArchitectureEdgeDrawing(String Source, String Target, ArchitecturePoint Start, ArchitecturePoint Middle, ArchitecturePoint End, ArchitectureArrow? SourceArrow, ArchitectureArrow? TargetArrow, ArchitectureLabel? Label) {
		this.source = Source;
		this.target = Target;
		this.start = Start;
		this.middle = Middle;
		this.end = End;
		this.sourceArrow = SourceArrow;
		this.targetArrow = TargetArrow;
		this.label = Label;
	}

	ArchitectureEdgeDrawing._copy(ArchitectureEdgeDrawing other) {
		this.source = other.source;
		this.target = other.target;
		this.start = other.start;
		this.middle = other.middle;
		this.end = other.end;
		this.sourceArrow = other.sourceArrow;
		this.targetArrow = other.targetArrow;
		this.label = other.label;
	}

	ArchitectureEdgeDrawing copy() {
		return ArchitectureEdgeDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ArchitectureEdgeDrawing && this.source == other.source && this.target == other.target && this.start == other.start && this.middle == other.middle && this.end == other.end && this.sourceArrow == other.sourceArrow && this.targetArrow == other.targetArrow && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.source, this.target, this.start, this.middle, this.end, this.sourceArrow, this.targetArrow, this.label);

	ArchitectureBox get box {
		return ArchitectureBox.fromEdges(math.min(this.start.x, math.min(this.middle.x, this.end.x)), math.min(this.start.y, math.min(this.middle.y, this.end.y)), math.max(this.start.x, math.max(this.middle.x, this.end.x)), math.max(this.start.y, math.max(this.middle.y, this.end.y)));
	}
}
