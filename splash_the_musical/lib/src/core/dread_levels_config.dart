// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLevelsConfig {
	static final DreadLevelsConfig default_ = DreadLevelsConfig();
	double? margin = null;
	double? strip = null;

	static MermaidValue sanitize(MermaidValue block) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		MermaidValue? margin = null;
		if (((margin = block.getItem("margin")) != null) && (margin!.kind == 2)) {
			entries["margin"] = margin!;
		}
		MermaidValue? strip = null;
		if (((strip = block.getItem("strip")) != null) && (strip!.kind == 2)) {
			entries["strip"] = strip!;
		}
		return MermaidValue.fromEntries(entries);
	}

	static DreadLevelsConfig fromValue(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 5))) {
			return DreadLevelsConfig.default_;
		}
		DreadLevelsConfig t5977_new = DreadLevelsConfig();
		t5977_new.margin = ConfigValues.readNumber(value!.getItem("margin"));
		t5977_new.strip = ConfigValues.readNumber(value!.getItem("strip"));
		return t5977_new;
	}
}
