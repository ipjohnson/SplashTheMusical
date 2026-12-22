// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapConfig {
	double padding = 10.0;
	double width = 1000.0;
	double height = 400.0;
	bool showValues = true;
	double diagramPadding = 8.0;
	bool useMaxWidth = true;
	MermaidValue? valueFormat = null;

	static TreemapConfig of(MermaidStyles styles) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		return styles.layoutValue<MermaidStyles, TreemapConfig>(styles, (MermaidStyles s) => TreemapConfig.from(ConfigMerge.applyConfigSiteMermaidValueString(s.key.site, s.key.documentConfig, s.key.diagramType).getItem("treemap")), (Object value) => value is TreemapConfig ? value as TreemapConfig : null);
	}

	static TreemapConfig from(MermaidValue? treemap) {
		MermaidValue? key(String name) => ((treemap != null) && (treemap!.kind == 5)) ? treemap!.getItem(name) : null;
		MermaidValue nodeWidth = key("nodeWidth") ?? MermaidValue.fromNumber(100.0);
		MermaidValue nodeHeight = key("nodeHeight") ?? MermaidValue.fromNumber(40.0);
		MermaidValue? padding = null;
		MermaidValue? diagramPadding = null;
		MermaidValue? useMaxWidth = null;
		TreemapConfig t16279_new = TreemapConfig();
		t16279_new.padding = (((padding = key("padding")) != null) && (!(padding!.kind == 0))) ? TreemapConfig.toNumber(padding!) : 10.0;
		t16279_new.width = TreemapConfig.truthy(nodeWidth) ? (TreemapConfig.toNumber(nodeWidth) * 10.0) : 960.0;
		t16279_new.height = TreemapConfig.truthy(nodeHeight) ? (TreemapConfig.toNumber(nodeHeight) * 10.0) : 500.0;
		MermaidValue? t16282_p;
		t16279_new.showValues = !((((t16282_p = key("showValues")) != null) && (t16282_p!.kind == 1)) && (t16282_p!.boolean_ == false));
		t16279_new.diagramPadding = (((diagramPadding = key("diagramPadding")) != null) && (!(diagramPadding!.kind == 0))) ? TreemapConfig.toNumber(diagramPadding!) : 8.0;
		t16279_new.useMaxWidth = ((useMaxWidth = key("useMaxWidth")) == null) || TreemapConfig.truthy(useMaxWidth!);
		t16279_new.valueFormat = key("valueFormat");
		return t16279_new;
	}

	static bool truthy(MermaidValue value) {
		return PreambleParser.isTruthy(value);
	}

	static double toNumber(MermaidValue value) {
		int t16288_s;
		return ((t16288_s = value.kind) == 0) ? 0.0 : ((t16288_s == 1) ? ((value.boolean_ ? 1 : 0).toDouble()) : ((t16288_s == 2) ? value.number : ((t16288_s == 3) ? JsDate.toNumber(chars(value.string), 0, value.string.length) : (((t16288_s == 4) && (value.items.length == 0)) ? 0.0 : (((t16288_s == 4) && (value.items.length == 1)) ? TreemapConfig.toNumber(value.items[0]) : double.nan)))));
	}
}
