// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartStyles {
	static final List<String?> ColorThemes = FlowchartStyles.buildColorThemes();

	static List<String?> buildColorThemes() {
		return <String?>["redux-color", "redux-dark-color"];
	}

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		String text(String name) {
			MermaidValue? value = null;
			return ((value = option(name)) != null) ? PreambleParser.toJsString(value!) : "undefined";
		}
		MermaidValue? or(String first, String second) {
			MermaidValue? value = null;
			return (((value = option(first)) != null) && PreambleParser.isTruthy(value!)) ? value! : option(second);
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		MermaidValue widthFn(double fallback) {
			MermaidValue? width = null;
			return (((width = option("strokeWidth")) != null) && (!(width!.kind == 0))) ? width! : MermaidValue.fromNumber(fallback);
		}
		List<CssRule> rules = <CssRule>[];
		FlowchartStyles.addColorSlots(rules, config, option("borderColorArray"), option("bkgColorArray"));
		MermaidValue? textColor = or("nodeTextColor", "textColor");
		rules.add(FlowchartStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("font-family", "fontFamily"), CssDeclaration.fromThemeStringMermaidValueString("color", textColor, "")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".cluster-label text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".cluster-label span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".cluster-label span p"], <CssDeclaration?>[fixed_("background-color", "transparent")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".label text", "span"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", textColor, ""), CssDeclaration.fromThemeStringMermaidValueString("color", textColor, "")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", widthFn(1.0), "px")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".rough-node .label text", ".node .label text", ".image-shape .label", ".icon-shape .label"], <CssDeclaration?>[fixed_("text-anchor", "middle")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".node .katex path"], <CssDeclaration?>[fixed_("fill", "#000"), fixed_("stroke", "#000"), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".rough-node .label", ".node .label", ".image-shape .label", ".icon-shape .label"], <CssDeclaration?>[fixed_("text-align", "center")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".node.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".root .anchor path"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("fill", text("lineColor"), true), fixed_("stroke-width", "0"), theme("stroke", "lineColor")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".arrowheadPath"], <CssDeclaration?>[theme("fill", "arrowheadColor")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".edgePaths .path"], <CssDeclaration?>[theme("stroke", "lineColor"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", widthFn(2.0), "px")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".flowchart-link"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("fill", "none")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".edgeLabel p"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".edgeLabel rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[FlowchartStyles.fade(text("edgeLabelBackground"))], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".cluster rect"], <CssDeclaration?>[theme("fill", "clusterBkg"), theme("stroke", "clusterBorder"), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".cluster text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".cluster span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(FlowchartStyles.rule(<String?>[".node .collapsed-indicator"], <CssDeclaration?>[theme("fill", "clusterBorder"), fixed_("stroke", "none"), fixed_("opacity", "0.6")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".node .collapsed-separator"], <CssDeclaration?>[theme("stroke", "clusterBorder"), fixed_("stroke-width", "0.75px")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>["div.mermaidTooltip"], <CssDeclaration?>[fixed_("position", "absolute"), fixed_("text-align", "center"), fixed_("max-width", "200px"), fixed_("padding", "2px"), theme("font-family", "fontFamily"), fixed_("font-size", "12px"), theme("background", "tertiaryColor"), CssDeclaration.fromThemeStringStringBool("border", "1px solid ${text("border2")}", false), fixed_("border-radius", "2px"), fixed_("pointer-events", "none"), fixed_("z-index", "100")], 0, 11));
		rules.add(FlowchartStyles.rule(<String?>[".flowchartTitleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), theme("fill", "textColor")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>["rect.text"], <CssDeclaration?>[fixed_("fill", "none"), fixed_("stroke-width", "0")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".icon-shape", ".image-shape"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".icon-shape p", ".image-shape p"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("padding", "2px")], 0, 2));
		rules.add(FlowchartStyles.rule(<String?>[".icon-shape .label rect", ".image-shape .label rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(FlowchartStyles.rule(<String?>[".label-icon"], <CssDeclaration?>[fixed_("display", "inline-block"), fixed_("height", "1em"), fixed_("overflow", "visible"), fixed_("vertical-align", "-0.125em")], 0, 4));
		rules.add(FlowchartStyles.rule(<String?>[".node .label-icon path"], <CssDeclaration?>[fixed_("fill", "currentColor"), fixed_("stroke", "revert"), fixed_("stroke-width", "revert")], 0, 3));
		return rules;
	}

	static (String?, String?)? lookGradient(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? variables = null;
		MermaidValue? useGradient = null;
		if (((!(((variables = config.themeVariables) != null) && (variables!.kind == 5))) || ((useGradient = variables!.getItem("useGradient")) == null)) || (!PreambleParser.isTruthy(useGradient!))) {
			return null;
		}
		String? paint(String name) {
			MermaidValue? value = null;
			return ((((value = variables!.getItem(name)) != null) && (value!.kind == 3)) && SvgValues.isAllowedPaint(chars(value!.string), 0, value!.string.length)) ? value!.string : null;
		}
		return (paint("gradientStart"), paint("gradientStop"));
	}

	static String? strokeWidth(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? variables = null;
		MermaidValue? width = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((width = variables!.getItem("strokeWidth")) != null) && (!(width!.kind == 0)))) ? PreambleParser.toJsString(width!) : null;
	}

	static bool isColorTheme(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		return (FlowchartStyles.paletteLength(config) > 0) && (ArrayIndexOf.indexOfStringArrayString(FlowchartStyles.ColorThemes, config.theme) >= 0);
	}

	static int paletteLength(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = null;
		MermaidValue? palette = null;
		return ((((options = config.themeVariables) != null) && (options!.kind == 5)) && (((palette = options!.getItem("borderColorArray")) != null) && (palette!.kind == 4))) ? palette!.items.length : 0;
	}

	static List<StyleClass> classes(FlowchartDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<StyleClass> classes = <StyleClass>[];
		List<FlowchartClass> t11195_l = document.classes;
		int t11196_n = t11195_l.length;
		for (int t11197_i = 0; t11197_i < t11196_n; t11197_i++) {
			FlowchartClass c = t11195_l[t11197_i];
			{
				classes.add(StyleClass(c.id, c.styles, c.textStyles));
			}
		}
		return classes;
	}

	static String? styleValue(List<String> compiled, List<String> own, String property) {
		String? value = null;
		for (int i = 0; i < (compiled.length + own.length); i++) {
			String style = (i < compiled.length) ? compiled[i] : own[i - compiled.length];
			List<String?> parts = style.split(String.fromCharCode(58));
			if (StringTrim.trimString(parts[0]!) == property) {
				value = (parts.length > 1) ? StringTrim.trimString(parts[1]!) : null;
			}
		}
		return value;
	}

	static double? labelFontSize(List<String> compiled, List<String> own) {
		String? size = null;
		for (int i = 0; i < (compiled.length + own.length); i++) {
			String style = (i < compiled.length) ? compiled[i] : own[i - compiled.length];
			List<String?> parts = style.split(String.fromCharCode(58));
			if (StringTrim.trimString(parts[0]!) == "font-size") {
				size = (parts.length > 1) ? StringTrim.trimString(parts[1]!) : null;
			}
		}
		Float64List px = Float64List(1);
		String? t11198_p;
		bool t11201_b = (((t11198_p = size) != null) && (t11198_p!.length > 2)) && size!.endsWith("px");
		if (t11201_b) {
			int t11200_b = size!.length - 2;
			t11201_b = doubleTryParse(size!.substring(0, 0 + t11200_b), 167, px);
		}
		return (t11201_b && (px[0] > 0.0)) ? px[0] : null;
	}

	static (String, String) nodeStyles(List<String> compiled, List<String> own) {
		if (compiled == null) {
			throw ArgumentError("ArgumentNullException: compiled");
		}
		if (own == null) {
			throw ArgumentError("ArgumentNullException: own");
		}
		Map<String, String?> map = <String, String?>{};
		for (int i = 0; i < (compiled.length + own.length); i++) {
			String style = (i < compiled.length) ? compiled[i] : own[i - compiled.length];
			List<String?> parts = style.split(String.fromCharCode(58));
			map[StringTrim.trimString(parts[0]!)] = (parts.length > 1) ? StringTrim.trimString(parts[1]!) : null;
		}
		List<String> label = <String>[];
		List<String> node = <String>[];
		for (final MapEntry(key: key, value: value) in map.entries) {
			{
				(FlowchartStyles.isLabelStyle(key) ? label : node).add("${key}:${value ?? ""} !important");
			}
		}
		return (StringJoin.joinCharIEnumerable(59, node), StringJoin.joinCharIEnumerable(59, label));
	}

	static String edgeStyle(List<String> compiled, List<String> styles) {
		if (compiled == null) {
			throw ArgumentError("ArgumentNullException: compiled");
		}
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		String fromClasses = StringJoin.joinCharIEnumerable(59, compiled);
		String own = FlowchartStyles.concatEach(styles, "", ";");
		String again = FlowchartStyles.concatEach(styles, ";", "");
		return "${(fromClasses.length > 0) ? "${fromClasses};${own};" : own};${again}";
	}

	static String concatEach(List<String> styles, String before, String after) {
		if (styles.length == 0) {
			return "";
		}
		StringBuffer text = StringBuffer();
		List<String> t11203_l = styles;
		int t11204_n = t11203_l.length;
		for (int t11205_i = 0; t11205_i < t11204_n; t11205_i++) {
			String style = t11203_l[t11205_i];
			{
				(((((text..write(before ?? "")))..write(style ?? "")))..write(after ?? ""));
			}
		}
		return text.toString();
	}

	static String? strokeColor(String edgeStyle) {
		if (edgeStyle == null) {
			throw ArgumentError("ArgumentNullException: edgeStyle");
		}
		int at = edgeStyle.indexOf("stroke:");
		if (at < 0) {
			return null;
		}
		Uint16List value_a = chars(edgeStyle);
		int value_o = at + "stroke:".length;
		int value_n = edgeStyle.length - (at + "stroke:".length);
		int end = SpanIndexOf.indexOfCharSpanChar(value_a, value_o, value_n, 59);
		return (end == 0) ? null : (String.fromCharCodes(value_a, value_o, value_o + ((end < 0) ? value_n : end)));
	}

	static List<CssDeclaration?> declarations(String styles, bool important, bool colorAsFill) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		List<CssDeclaration?> declarations = <CssDeclaration?>[];
		Uint16List t11206_a = chars(styles);
		int t11207_o = 0;
		int t11208_n = styles.length;
		int t11209_c = 59;
		int t11210_s = 0;
		int t11211_e = CharSpan.splitEnd(t11206_a, t11207_o, t11208_n, t11210_s, t11209_c);
		for (; t11210_s <= t11208_n; t11210_s = t11211_e + 1, t11211_e = CharSpan.splitEnd(t11206_a, t11207_o, t11208_n, t11210_s, t11209_c)) {
			{
				Uint16List t11212_a = chars(styles);
				int t11213_p = CharSpan.trimCharSpan(t11212_a, t11210_s, t11211_e - t11210_s);
				int t11214_o = t11213_p ~/ 67108864;
				int t11215_n = t11213_p % 67108864;
				Uint16List style_a = t11212_a;
				int style_o = t11214_o;
				int style_n = t11215_n;
				if (CharSpan.endsWithCharSpanCharSpan(style_a, style_o, style_n, chars("!important"), 0, 10)) {
					int t11216_p = CharSpan.trimEndCharSpan(style_a, style_o, style_n - "!important".length);
					int t11217_o = t11216_p ~/ 67108864;
					int t11218_n = t11216_p % 67108864;
					int t11219_o = t11217_o;
					int t11220_n = t11218_n;
					style_a = style_a;
					style_o = t11219_o;
					style_n = t11220_n;
				}
				if (style_n == 0) {
					continue;
				}
				bool t11224_b = colorAsFill && CharSpan.startsWithCharSpanCharSpan(style_a, style_o, style_n, chars("color"), 0, 5);
				if (t11224_b) {
					int t11221_p = CharSpan.trimStartCharSpan(style_a, style_o + 5, style_n - 5);
					int t11222_o = t11221_p ~/ 67108864;
					int t11223_n = t11221_p % 67108864;
					t11224_b = CharSpan.startsWithCharSpanChar(style_a, t11222_o, t11223_n, 58);
				}
				if (t11224_b) {
					Uint16List t11225_a = chars("fill${String.fromCharCodes(style_a, style_o + 5, (style_o + 5) + (style_n - 5))}");
					declarations.add(CssDeclaration.fromSource(t11225_a, 0, t11225_a.length, important));
				} else {
					declarations.add(CssDeclaration.fromSource(style_a, style_o, style_n, important));
				}
			}
		}
		return List<CssDeclaration?>.of(<CssDeclaration?>[...declarations], growable: false);
	}

	static List<CssRule> elementRules(FlowchartDrawing root) {
		if (root == null) {
			throw ArgumentError("ArgumentNullException: root");
		}
		List<CssRule> rules = <CssRule>[];
		void add(String cls, List<String?> selectors, String styles, bool important, bool colorAsFill) {
			List<CssSelector> t11226_b = FlowchartStyles.selectors(".${cls}", selectors).cast<CssSelector>();
			List<CssDeclaration?> t11227_a = FlowchartStyles.declarations(styles, important, colorAsFill);
			rules.add(CssStyleRule.ofIReadOnlyListCssDeclarationSpan(t11226_b, t11227_a, 0, t11227_a.length));
		}
		int count = 0;
		String next() => "stm-style-${(count++).toString()}";
		bool steps = false;
		void walk(FlowchartDrawing drawing) {
			List<FlowchartClusterDrawing> t11228_l = drawing.clusters;
			int t11229_n = t11228_l.length;
			for (int t11230_i = 0; t11230_i < t11229_n; t11230_i++) {
				FlowchartClusterDrawing cluster = t11228_l[t11230_i];
				{
					if ((cluster.nodeStyles.length > 0) || (cluster.labelStyles.length > 0)) {
						String cls = cluster.styleClass = next();
						add(cls, <String?>[">rect"], cluster.nodeStyles, true, false);
						add(cls, <String?>[">.cluster-label text"], cluster.labelStyles, true, true);
						String t11232_p;
						if (((cluster != null) && (cluster.rough != null)) && (((t11232_p = cluster.shape) == "rect") || (t11232_p == "swimlane"))) {
							String frame = (cluster.shape == "swimlane") ? ">.swimlane-title>path" : ">g>path";
							List<String?> styles = StringSplit.splitStringCharBoolBool(cluster.nodeStyles, 59, true, true);
							List<String> fills = <String>[];
							List<String> strokes = <String>[];
							List<String?> t11233_a = styles;
							int t11234_o = 0;
							int t11235_n = styles.length;
							for (int t11236_i = 0; t11236_i < t11235_n; t11236_i++) {
								String s = t11233_a[t11234_o + t11236_i]!;
								{
									if (StringTrim.trimString(s.split(String.fromCharCode(58))[0]!) == "fill") {
										int t11237_s = s.indexOf(String.fromCharCode(58));
										fills.add("stroke${s.substring(t11237_s, s.length)}");
									}
								}
							}
							List<String?> t11238_a = styles;
							int t11239_o = 0;
							int t11240_n = styles.length;
							for (int t11241_i = 0; t11241_i < t11240_n; t11241_i++) {
								String s = t11238_a[t11239_o + t11241_i]!;
								{
									if (s.split(String.fromCharCode(58))[0]!.contains("stroke")) {
										strokes.add(s);
									}
								}
							}
							String background = StringJoin.joinCharIEnumerable(59, fills);
							String border = StringJoin.joinCharIEnumerable(59, strokes);
							if (background.length > 0) {
								add(cls, <String?>["${frame}:first-of-type"], background, true, false);
							}
							if (border.length > 0) {
								add(cls, <String?>["${frame}:nth-of-type(2)"], border, true, false);
							}
						}
					}
				}
			}
			List<FlowchartEdgeDrawing> t11242_l = drawing.edges;
			int t11243_n = t11242_l.length;
			for (int t11244_i = 0; t11244_i < t11243_n; t11244_i++) {
				FlowchartEdgeDrawing edge = t11242_l[t11244_i];
				{
					FlowchartEdgeStep? edgeStep = null;
					steps |= ((edgeStep = edge.step) != null) && (edgeStep!.motionPath.length > 0);
					if (StringTrim.trimStringChar(edge.pathStyle, 59).length > 0) {
						add(edge.styleClass = next(), <String?>[""], edge.pathStyle, false, false);
					}
					List<String> labelStyles = <String>[];
					List<String?> t11246_a = edge.labelStyles.split(String.fromCharCode(59));
					int t11247_o = 0;
					int t11248_n = t11246_a.length;
					for (int t11249_i = 0; t11249_i < t11248_n; t11249_i++) {
						String s = t11246_a[t11247_o + t11249_i]!;
						{
							if (FlowchartStyles.isLabelStyle(StringTrim.trimString(s.split(String.fromCharCode(58))[0]!))) {
								labelStyles.add(s);
							}
						}
					}
					String label = StringJoin.joinCharIEnumerable(59, labelStyles);
					FlowchartLabelBox? t11250_p = null;
					if ((label.length > 0) && (((t11250_p = edge.label) != null) && (t11250_p!.hasText == true))) {
						add(edge.labelStyleClass = next(), <String?>[" text"], label, false, true);
					}
				}
			}
			List<FlowchartNodeDrawing> t11252_l = drawing.backgrounds;
			int t11253_n = t11252_l.length;
			for (int t11254_i = 0; t11254_i < t11253_n; t11254_i++) {
				FlowchartNodeDrawing background = t11252_l[t11254_i];
				{
					if (background.nodeStyles.length > 0) {
						add(background.styleClass = next(), <String?>[">:not(.label)", ">:not(.label) *"], background.nodeStyles, true, false);
					}
				}
			}
			List<FlowchartNodeDrawing> t11255_l = drawing.nodes;
			int t11256_n = t11255_l.length;
			for (int t11257_i = 0; t11257_i < t11256_n; t11257_i++) {
				FlowchartNodeDrawing node = t11255_l[t11257_i];
				{
					FlowchartDrawing? subgraph = null;
					if ((subgraph = node.subgraph) != null) {
						walk(subgraph!);
					} else if ((node.nodeStyles.length > 0) || (node.labelStyles.length > 0)) {
						String cls = node.styleClass = next();
						ShapeGeometry? geometry = null;
						bool rough = ((geometry = node.geometry) != null) && FlowchartStyles.hasDrawable(geometry!.elements);
						bool grouped = node.labelGroups != null;
						List<String?> selectors = grouped ? (rough ? (<String?>[">:not(.text)"]) : (<String?>[">:not(.text)", ">:not(.text) *"])) : (rough ? (<String?>[">:not(.label)"]) : (<String?>[">:not(.label)", ">:not(.label) *"]));
						add(cls, selectors, node.nodeStyles, true, false);
						add(cls, <String?>[grouped ? ">.text text" : ">.label text"], node.labelStyles, true, true);
					}
				}
			}
		}
		walk(root);
		if (steps) {
			rules.add(CssReducedMotionRule(<CssStyleRule>[FlowchartStyles.rule(<String?>[".edge-step-dot", ".edge-step-highlight"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("display", "none", false)], 0, 1)]));
		}
		return rules;
	}

	static bool hasDrawable(List<ShapeElement> elements) {
		List<ShapeElement> t11260_l = elements;
		int t11261_n = t11260_l.length;
		for (int t11262_i = 0; t11262_i < t11261_n; t11262_i++) {
			ShapeElement element = t11260_l[t11262_i];
			{
				if (element.drawable != null) {
					return true;
				}
			}
		}
		return false;
	}

	static bool isLabelStyle(String key) {
		return (((((((((((((((((key == "color") || (key == "font-size")) || (key == "font-family")) || (key == "font-weight")) || (key == "font-style")) || (key == "text-decoration")) || (key == "text-align")) || (key == "text-transform")) || (key == "line-height")) || (key == "letter-spacing")) || (key == "word-spacing")) || (key == "text-shadow")) || (key == "text-overflow")) || (key == "white-space")) || (key == "word-wrap")) || (key == "word-break")) || (key == "overflow-wrap")) || (key == "hyphens");
	}

	static void addColorSlots(List<CssRule> rules, MermaidConfig config, MermaidValue? borders, MermaidValue? backgrounds) {
		if ((!FlowchartStyles.isColorTheme(config)) || (!((borders != null) && (borders!.kind == 4)))) {
			return;
		}
		String? name = null;
		String look = ((((name = config.look) != null) && (name!.length > 0)) && FlowchartStyles.isLookName(name!)) ? name! : "classic";
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		List<MermaidValue> palette = borders!.items;
		for (int i = 0; i < palette.length; i++) {
			String border = PreambleParser.toJsString(palette[i]);
			CssDeclaration? stroke() => CssDeclaration.fromThemeStringStringBool("stroke", border, false);
			String? fill = (fills == null) ? null : PreambleParser.toJsString(fills![i.remainder(fills!.length)]);
			CssDeclaration? fillFn() => (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false);
			String slot = "[data-look=\"${look}\"][data-color-id=\"color-${i}\"]";
			List<String?> collapsed(String suffix) => <String?>["${slot}.node ${suffix}", "${slot}.rough-node ${suffix}"];
			List<String?> lane(String suffix) => <String?>["${slot}.swimlane.cluster .swimlane-title${suffix}", "${slot}.swimlane.cluster .swimlane-body${suffix}"];
			rules.add(FlowchartStyles.rule(<String?>["${slot}.cluster:not(.swimlane) rect"], <CssDeclaration?>[stroke(), fillFn()], 0, 2));
			rules.add(FlowchartStyles.rule(<String?>["${slot}.cluster:not(.swimlane) path"], <CssDeclaration?>[stroke(), fillFn()], 0, 2));
			rules.add(FlowchartStyles.rule(<String?>["${slot}.swimlane.cluster rect.swimlane-title", "${slot}.swimlane.cluster rect.swimlane-body"], <CssDeclaration?>[stroke(), fillFn()], 0, 2));
			rules.add(FlowchartStyles.rule(lane(" path:nth-of-type(2)"), <CssDeclaration?>[stroke()], 0, 1));
			if (fill != null) {
				rules.add(FlowchartStyles.rule(lane(" path:first-of-type"), <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke", fill!, false)], 0, 1));
			}
			rules.add(FlowchartStyles.rule(List<String?>.of(<String?>[...collapsed(".collapsed-group"), ...collapsed(".collapsed-group path")], growable: false), <CssDeclaration?>[stroke(), fillFn()], 0, 2));
			rules.add(FlowchartStyles.rule(collapsed(".collapsed-indicator"), <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("fill", border, false)], 0, 1));
			rules.add(FlowchartStyles.rule(collapsed(".collapsed-separator"), <CssDeclaration?>[stroke()], 0, 1));
		}
	}

	static bool isLookName(String name) {
		String t11267_l = name;
		int t11268_n = t11267_l.length;
		for (int t11269_i = 0; t11269_i < t11268_n; t11269_i++) {
			int c = t11267_l.codeUnitAt(t11269_i);
			{
				if ((!CharIsAscii.isAsciiLetterOrDigit(c)) && (!((c == 95) || (c == 45)))) {
					return false;
				}
			}
		}
		return true;
	}

	static CssDeclaration? fade(String color) {
		try {
			return CssDeclaration.fromThemeStringStringBool("background-color", Khroma.fade(color, 0.5), false);
		} catch (t11270_e) {
			if (t11270_e is MermaidFormatException) {
				return null;
			} else {
				rethrow;
			}
		}
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(FlowchartStyles.selectors("", selectors).cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}

	static List<CssSelector?> selectors(String prefix, List<String?> selectors) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse("${prefix}${selectors[i]!}");
		}
		return parsed;
	}
}
