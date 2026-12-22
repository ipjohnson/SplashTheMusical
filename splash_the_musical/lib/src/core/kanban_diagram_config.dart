// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? padding = 8.0;
	double? sectionWidth = 200.0;
	String? ticketBaseUrl = "";

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "sectionWidth", this.sectionWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "ticketBaseUrl", this.ticketBaseUrl);
		return MermaidValue.fromEntries(entries);
	}

	static KanbanDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		KanbanDiagramConfig t5998_new = KanbanDiagramConfig();
		t5998_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5998_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5998_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5998_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5998_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5998_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t5998_new.sectionWidth = ConfigValues.readNumber(mapping.getItem("sectionWidth"));
		t5998_new.ticketBaseUrl = ConfigValues.readString(mapping.getItem("ticketBaseUrl"));
		return t5998_new;
	}
}
