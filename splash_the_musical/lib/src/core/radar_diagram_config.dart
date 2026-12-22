// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? width = 600.0;
	double? height = 600.0;
	double? marginTop = 50.0;
	double? marginRight = 50.0;
	double? marginBottom = 50.0;
	double? marginLeft = 50.0;
	double? axisScaleFactor = 1.0;
	double? axisLabelFactor = 1.05;
	double? curveTension = 0.17;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "marginTop", this.marginTop);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "marginRight", this.marginRight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "marginBottom", this.marginBottom);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "marginLeft", this.marginLeft);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "axisScaleFactor", this.axisScaleFactor);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "axisLabelFactor", this.axisLabelFactor);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "curveTension", this.curveTension);
		return MermaidValue.fromEntries(entries);
	}

	static RadarDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		RadarDiagramConfig t6005_new = RadarDiagramConfig();
		t6005_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6005_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6005_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6005_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6005_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6005_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t6005_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t6005_new.marginTop = ConfigValues.readNumber(mapping.getItem("marginTop"));
		t6005_new.marginRight = ConfigValues.readNumber(mapping.getItem("marginRight"));
		t6005_new.marginBottom = ConfigValues.readNumber(mapping.getItem("marginBottom"));
		t6005_new.marginLeft = ConfigValues.readNumber(mapping.getItem("marginLeft"));
		t6005_new.axisScaleFactor = ConfigValues.readNumber(mapping.getItem("axisScaleFactor"));
		t6005_new.axisLabelFactor = ConfigValues.readNumber(mapping.getItem("axisLabelFactor"));
		t6005_new.curveTension = ConfigValues.readNumber(mapping.getItem("curveTension"));
		return t6005_new;
	}
}
