// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StmLook implements IDiagramLook {
	late final StmLookLookTheme _theme;
	static final StmLook calm = StmLook.make("calm");
	static final StmLook calmDark = StmLook.make("calm-dark");
	static final StmLook paper = StmLook.make("paper");
	static final StmLook paperDark = StmLook.make("paper-dark");
	static final StmLook soft = StmLook.make("soft");
	static final StmLook softDark = StmLook.make("soft-dark");
	static final StmLook lift = StmLook.make("lift");
	static final StmLook studio = StmLook.make("studio");
	static final StmLook midnight = StmLook.make("midnight");
	static final StmLook neon = StmLook.make("neon");
	static final List<StmLook> looks = <StmLook>[StmLook.calm, StmLook.calmDark, StmLook.paper, StmLook.paperDark, StmLook.soft, StmLook.softDark, StmLook.lift, StmLook.studio, StmLook.midnight, StmLook.neon];
	late final LookDesign design;
	int designHash = 0;
	MermaidValue? _configDefaults = null;
	late List<LookClass> _classes;
	late LookOptions _options;
	late final ILookRules rules;

	StmLook(LookDesign design) {
		if (design == null) {
			throw ArgumentError("ArgumentNullException: design");
		}
		String t18957_b = design.name;
		if (t18957_b == null) {
			throw ArgumentError("ArgumentNullException: design");
		}
		if ((t18957_b ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: design");
		}
		LookPalette t18958_b = design.palette;
		if (t18958_b == null) {
			throw ArgumentError("ArgumentNullException: design");
		}
		LookShape t18959_b = design.shape;
		if (t18959_b == null) {
			throw ArgumentError("ArgumentNullException: design");
		}
		StmLook.check(design.palette, design.shape);
		this.design = design;
		this.designHash = HashCodeCombine.hashString(design.name);
		this.rules = StmLookLookRules(this);
		String? name = design.name;
		LookShape? shape = design.shape;
		LookPalette? palette = design.palette;
		this._theme = StmLookLookTheme(name!, StmLook.themeVariables(design));
		this._configDefaults = StmLook.defaults(name!, shape!);
		this._classes = <LookClass>[StmLook.class_("idle", palette!.idle, 1.0, null), StmLook.class_("active", palette!.active, shape!.strokeWidth + 1.5, null), StmLook.class_("done", palette!.done, math.max(2.0, shape!.strokeWidth), null), StmLook.class_("blocked", palette!.blocked, math.max(2.0, shape!.strokeWidth), "6 4")];
		LookOptions t18960_new = LookOptions();
		t18960_new.opaqueEdgeLabels = true;
		t18960_new.separateEdgeLabels = true;
		t18960_new.cornerRadius = shape!.cornerRadius;
		t18960_new.layeredSpacing = shape!.spacing;
		t18960_new.compactOutput = true;
		t18960_new.shadow = design.shadow;
		t18960_new.sheen = design.sheen;
		this._options = t18960_new;
	}

	static List<StmLook> get all {
		return StmLook.looks;
	}

	static StmLook make(String name) {
		return StmLook.designOf(name).toLook();
	}

	static LookDesign designOf(String name) {
		if (name == "calm") {
			return LookDesign(name, StmLooks.calmLight, StmLooks.calmShape);
		} else if (name == "calm-dark") {
			LookDesign t18961_new = LookDesign(name, StmLooks.calmDark, StmLooks.calmShape);
			t18961_new.dark = true;
			return t18961_new;
		} else if (name == "paper") {
			return LookDesign(name, StmLooks.paperLight, StmLooks.paperShape);
		} else if (name == "paper-dark") {
			LookDesign t18962_new = LookDesign(name, StmLooks.paperDark, StmLooks.paperShape);
			t18962_new.dark = true;
			return t18962_new;
		} else if (name == "soft") {
			return LookDesign(name, StmLooks.softLight, StmLooks.softShape);
		} else if (name == "soft-dark") {
			LookDesign t18963_new = LookDesign(name, StmLooks.softDark, StmLooks.softShape);
			t18963_new.dark = true;
			return t18963_new;
		} else if (name == "lift") {
			{
				LookShadow shadow = LookShadow(0.0, 3.0, 8.0, "#1e293b", 0.12);
				shadow.activeColor = "#3b82f6";
				shadow.activeOpacity = 0.35;
				shadow.activeBlur = 9.0;
				LookDesign t18964_new = LookDesign(name, StmLooks.liftLight, StmLooks.liftShape);
				t18964_new.shadow = shadow;
				return t18964_new;
			}
		} else if (name == "studio") {
			{
				LookShadow shadow = LookShadow(0.0, 5.0, 10.0, "#4338ca", 0.2);
				shadow.activeColor = "#6366f1";
				shadow.activeOpacity = 0.55;
				shadow.activeBlur = 12.0;
				LookSheen sheen = LookSheen(0.85, 0.0);
				sheen.color = "#ffffff";
				LookDesign t18965_new = LookDesign(name, StmLooks.studioLight, StmLooks.studioShape);
				t18965_new.shadow = shadow;
				t18965_new.sheen = sheen;
				return t18965_new;
			}
		} else if (name == "midnight") {
			{
				LookShadow shadow = LookShadow(0.0, 6.0, 12.0, "#000000", 0.55);
				shadow.activeColor = "#60a5fa";
				shadow.activeOpacity = 0.5;
				shadow.activeBlur = 12.0;
				LookSheen sheen = LookSheen(0.1, 0.0);
				sheen.color = "#ffffff";
				LookDesign t18966_new = LookDesign(name, StmLooks.midnightDark, StmLooks.midnightShape);
				t18966_new.dark = true;
				t18966_new.shadow = shadow;
				t18966_new.sheen = sheen;
				return t18966_new;
			}
		} else if (name == "neon") {
			{
				LookShadow shadow = LookShadow(0.0, 0.0, 12.0, "#a855f7", 0.4);
				shadow.activeColor = "#22d3ee";
				shadow.activeOpacity = 0.75;
				shadow.activeBlur = 16.0;
				LookSheen sheen = LookSheen(0.3, 0.04);
				sheen.color = "#c084fc";
				sheen.bottomColor = "#22d3ee";
				LookDesign t18967_new = LookDesign(name, StmLooks.neonDark, StmLooks.neonShape);
				t18967_new.dark = true;
				t18967_new.shadow = shadow;
				t18967_new.sheen = sheen;
				return t18967_new;
			}
		} else {
			throw ArgumentError("ArgumentOutOfRangeException: name");
		}
	}

	String get name {
		return this.design.name;
	}

	bool get dark {
		return this.design.dark;
	}

	RoleColors get roles {
		return RoleColors.ofStringStringStringString(this.design.palette.done.stroke, this.design.palette.blocked.stroke, AnimationRoles.warn(this.dark), this.design.palette.active.stroke);
	}

	String get background {
		return this.design.palette.background;
	}

	MermaidValue? get configDefaults {
		return this._configDefaults;
	}

	IThemeProvider? get themes {
		return this._theme;
	}

	List<LookClass> get classes {
		return this._classes;
	}

	LookOptions get options {
		return this._options;
	}

	List<CssRule> typeRules(String diagramType, MermaidConfig config) {
		LookShape? shape = this.design.shape;
		LookPalette? palette = this.design.palette;
		return <CssRule>[StmLook.rule(".cluster rect", <(String, String)?>[("stroke-width", StmLook.px(shape!.groupStrokeWidth)), ("stroke-dasharray", shape!.groupDash ?? "0")]), StmLook.rule(".cluster-label text", <(String, String)?>[("fill", palette!.groupTitle)]), StmLook.rule(".marker.er circle", <(String, String)?>[("fill", palette!.background)])];
	}

	static void check(LookPalette palette, LookShape shape) {
		List<(String, String)> t18968_l = palette.colors();
		int t18969_n = t18968_l.length;
		for (int t18970_i = 0; t18970_i < t18969_n; t18970_i++) {
			(String, String) t18971_e = t18968_l[t18970_i];
			String name = t18971_e.$1;
			String color = t18971_e.$2;
			{
				if (color! == null) {
					throw ArgumentError("ArgumentNullException");
				}
				SchemeColor.parse(color!, name!);
			}
		}
		LookChecks.length(shape.strokeWidth, "StrokeWidth");
		LookChecks.length(shape.groupStrokeWidth, "GroupStrokeWidth");
		LookChecks.length(shape.cornerRadius, "CornerRadius");
		LookChecks.length(shape.roundRadius, "RoundRadius");
		if ((!shape.spacing.isFinite) || (shape.spacing <= 0.0)) {
			throw ArgumentError("ArgumentOutOfRangeException: Spacing");
		}
		String? dash = null;
		if (((dash = shape.groupDash) != null) && (CssDeclaration.fromThemeStringStringBool("stroke-dasharray", dash!, false) == null)) {
			throw ArgumentError("ArgumentException");
		}
	}

	static LookClass class_(String name, LookPaint paint, double width, String? dash) {
		List<String> styles = <String>["fill:${paint.fill}", "stroke:${paint.stroke}", "stroke-width:${StmLook.px(width)}"];
		if (dash != null) {
			styles.add("stroke-dasharray:${dash!}");
		}
		return LookClass(name, styles);
	}

	static CssStyleRule rule(String selector, List<(String, String)?> declarations) {
		List<CssDeclaration?> parsed = List<CssDeclaration?>.filled(declarations.length, null);
		for (int i = 0; i < parsed.length; i++) {
			(String, String) t18973_t = declarations[i]!;
			String declaration_1 = t18973_t.$1;
			String declaration_2 = t18973_t.$2;
			parsed[i] = CssDeclaration.fromThemeStringStringBool(declaration_1, declaration_2, false);
		}
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), parsed, 0, parsed.length);
	}

	static String px(double value) {
		return "${DoubleToString.format(value)}px";
	}

	static MermaidValue defaults(String theme, LookShape shape) {
		double f = shape.spacing;
		MermaidValue spacing = StmLook.mapping(<(String, MermaidValue)?>[("nodeSpacing", StmLook.number(50.0 * f)), ("rankSpacing", StmLook.number(50.0 * f))]);
		return StmLook.mapping(<(String, MermaidValue)?>[("theme", MermaidValue.fromString(theme)), ("look", MermaidValue.fromString("classic")), ("flowchart", spacing), ("state", spacing), ("er", StmLook.mapping(<(String, MermaidValue)?>[("nodeSpacing", StmLook.number(140.0 * f)), ("rankSpacing", StmLook.number(80.0 * f))])), ("sequence", StmLook.mapping(<(String, MermaidValue)?>[("actorMargin", StmLook.number(50.0 * f))])), ("block", StmLook.mapping(<(String, MermaidValue)?>[("padding", StmLook.number(8.0 * f))]))]);
	}

	static Map<String, MermaidValue> themeVariables(LookDesign design) {
		LookShape? shape = design.shape;
		LookPalette? p = design.palette;
		Map<String, MermaidValue> variables = <String, MermaidValue>{};
		void set(String name, String value) => variables[name] = MermaidValue.fromString(value);
		variables["darkMode"] = design.dark ? MermaidValue.true_ : MermaidValue.false_;
		variables["useGradient"] = MermaidValue.false_;
		set("dropShadow", "none");
		variables["radius"] = StmLook.number(shape!.roundRadius);
		variables["strokeWidth"] = StmLook.number(shape!.strokeWidth);
		set("background", p!.background);
		set("primaryColor", p!.node.fill);
		set("primaryBorderColor", p!.node.stroke);
		set("primaryTextColor", p!.nodeText);
		set("secondaryColor", p!.group.fill);
		set("secondaryBorderColor", p!.group.stroke);
		set("secondaryTextColor", p!.text);
		set("tertiaryColor", p!.group.fill);
		set("tertiaryBorderColor", p!.group.stroke);
		set("tertiaryTextColor", p!.text);
		set("mainBkg", p!.node.fill);
		set("nodeBkg", p!.node.fill);
		set("nodeBorder", p!.node.stroke);
		set("nodeTextColor", p!.nodeText);
		set("textColor", p!.text);
		set("lineColor", p!.line);
		set("arrowheadColor", p!.line);
		set("defaultLinkColor", p!.line);
		set("clusterBkg", p!.group.fill);
		set("clusterBorder", p!.group.stroke);
		set("titleColor", p!.groupTitle);
		set("edgeLabelBackground", p!.background);
		set("noteBkgColor", p!.note.fill);
		set("noteBorderColor", p!.note.stroke);
		set("noteTextColor", p!.noteText);
		set("actorBkg", p!.node.fill);
		set("actorBorder", p!.node.stroke);
		set("actorTextColor", p!.nodeText);
		set("actorLineColor", p!.lifeline);
		set("signalColor", p!.line);
		set("signalTextColor", p!.text);
		set("labelBoxBkgColor", p!.group.fill);
		set("labelBoxBorderColor", p!.group.stroke);
		set("labelTextColor", p!.text);
		set("loopTextColor", p!.text);
		set("activationBkgColor", p!.activation);
		set("activationBorderColor", p!.node.stroke);
		set("sequenceNumberColor", p!.background);
		set("stateBkg", p!.node.fill);
		set("stateBorder", p!.node.stroke);
		set("stateLabelColor", p!.nodeText);
		set("labelBackgroundColor", p!.background);
		set("compositeBackground", p!.group.fill);
		set("compositeTitleBackground", p!.node.fill);
		set("compositeBorder", p!.node.stroke);
		set("altBackground", p!.group.fill);
		set("transitionColor", p!.line);
		set("transitionLabelColor", p!.text);
		set("rowOdd", p!.node.fill);
		set("rowEven", p!.rowEven);
		set("attributeBackgroundColorOdd", p!.node.fill);
		set("attributeBackgroundColorEven", p!.rowEven);
		set("classText", p!.nodeText);
		set("requirementBackground", p!.node.fill);
		set("requirementBorderColor", p!.node.stroke);
		set("requirementTextColor", p!.nodeText);
		set("relationColor", p!.line);
		set("relationLabelBackground", p!.background);
		set("relationLabelColor", p!.text);
		set("personBkg", p!.node.fill);
		set("personBorder", p!.node.stroke);
		variables["packet"] = StmLook.mapping(<(String, MermaidValue)?>[("startByteColor", MermaidValue.fromString(p!.text)), ("endByteColor", MermaidValue.fromString(p!.text)), ("labelColor", MermaidValue.fromString(p!.nodeText)), ("titleColor", MermaidValue.fromString(p!.text)), ("blockStrokeColor", MermaidValue.fromString(p!.node.stroke)), ("blockFillColor", MermaidValue.fromString(p!.node.fill))]);
		variables["cynefin"] = StmLook.mapping(<(String, MermaidValue)?>[("boundaryColor", MermaidValue.fromString(p!.line)), ("cliffColor", MermaidValue.fromString(p!.blocked.stroke)), ("arrowColor", MermaidValue.fromString(p!.line)), ("complexBg", MermaidValue.fromString(p!.done.fill)), ("complicatedBg", MermaidValue.fromString(p!.active.fill)), ("chaoticBg", MermaidValue.fromString(p!.blocked.fill)), ("clearBg", MermaidValue.fromString(p!.note.fill)), ("confusionBg", MermaidValue.fromString(p!.idle.fill)), ("textColor", MermaidValue.fromString(p!.text)), ("labelColor", MermaidValue.fromString(p!.text))]);
		return variables;
	}

	static MermaidValue number(double value) {
		return MermaidValue.fromNumber(value);
	}

	static MermaidValue mapping(List<(String, MermaidValue)?> entries) {
		Map<String, MermaidValue> mapping = <String, MermaidValue>{};
		List<(String, MermaidValue)?> t18974_l = entries;
		int t18975_n = t18974_l.length;
		for (int t18976_i = 0; t18976_i < t18975_n; t18976_i++) {
			(String, MermaidValue) t18977_e = t18974_l[t18976_i]!;
			String key = t18977_e.$1;
			MermaidValue value = t18977_e.$2;
			{
				mapping[key!] = value!;
			}
		}
		return MermaidValue.fromEntries(mapping);
	}
}
