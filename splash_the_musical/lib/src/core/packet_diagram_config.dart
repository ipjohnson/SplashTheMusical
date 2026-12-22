// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? rowHeight = 32.0;
	double? bitWidth = 32.0;
	double? bitsPerRow = 32.0;
	bool? showBits = true;
	String? bitOrder = "ascending";
	double? paddingX = 5.0;
	double? paddingY = 5.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rowHeight", this.rowHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "bitWidth", this.bitWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "bitsPerRow", this.bitsPerRow);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showBits", this.showBits);
		ConfigValues.addOrderedDictionaryStringString(entries, "bitOrder", this.bitOrder);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "paddingX", this.paddingX);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "paddingY", this.paddingY);
		return MermaidValue.fromEntries(entries);
	}

	static PacketDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		PacketDiagramConfig t6002_new = PacketDiagramConfig();
		t6002_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6002_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6002_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6002_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6002_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6002_new.rowHeight = ConfigValues.readNumber(mapping.getItem("rowHeight"));
		t6002_new.bitWidth = ConfigValues.readNumber(mapping.getItem("bitWidth"));
		t6002_new.bitsPerRow = ConfigValues.readNumber(mapping.getItem("bitsPerRow"));
		t6002_new.showBits = ConfigValues.readBoolean(mapping.getItem("showBits"));
		t6002_new.bitOrder = ConfigValues.readString(mapping.getItem("bitOrder"));
		t6002_new.paddingX = ConfigValues.readNumber(mapping.getItem("paddingX"));
		t6002_new.paddingY = ConfigValues.readNumber(mapping.getItem("paddingY"));
		return t6002_new;
	}
}
