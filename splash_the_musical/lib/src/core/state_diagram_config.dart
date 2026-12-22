// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = "elk";
	double? wrappingWidth = 120.0;
	double? minNodeWidth = 120.0;
	double? titleTopMargin = 25.0;
	bool? arrowMarkerAbsolute = null;
	double? dividerMargin = 10.0;
	double? sizeUnit = 5.0;
	double? padding = 8.0;
	double? textHeight = 10.0;
	double? titleShift = -15.0;
	double? noteMargin = 10.0;
	double? nodeSpacing = null;
	double? rankSpacing = null;
	double? forkWidth = 70.0;
	double? forkHeight = 7.0;
	double? miniPadding = 2.0;
	double? fontSizeFactor = 5.02;
	double? fontSize = 24.0;
	double? labelHeight = 16.0;
	String? edgeLengthFactor = "20";
	double? compositTitleSize = 35.0;
	double? radius = 5.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "wrappingWidth", this.wrappingWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "minNodeWidth", this.minNodeWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "arrowMarkerAbsolute", this.arrowMarkerAbsolute);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "dividerMargin", this.dividerMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "sizeUnit", this.sizeUnit);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "textHeight", this.textHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleShift", this.titleShift);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "noteMargin", this.noteMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSpacing", this.nodeSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rankSpacing", this.rankSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "forkWidth", this.forkWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "forkHeight", this.forkHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "miniPadding", this.miniPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSizeFactor", this.fontSizeFactor);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "labelHeight", this.labelHeight);
		ConfigValues.addOrderedDictionaryStringString(entries, "edgeLengthFactor", this.edgeLengthFactor);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "compositTitleSize", this.compositTitleSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "radius", this.radius);
		return MermaidValue.fromEntries(entries);
	}

	static StateDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		StateDiagramConfig t6010_new = StateDiagramConfig();
		t6010_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6010_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6010_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6010_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6010_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6010_new.wrappingWidth = ConfigValues.readNumber(mapping.getItem("wrappingWidth"));
		t6010_new.minNodeWidth = ConfigValues.readNumber(mapping.getItem("minNodeWidth"));
		t6010_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t6010_new.arrowMarkerAbsolute = ConfigValues.readBoolean(mapping.getItem("arrowMarkerAbsolute"));
		t6010_new.dividerMargin = ConfigValues.readNumber(mapping.getItem("dividerMargin"));
		t6010_new.sizeUnit = ConfigValues.readNumber(mapping.getItem("sizeUnit"));
		t6010_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t6010_new.textHeight = ConfigValues.readNumber(mapping.getItem("textHeight"));
		t6010_new.titleShift = ConfigValues.readNumber(mapping.getItem("titleShift"));
		t6010_new.noteMargin = ConfigValues.readNumber(mapping.getItem("noteMargin"));
		t6010_new.nodeSpacing = ConfigValues.readNumber(mapping.getItem("nodeSpacing"));
		t6010_new.rankSpacing = ConfigValues.readNumber(mapping.getItem("rankSpacing"));
		t6010_new.forkWidth = ConfigValues.readNumber(mapping.getItem("forkWidth"));
		t6010_new.forkHeight = ConfigValues.readNumber(mapping.getItem("forkHeight"));
		t6010_new.miniPadding = ConfigValues.readNumber(mapping.getItem("miniPadding"));
		t6010_new.fontSizeFactor = ConfigValues.readNumber(mapping.getItem("fontSizeFactor"));
		t6010_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		t6010_new.labelHeight = ConfigValues.readNumber(mapping.getItem("labelHeight"));
		t6010_new.edgeLengthFactor = ConfigValues.readString(mapping.getItem("edgeLengthFactor"));
		t6010_new.compositTitleSize = ConfigValues.readNumber(mapping.getItem("compositTitleSize"));
		t6010_new.radius = ConfigValues.readNumber(mapping.getItem("radius"));
		return t6010_new;
	}
}
