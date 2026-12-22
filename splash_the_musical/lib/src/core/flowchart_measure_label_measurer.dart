// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartMeasureLabelMeasurer implements IShapeLabelMeasurer {
	late FlowchartMeasure _measure;
	late List<List<LabelRun>> lines;
	bool hasLabel = false;
	late FlowchartLabelBox box;
	bool hasMinWidth = true;
	int extraLines = 0;
	double inset = 0.0;
	bool pictured = false;
	bool noWrap = false;
	(int, int) images = (0, 0);
	FlowchartFont? font = null;

	FlowchartMeasureLabelMeasurer(FlowchartMeasure measure, List<List<LabelRun>> lines, bool hasLabel) {
		this._measure = measure;
		this.lines = lines;
		this.hasLabel = hasLabel;
		this.box = FlowchartLabelBox.empty(measure.nodeHtmlLabels);
	}

	ShapeLabel measure(double? nodeWidth, bool ignoreMinWidth) {
		double width = FlowchartMeasure.truthy(nodeWidth) ? nodeWidth! : this._measure._wrappingWidth;
		double minWidth = (((this.hasLabel && (!FlowchartMeasure.truthy(nodeWidth))) && (!ignoreMinWidth)) && this.hasMinWidth) ? this._measure._minNodeWidth : 0.0;
		FlowchartFont font = this.font ?? this._measure.font;
		this.box = this._measure.nodeHtmlLabels ? FlowchartLabelText.measure(this.lines, font, this.noWrap ? double.infinity : width, minWidth, true, this.inset) : FlowchartLabelText.measureSvg(this.lines, font, width, minWidth, this.pictured && this.hasLabel);
		if ((!this.box.html) && this._measure.svgLabelsStartAnchored) {
			FlowchartLabelBox t10563_new = FlowchartLabelBox(this.box.lines, this.box.width, this.box.height, this.box.lineHeight, false);
			t10563_new.y = this.box.y;
			t10563_new.alignStart = true;
			this.box = t10563_new;
		}
		if (this.extraLines > 0) {
			FlowchartLabelBox t10564_new = FlowchartLabelBox(this.box.lines, this.box.width, this.box.height + ((this.extraLines.toDouble()) * this.box.lineHeight), this.box.lineHeight, this.box.html);
			t10564_new.lineShifts = this.box.lineShifts;
			t10564_new.inset = this.box.inset + (((this.extraLines ~/ 2).toDouble()) * this.box.lineHeight);
			this.box = t10564_new;
		}
		if ((this.images.$1 + this.images.$2) > 0) {
			this.box = this.withImages(width, minWidth);
		}
		if (this.font != null) {
			this.box.fontSize = this.font!.size;
		}
		return this.box.toShapeLabel();
	}

	FlowchartLabelBox withImages(double wrapWidth, double minWidth) {
		int shown = this.images.$1;
		if (this.box.lines.length == 0) {
			return FlowchartLabelBox(<List<LabelRun>>[], math.max(this._measure._imageSize, minWidth), (shown.toDouble()) * this._measure._imageSize, this.box.lineHeight, true);
		}
		double width = math.max(this.box.width, wrapWidth);
		return FlowchartLabelBox(this.box.lines, width, this.box.height + ((shown.toDouble()) * width), this.box.lineHeight, true);
	}
}
