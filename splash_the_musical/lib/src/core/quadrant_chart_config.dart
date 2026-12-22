// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantChartConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? chartWidth = 500.0;
	double? chartHeight = 500.0;
	double? titleFontSize = 20.0;
	double? titlePadding = 10.0;
	double? quadrantPadding = 5.0;
	double? xAxisLabelPadding = 5.0;
	double? yAxisLabelPadding = 5.0;
	double? xAxisLabelFontSize = 16.0;
	double? yAxisLabelFontSize = 16.0;
	double? quadrantLabelFontSize = 16.0;
	double? quadrantTextTopPadding = 5.0;
	double? pointTextPadding = 5.0;
	double? pointLabelFontSize = 12.0;
	double? pointRadius = 5.0;
	String? xAxisPosition = "top";
	String? yAxisPosition = "left";
	double? quadrantInternalBorderStrokeWidth = 1.0;
	double? quadrantExternalBorderStrokeWidth = 2.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "chartWidth", this.chartWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "chartHeight", this.chartHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleFontSize", this.titleFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titlePadding", this.titlePadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "quadrantPadding", this.quadrantPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "xAxisLabelPadding", this.xAxisLabelPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "yAxisLabelPadding", this.yAxisLabelPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "xAxisLabelFontSize", this.xAxisLabelFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "yAxisLabelFontSize", this.yAxisLabelFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "quadrantLabelFontSize", this.quadrantLabelFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "quadrantTextTopPadding", this.quadrantTextTopPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "pointTextPadding", this.pointTextPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "pointLabelFontSize", this.pointLabelFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "pointRadius", this.pointRadius);
		ConfigValues.addOrderedDictionaryStringString(entries, "xAxisPosition", this.xAxisPosition);
		ConfigValues.addOrderedDictionaryStringString(entries, "yAxisPosition", this.yAxisPosition);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "quadrantInternalBorderStrokeWidth", this.quadrantInternalBorderStrokeWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "quadrantExternalBorderStrokeWidth", this.quadrantExternalBorderStrokeWidth);
		return MermaidValue.fromEntries(entries);
	}

	static QuadrantChartConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		QuadrantChartConfig t6004_new = QuadrantChartConfig();
		t6004_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6004_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6004_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6004_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6004_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6004_new.chartWidth = ConfigValues.readNumber(mapping.getItem("chartWidth"));
		t6004_new.chartHeight = ConfigValues.readNumber(mapping.getItem("chartHeight"));
		t6004_new.titleFontSize = ConfigValues.readNumber(mapping.getItem("titleFontSize"));
		t6004_new.titlePadding = ConfigValues.readNumber(mapping.getItem("titlePadding"));
		t6004_new.quadrantPadding = ConfigValues.readNumber(mapping.getItem("quadrantPadding"));
		t6004_new.xAxisLabelPadding = ConfigValues.readNumber(mapping.getItem("xAxisLabelPadding"));
		t6004_new.yAxisLabelPadding = ConfigValues.readNumber(mapping.getItem("yAxisLabelPadding"));
		t6004_new.xAxisLabelFontSize = ConfigValues.readNumber(mapping.getItem("xAxisLabelFontSize"));
		t6004_new.yAxisLabelFontSize = ConfigValues.readNumber(mapping.getItem("yAxisLabelFontSize"));
		t6004_new.quadrantLabelFontSize = ConfigValues.readNumber(mapping.getItem("quadrantLabelFontSize"));
		t6004_new.quadrantTextTopPadding = ConfigValues.readNumber(mapping.getItem("quadrantTextTopPadding"));
		t6004_new.pointTextPadding = ConfigValues.readNumber(mapping.getItem("pointTextPadding"));
		t6004_new.pointLabelFontSize = ConfigValues.readNumber(mapping.getItem("pointLabelFontSize"));
		t6004_new.pointRadius = ConfigValues.readNumber(mapping.getItem("pointRadius"));
		t6004_new.xAxisPosition = ConfigValues.readString(mapping.getItem("xAxisPosition"));
		t6004_new.yAxisPosition = ConfigValues.readString(mapping.getItem("yAxisPosition"));
		t6004_new.quadrantInternalBorderStrokeWidth = ConfigValues.readNumber(mapping.getItem("quadrantInternalBorderStrokeWidth"));
		t6004_new.quadrantExternalBorderStrokeWidth = ConfigValues.readNumber(mapping.getItem("quadrantExternalBorderStrokeWidth"));
		return t6004_new;
	}
}
