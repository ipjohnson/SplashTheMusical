// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	double? titleTopMargin = 25.0;
	double? diagramPadding = 20.0;
	String? layoutDirection = "TB";
	double? minEntityWidth = 100.0;
	double? minEntityHeight = 75.0;
	double? entityPadding = 15.0;
	double? nodeSpacing = 140.0;
	double? rankSpacing = 80.0;
	String? stroke = "gray";
	String? fill = "honeydew";
	double? fontSize = 12.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		ConfigValues.addOrderedDictionaryStringString(entries, "layoutDirection", this.layoutDirection);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "minEntityWidth", this.minEntityWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "minEntityHeight", this.minEntityHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "entityPadding", this.entityPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSpacing", this.nodeSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rankSpacing", this.rankSpacing);
		ConfigValues.addOrderedDictionaryStringString(entries, "stroke", this.stroke);
		ConfigValues.addOrderedDictionaryStringString(entries, "fill", this.fill);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		return MermaidValue.fromEntries(entries);
	}

	static ErDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		ErDiagramConfig t6031_new = ErDiagramConfig();
		t6031_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6031_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6031_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6031_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6031_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6031_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t6031_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		t6031_new.layoutDirection = ConfigValues.readString(mapping.getItem("layoutDirection"));
		t6031_new.minEntityWidth = ConfigValues.readNumber(mapping.getItem("minEntityWidth"));
		t6031_new.minEntityHeight = ConfigValues.readNumber(mapping.getItem("minEntityHeight"));
		t6031_new.entityPadding = ConfigValues.readNumber(mapping.getItem("entityPadding"));
		t6031_new.nodeSpacing = ConfigValues.readNumber(mapping.getItem("nodeSpacing"));
		t6031_new.rankSpacing = ConfigValues.readNumber(mapping.getItem("rankSpacing"));
		t6031_new.stroke = ConfigValues.readString(mapping.getItem("stroke"));
		t6031_new.fill = ConfigValues.readString(mapping.getItem("fill"));
		t6031_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		return t6031_new;
	}
}
