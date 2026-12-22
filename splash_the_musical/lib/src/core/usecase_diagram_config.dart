// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	double? wrappingWidth = 120.0;
	double? minNodeWidth = 120.0;
	double? actorFontSize = 14.0;
	String? actorFontFamily = "\"Open Sans\", sans-serif";
	String? actorFontWeight = "normal";
	double? usecaseFontSize = 12.0;
	String? usecaseFontFamily = "\"Open Sans\", sans-serif";
	String? usecaseFontWeight = "normal";
	double? nodeSpacing = 50.0;
	double? rankSpacing = 50.0;
	double? diagramPadding = 20.0;
	String? colorScheme = "role";

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "wrappingWidth", this.wrappingWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "minNodeWidth", this.minNodeWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "actorFontSize", this.actorFontSize);
		ConfigValues.addOrderedDictionaryStringString(entries, "actorFontFamily", this.actorFontFamily);
		ConfigValues.addOrderedDictionaryStringString(entries, "actorFontWeight", this.actorFontWeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "usecaseFontSize", this.usecaseFontSize);
		ConfigValues.addOrderedDictionaryStringString(entries, "usecaseFontFamily", this.usecaseFontFamily);
		ConfigValues.addOrderedDictionaryStringString(entries, "usecaseFontWeight", this.usecaseFontWeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSpacing", this.nodeSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rankSpacing", this.rankSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		ConfigValues.addOrderedDictionaryStringString(entries, "colorScheme", this.colorScheme);
		return MermaidValue.fromEntries(entries);
	}

	static UsecaseDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		UsecaseDiagramConfig t6015_new = UsecaseDiagramConfig();
		t6015_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6015_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6015_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6015_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6015_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6015_new.wrappingWidth = ConfigValues.readNumber(mapping.getItem("wrappingWidth"));
		t6015_new.minNodeWidth = ConfigValues.readNumber(mapping.getItem("minNodeWidth"));
		t6015_new.actorFontSize = ConfigValues.readNumber(mapping.getItem("actorFontSize"));
		t6015_new.actorFontFamily = ConfigValues.readString(mapping.getItem("actorFontFamily"));
		t6015_new.actorFontWeight = ConfigValues.readString(mapping.getItem("actorFontWeight"));
		t6015_new.usecaseFontSize = ConfigValues.readNumber(mapping.getItem("usecaseFontSize"));
		t6015_new.usecaseFontFamily = ConfigValues.readString(mapping.getItem("usecaseFontFamily"));
		t6015_new.usecaseFontWeight = ConfigValues.readString(mapping.getItem("usecaseFontWeight"));
		t6015_new.nodeSpacing = ConfigValues.readNumber(mapping.getItem("nodeSpacing"));
		t6015_new.rankSpacing = ConfigValues.readNumber(mapping.getItem("rankSpacing"));
		t6015_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		t6015_new.colorScheme = ConfigValues.readString(mapping.getItem("colorScheme"));
		return t6015_new;
	}
}
