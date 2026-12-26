// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = null;
	String? theme = null;
	String? look = null;
	String? layout = null;
	bool? compactMode = null;
	double? padding = null;
	double? verticalSeparation = null;
	double? horizontalSeparation = null;
	double? arcRadius = null;
	double? fontSize = null;
	String? fontFamily = null;
	String? terminalFill = null;
	String? terminalStroke = null;
	String? terminalTextColor = null;
	String? nonTerminalFill = null;
	String? nonTerminalStroke = null;
	String? nonTerminalTextColor = null;
	String? lineColor = null;
	double? strokeWidth = null;
	String? markerFill = null;
	String? commentFill = null;
	String? commentStroke = null;
	String? commentTextColor = null;
	String? specialFill = null;
	String? specialStroke = null;
	String? ruleNameColor = null;
	bool? showMarkers = null;
	double? markerRadius = null;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "compactMode", this.compactMode);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "verticalSeparation", this.verticalSeparation);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "horizontalSeparation", this.horizontalSeparation);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "arcRadius", this.arcRadius);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		ConfigValues.addOrderedDictionaryStringString(entries, "fontFamily", this.fontFamily);
		ConfigValues.addOrderedDictionaryStringString(entries, "terminalFill", this.terminalFill);
		ConfigValues.addOrderedDictionaryStringString(entries, "terminalStroke", this.terminalStroke);
		ConfigValues.addOrderedDictionaryStringString(entries, "terminalTextColor", this.terminalTextColor);
		ConfigValues.addOrderedDictionaryStringString(entries, "nonTerminalFill", this.nonTerminalFill);
		ConfigValues.addOrderedDictionaryStringString(entries, "nonTerminalStroke", this.nonTerminalStroke);
		ConfigValues.addOrderedDictionaryStringString(entries, "nonTerminalTextColor", this.nonTerminalTextColor);
		ConfigValues.addOrderedDictionaryStringString(entries, "lineColor", this.lineColor);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "strokeWidth", this.strokeWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "markerFill", this.markerFill);
		ConfigValues.addOrderedDictionaryStringString(entries, "commentFill", this.commentFill);
		ConfigValues.addOrderedDictionaryStringString(entries, "commentStroke", this.commentStroke);
		ConfigValues.addOrderedDictionaryStringString(entries, "commentTextColor", this.commentTextColor);
		ConfigValues.addOrderedDictionaryStringString(entries, "specialFill", this.specialFill);
		ConfigValues.addOrderedDictionaryStringString(entries, "specialStroke", this.specialStroke);
		ConfigValues.addOrderedDictionaryStringString(entries, "ruleNameColor", this.ruleNameColor);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showMarkers", this.showMarkers);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "markerRadius", this.markerRadius);
		return MermaidValue.fromEntries(entries);
	}

	static RailroadDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		RailroadDiagramConfig t6046_new = RailroadDiagramConfig();
		t6046_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6046_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6046_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6046_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6046_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6046_new.compactMode = ConfigValues.readBoolean(mapping.getItem("compactMode"));
		t6046_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t6046_new.verticalSeparation = ConfigValues.readNumber(mapping.getItem("verticalSeparation"));
		t6046_new.horizontalSeparation = ConfigValues.readNumber(mapping.getItem("horizontalSeparation"));
		t6046_new.arcRadius = ConfigValues.readNumber(mapping.getItem("arcRadius"));
		t6046_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		t6046_new.fontFamily = ConfigValues.readString(mapping.getItem("fontFamily"));
		t6046_new.terminalFill = ConfigValues.readString(mapping.getItem("terminalFill"));
		t6046_new.terminalStroke = ConfigValues.readString(mapping.getItem("terminalStroke"));
		t6046_new.terminalTextColor = ConfigValues.readString(mapping.getItem("terminalTextColor"));
		t6046_new.nonTerminalFill = ConfigValues.readString(mapping.getItem("nonTerminalFill"));
		t6046_new.nonTerminalStroke = ConfigValues.readString(mapping.getItem("nonTerminalStroke"));
		t6046_new.nonTerminalTextColor = ConfigValues.readString(mapping.getItem("nonTerminalTextColor"));
		t6046_new.lineColor = ConfigValues.readString(mapping.getItem("lineColor"));
		t6046_new.strokeWidth = ConfigValues.readNumber(mapping.getItem("strokeWidth"));
		t6046_new.markerFill = ConfigValues.readString(mapping.getItem("markerFill"));
		t6046_new.commentFill = ConfigValues.readString(mapping.getItem("commentFill"));
		t6046_new.commentStroke = ConfigValues.readString(mapping.getItem("commentStroke"));
		t6046_new.commentTextColor = ConfigValues.readString(mapping.getItem("commentTextColor"));
		t6046_new.specialFill = ConfigValues.readString(mapping.getItem("specialFill"));
		t6046_new.specialStroke = ConfigValues.readString(mapping.getItem("specialStroke"));
		t6046_new.ruleNameColor = ConfigValues.readString(mapping.getItem("ruleNameColor"));
		t6046_new.showMarkers = ConfigValues.readBoolean(mapping.getItem("showMarkers"));
		t6046_new.markerRadius = ConfigValues.readNumber(mapping.getItem("markerRadius"));
		return t6046_new;
	}
}
