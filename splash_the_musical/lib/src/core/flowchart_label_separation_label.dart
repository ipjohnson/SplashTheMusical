// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLabelSeparationLabel {
	int edge = 0;
	int terminal = 0;
	double width = 0.0;
	double height = 0.0;
	double x = 0.0;
	double y = 0.0;
	bool loop = false;

	FlowchartLabelSeparationLabel.ofIntIntDoubleDoubleDoubleDoubleBool(int Edge, int Terminal, double Width, double Height, double X, double Y, bool Loop) {
		this.edge = Edge;
		this.terminal = Terminal;
		this.width = Width;
		this.height = Height;
		this.x = X;
		this.y = Y;
		this.loop = Loop;
	}

	FlowchartLabelSeparationLabel();

	FlowchartLabelSeparationLabel._copy(FlowchartLabelSeparationLabel other) {
		this.edge = other.edge;
		this.terminal = other.terminal;
		this.width = other.width;
		this.height = other.height;
		this.x = other.x;
		this.y = other.y;
		this.loop = other.loop;
	}

	FlowchartLabelSeparationLabel copy() {
		return FlowchartLabelSeparationLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartLabelSeparationLabel && this.edge == other.edge && this.terminal == other.terminal && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.loop == other.loop;
	}

	@override
	int get hashCode => Object.hash(this.edge, this.terminal, this.width, this.height, this.x, this.y, this.loop);
}
