// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadConfig {
	static const String Key = "dread";
	static final DreadConfig default_ = DreadConfig();
	double? compaction = null;
	bool? joinTargets = null;
	double? separation = null;
	bool? centre = null;
	bool? inLine = null;
	bool? narrow = null;
	bool? pack = null;
	double? trunk = null;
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
		MermaidValue? separation = null;
		if (((separation = block.getItem("separation")) != null) && (separation!.kind == 2)) {
			entries["separation"] = separation!;
		}
		MermaidValue? centre = null;
		if (((centre = block.getItem("centre")) != null) && (centre!.kind == 1)) {
			entries["centre"] = centre!;
		}
		MermaidValue? inLine = null;
		if (((inLine = block.getItem("inLine")) != null) && (inLine!.kind == 1)) {
			entries["inLine"] = inLine!;
		}
		MermaidValue? narrow = null;
		if (((narrow = block.getItem("narrow")) != null) && (narrow!.kind == 1)) {
			entries["narrow"] = narrow!;
		}
		MermaidValue? pack = null;
		if (((pack = block.getItem("pack")) != null) && (pack!.kind == 1)) {
			entries["pack"] = pack!;
		}
		MermaidValue? trunk = null;
		if (((trunk = block.getItem("trunk")) != null) && (trunk!.kind == 2)) {
			entries["trunk"] = trunk!;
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
		DreadConfig t6011_new = DreadConfig();
		t6011_new.compaction = ConfigValues.readNumber(value!.getItem("compaction"));
		t6011_new.joinTargets = ConfigValues.readBoolean(value!.getItem("joinTargets"));
		t6011_new.separation = ConfigValues.readNumber(value!.getItem("separation"));
		t6011_new.centre = ConfigValues.readBoolean(value!.getItem("centre"));
		t6011_new.inLine = ConfigValues.readBoolean(value!.getItem("inLine"));
		t6011_new.narrow = ConfigValues.readBoolean(value!.getItem("narrow"));
		t6011_new.pack = ConfigValues.readBoolean(value!.getItem("pack"));
		t6011_new.trunk = ConfigValues.readNumber(value!.getItem("trunk"));
		t6011_new.levels = DreadLevelsConfig.fromValue(value!.getItem("levels"));
		t6011_new.collapse = DreadCollapseConfig.fromValue(value!.getItem("collapse"));
		return t6011_new;
	}
}
