// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartAxisSettings {
	bool showLabel = false;
	double labelFontSize = 0.0;
	double labelPadding = 0.0;
	bool showTitle = false;
	double titleFontSize = 0.0;
	double titlePadding = 0.0;
	bool showTick = false;
	double tickLength = 0.0;
	double tickWidth = 0.0;
	bool showAxisLine = false;
	double axisLineWidth = 0.0;
	double labelRotation = 0.0;

	XyChartAxisSettings(bool ShowLabel, double LabelFontSize, double LabelPadding, bool ShowTitle, double TitleFontSize, double TitlePadding, bool ShowTick, double TickLength, double TickWidth, bool ShowAxisLine, double AxisLineWidth, double LabelRotation) {
		this.showLabel = ShowLabel;
		this.labelFontSize = LabelFontSize;
		this.labelPadding = LabelPadding;
		this.showTitle = ShowTitle;
		this.titleFontSize = TitleFontSize;
		this.titlePadding = TitlePadding;
		this.showTick = ShowTick;
		this.tickLength = TickLength;
		this.tickWidth = TickWidth;
		this.showAxisLine = ShowAxisLine;
		this.axisLineWidth = AxisLineWidth;
		this.labelRotation = LabelRotation;
	}

	XyChartAxisSettings._copy(XyChartAxisSettings other) {
		this.showLabel = other.showLabel;
		this.labelFontSize = other.labelFontSize;
		this.labelPadding = other.labelPadding;
		this.showTitle = other.showTitle;
		this.titleFontSize = other.titleFontSize;
		this.titlePadding = other.titlePadding;
		this.showTick = other.showTick;
		this.tickLength = other.tickLength;
		this.tickWidth = other.tickWidth;
		this.showAxisLine = other.showAxisLine;
		this.axisLineWidth = other.axisLineWidth;
		this.labelRotation = other.labelRotation;
	}

	XyChartAxisSettings copy() {
		return XyChartAxisSettings._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartAxisSettings && this.showLabel == other.showLabel && (this.labelFontSize == other.labelFontSize || (this.labelFontSize.isNaN && other.labelFontSize.isNaN)) && (this.labelPadding == other.labelPadding || (this.labelPadding.isNaN && other.labelPadding.isNaN)) && this.showTitle == other.showTitle && (this.titleFontSize == other.titleFontSize || (this.titleFontSize.isNaN && other.titleFontSize.isNaN)) && (this.titlePadding == other.titlePadding || (this.titlePadding.isNaN && other.titlePadding.isNaN)) && this.showTick == other.showTick && (this.tickLength == other.tickLength || (this.tickLength.isNaN && other.tickLength.isNaN)) && (this.tickWidth == other.tickWidth || (this.tickWidth.isNaN && other.tickWidth.isNaN)) && this.showAxisLine == other.showAxisLine && (this.axisLineWidth == other.axisLineWidth || (this.axisLineWidth.isNaN && other.axisLineWidth.isNaN)) && (this.labelRotation == other.labelRotation || (this.labelRotation.isNaN && other.labelRotation.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.showLabel, this.labelFontSize, this.labelPadding, this.showTitle, this.titleFontSize, this.titlePadding, this.showTick, this.tickLength, this.tickWidth, this.showAxisLine, this.axisLineWidth, this.labelRotation);

	static XyChartAxisSettings from(XYChartAxisConfig c) {
		return XyChartAxisSettings(c.showLabel ?? true, c.labelFontSize ?? 14.0, c.labelPadding ?? 5.0, c.showTitle ?? true, c.titleFontSize ?? 16.0, c.titlePadding ?? 5.0, c.showTick ?? true, c.tickLength ?? 5.0, c.tickWidth ?? 2.0, c.showAxisLine ?? true, c.axisLineWidth ?? 2.0, c.labelRotation ?? 0.0);
	}
}
