// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SchemePalette {
	static final List<String?> Categorical = SchemePalette.buildCategorical();
	bool dark = false;
	SchemeColor background = SchemeColor();
	SchemeColor foreground = SchemeColor();
	SchemeColor muted = SchemeColor();
	SchemeColor line = SchemeColor();
	SchemeColor accent = SchemeColor();
	SchemeColor surface = SchemeColor();
	SchemeColor cluster = SchemeColor();
	SchemeColor clusterBorder = SchemeColor();
	SchemeColor secondary = SchemeColor();
	SchemeColor note = SchemeColor();
	SchemeColor noteBorder = SchemeColor();
	SchemeColor rowOdd = SchemeColor();
	SchemeColor rowEven = SchemeColor();
	SchemeColor text = SchemeColor();
	SchemeColor border = SchemeColor();
	SchemeColor done = SchemeColor();
	SchemeColor blocked = SchemeColor();
	late List<SchemeColor?> series;

	SchemePalette();

	SchemePalette._copy(SchemePalette other) {
		this.dark = other.dark;
		this.background = other.background;
		this.foreground = other.foreground;
		this.muted = other.muted;
		this.line = other.line;
		this.accent = other.accent;
		this.surface = other.surface;
		this.cluster = other.cluster;
		this.clusterBorder = other.clusterBorder;
		this.secondary = other.secondary;
		this.note = other.note;
		this.noteBorder = other.noteBorder;
		this.rowOdd = other.rowOdd;
		this.rowEven = other.rowEven;
		this.text = other.text;
		this.border = other.border;
		this.done = other.done;
		this.blocked = other.blocked;
		this.series = other.series;
	}

	SchemePalette copy() {
		return SchemePalette._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SchemePalette && this.dark == other.dark && this.background == other.background && this.foreground == other.foreground && this.muted == other.muted && this.line == other.line && this.accent == other.accent && this.surface == other.surface && this.cluster == other.cluster && this.clusterBorder == other.clusterBorder && this.secondary == other.secondary && this.note == other.note && this.noteBorder == other.noteBorder && this.rowOdd == other.rowOdd && this.rowEven == other.rowEven && this.text == other.text && this.border == other.border && this.done == other.done && this.blocked == other.blocked && this.series == other.series;
	}

	@override
	int get hashCode => Object.hash(this.dark, this.background, this.foreground, this.muted, this.line, this.accent, this.surface, this.cluster, this.clusterBorder, this.secondary, this.note, this.noteBorder, this.rowOdd, this.rowEven, this.text, this.border, this.done, this.blocked, this.series);

	static SchemeColor get green {
		return SchemeColor.fromKhroma("#59a14f");
	}

	static SchemeColor get red {
		return SchemeColor.fromKhroma("#e15759");
	}

	static List<String?> buildCategorical() {
		return <String?>["#4e79a7", "#f28e2b", "#e15759", "#76b7b2", "#59a14f", "#edc948", "#b07aa1", "#ff9da7", "#9c755f", "#bab0ac", "#86bcb6", "#8cd17d"];
	}

	static SchemePalette from(ColorScheme scheme) {
		if (scheme == null) {
			throw ArgumentError("ArgumentNullException: scheme");
		}
		SchemeColor background = SchemeColor.parse(scheme.background, "Background");
		SchemeColor foreground = SchemeColor.parse(scheme.foreground, "Foreground");
		bool dark = background.luminance < foreground.luminance;
		String? m = null;
		SchemeColor muted = ((m = scheme.muted) != null) ? SchemeColor.parse(m!, "Muted") : SchemeColor.mix(foreground, background, 0.6);
		String? l = null;
		SchemeColor line = ((l = scheme.line) != null) ? SchemeColor.parse(l!, "Line") : SchemeColor.mix(muted, foreground, 0.74);
		String? a = null;
		SchemeColor accent = ((a = scheme.accent) != null) ? SchemeColor.parse(a!, "Accent") : SchemeColor.fromKhroma(dark ? "#60a5fa" : "#3b82f6");
		SchemeColor surface = SchemeColor.mix(muted, background, 0.11);
		SchemeColor cluster = SchemeColor.mix(muted, background, 0.06);
		SchemeColor secondary = SchemeColor.mix(accent, background, 0.14);
		SchemeColor note = SchemeColor.mix(accent, background, 0.08);
		SchemeColor rowOdd = SchemeColor.mix(muted, background, 0.04);
		SchemeColor rowEven = SchemeColor.mix(muted, background, 0.1);
		SchemeColor text = SchemeColor.readable(foreground, <SchemeColor?>[background, surface, cluster, secondary, note, rowOdd, rowEven], 0, 7, 4.5);
		SchemePalette t19176_new = SchemePalette();
		t19176_new.dark = dark;
		t19176_new.background = background;
		t19176_new.foreground = foreground;
		t19176_new.muted = muted;
		t19176_new.line = line;
		t19176_new.accent = accent;
		t19176_new.surface = surface;
		t19176_new.cluster = cluster;
		t19176_new.clusterBorder = SchemeColor.mix(muted, background, 0.42);
		t19176_new.secondary = secondary;
		t19176_new.note = note;
		t19176_new.noteBorder = SchemeColor.mix(accent, background, 0.5);
		t19176_new.rowOdd = rowOdd;
		t19176_new.rowEven = rowEven;
		t19176_new.text = text;
		t19176_new.border = SchemeColor.readable(line, <SchemeColor?>[background, surface, rowOdd, rowEven], 0, 4, 4.5);
		t19176_new.done = dark ? SchemePalette.brighter(SchemePalette.green) : SchemePalette.green;
		t19176_new.blocked = dark ? SchemePalette.brighter(SchemePalette.red) : SchemePalette.red;
		t19176_new.series = SchemePalette.seriesColors(dark);
		return t19176_new;
	}

	static List<SchemeColor?> seriesColors(bool dark) {
		List<SchemeColor?> series = List<SchemeColor?>.filled(SchemePalette.Categorical.length, null);
		for (int i = 0; i < series.length; i++) {
			SchemeColor color = SchemeColor.fromKhroma(SchemePalette.Categorical[i]!);
			series[i] = dark ? SchemePalette.brighter(color) : color;
		}
		return series;
	}

	static SchemeColor brighter(SchemeColor color) {
		return SchemeColor.fromKhroma(Khroma.lighten(color.hex, 18.0));
	}
}
