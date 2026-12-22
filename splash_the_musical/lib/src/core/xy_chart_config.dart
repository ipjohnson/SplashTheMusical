// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XYChartConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? width = 700.0;
	double? height = 500.0;
	double? titleFontSize = 20.0;
	double? titlePadding = 10.0;
	bool? showDataLabel = false;
	bool? showDataLabelOutsideBar = false;
	bool? showTitle = true;
	bool? showLegend = true;
	double? legendFontSize = 14.0;
	double? legendPadding = 10.0;
	XYChartAxisConfig xAxis = XYChartAxisConfig();
	XYChartAxisConfig yAxis = XYChartAxisConfig();
	String? chartOrientation = "vertical";
	double? plotReservedSpacePercent = 50.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleFontSize", this.titleFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titlePadding", this.titlePadding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showDataLabel", this.showDataLabel);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showDataLabelOutsideBar", this.showDataLabelOutsideBar);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showTitle", this.showTitle);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showLegend", this.showLegend);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "legendFontSize", this.legendFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "legendPadding", this.legendPadding);
		ConfigValues.addObject(entries, "xAxis", this.xAxis.toValue());
		ConfigValues.addObject(entries, "yAxis", this.yAxis.toValue());
		ConfigValues.addOrderedDictionaryStringString(entries, "chartOrientation", this.chartOrientation);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "plotReservedSpacePercent", this.plotReservedSpacePercent);
		return MermaidValue.fromEntries(entries);
	}

	static XYChartConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		XYChartConfig t6019_new = XYChartConfig();
		t6019_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6019_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6019_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6019_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6019_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6019_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t6019_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t6019_new.titleFontSize = ConfigValues.readNumber(mapping.getItem("titleFontSize"));
		t6019_new.titlePadding = ConfigValues.readNumber(mapping.getItem("titlePadding"));
		t6019_new.showDataLabel = ConfigValues.readBoolean(mapping.getItem("showDataLabel"));
		t6019_new.showDataLabelOutsideBar = ConfigValues.readBoolean(mapping.getItem("showDataLabelOutsideBar"));
		t6019_new.showTitle = ConfigValues.readBoolean(mapping.getItem("showTitle"));
		t6019_new.showLegend = ConfigValues.readBoolean(mapping.getItem("showLegend"));
		t6019_new.legendFontSize = ConfigValues.readNumber(mapping.getItem("legendFontSize"));
		t6019_new.legendPadding = ConfigValues.readNumber(mapping.getItem("legendPadding"));
		t6019_new.xAxis = XYChartAxisConfig.fromValue(mapping.getItem("xAxis"));
		t6019_new.yAxis = XYChartAxisConfig.fromValue(mapping.getItem("yAxis"));
		t6019_new.chartOrientation = ConfigValues.readString(mapping.getItem("chartOrientation"));
		t6019_new.plotReservedSpacePercent = ConfigValues.readNumber(mapping.getItem("plotReservedSpacePercent"));
		return t6019_new;
	}
}
