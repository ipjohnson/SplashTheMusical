// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadConfig {
	static const String Key = "dread";
	static final DreadConfig default_ = DreadConfig();
	double? compaction = null;
	bool? joinTargets = null;
	DreadLevelsConfig levels = DreadLevelsConfig.default_;
	DreadCollapseConfig collapse = DreadCollapseConfig.default_;

	static MermaidValue sanitize(MermaidValue block) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		MermaidValue? compaction = null;
		if (((compaction = block.getItem("compaction")) != null) && (compaction!.kind == 2)) {
			entries["compaction"] = compaction!;
		}
		MermaidValue? joinTargets = null;
		if (((joinTargets = block.getItem("joinTargets")) != null) && (joinTargets!.kind == 1)) {
			entries["joinTargets"] = joinTargets!;
		}
		MermaidValue? levels = null;
		if (((levels = block.getItem("levels")) != null) && (levels!.kind == 5)) {
			entries["levels"] = DreadLevelsConfig.sanitize(levels!);
		}
		MermaidValue? collapse = null;
		if (((collapse = block.getItem("collapse")) != null) && (collapse!.kind == 5)) {
			entries["collapse"] = DreadCollapseConfig.sanitize(collapse!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static DreadConfig fromValue(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 5))) {
			return DreadConfig.default_;
		}
		DreadConfig t5971_new = DreadConfig();
		t5971_new.compaction = ConfigValues.readNumber(value!.getItem("compaction"));
		t5971_new.joinTargets = ConfigValues.readBoolean(value!.getItem("joinTargets"));
		t5971_new.levels = DreadLevelsConfig.fromValue(value!.getItem("levels"));
		t5971_new.collapse = DreadCollapseConfig.fromValue(value!.getItem("collapse"));
		return t5971_new;
	}
}
