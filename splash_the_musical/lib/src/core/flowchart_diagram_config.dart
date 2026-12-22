// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	double? titleTopMargin = 25.0;
	SubGraphTitleMarginConfig subGraphTitleMargin = SubGraphTitleMarginConfig();
	bool? arrowMarkerAbsolute = null;
	double? diagramPadding = 8.0;
	bool? htmlLabels = null;
	double? nodeSpacing = 50.0;
	double? rankSpacing = 50.0;
	String? curve = "basis";
	double? padding = 15.0;
	double? wrappingWidth = 120.0;
	double? minNodeWidth = 120.0;
	double? stepDuration = 1.0;
	bool? stepNumbers = false;
	bool? inheritDir = false;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addObject(entries, "subGraphTitleMargin", this.subGraphTitleMargin.toValue());
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "arrowMarkerAbsolute", this.arrowMarkerAbsolute);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "htmlLabels", this.htmlLabels);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSpacing", this.nodeSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rankSpacing", this.rankSpacing);
		ConfigValues.addOrderedDictionaryStringString(entries, "curve", this.curve);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "wrappingWidth", this.wrappingWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "minNodeWidth", this.minNodeWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "stepDuration", this.stepDuration);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "stepNumbers", this.stepNumbers);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "inheritDir", this.inheritDir);
		return MermaidValue.fromEntries(entries);
	}

	static FlowchartDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		FlowchartDiagramConfig t5993_new = FlowchartDiagramConfig();
		t5993_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5993_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5993_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5993_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5993_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5993_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t5993_new.subGraphTitleMargin = SubGraphTitleMarginConfig.fromValue(mapping.getItem("subGraphTitleMargin"));
		t5993_new.arrowMarkerAbsolute = ConfigValues.readBoolean(mapping.getItem("arrowMarkerAbsolute"));
		t5993_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		t5993_new.htmlLabels = ConfigValues.readBoolean(mapping.getItem("htmlLabels"));
		t5993_new.nodeSpacing = ConfigValues.readNumber(mapping.getItem("nodeSpacing"));
		t5993_new.rankSpacing = ConfigValues.readNumber(mapping.getItem("rankSpacing"));
		t5993_new.curve = ConfigValues.readString(mapping.getItem("curve"));
		t5993_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t5993_new.wrappingWidth = ConfigValues.readNumber(mapping.getItem("wrappingWidth"));
		t5993_new.minNodeWidth = ConfigValues.readNumber(mapping.getItem("minNodeWidth"));
		t5993_new.stepDuration = ConfigValues.readNumber(mapping.getItem("stepDuration"));
		t5993_new.stepNumbers = ConfigValues.readBoolean(mapping.getItem("stepNumbers"));
		t5993_new.inheritDir = ConfigValues.readBoolean(mapping.getItem("inheritDir"));
		return t5993_new;
	}
}
