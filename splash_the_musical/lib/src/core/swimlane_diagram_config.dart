// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SwimlaneDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = "swimlane";
	MermaidValue? lineHops = MermaidValue.fromString("arc");
	bool? ignoreCrossLaneEdges = true;
	bool? optimizeRanksByCrossings = true;
	bool? automaticLaneOrdering = false;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "lineHops", this.lineHops);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "ignoreCrossLaneEdges", this.ignoreCrossLaneEdges);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "optimizeRanksByCrossings", this.optimizeRanksByCrossings);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "automaticLaneOrdering", this.automaticLaneOrdering);
		return MermaidValue.fromEntries(entries);
	}

	static SwimlaneDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		SwimlaneDiagramConfig t6012_new = SwimlaneDiagramConfig();
		t6012_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6012_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6012_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6012_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6012_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6012_new.lineHops = ConfigValues.readValue(mapping.getItem("lineHops"));
		t6012_new.ignoreCrossLaneEdges = ConfigValues.readBoolean(mapping.getItem("ignoreCrossLaneEdges"));
		t6012_new.optimizeRanksByCrossings = ConfigValues.readBoolean(mapping.getItem("optimizeRanksByCrossings"));
		t6012_new.automaticLaneOrdering = ConfigValues.readBoolean(mapping.getItem("automaticLaneOrdering"));
		return t6012_new;
	}
}
