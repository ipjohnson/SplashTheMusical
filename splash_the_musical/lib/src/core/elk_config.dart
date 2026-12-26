// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ElkConfig {
	bool? mergeEdges = false;
	String? nodePlacementStrategy = null;
	String? nodePlacementAlignment = null;
	String? preset = "default";
	bool? straightenEdges = true;
	MermaidValue? lineHops = MermaidValue.true_;
	String? layeringStrategy = null;
	double? layeringLayerBound = 4.0;
	String? cycleBreakingStrategy = null;
	bool? forceNodeModelOrder = false;
	String? considerModelOrder = "NODES_AND_EDGES";
	bool? keepEntryNodeOnTop = false;
	bool? orientFeedbackEdges = true;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "mergeEdges", this.mergeEdges);
		ConfigValues.addOrderedDictionaryStringString(entries, "nodePlacementStrategy", this.nodePlacementStrategy);
		ConfigValues.addOrderedDictionaryStringString(entries, "nodePlacementAlignment", this.nodePlacementAlignment);
		ConfigValues.addOrderedDictionaryStringString(entries, "preset", this.preset);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "straightenEdges", this.straightenEdges);
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "lineHops", this.lineHops);
		ConfigValues.addOrderedDictionaryStringString(entries, "layeringStrategy", this.layeringStrategy);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "layeringLayerBound", this.layeringLayerBound);
		ConfigValues.addOrderedDictionaryStringString(entries, "cycleBreakingStrategy", this.cycleBreakingStrategy);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "forceNodeModelOrder", this.forceNodeModelOrder);
		ConfigValues.addOrderedDictionaryStringString(entries, "considerModelOrder", this.considerModelOrder);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "keepEntryNodeOnTop", this.keepEntryNodeOnTop);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "orientFeedbackEdges", this.orientFeedbackEdges);
		return MermaidValue.fromEntries(entries);
	}

	static ElkConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		ElkConfig t6030_new = ElkConfig();
		t6030_new.mergeEdges = ConfigValues.readBoolean(mapping.getItem("mergeEdges"));
		t6030_new.nodePlacementStrategy = ConfigValues.readString(mapping.getItem("nodePlacementStrategy"));
		t6030_new.nodePlacementAlignment = ConfigValues.readString(mapping.getItem("nodePlacementAlignment"));
		t6030_new.preset = ConfigValues.readString(mapping.getItem("preset"));
		t6030_new.straightenEdges = ConfigValues.readBoolean(mapping.getItem("straightenEdges"));
		t6030_new.lineHops = ConfigValues.readValue(mapping.getItem("lineHops"));
		t6030_new.layeringStrategy = ConfigValues.readString(mapping.getItem("layeringStrategy"));
		t6030_new.layeringLayerBound = ConfigValues.readNumber(mapping.getItem("layeringLayerBound"));
		t6030_new.cycleBreakingStrategy = ConfigValues.readString(mapping.getItem("cycleBreakingStrategy"));
		t6030_new.forceNodeModelOrder = ConfigValues.readBoolean(mapping.getItem("forceNodeModelOrder"));
		t6030_new.considerModelOrder = ConfigValues.readString(mapping.getItem("considerModelOrder"));
		t6030_new.keepEntryNodeOnTop = ConfigValues.readBoolean(mapping.getItem("keepEntryNodeOnTop"));
		t6030_new.orientFeedbackEdges = ConfigValues.readBoolean(mapping.getItem("orientFeedbackEdges"));
		return t6030_new;
	}
}
