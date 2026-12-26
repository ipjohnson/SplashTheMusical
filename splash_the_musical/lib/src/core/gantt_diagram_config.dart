// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? titleTopMargin = 25.0;
	double? barHeight = 20.0;
	double? barGap = 4.0;
	double? topPadding = 50.0;
	double? rightPadding = 75.0;
	double? leftPadding = 75.0;
	double? gridLineStartPadding = 35.0;
	double? fontSize = 11.0;
	MermaidValue? sectionFontSize = MermaidValue.fromNumber(11.0);
	double? numberSectionStyles = 4.0;
	String? axisFormat = "%Y-%m-%d";
	String? tickInterval = null;
	bool? topAxis = false;
	String? displayMode = "";
	String? weekday = "sunday";

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "barHeight", this.barHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "barGap", this.barGap);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "topPadding", this.topPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rightPadding", this.rightPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "leftPadding", this.leftPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "gridLineStartPadding", this.gridLineStartPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "sectionFontSize", this.sectionFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "numberSectionStyles", this.numberSectionStyles);
		ConfigValues.addOrderedDictionaryStringString(entries, "axisFormat", this.axisFormat);
		ConfigValues.addOrderedDictionaryStringString(entries, "tickInterval", this.tickInterval);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "topAxis", this.topAxis);
		ConfigValues.addOrderedDictionaryStringString(entries, "displayMode", this.displayMode);
		ConfigValues.addOrderedDictionaryStringString(entries, "weekday", this.weekday);
		return MermaidValue.fromEntries(entries);
	}

	static GanttDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		GanttDiagramConfig t6034_new = GanttDiagramConfig();
		t6034_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6034_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6034_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6034_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6034_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6034_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t6034_new.barHeight = ConfigValues.readNumber(mapping.getItem("barHeight"));
		t6034_new.barGap = ConfigValues.readNumber(mapping.getItem("barGap"));
		t6034_new.topPadding = ConfigValues.readNumber(mapping.getItem("topPadding"));
		t6034_new.rightPadding = ConfigValues.readNumber(mapping.getItem("rightPadding"));
		t6034_new.leftPadding = ConfigValues.readNumber(mapping.getItem("leftPadding"));
		t6034_new.gridLineStartPadding = ConfigValues.readNumber(mapping.getItem("gridLineStartPadding"));
		t6034_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		t6034_new.sectionFontSize = ConfigValues.readValue(mapping.getItem("sectionFontSize"));
		t6034_new.numberSectionStyles = ConfigValues.readNumber(mapping.getItem("numberSectionStyles"));
		t6034_new.axisFormat = ConfigValues.readString(mapping.getItem("axisFormat"));
		t6034_new.tickInterval = ConfigValues.readString(mapping.getItem("tickInterval"));
		t6034_new.topAxis = ConfigValues.readBoolean(mapping.getItem("topAxis"));
		t6034_new.displayMode = ConfigValues.readString(mapping.getItem("displayMode"));
		t6034_new.weekday = ConfigValues.readString(mapping.getItem("weekday"));
		return t6034_new;
	}
}
