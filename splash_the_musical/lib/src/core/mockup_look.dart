// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupLook {

	static Map<String, String>? variables(DiagramRenderContext context) {
		MermaidConfig config = context.config;
		String? theme = null;
		if ((!(((theme = config.theme) != null) && (theme!.length > 0))) || MermaidThemes.default_.hasTheme(theme!)) {
			return null;
		}
		MermaidValue? themeVariables = config.themeVariables;
		SchemeColor background = MockupLook.opaque(MockupLook.variable(themeVariables, "background"), SchemeColor.white, SchemeColor.white);
		bool dark = background.luminance < 0.18;
		SchemeColor surface = MockupLook.opaque(MockupLook.variable(themeVariables, "mainBkg") ?? MockupLook.variable(themeVariables, "primaryColor"), background, background);
		List<SchemeColor?> fills_a = <SchemeColor?>[background, surface];
		int fills_o = 0;
		int fills_n = 2;
		SchemeColor given = MockupLook.opaque(MockupLook.variable(themeVariables, "textColor") ?? MockupLook.variable(themeVariables, "primaryTextColor"), background, dark ? SchemeColor.white : SchemeColor.black);
		SchemeColor text = SchemeColor.readable(given, fills_a, fills_o, fills_n, 4.5);
		SchemeColor muted = SchemeColor.readable(SchemeColor.mix(text, background, 0.6), fills_a, fills_o, fills_n, 4.5);
		SchemeColor border = MockupLook.opaque(MockupLook.variable(themeVariables, "nodeBorder") ?? (MockupLook.variable(themeVariables, "primaryBorderColor") ?? MockupLook.variable(themeVariables, "lineColor")), background, muted);
		AnimationRoles roles = AnimationRoles.fromMermaidValueNullableRoleColors(themeVariables, context.styles.key.site.lookRoles);
		Map<String, String> variables = <String, String>{};
		variables["--bg"] = background.hex;
		variables["--surface"] = surface.hex;
		variables["--text"] = text.hex;
		variables["--muted"] = muted.hex;
		variables["--border"] = border.hex;
		variables["--accent"] = roles.getItem(3).color;
		variables["--on-accent"] = roles.getItem(3).on;
		variables["--ok"] = roles.getItem(0).color;
		variables["--warn"] = roles.getItem(2).color;
		variables["--fail"] = roles.getItem(1).color;
		variables["--info"] = roles.getItem(3).color;
		double? t19462_p;
		if ((t19462_p = context.look.cornerRadius) != null) {
			variables["--radius"] = "${DoubleToString.format(t19462_p!)}px";
		}
		String? font = null;
		if ((font = MockupLook.measured(config.fontFamily)) != null) {
			variables["--font"] = font!;
		}
		return variables;
	}

	static String? measured(String? families) {
		if (families == null) {
			return null;
		}
		List<String?> t19464_a = StringSplit.splitStringCharArrayBoolBool(families!, Uint16List.fromList([44, 59]), false, false);
		int t19465_o = 0;
		int t19466_n = t19464_a.length;
		for (int t19467_i = 0; t19467_i < t19466_n; t19467_i++) {
			String part_ = t19464_a[t19465_o + t19467_i]!;
			{
				String family = StringTrim.trimString(StringTrim.trimStringCharSpan(StringTrim.trimString(part_), Uint16List.fromList([34, 39]), 0, 2));
				if ((family.length > 0) && (FontTables.findFamily(chars(family), 0, family.length) >= 0)) {
					return family;
				}
			}
		}
		return null;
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
