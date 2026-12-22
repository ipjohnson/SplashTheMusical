// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? padding = 40.0;
	double? iconSize = 80.0;
	double? fontSize = 16.0;
	bool? randomize = false;
	double? nodeSeparation = 75.0;
	double? idealEdgeLengthMultiplier = 1.5;
	double? edgeElasticity = 0.45;
	double? numIter = 2500.0;
	double? seed = 1.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "iconSize", this.iconSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "randomize", this.randomize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSeparation", this.nodeSeparation);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "idealEdgeLengthMultiplier", this.idealEdgeLengthMultiplier);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "edgeElasticity", this.edgeElasticity);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "numIter", this.numIter);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "seed", this.seed);
		return MermaidValue.fromEntries(entries);
	}

	static ArchitectureDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		ArchitectureDiagramConfig t5985_new = ArchitectureDiagramConfig();
		t5985_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5985_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5985_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5985_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5985_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5985_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t5985_new.iconSize = ConfigValues.readNumber(mapping.getItem("iconSize"));
		t5985_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		t5985_new.randomize = ConfigValues.readBoolean(mapping.getItem("randomize"));
		t5985_new.nodeSeparation = ConfigValues.readNumber(mapping.getItem("nodeSeparation"));
		t5985_new.idealEdgeLengthMultiplier = ConfigValues.readNumber(mapping.getItem("idealEdgeLengthMultiplier"));
		t5985_new.edgeElasticity = ConfigValues.readNumber(mapping.getItem("edgeElasticity"));
		t5985_new.numIter = ConfigValues.readNumber(mapping.getItem("numIter"));
		t5985_new.seed = ConfigValues.readNumber(mapping.getItem("seed"));
		return t5985_new;
	}
}
