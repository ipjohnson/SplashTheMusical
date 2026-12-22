// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PacketStyles {
	static final List<(String, String)?> Defaults = PacketStyles.buildDefaults();

	static List<(String, String)?> buildDefaults() {
		return <(String, String)?>[("byteFontSize", "10px"), ("startByteColor", "black"), ("endByteColor", "black"), ("labelColor", "black"), ("labelFontSize", "12px"), ("titleColor", "black"), ("titleFontSize", "14px"), ("blockStrokeColor", "black"), ("blockStrokeWidth", "1"), ("blockFillColor", "#efefef")];
	}

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, PacketStyles.option(config, name), "");
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		return <CssRule>[PacketStyles.rule(".packetByte", <CssDeclaration?>[theme("font-size", "byteFontSize")], 0, 1), PacketStyles.rule(".packetByte.start", <CssDeclaration?>[theme("fill", "startByteColor")], 0, 1), PacketStyles.rule(".packetByte.end", <CssDeclaration?>[theme("fill", "endByteColor")], 0, 1), PacketStyles.rule(".packetLabel", <CssDeclaration?>[theme("fill", "labelColor"), theme("font-size", "labelFontSize")], 0, 2), PacketStyles.rule(".packetTitle", <CssDeclaration?>[theme("fill", "titleColor"), theme("font-size", "titleFontSize")], 0, 2), PacketStyles.rule(".packetBlock", <CssDeclaration?>[theme("stroke", "blockStrokeColor"), theme("stroke-width", "blockStrokeWidth"), theme("fill", "blockFillColor")], 0, 3)];
	}

	static double fontSize(MermaidConfig config, String name, double fallback) {
		MermaidValue value = PacketStyles.option(config, name);
		if (!((value != null) && (value.kind == 3))) {
			return fallback;
		}
		Uint16List t13327_a = chars(value.string);
		int t13328_p = CharSpan.trimCharSpan(t13327_a, 0, value.string.length);
		int t13329_o = t13328_p ~/ 67108864;
		int t13330_n = t13328_p % 67108864;
		Uint16List text_a = t13327_a;
		int text_o = t13329_o;
		int text_n = t13330_n;
		Float64List pixels = Float64List(1);
		return (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("px"), 0, 2) && (doubleTryParseSpan(text_a, text_o, text_n - 2, 32, pixels))) ? pixels[0] : fallback;
	}

	static MermaidValue option(MermaidConfig config, String name) {
		MermaidValue? variables = null;
		MermaidValue? packet = null;
		MermaidValue? value = null;
		if (((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((packet = variables!.getItem("packet")) != null) && (packet!.kind == 5))) && ((value = packet!.getItem(name)) != null)) {
			return value!;
		}
		List<(String, String)?> t13336_l = PacketStyles.Defaults;
		int t13337_n = t13336_l.length;
		for (int t13338_i = 0; t13338_i < t13337_n; t13338_i++) {
			(String, String) t13339_e = t13336_l[t13338_i]!;
			String key = t13339_e.$1;
			String fallback = t13339_e.$2;
			{
				if (key! == name) {
					return MermaidValue.fromString(fallback!);
				}
			}
		}
		throw ArgumentError("ArgumentOutOfRangeException: name");
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
