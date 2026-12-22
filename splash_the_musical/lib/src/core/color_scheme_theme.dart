// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ColorSchemeTheme implements IThemeProvider {
	late String themeName;
	late final Map<String, MermaidValue> _variables;

	ColorSchemeTheme(String themeName, SchemePalette palette) {
		this.themeName = themeName;
		this._variables = ColorSchemeTheme.variables(palette);
	}

	bool hasTheme(String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		return name == this.themeName;
	}

	MermaidValue getThemeVariables(String name, MermaidValue? overrides) {
		if (!this.hasTheme(name)) {
			throw ArgumentError("ArgumentException");
		}
		if ((overrides != null) && (overrides!.kind == 0)) {
			return MermaidThemes.default_.getThemeVariables("base", overrides!);
		}
		Map<String, MermaidValue> variables = Map<String, MermaidValue>.of(this._variables);
		if ((overrides != null) && (overrides!.kind == 5)) {
			for (final MapEntry(key: key, value: value) in overrides!.entries.entries) {
				{
					List<MermaidValue?> own = List<MermaidValue?>.filled(1, null);
					variables[key] = (((dictionaryTryGetValue<String, MermaidValue>(variables, key, own, null)) && (own[0]!.kind == 5)) && (value.kind == 5)) ? ColorSchemeTheme.merged(own[0]!, value) : value;
				}
			}
		}
		return MermaidThemes.default_.getThemeVariables("base", MermaidValue.fromEntries(variables));
	}

	static Map<String, MermaidValue> variables(SchemePalette p) {
		String text = p.text.hex;
		String border = p.border.hex;
		String line = p.line.hex;
		String background = p.background.hex;
		String surface = p.surface.hex;
		String cluster = p.cluster.hex;
		String accent = p.accent.hex;
		String muted = p.muted.hex;
		List<SchemeColor?> series = List<SchemeColor?>.filled(p.series.length, null);
		List<String?> seriesHex = List<String?>.filled(p.series.length, null);
		for (int i = 0; i < series.length; i++) {
			series[i] = SchemeColor.mix(p.series[i]!, p.background, 0.75);
			seriesHex[i] = p.series[i]!.hex;
		}
		SchemeColor crit = SchemeColor.mix(p.blocked, p.background, 0.3);
		SchemeColor task = SchemeColor.mix(p.accent, p.background, 0.25);
		SchemeColor done = SchemeColor.mix(p.muted, p.background, 0.25);
		String taskText = SchemeColor.readable(p.text, <SchemeColor?>[p.secondary, task, done, crit, p.background], 0, 5, 4.5).hex;
		Map<String, MermaidValue> v = <String, MermaidValue>{};
		void set(String key, String color) => v[key] = MermaidValue.fromString(color);
		v["darkMode"] = MermaidValue.fromBoolean(p.dark);
		set("background", background);
		set("primaryColor", surface);
		set("primaryBorderColor", border);
		set("primaryTextColor", text);
		set("secondaryColor", p.secondary.hex);
		set("secondaryBorderColor", accent);
		set("secondaryTextColor", text);
		set("tertiaryColor", cluster);
		set("tertiaryBorderColor", p.clusterBorder.hex);
		set("tertiaryTextColor", text);
		set("noteBkgColor", p.note.hex);
		set("noteBorderColor", p.noteBorder.hex);
		set("noteTextColor", text);
		set("lineColor", line);
		set("arrowheadColor", line);
		set("defaultLinkColor", line);
		set("textColor", text);
		set("titleColor", text);
		set("mainBkg", surface);
		set("nodeBkg", surface);
		set("nodeBorder", border);
		set("nodeTextColor", text);
		set("clusterBkg", cluster);
		set("clusterBorder", p.clusterBorder.hex);
		set("edgeLabelBackground", background);
		set("actorBkg", surface);
		set("actorBorder", border);
		set("actorTextColor", text);
		set("actorLineColor", p.clusterBorder.hex);
		set("signalColor", line);
		set("signalTextColor", text);
		set("labelBoxBkgColor", surface);
		set("labelBoxBorderColor", border);
		set("labelTextColor", text);
		set("loopTextColor", text);
		set("activationBkgColor", p.secondary.hex);
		set("activationBorderColor", accent);
		set("sequenceNumberColor", SchemeColor.readable(p.background, <SchemeColor?>[p.line], 0, 1, 4.5).hex);
		set("stateBkg", surface);
		set("stateLabelColor", text);
		set("labelBackgroundColor", background);
		set("transitionColor", line);
		set("transitionLabelColor", text);
		set("compositeBackground", background);
		set("compositeTitleBackground", surface);
		set("compositeBorder", border);
		set("altBackground", cluster);
		set("specialStateColor", line);
		set("errorBkgColor", cluster);
		set("errorTextColor", text);
		set("classText", text);
		set("rowOdd", p.rowOdd.hex);
		set("rowEven", p.rowEven.hex);
		set("attributeBackgroundColorOdd", p.rowOdd.hex);
		set("attributeBackgroundColorEven", p.rowEven.hex);
		set("requirementBackground", surface);
		set("requirementBorderColor", border);
		set("requirementTextColor", text);
		set("relationColor", line);
		set("relationLabelBackground", background);
		set("relationLabelColor", text);
		set("personBkg", surface);
		set("personBorder", border);
		set("rectBkgColor", cluster);
		set("gridColor", SchemeColor.mix(p.foreground, p.background, 0.15).hex);
		set("sectionBkgColor", cluster);
		set("altSectionBkgColor", background);
		set("sectionBkgColor2", surface);
		set("excludeBkgColor", SchemeColor.mix(p.muted, p.background, 0.08).hex);
		set("taskBkgColor", p.secondary.hex);
		set("taskBorderColor", accent);
		set("activeTaskBkgColor", task.hex);
		set("activeTaskBorderColor", accent);
		set("doneTaskBkgColor", done.hex);
		set("doneTaskBorderColor", muted);
		set("critBkgColor", crit.hex);
		set("critBorderColor", p.blocked.hex);
		set("todayLineColor", p.blocked.hex);
		set("vertLineColor", accent);
		set("taskTextColor", taskText);
		set("taskTextOutsideColor", text);
		set("taskTextLightColor", taskText);
		set("taskTextDarkColor", taskText);
		set("taskTextClickableColor", accent);
		for (int i = 0; i < series.length; i++) {
			set("pie${(i + 1).toString()}", series[i]!.hex);
		}
		set("pieTitleTextColor", text);
		set("pieSectionTextColor", SchemeColor.readable(p.text, series, 0, series.length, 4.5).hex);
		set("pieLegendTextColor", text);
		set("pieStrokeColor", background);
		set("pieOuterStrokeColor", border);
		set("quadrant1Fill", surface);
		set("quadrant2Fill", cluster);
		set("quadrant3Fill", p.rowEven.hex);
		set("quadrant4Fill", p.rowOdd.hex);
		set("quadrant1TextFill", text);
		set("quadrant2TextFill", text);
		set("quadrant3TextFill", text);
		set("quadrant4TextFill", text);
		set("quadrantPointFill", accent);
		set("quadrantPointTextFill", text);
		set("quadrantXAxisTextFill", text);
		set("quadrantYAxisTextFill", text);
		set("quadrantInternalBorderStrokeFill", border);
		set("quadrantExternalBorderStrokeFill", border);
		set("quadrantTitleFill", text);
		Map<String, MermaidValue> t18923_new = <String, MermaidValue>{};
		t18923_new["backgroundColor"] = MermaidValue.fromString(background);
		t18923_new["plotColorPalette"] = MermaidValue.fromString(StringJoin.joinCharStringArray(44, seriesHex));
		v["xyChart"] = MermaidValue.fromEntries(t18923_new);
		Map<String, MermaidValue> t18924_new = <String, MermaidValue>{};
		t18924_new["startByteColor"] = MermaidValue.fromString(text);
		t18924_new["endByteColor"] = MermaidValue.fromString(text);
		t18924_new["labelColor"] = MermaidValue.fromString(text);
		t18924_new["titleColor"] = MermaidValue.fromString(text);
		t18924_new["blockStrokeColor"] = MermaidValue.fromString(border);
		t18924_new["blockFillColor"] = MermaidValue.fromString(surface);
		v["packet"] = MermaidValue.fromEntries(t18924_new);
		Map<String, MermaidValue> t18925_new = <String, MermaidValue>{};
		t18925_new["boundaryColor"] = MermaidValue.fromString(line);
		t18925_new["cliffColor"] = MermaidValue.fromString(p.blocked.hex);
		t18925_new["arrowColor"] = MermaidValue.fromString(line);
		t18925_new["complexBg"] = MermaidValue.fromString(series[4]!.hex);
		t18925_new["complicatedBg"] = MermaidValue.fromString(series[0]!.hex);
		t18925_new["chaoticBg"] = MermaidValue.fromString(series[2]!.hex);
		t18925_new["clearBg"] = MermaidValue.fromString(series[5]!.hex);
		t18925_new["confusionBg"] = MermaidValue.fromString(series[6]!.hex);
		t18925_new["textColor"] = MermaidValue.fromString(text);
		t18925_new["labelColor"] = MermaidValue.fromString(text);
		v["cynefin"] = MermaidValue.fromEntries(t18925_new);
		return v;
	}

	static MermaidValue merged(MermaidValue own, MermaidValue value) {
		Map<String, MermaidValue> merged = Map<String, MermaidValue>.of(own.entries);
		for (final MapEntry(key: key, value: item) in value.entries.entries) {
			{
				merged[key] = item;
			}
		}
		return MermaidValue.fromEntries(merged);
	}
}
