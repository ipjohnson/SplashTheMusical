// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? diagramPadding = 20.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		return MermaidValue.fromEntries(entries);
	}

	static IshikawaDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		IshikawaDiagramConfig t5996_new = IshikawaDiagramConfig();
		t5996_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5996_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5996_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5996_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5996_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5996_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		return t5996_new;
	}
}
