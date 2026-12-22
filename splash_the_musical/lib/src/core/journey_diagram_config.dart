// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? diagramMarginX = 50.0;
	double? diagramMarginY = 10.0;
	double? leftMargin = 150.0;
	double? maxLabelWidth = 360.0;
	double? width = 150.0;
	double? height = 50.0;
	double? boxMargin = 10.0;
	double? boxTextMargin = 5.0;
	double? noteMargin = 10.0;
	double? messageMargin = 35.0;
	String? messageAlign = "center";
	double? bottomMarginAdj = 1.0;
	bool? rightAngles = false;
	MermaidValue? taskFontSize = MermaidValue.fromNumber(14.0);
	String? taskFontFamily = "\"Open Sans\", sans-serif";
	double? taskMargin = 50.0;
	double? activationWidth = 10.0;
	String? textPlacement = "fo";
	List<String>? actorColours = <String>["#8FBC8F", "#7CFC00", "#00FFFF", "#20B2AA", "#B0E0E6", "#FFFFE0"];
	List<String>? sectionFills = <String>["#191970", "#8B008B", "#4B0082", "#2F4F4F", "#800000", "#8B4513", "#00008B"];
	List<String>? sectionColours = <String>["#fff"];
	String? titleColor = "";
	String? titleFontFamily = "\"trebuchet ms\", verdana, arial, sans-serif";
	String? titleFontSize = "4ex";

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramMarginX", this.diagramMarginX);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramMarginY", this.diagramMarginY);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "leftMargin", this.leftMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "maxLabelWidth", this.maxLabelWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "boxMargin", this.boxMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "boxTextMargin", this.boxTextMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "noteMargin", this.noteMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "messageMargin", this.messageMargin);
		ConfigValues.addOrderedDictionaryStringString(entries, "messageAlign", this.messageAlign);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "bottomMarginAdj", this.bottomMarginAdj);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "rightAngles", this.rightAngles);
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "taskFontSize", this.taskFontSize);
		ConfigValues.addOrderedDictionaryStringString(entries, "taskFontFamily", this.taskFontFamily);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "taskMargin", this.taskMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "activationWidth", this.activationWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "textPlacement", this.textPlacement);
		ConfigValues.addOrderedDictionaryStringIReadOnlyList(entries, "actorColours", this.actorColours);
		ConfigValues.addOrderedDictionaryStringIReadOnlyList(entries, "sectionFills", this.sectionFills);
		ConfigValues.addOrderedDictionaryStringIReadOnlyList(entries, "sectionColours", this.sectionColours);
		ConfigValues.addOrderedDictionaryStringString(entries, "titleColor", this.titleColor);
		ConfigValues.addOrderedDictionaryStringString(entries, "titleFontFamily", this.titleFontFamily);
		ConfigValues.addOrderedDictionaryStringString(entries, "titleFontSize", this.titleFontSize);
		return MermaidValue.fromEntries(entries);
	}

	static JourneyDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		JourneyDiagramConfig t5997_new = JourneyDiagramConfig();
		t5997_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5997_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5997_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5997_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5997_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5997_new.diagramMarginX = ConfigValues.readNumber(mapping.getItem("diagramMarginX"));
		t5997_new.diagramMarginY = ConfigValues.readNumber(mapping.getItem("diagramMarginY"));
		t5997_new.leftMargin = ConfigValues.readNumber(mapping.getItem("leftMargin"));
		t5997_new.maxLabelWidth = ConfigValues.readNumber(mapping.getItem("maxLabelWidth"));
		t5997_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t5997_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t5997_new.boxMargin = ConfigValues.readNumber(mapping.getItem("boxMargin"));
		t5997_new.boxTextMargin = ConfigValues.readNumber(mapping.getItem("boxTextMargin"));
		t5997_new.noteMargin = ConfigValues.readNumber(mapping.getItem("noteMargin"));
		t5997_new.messageMargin = ConfigValues.readNumber(mapping.getItem("messageMargin"));
		t5997_new.messageAlign = ConfigValues.readString(mapping.getItem("messageAlign"));
		t5997_new.bottomMarginAdj = ConfigValues.readNumber(mapping.getItem("bottomMarginAdj"));
		t5997_new.rightAngles = ConfigValues.readBoolean(mapping.getItem("rightAngles"));
		t5997_new.taskFontSize = ConfigValues.readValue(mapping.getItem("taskFontSize"));
		t5997_new.taskFontFamily = ConfigValues.readString(mapping.getItem("taskFontFamily"));
		t5997_new.taskMargin = ConfigValues.readNumber(mapping.getItem("taskMargin"));
		t5997_new.activationWidth = ConfigValues.readNumber(mapping.getItem("activationWidth"));
		t5997_new.textPlacement = ConfigValues.readString(mapping.getItem("textPlacement"));
		t5997_new.actorColours = ConfigValues.readStringList(mapping.getItem("actorColours"));
		t5997_new.sectionFills = ConfigValues.readStringList(mapping.getItem("sectionFills"));
		t5997_new.sectionColours = ConfigValues.readStringList(mapping.getItem("sectionColours"));
		t5997_new.titleColor = ConfigValues.readString(mapping.getItem("titleColor"));
		t5997_new.titleFontFamily = ConfigValues.readString(mapping.getItem("titleFontFamily"));
		t5997_new.titleFontSize = ConfigValues.readString(mapping.getItem("titleFontSize"));
		return t5997_new;
	}
}
