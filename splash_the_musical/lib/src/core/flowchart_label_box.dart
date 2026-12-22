// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLabelBox {
	late final List<List<LabelRun>> lines;
	double width = 0.0;
	double height = 0.0;
	double lineHeight = 0.0;
	bool html = false;
	double x = 0.0;
	double y = 0.0;
	double inset = 0.0;
	bool alignStart = false;
	List<double>? lineShifts = null;
	double? fontSize = null;
	bool runsSetStyle = false;
	bool atTextOrigin = false;
	bool underline = false;

	FlowchartLabelBox(List<List<LabelRun>> lines, double width, double height, double lineHeight, bool html) {
		this.lines = lines;
		this.width = width;
		this.height = height;
		this.lineHeight = lineHeight;
		this.html = html;
	}

	static FlowchartLabelBox empty(bool html) {
		return FlowchartLabelBox(<List<LabelRun>>[], 0.0, 0.0, 0.0, html);
	}

	bool get hasText {
		for (int i = 0; i < this.lines.length; i++) {
			List<LabelRun> line = this.lines[i];
			for (int j = 0; j < line.length; j++) {
				if (!CharIsWhiteSpace.isNullOrWhiteSpace(line[j].text)) {
					return true;
				}
			}
		}
		return false;
	}

	ShapeLabel toShapeLabel() {
		return ShapeLabel.ofDoubleDoubleBoolDoubleDouble(this.width, this.height, this.html, this.x, this.y);
	}
}
