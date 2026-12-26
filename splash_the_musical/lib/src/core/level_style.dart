// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelStyle {
	static const String DefaultFontFamily = "\"trebuchet ms\", verdana, arial, sans-serif";
	late final List<LevelInk?> _tones;
	static final LevelStyle default_ = LevelStyle(SchemeColor.white, SchemeColor.fromRgb(236.0, 236.0, 255.0), SchemeColor.fromRgb(51.0, 51.0, 51.0), SchemeColor.fromRgb(147.0, 112.0, 219.0), "\"trebuchet ms\", verdana, arial, sans-serif", 6.0);
	late final String background;
	late final String surface;
	late final String text;
	late final String muted;
	late final String border;
	late final String divider;
	LevelInk pill = LevelInk();
	late final String required_;
	late final String fontFamily;
	double cornerRadius = 0.0;

	LevelStyle(SchemeColor background, SchemeColor surface, SchemeColor text, SchemeColor border, String fontFamily, double cornerRadius) {
		List<SchemeColor?> grounds_a = <SchemeColor?>[background, surface];
		int grounds_o = 0;
		int grounds_n = 2;
		SchemeColor readable = SchemeColor.readable(text, grounds_a, grounds_o, grounds_n, 4.5);
		SchemeColor muted = SchemeColor.readable(SchemeColor.mix(readable, background, 0.6), grounds_a, grounds_o, grounds_n, 4.5);
		this.background = background.hex;
		this.surface = surface.hex;
		this.text = readable.hex;
		this.muted = muted.hex;
		this.border = border.hex;
		this.divider = SchemeColor.mix(border, background, 0.35).hex;
		SchemeColor pill = SchemeColor.mix(readable, background, 0.9);
		this.pill = LevelInk.ofStringStringString(pill.hex, pill.hex, SchemeColor.readable(background, <SchemeColor?>[pill], 0, 1, 4.5).hex);
		this.required_ = SchemeColor.readable(LevelStyle.hue(5, muted), grounds_a, grounds_o, grounds_n, 4.5).hex;
		this.fontFamily = fontFamily;
		this.cornerRadius = cornerRadius;
		Int32List tones = Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7]);
		this._tones = List<LevelInk?>.filled(tones.length, null);
		Int32List t19124_a = tones;
		int t19125_o = 0;
		int t19126_n = tones.length;
		for (int t19127_i = 0; t19127_i < t19126_n; t19127_i++) {
			int tone = t19124_a[t19125_o + t19127_i];
			{
				SchemeColor hue = LevelStyle.hue(tone, muted);
				SchemeColor fill = SchemeColor.mix(hue, background, 0.16);
				this._tones[tone] = LevelInk.ofStringStringString(fill.hex, SchemeColor.mix(hue, background, 0.55).hex, SchemeColor.readable(hue, <SchemeColor?>[fill], 0, 1, 4.5).hex);
			}
		}
	}

	LevelInk tone(int tone) {
		return this._tones[tone]!;
	}

	static LevelStyle fromDiagramRenderContext(DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return LevelStyle.fromMermaidConfigNullableDouble(context.config, context.look.cornerRadius);
	}

	static LevelStyle fromMermaidConfigNullableDouble(MermaidConfig config, double? cornerRadius) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? variables = config.themeVariables;
		SchemeColor background = LevelStyle.opaque(LevelStyle.variable(variables, "background"), SchemeColor.white, SchemeColor.white);
		bool dark = background.luminance < 0.18;
		SchemeColor surface = LevelStyle.opaque(LevelStyle.variable(variables, "mainBkg") ?? LevelStyle.variable(variables, "primaryColor"), background, background);
		SchemeColor text = LevelStyle.opaque(LevelStyle.variable(variables, "textColor") ?? LevelStyle.variable(variables, "primaryTextColor"), background, dark ? SchemeColor.white : SchemeColor.black);
		SchemeColor border = LevelStyle.opaque(LevelStyle.variable(variables, "nodeBorder") ?? (LevelStyle.variable(variables, "primaryBorderColor") ?? LevelStyle.variable(variables, "lineColor")), background, SchemeColor.mix(text, background, 0.6));
		String? family = null;
		String font = (((family = config.fontFamily) != null) && (family!.length > 0)) ? family! : "\"trebuchet ms\", verdana, arial, sans-serif";
		return LevelStyle(background, surface, text, border, font, cornerRadius ?? 6.0);
	}

	static SchemeColor hue(int tone, SchemeColor muted) {
		return (tone == 1) ? SchemeColor.fromRgb(37.0, 99.0, 235.0) : ((tone == 2) ? SchemeColor.fromRgb(22.0, 163.0, 74.0) : ((tone == 3) ? SchemeColor.fromRgb(234.0, 88.0, 12.0) : ((tone == 4) ? SchemeColor.fromRgb(13.0, 148.0, 136.0) : ((tone == 5) ? SchemeColor.fromRgb(220.0, 38.0, 38.0) : ((tone == 6) ? SchemeColor.fromRgb(217.0, 119.0, 6.0) : ((tone == 7) ? SchemeColor.fromRgb(107.0, 114.0, 128.0) : muted))))));
	}

	static String? variable(MermaidValue? variables, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? map = null;
		return (((((map = variables) != null) && (map!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(map!.entries, name, value, null))) && (value[0]!.kind == 3)) ? value[0]!.string : null;
	}

	static SchemeColor opaque(String? color, SchemeColor under, SchemeColor fallback) {
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		if ((color == null) || (!Khroma.tryRgba(StringTrim.trimString(color!), r, g, b, a))) {
			return fallback;
		}
		return SchemeColor.mix(SchemeColor.fromRgb(r[0], g[0], b[0]), under, MathClamp.clampDoubleDoubleDouble(a[0], 0.0, 1.0));
	}
}
