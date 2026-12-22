// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = null;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	double? titleTopMargin = null;
	bool? arrowMarkerAbsolute = null;
	double? dividerMargin = null;
	double? padding = null;
	double? textHeight = null;
	double? nodeSpacing = null;
	double? rankSpacing = null;
	double? diagramPadding = null;
	bool? htmlLabels = null;
	bool? hideEmptyMembersBox = false;
	bool? hierarchicalNamespaces = true;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "arrowMarkerAbsolute", this.arrowMarkerAbsolute);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "dividerMargin", this.dividerMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "textHeight", this.textHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSpacing", this.nodeSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rankSpacing", this.rankSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "htmlLabels", this.htmlLabels);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "hideEmptyMembersBox", this.hideEmptyMembersBox);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "hierarchicalNamespaces", this.hierarchicalNamespaces);
		return MermaidValue.fromEntries(entries);
	}

	static ClassDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		ClassDiagramConfig t5988_new = ClassDiagramConfig();
		t5988_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5988_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5988_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5988_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5988_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5988_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t5988_new.arrowMarkerAbsolute = ConfigValues.readBoolean(mapping.getItem("arrowMarkerAbsolute"));
		t5988_new.dividerMargin = ConfigValues.readNumber(mapping.getItem("dividerMargin"));
		t5988_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t5988_new.textHeight = ConfigValues.readNumber(mapping.getItem("textHeight"));
		t5988_new.nodeSpacing = ConfigValues.readNumber(mapping.getItem("nodeSpacing"));
		t5988_new.rankSpacing = ConfigValues.readNumber(mapping.getItem("rankSpacing"));
		t5988_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		t5988_new.htmlLabels = ConfigValues.readBoolean(mapping.getItem("htmlLabels"));
		t5988_new.hideEmptyMembersBox = ConfigValues.readBoolean(mapping.getItem("hideEmptyMembersBox"));
		t5988_new.hierarchicalNamespaces = ConfigValues.readBoolean(mapping.getItem("hierarchicalNamespaces"));
		return t5988_new;
	}
}
