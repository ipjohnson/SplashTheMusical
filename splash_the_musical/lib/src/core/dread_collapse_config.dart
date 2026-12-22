// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadCollapseConfig {
	static final DreadCollapseConfig default_ = DreadCollapseConfig();
	double? depth = null;
	double? over = null;

	bool get set {
		return (this.depth != null) || (this.over != null);
	}

	static MermaidValue sanitize(MermaidValue block) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		MermaidValue? depth = null;
		if (((depth = block.getItem("depth")) != null) && (depth!.kind == 2)) {
			entries["depth"] = depth!;
		}
		MermaidValue? over = null;
		if (((over = block.getItem("over")) != null) && (over!.kind == 2)) {
			entries["over"] = over!;
		}
		return MermaidValue.fromEntries(entries);
	}

	static DreadCollapseConfig fromValue(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 5))) {
			return DreadCollapseConfig.default_;
		}
		DreadCollapseConfig t5983_new = DreadCollapseConfig();
		t5983_new.depth = ConfigValues.readNumber(value!.getItem("depth"));
		t5983_new.over = ConfigValues.readNumber(value!.getItem("over"));
		return t5983_new;
	}
}
