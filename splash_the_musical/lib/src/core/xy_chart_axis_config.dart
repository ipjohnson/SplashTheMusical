// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XYChartAxisConfig {
	bool? showLabel = true;
	double? labelFontSize = 14.0;
	double? labelPadding = 5.0;
	bool? showTitle = true;
	double? titleFontSize = 16.0;
	double? titlePadding = 5.0;
	bool? showTick = true;
	double? tickLength = 5.0;
	double? tickWidth = 2.0;
	bool? showAxisLine = true;
	double? axisLineWidth = 2.0;
	double? labelRotation = 0.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showLabel", this.showLabel);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "labelFontSize", this.labelFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "labelPadding", this.labelPadding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showTitle", this.showTitle);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleFontSize", this.titleFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titlePadding", this.titlePadding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showTick", this.showTick);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "tickLength", this.tickLength);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "tickWidth", this.tickWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showAxisLine", this.showAxisLine);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "axisLineWidth", this.axisLineWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "labelRotation", this.labelRotation);
		return MermaidValue.fromEntries(entries);
	}

	static XYChartAxisConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		XYChartAxisConfig t6018_new = XYChartAxisConfig();
		t6018_new.showLabel = ConfigValues.readBoolean(mapping.getItem("showLabel"));
		t6018_new.labelFontSize = ConfigValues.readNumber(mapping.getItem("labelFontSize"));
		t6018_new.labelPadding = ConfigValues.readNumber(mapping.getItem("labelPadding"));
		t6018_new.showTitle = ConfigValues.readBoolean(mapping.getItem("showTitle"));
		t6018_new.titleFontSize = ConfigValues.readNumber(mapping.getItem("titleFontSize"));
		t6018_new.titlePadding = ConfigValues.readNumber(mapping.getItem("titlePadding"));
		t6018_new.showTick = ConfigValues.readBoolean(mapping.getItem("showTick"));
		t6018_new.tickLength = ConfigValues.readNumber(mapping.getItem("tickLength"));
		t6018_new.tickWidth = ConfigValues.readNumber(mapping.getItem("tickWidth"));
		t6018_new.showAxisLine = ConfigValues.readBoolean(mapping.getItem("showAxisLine"));
		t6018_new.axisLineWidth = ConfigValues.readNumber(mapping.getItem("axisLineWidth"));
		t6018_new.labelRotation = ConfigValues.readNumber(mapping.getItem("labelRotation"));
		return t6018_new;
	}
}
