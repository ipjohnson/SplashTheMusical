// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelConfig {
	static const String OpenApiKey = "openapi";
	static const String DataKey = "data";
	static const String FocusKey = "focus";
	static final LevelConfig default_ = LevelConfig();
	String? focus = null;
	double? width = null;
	double? height = null;
	double? rows = null;

	bool get setsFrame {
		return ((this.width != null) || (this.height != null)) || (this.rows != null);
	}

	static bool isBlock(String key) {
		return (key == "openapi") || (key == "data");
	}

	static MermaidValue sanitize(MermaidValue block) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		MermaidValue? focus = null;
		if (((focus = block.getItem("focus")) != null) && (focus!.kind == 3)) {
			entries["focus"] = focus!;
		}
		MermaidValue? width = null;
		if (((width = block.getItem("width")) != null) && (width!.kind == 2)) {
			entries["width"] = width!;
		}
		MermaidValue? height = null;
		if (((height = block.getItem("height")) != null) && (height!.kind == 2)) {
			entries["height"] = height!;
		}
		MermaidValue? rows = null;
		if (((rows = block.getItem("rows")) != null) && (rows!.kind == 2)) {
			entries["rows"] = rows!;
		}
		return MermaidValue.fromEntries(entries);
	}

	static LevelConfig fromValue(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 5))) {
			return LevelConfig.default_;
		}
		MermaidValue? focus = null;
		LevelConfig t6069_new = LevelConfig();
		t6069_new.focus = (((focus = value!.getItem("focus")) != null) && (focus!.kind == 3)) ? focus!.string : null;
		t6069_new.width = ConfigValues.readNumber(value!.getItem("width"));
		t6069_new.height = ConfigValues.readNumber(value!.getItem("height"));
		t6069_new.rows = ConfigValues.readNumber(value!.getItem("rows"));
		return t6069_new;
	}
}
