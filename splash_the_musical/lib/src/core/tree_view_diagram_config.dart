// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? rowIndent = 10.0;
	double? paddingX = 5.0;
	double? paddingY = 5.0;
	double? lineThickness = 1.0;
	bool? showIcons = false;
	String? defaultIconPack = "";
	Map<String, String>? filenameIcons = <String, String>{};
	Map<String, String>? extensionIcons = <String, String>{};

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rowIndent", this.rowIndent);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "paddingX", this.paddingX);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "paddingY", this.paddingY);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "lineThickness", this.lineThickness);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showIcons", this.showIcons);
		ConfigValues.addOrderedDictionaryStringString(entries, "defaultIconPack", this.defaultIconPack);
		ConfigValues.addOrderedDictionaryStringIReadOnlyDictionary(entries, "filenameIcons", this.filenameIcons);
		ConfigValues.addOrderedDictionaryStringIReadOnlyDictionary(entries, "extensionIcons", this.extensionIcons);
		return MermaidValue.fromEntries(entries);
	}

	static TreeViewDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		TreeViewDiagramConfig t6014_new = TreeViewDiagramConfig();
		t6014_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6014_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6014_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6014_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6014_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6014_new.rowIndent = ConfigValues.readNumber(mapping.getItem("rowIndent"));
		t6014_new.paddingX = ConfigValues.readNumber(mapping.getItem("paddingX"));
		t6014_new.paddingY = ConfigValues.readNumber(mapping.getItem("paddingY"));
		t6014_new.lineThickness = ConfigValues.readNumber(mapping.getItem("lineThickness"));
		t6014_new.showIcons = ConfigValues.readBoolean(mapping.getItem("showIcons"));
		t6014_new.defaultIconPack = ConfigValues.readString(mapping.getItem("defaultIconPack"));
		t6014_new.filenameIcons = ConfigValues.readStringMap(mapping.getItem("filenameIcons"));
		t6014_new.extensionIcons = ConfigValues.readStringMap(mapping.getItem("extensionIcons"));
		return t6014_new;
	}
}
