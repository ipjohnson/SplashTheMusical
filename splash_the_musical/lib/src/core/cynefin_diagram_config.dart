// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? width = 800.0;
	double? height = 600.0;
	double? padding = 40.0;
	bool? showDomainDescriptions = true;
	double? boundaryAmplitude = 8.0;
	double? seed = 0.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showDomainDescriptions", this.showDomainDescriptions);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "boundaryAmplitude", this.boundaryAmplitude);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "seed", this.seed);
		return MermaidValue.fromEntries(entries);
	}

	static CynefinDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		CynefinDiagramConfig t5989_new = CynefinDiagramConfig();
		t5989_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5989_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5989_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5989_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5989_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5989_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t5989_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t5989_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t5989_new.showDomainDescriptions = ConfigValues.readBoolean(mapping.getItem("showDomainDescriptions"));
		t5989_new.boundaryAmplitude = ConfigValues.readNumber(mapping.getItem("boundaryAmplitude"));
		t5989_new.seed = ConfigValues.readNumber(mapping.getItem("seed"));
		return t5989_new;
	}
}
