// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BaseTheme extends Theme {

	@override
	String get name {
		return "base";
	}

	@override
	void construct() {
		this.set("background", Theme.str("#f4f4f4"));
		this.set("primaryColor", Theme.str("#fff4dd"));
		this.set("noteBkgColor", Theme.str("#fff5ad"));
		this.set("noteTextColor", Theme.str("#333"));
		this.set("THEME_COLOR_LIMIT", Theme.num_(12.0));
		this.set("radius", Theme.num_(5.0));
		this.set("strokeWidth", Theme.num_(1.0));
		this.set("fontFamily", Theme.str("\"trebuchet ms\", verdana, arial, sans-serif"));
		this.set("fontSize", Theme.str("16px"));
		this.set("useGradient", MermaidValue.true_);
		this.set("dropShadow", Theme.str("drop-shadow( 1px 2px 2px rgba(185,185,185,1))"));
	}

	@override
	void updateColors() {
		this.set("primaryTextColor", Theme.or(this.get("primaryTextColor")) ?? (Theme.truthy(this.get("darkMode")) ? Theme.str("#eee") : Theme.str("#333")));
		this.set("secondaryColor", Theme.or(this.get("secondaryColor")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-120.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("tertiaryColor", Theme.or(this.get("tertiaryColor")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(180.0, 0.0, 5.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("primaryBorderColor", Theme.or(this.get("primaryBorderColor")) ?? Theme.mkBorder(this.get("primaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("secondaryBorderColor", Theme.or(this.get("secondaryBorderColor")) ?? Theme.mkBorder(this.get("secondaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("tertiaryBorderColor", Theme.or(this.get("tertiaryBorderColor")) ?? Theme.mkBorder(this.get("tertiaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("noteBorderColor", Theme.or(this.get("noteBorderColor")) ?? Theme.mkBorder(this.get("noteBkgColor"), Theme.truthy(this.get("darkMode"))));
		this.set("noteBkgColor", Theme.or(this.get("noteBkgColor")) ?? Theme.str("#fff5ad"));
		this.set("noteTextColor", Theme.or(this.get("noteTextColor")) ?? Theme.str("#333"));
		this.set("secondaryTextColor", Theme.or(this.get("secondaryTextColor")) ?? Theme.invert(this.get("secondaryColor")));
		this.set("tertiaryTextColor", Theme.or(this.get("tertiaryTextColor")) ?? Theme.invert(this.get("tertiaryColor")));
		this.set("lineColor", Theme.or(this.get("lineColor")) ?? Theme.invert(this.get("background")));
		this.set("arrowheadColor", Theme.or(this.get("arrowheadColor")) ?? Theme.invert(this.get("background")));
		this.set("textColor", Theme.or(this.get("textColor")) ?? this.get("primaryTextColor"));
		this.set("border2", Theme.or(this.get("border2")) ?? this.get("tertiaryBorderColor"));
		this.set("nodeBkg", Theme.or(this.get("nodeBkg")) ?? this.get("primaryColor"));
		this.set("mainBkg", Theme.or(this.get("mainBkg")) ?? this.get("primaryColor"));
		this.set("nodeBorder", Theme.or(this.get("nodeBorder")) ?? this.get("primaryBorderColor"));
		this.set("clusterBkg", Theme.or(this.get("clusterBkg")) ?? this.get("tertiaryColor"));
		this.set("clusterBorder", Theme.or(this.get("clusterBorder")) ?? this.get("tertiaryBorderColor"));
		this.set("defaultLinkColor", Theme.or(this.get("defaultLinkColor")) ?? this.get("lineColor"));
		this.set("titleColor", Theme.or(this.get("titleColor")) ?? this.get("tertiaryTextColor"));
		this.set("edgeLabelBackground", Theme.or(this.get("edgeLabelBackground")) ?? (Theme.truthy(this.get("darkMode")) ? Theme.darken(this.get("secondaryColor"), 30.0) : this.get("secondaryColor")));
		this.set("flowContainerStroke", Theme.or(this.get("flowContainerStroke")) ?? this.get("secondaryBorderColor"));
		this.set("nodeTextColor", Theme.or(this.get("nodeTextColor")) ?? this.get("primaryTextColor"));
		this.set("actorBorder", Theme.or(this.get("actorBorder")) ?? this.get("primaryBorderColor"));
		this.set("actorBkg", Theme.or(this.get("actorBkg")) ?? this.get("mainBkg"));
		this.set("actorTextColor", Theme.or(this.get("actorTextColor")) ?? this.get("primaryTextColor"));
		this.set("actorLineColor", Theme.or(this.get("actorLineColor")) ?? this.get("actorBorder"));
		this.set("labelBoxBkgColor", Theme.or(this.get("labelBoxBkgColor")) ?? this.get("actorBkg"));
		this.set("signalColor", Theme.or(this.get("signalColor")) ?? this.get("textColor"));
		this.set("signalTextColor", Theme.or(this.get("signalTextColor")) ?? this.get("textColor"));
		this.set("labelBoxBorderColor", Theme.or(this.get("labelBoxBorderColor")) ?? this.get("actorBorder"));
		this.set("labelTextColor", Theme.or(this.get("labelTextColor")) ?? this.get("actorTextColor"));
		this.set("loopTextColor", Theme.or(this.get("loopTextColor")) ?? this.get("actorTextColor"));
		this.set("activationBorderColor", Theme.or(this.get("activationBorderColor")) ?? Theme.darken(this.get("secondaryColor"), 10.0));
		this.set("activationBkgColor", Theme.or(this.get("activationBkgColor")) ?? this.get("secondaryColor"));
		this.set("sequenceNumberColor", Theme.or(this.get("sequenceNumberColor")) ?? Theme.invert(this.get("lineColor")));
		this.set("rectBkgColor", Theme.or(this.get("rectBkgColor")) ?? this.get("tertiaryColor"));
		this.set("sectionBkgColor", Theme.or(this.get("sectionBkgColor")) ?? this.get("tertiaryColor"));
		this.set("altSectionBkgColor", Theme.or(this.get("altSectionBkgColor")) ?? Theme.str("white"));
		this.set("sectionBkgColor", Theme.or(this.get("sectionBkgColor")) ?? this.get("secondaryColor"));
		this.set("sectionBkgColor2", Theme.or(this.get("sectionBkgColor2")) ?? this.get("primaryColor"));
		this.set("excludeBkgColor", Theme.or(this.get("excludeBkgColor")) ?? Theme.str("#eeeeee"));
		this.set("taskBorderColor", Theme.or(this.get("taskBorderColor")) ?? this.get("primaryBorderColor"));
		this.set("taskBkgColor", Theme.or(this.get("taskBkgColor")) ?? this.get("primaryColor"));
		this.set("activeTaskBorderColor", Theme.or(this.get("activeTaskBorderColor")) ?? this.get("primaryColor"));
		this.set("activeTaskBkgColor", Theme.or(this.get("activeTaskBkgColor")) ?? Theme.lighten(this.get("primaryColor"), 23.0));
		this.set("gridColor", Theme.or(this.get("gridColor")) ?? Theme.str("lightgrey"));
		this.set("doneTaskBkgColor", Theme.or(this.get("doneTaskBkgColor")) ?? Theme.str("lightgrey"));
		this.set("doneTaskBorderColor", Theme.or(this.get("doneTaskBorderColor")) ?? Theme.str("grey"));
		this.set("critBorderColor", Theme.or(this.get("critBorderColor")) ?? Theme.str("#ff8888"));
		this.set("critBkgColor", Theme.or(this.get("critBkgColor")) ?? Theme.str("red"));
		this.set("todayLineColor", Theme.or(this.get("todayLineColor")) ?? Theme.str("red"));
		this.set("vertLineColor", Theme.or(this.get("vertLineColor")) ?? Theme.str("navy"));
		this.set("taskTextColor", Theme.or(this.get("taskTextColor")) ?? this.get("textColor"));
		this.set("taskTextOutsideColor", Theme.or(this.get("taskTextOutsideColor")) ?? this.get("textColor"));
		this.set("taskTextLightColor", Theme.or(this.get("taskTextLightColor")) ?? this.get("textColor"));
		this.set("taskTextColor", Theme.or(this.get("taskTextColor")) ?? this.get("primaryTextColor"));
		this.set("taskTextDarkColor", Theme.or(this.get("taskTextDarkColor")) ?? this.get("textColor"));
		this.set("taskTextClickableColor", Theme.or(this.get("taskTextClickableColor")) ?? Theme.str("#003163"));
		this.set("noteFontWeight", Theme.or(this.get("noteFontWeight")) ?? Theme.str("normal"));
		this.set("fontWeight", Theme.or(this.get("fontWeight")) ?? Theme.str("normal"));
		this.set("personBorder", Theme.or(this.get("personBorder")) ?? this.get("primaryBorderColor"));
		this.set("personBkg", Theme.or(this.get("personBkg")) ?? this.get("mainBkg"));
		if (Theme.truthy(this.get("darkMode"))) {
			this.set("rowOdd", Theme.or(Theme.or(this.get("rowOdd")) ?? Theme.darken(this.get("mainBkg"), 5.0)) ?? Theme.str("#ffffff"));
			this.set("rowEven", Theme.or(this.get("rowEven")) ?? Theme.darken(this.get("mainBkg"), 10.0));
		} else {
			this.set("rowOdd", Theme.or(Theme.or(this.get("rowOdd")) ?? Theme.lighten(this.get("mainBkg"), 75.0)) ?? Theme.str("#ffffff"));
			this.set("rowEven", Theme.or(this.get("rowEven")) ?? Theme.lighten(this.get("mainBkg"), 5.0));
		}
		this.set("transitionColor", Theme.or(this.get("transitionColor")) ?? this.get("lineColor"));
		this.set("transitionLabelColor", Theme.or(this.get("transitionLabelColor")) ?? this.get("textColor"));
		this.set("stateLabelColor", Theme.or(Theme.or(this.get("stateLabelColor")) ?? this.get("stateBkg")) ?? this.get("primaryTextColor"));
		this.set("stateBkg", Theme.or(this.get("stateBkg")) ?? this.get("mainBkg"));
		this.set("labelBackgroundColor", Theme.or(this.get("labelBackgroundColor")) ?? this.get("stateBkg"));
		this.set("compositeBackground", Theme.or(Theme.or(this.get("compositeBackground")) ?? this.get("background")) ?? this.get("tertiaryColor"));
		this.set("altBackground", Theme.or(this.get("altBackground")) ?? this.get("tertiaryColor"));
		this.set("compositeTitleBackground", Theme.or(this.get("compositeTitleBackground")) ?? this.get("mainBkg"));
		this.set("compositeBorder", Theme.or(this.get("compositeBorder")) ?? this.get("nodeBorder"));
		this.set("innerEndBackground", this.get("nodeBorder"));
		this.set("errorBkgColor", Theme.or(this.get("errorBkgColor")) ?? this.get("tertiaryColor"));
		this.set("errorTextColor", Theme.or(this.get("errorTextColor")) ?? this.get("tertiaryTextColor"));
		this.set("transitionColor", Theme.or(this.get("transitionColor")) ?? this.get("lineColor"));
		this.set("specialStateColor", this.get("lineColor"));
		this.set("cScale0", Theme.or(this.get("cScale0")) ?? this.get("primaryColor"));
		this.set("cScale1", Theme.or(this.get("cScale1")) ?? this.get("secondaryColor"));
		this.set("cScale2", Theme.or(this.get("cScale2")) ?? this.get("tertiaryColor"));
		this.set("cScale3", Theme.or(this.get("cScale3")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(30.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale4", Theme.or(this.get("cScale4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale5", Theme.or(this.get("cScale5")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(90.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale6", Theme.or(this.get("cScale6")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale7", Theme.or(this.get("cScale7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(150.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale8", Theme.or(this.get("cScale8")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(210.0, 0.0, 150.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale9", Theme.or(this.get("cScale9")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(270.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale10", Theme.or(this.get("cScale10")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(300.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale11", Theme.or(this.get("cScale11")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(330.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		if (Theme.truthy(this.get("darkMode"))) {
			for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
				this.set(Theme.key("cScale", i), Theme.darken(this.get(Theme.key("cScale", i)), 75.0));
			}
		} else {
			for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
				this.set(Theme.key("cScale", i), Theme.darken(this.get(Theme.key("cScale", i)), 25.0));
			}
		}
		for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
			this.set(Theme.key("cScaleInv", i), Theme.or(this.get(Theme.key("cScaleInv", i))) ?? Theme.invert(this.get(Theme.key("cScale", i))));
		}
		for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
			if (Theme.truthy(this.get("darkMode"))) {
				this.set(Theme.key("cScalePeer", i), Theme.or(this.get(Theme.key("cScalePeer", i))) ?? Theme.lighten(this.get(Theme.key("cScale", i)), 10.0));
			} else {
				this.set(Theme.key("cScalePeer", i), Theme.or(this.get(Theme.key("cScalePeer", i))) ?? Theme.darken(this.get(Theme.key("cScale", i)), 10.0));
			}
		}
		this.set("scaleLabelColor", Theme.or(this.get("scaleLabelColor")) ?? this.get("labelTextColor"));
		for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
			this.set(Theme.key("cScaleLabel", i), Theme.or(this.get(Theme.key("cScaleLabel", i))) ?? this.get("scaleLabelColor"));
		}
		int multiplier = Theme.truthy(this.get("darkMode")) ? (-4) : (-1);
		for (int i = 0; i < 5; i++) {
			this.set(Theme.key("surface", i), Theme.or(this.get(Theme.key("surface", i))) ?? Theme.adjust(this.get("mainBkg"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(180.0, -15.0, (multiplier * (5 + (i * 3))).toDouble(), 0.0, 0.0, 0.0, 0.0)));
			this.set(Theme.key("surfacePeer", i), Theme.or(this.get(Theme.key("surfacePeer", i))) ?? Theme.adjust(this.get("mainBkg"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(180.0, -15.0, (multiplier * (8 + (i * 3))).toDouble(), 0.0, 0.0, 0.0, 0.0)));
		}
		this.set("classText", Theme.or(this.get("classText")) ?? this.get("textColor"));
		this.set("fillType0", Theme.or(this.get("fillType0")) ?? this.get("primaryColor"));
		this.set("fillType1", Theme.or(this.get("fillType1")) ?? this.get("secondaryColor"));
		this.set("fillType2", Theme.or(this.get("fillType2")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType3", Theme.or(this.get("fillType3")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType4", Theme.or(this.get("fillType4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType5", Theme.or(this.get("fillType5")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType6", Theme.or(this.get("fillType6")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(128.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType7", Theme.or(this.get("fillType7")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(128.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie1", Theme.or(this.get("pie1")) ?? this.get("primaryColor"));
		this.set("pie2", Theme.or(this.get("pie2")) ?? this.get("secondaryColor"));
		this.set("pie3", Theme.or(this.get("pie3")) ?? this.get("tertiaryColor"));
		this.set("pie4", Theme.or(this.get("pie4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie5", Theme.or(this.get("pie5")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie6", Theme.or(this.get("pie6")) ?? Theme.adjust(this.get("tertiaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie7", Theme.or(this.get("pie7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie8", Theme.or(this.get("pie8")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-60.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie9", Theme.or(this.get("pie9")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie10", Theme.or(this.get("pie10")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -20.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie11", Theme.or(this.get("pie11")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-60.0, 0.0, -20.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie12", Theme.or(this.get("pie12")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pieTitleTextSize", Theme.or(this.get("pieTitleTextSize")) ?? Theme.str("25px"));
		this.set("pieTitleTextColor", Theme.or(this.get("pieTitleTextColor")) ?? this.get("taskTextDarkColor"));
		this.set("pieSectionTextSize", Theme.or(this.get("pieSectionTextSize")) ?? Theme.str("17px"));
		this.set("pieSectionTextColor", Theme.or(this.get("pieSectionTextColor")) ?? this.get("textColor"));
		this.set("pieLegendTextSize", Theme.or(this.get("pieLegendTextSize")) ?? Theme.str("17px"));
		this.set("pieLegendTextColor", Theme.or(this.get("pieLegendTextColor")) ?? this.get("taskTextDarkColor"));
		this.set("pieStrokeColor", Theme.or(this.get("pieStrokeColor")) ?? Theme.str("black"));
		this.set("pieStrokeWidth", Theme.or(this.get("pieStrokeWidth")) ?? Theme.str("2px"));
		this.set("pieOuterStrokeWidth", Theme.or(this.get("pieOuterStrokeWidth")) ?? Theme.str("2px"));
		this.set("pieOuterStrokeColor", Theme.or(this.get("pieOuterStrokeColor")) ?? Theme.str("black"));
		this.set("pieOpacity", Theme.or(this.get("pieOpacity")) ?? Theme.str("0.7"));
		this.set("venn1", Theme.nullish(this.get("venn1")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn2", Theme.nullish(this.get("venn2")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn3", Theme.nullish(this.get("venn3")) ?? Theme.adjust(this.get("tertiaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn4", Theme.nullish(this.get("venn4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn5", Theme.nullish(this.get("venn5")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-60.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn6", Theme.nullish(this.get("venn6")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn7", Theme.nullish(this.get("venn7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn8", Theme.nullish(this.get("venn8")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("vennTitleTextColor", Theme.nullish(this.get("vennTitleTextColor")) ?? this.get("titleColor"));
		this.set("vennSetTextColor", Theme.nullish(this.get("vennSetTextColor")) ?? this.get("textColor"));
		this.set("cynefin", Theme.obj(<(String, MermaidValue?)?>[("domainFontSize", Theme.or(Theme.member(this.get("cynefin"), "domainFontSize")) ?? Theme.num_(16.0)), ("itemFontSize", Theme.or(Theme.member(this.get("cynefin"), "itemFontSize")) ?? Theme.num_(12.0)), ("boundaryColor", Theme.or(Theme.member(this.get("cynefin"), "boundaryColor")) ?? this.get("lineColor")), ("boundaryWidth", Theme.or(Theme.member(this.get("cynefin"), "boundaryWidth")) ?? Theme.num_(2.0)), ("cliffColor", Theme.or(Theme.member(this.get("cynefin"), "cliffColor")) ?? Theme.str("#8B0000")), ("cliffWidth", Theme.or(Theme.member(this.get("cynefin"), "cliffWidth")) ?? Theme.num_(4.0)), ("arrowColor", Theme.or(Theme.member(this.get("cynefin"), "arrowColor")) ?? this.get("lineColor")), ("arrowWidth", Theme.or(Theme.member(this.get("cynefin"), "arrowWidth")) ?? Theme.num_(2.0)), ("complexBg", Theme.or(Theme.member(this.get("cynefin"), "complexBg")) ?? Theme.str("#E8F5E9")), ("complicatedBg", Theme.or(Theme.member(this.get("cynefin"), "complicatedBg")) ?? Theme.str("#E3F2FD")), ("chaoticBg", Theme.or(Theme.member(this.get("cynefin"), "chaoticBg")) ?? Theme.str("#FBE9E7")), ("clearBg", Theme.or(Theme.member(this.get("cynefin"), "clearBg")) ?? Theme.str("#FFF8E1")), ("confusionBg", Theme.or(Theme.member(this.get("cynefin"), "confusionBg")) ?? Theme.str("#F3E5F5")), ("textColor", Theme.or(Theme.member(this.get("cynefin"), "textColor")) ?? this.get("textColor")), ("labelColor", Theme.or(Theme.member(this.get("cynefin"), "labelColor")) ?? this.get("primaryTextColor"))], 0, 15));
		this.set("radar", Theme.obj(<(String, MermaidValue?)?>[("axisColor", Theme.or(Theme.member(this.get("radar"), "axisColor")) ?? this.get("lineColor")), ("axisStrokeWidth", Theme.or(Theme.member(this.get("radar"), "axisStrokeWidth")) ?? Theme.num_(2.0)), ("axisLabelFontSize", Theme.or(Theme.member(this.get("radar"), "axisLabelFontSize")) ?? Theme.num_(12.0)), ("curveOpacity", Theme.or(Theme.member(this.get("radar"), "curveOpacity")) ?? Theme.num_(0.5)), ("curveStrokeWidth", Theme.or(Theme.member(this.get("radar"), "curveStrokeWidth")) ?? Theme.num_(2.0)), ("graticuleColor", Theme.or(Theme.member(this.get("radar"), "graticuleColor")) ?? Theme.str("#DEDEDE")), ("graticuleStrokeWidth", Theme.or(Theme.member(this.get("radar"), "graticuleStrokeWidth")) ?? Theme.num_(1.0)), ("graticuleOpacity", Theme.or(Theme.member(this.get("radar"), "graticuleOpacity")) ?? Theme.num_(0.3)), ("legendBoxSize", Theme.or(Theme.member(this.get("radar"), "legendBoxSize")) ?? Theme.num_(12.0)), ("legendFontSize", Theme.or(Theme.member(this.get("radar"), "legendFontSize")) ?? Theme.num_(12.0))], 0, 10));
		this.set("wardleyEvolutionColor", Theme.or(this.get("wardleyEvolutionColor")) ?? Theme.str("#dc3545"));
		this.set("wardley", Theme.obj(<(String, MermaidValue?)?>[("backgroundColor", Theme.or(Theme.member(this.get("wardley"), "backgroundColor")) ?? this.get("background")), ("axisColor", Theme.or(Theme.member(this.get("wardley"), "axisColor")) ?? this.get("lineColor")), ("axisTextColor", Theme.or(Theme.member(this.get("wardley"), "axisTextColor")) ?? this.get("primaryTextColor")), ("gridColor", Theme.or(Theme.member(this.get("wardley"), "gridColor")) ?? this.get("gridColor")), ("componentFill", Theme.or(Theme.member(this.get("wardley"), "componentFill")) ?? this.get("background")), ("componentStroke", Theme.or(Theme.member(this.get("wardley"), "componentStroke")) ?? this.get("lineColor")), ("componentLabelColor", Theme.or(Theme.member(this.get("wardley"), "componentLabelColor")) ?? this.get("primaryTextColor")), ("linkStroke", Theme.or(Theme.member(this.get("wardley"), "linkStroke")) ?? this.get("lineColor")), ("evolutionStroke", Theme.or(Theme.member(this.get("wardley"), "evolutionStroke")) ?? this.get("wardleyEvolutionColor")), ("annotationStroke", Theme.or(Theme.member(this.get("wardley"), "annotationStroke")) ?? this.get("lineColor")), ("annotationTextColor", Theme.or(Theme.member(this.get("wardley"), "annotationTextColor")) ?? this.get("primaryTextColor")), ("annotationFill", Theme.or(Theme.member(this.get("wardley"), "annotationFill")) ?? this.get("background"))], 0, 12));
		this.set("archEdgeColor", Theme.or(this.get("archEdgeColor")) ?? Theme.str("#777"));
		this.set("archEdgeArrowColor", Theme.or(this.get("archEdgeArrowColor")) ?? Theme.str("#777"));
		this.set("archEdgeWidth", Theme.or(this.get("archEdgeWidth")) ?? Theme.str("3"));
		this.set("archGroupBorderColor", Theme.or(this.get("archGroupBorderColor")) ?? Theme.str("#000"));
		this.set("archGroupBorderWidth", Theme.or(this.get("archGroupBorderWidth")) ?? Theme.str("2px"));
		this.set("quadrant1Fill", Theme.or(this.get("quadrant1Fill")) ?? this.get("primaryColor"));
		this.set("quadrant2Fill", Theme.or(this.get("quadrant2Fill")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 5.0, 5.0, 5.0, 0.0)));
		this.set("quadrant3Fill", Theme.or(this.get("quadrant3Fill")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 10.0, 10.0, 10.0, 0.0)));
		this.set("quadrant4Fill", Theme.or(this.get("quadrant4Fill")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 15.0, 15.0, 15.0, 0.0)));
		this.set("quadrant1TextFill", Theme.or(this.get("quadrant1TextFill")) ?? this.get("primaryTextColor"));
		this.set("quadrant2TextFill", Theme.or(this.get("quadrant2TextFill")) ?? Theme.adjust(this.get("primaryTextColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, -5.0, -5.0, -5.0, 0.0)));
		this.set("quadrant3TextFill", Theme.or(this.get("quadrant3TextFill")) ?? Theme.adjust(this.get("primaryTextColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, -10.0, -10.0, -10.0, 0.0)));
		this.set("quadrant4TextFill", Theme.or(this.get("quadrant4TextFill")) ?? Theme.adjust(this.get("primaryTextColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, -15.0, -15.0, -15.0, 0.0)));
		this.set("quadrantPointFill", (Theme.truthy(this.get("quadrantPointFill")) || Theme.isDark(this.get("quadrant1Fill"))) ? Theme.lighten(this.get("quadrant1Fill"), double.nan) : Theme.darken(this.get("quadrant1Fill"), double.nan));
		this.set("quadrantPointTextFill", Theme.or(this.get("quadrantPointTextFill")) ?? this.get("primaryTextColor"));
		this.set("quadrantXAxisTextFill", Theme.or(this.get("quadrantXAxisTextFill")) ?? this.get("primaryTextColor"));
		this.set("quadrantYAxisTextFill", Theme.or(this.get("quadrantYAxisTextFill")) ?? this.get("primaryTextColor"));
		this.set("quadrantInternalBorderStrokeFill", Theme.or(this.get("quadrantInternalBorderStrokeFill")) ?? this.get("primaryBorderColor"));
		this.set("quadrantExternalBorderStrokeFill", Theme.or(this.get("quadrantExternalBorderStrokeFill")) ?? this.get("primaryBorderColor"));
		this.set("quadrantTitleFill", Theme.or(this.get("quadrantTitleFill")) ?? this.get("primaryTextColor"));
		this.set("xyChart", Theme.obj(<(String, MermaidValue?)?>[("backgroundColor", Theme.or(Theme.member(this.get("xyChart"), "backgroundColor")) ?? this.get("background")), ("titleColor", Theme.or(Theme.member(this.get("xyChart"), "titleColor")) ?? this.get("primaryTextColor")), ("dataLabelColor", Theme.or(Theme.member(this.get("xyChart"), "dataLabelColor")) ?? this.get("primaryTextColor")), ("legendTextColor", Theme.or(Theme.member(this.get("xyChart"), "legendTextColor")) ?? this.get("primaryTextColor")), ("xAxisTitleColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisTitleColor")) ?? this.get("primaryTextColor")), ("xAxisLabelColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisLabelColor")) ?? this.get("primaryTextColor")), ("xAxisTickColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisTickColor")) ?? this.get("primaryTextColor")), ("xAxisLineColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisLineColor")) ?? this.get("primaryTextColor")), ("yAxisTitleColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisTitleColor")) ?? this.get("primaryTextColor")), ("yAxisLabelColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisLabelColor")) ?? this.get("primaryTextColor")), ("yAxisTickColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisTickColor")) ?? this.get("primaryTextColor")), ("yAxisLineColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisLineColor")) ?? this.get("primaryTextColor")), ("plotColorPalette", Theme.or(Theme.member(this.get("xyChart"), "plotColorPalette")) ?? Theme.str("#FFF4DD,#FFD8B1,#FFA07A,#ECEFF1,#D6DBDF,#C3E0A8,#FFB6A4,#FFD74D,#738FA7,#FFFFF0"))], 0, 13));
		this.set("requirementBackground", Theme.or(this.get("requirementBackground")) ?? this.get("primaryColor"));
		this.set("requirementBorderColor", Theme.or(this.get("requirementBorderColor")) ?? this.get("primaryBorderColor"));
		this.set("requirementBorderSize", Theme.or(this.get("requirementBorderSize")) ?? Theme.str("1"));
		this.set("requirementTextColor", Theme.or(this.get("requirementTextColor")) ?? this.get("primaryTextColor"));
		this.set("relationColor", Theme.or(this.get("relationColor")) ?? this.get("lineColor"));
		this.set("relationLabelBackground", Theme.or(this.get("relationLabelBackground")) ?? (Theme.truthy(this.get("darkMode")) ? Theme.darken(this.get("secondaryColor"), 30.0) : this.get("secondaryColor")));
		this.set("relationLabelColor", Theme.or(this.get("relationLabelColor")) ?? this.get("actorTextColor"));
		this.set("git0", Theme.or(this.get("git0")) ?? this.get("primaryColor"));
		this.set("git1", Theme.or(this.get("git1")) ?? this.get("secondaryColor"));
		this.set("git2", Theme.or(this.get("git2")) ?? this.get("tertiaryColor"));
		this.set("git3", Theme.or(this.get("git3")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-30.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("git4", Theme.or(this.get("git4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-60.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("git5", Theme.or(this.get("git5")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-90.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("git6", Theme.or(this.get("git6")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("git7", Theme.or(this.get("git7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		if (Theme.truthy(this.get("darkMode"))) {
			this.set("git0", Theme.lighten(this.get("git0"), 25.0));
			this.set("git1", Theme.lighten(this.get("git1"), 25.0));
			this.set("git2", Theme.lighten(this.get("git2"), 25.0));
			this.set("git3", Theme.lighten(this.get("git3"), 25.0));
			this.set("git4", Theme.lighten(this.get("git4"), 25.0));
			this.set("git5", Theme.lighten(this.get("git5"), 25.0));
			this.set("git6", Theme.lighten(this.get("git6"), 25.0));
			this.set("git7", Theme.lighten(this.get("git7"), 25.0));
		} else {
			this.set("git0", Theme.darken(this.get("git0"), 25.0));
			this.set("git1", Theme.darken(this.get("git1"), 25.0));
			this.set("git2", Theme.darken(this.get("git2"), 25.0));
			this.set("git3", Theme.darken(this.get("git3"), 25.0));
			this.set("git4", Theme.darken(this.get("git4"), 25.0));
			this.set("git5", Theme.darken(this.get("git5"), 25.0));
			this.set("git6", Theme.darken(this.get("git6"), 25.0));
			this.set("git7", Theme.darken(this.get("git7"), 25.0));
		}
		this.set("gitInv0", Theme.or(this.get("gitInv0")) ?? Theme.invert(this.get("git0")));
		this.set("gitInv1", Theme.or(this.get("gitInv1")) ?? Theme.invert(this.get("git1")));
		this.set("gitInv2", Theme.or(this.get("gitInv2")) ?? Theme.invert(this.get("git2")));
		this.set("gitInv3", Theme.or(this.get("gitInv3")) ?? Theme.invert(this.get("git3")));
		this.set("gitInv4", Theme.or(this.get("gitInv4")) ?? Theme.invert(this.get("git4")));
		this.set("gitInv5", Theme.or(this.get("gitInv5")) ?? Theme.invert(this.get("git5")));
		this.set("gitInv6", Theme.or(this.get("gitInv6")) ?? Theme.invert(this.get("git6")));
		this.set("gitInv7", Theme.or(this.get("gitInv7")) ?? Theme.invert(this.get("git7")));
		this.set("branchLabelColor", Theme.or(this.get("branchLabelColor")) ?? (Theme.truthy(this.get("darkMode")) ? Theme.str("black") : this.get("labelTextColor")));
		this.set("gitBranchLabel0", Theme.or(this.get("gitBranchLabel0")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel1", Theme.or(this.get("gitBranchLabel1")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel2", Theme.or(this.get("gitBranchLabel2")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel3", Theme.or(this.get("gitBranchLabel3")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel4", Theme.or(this.get("gitBranchLabel4")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel5", Theme.or(this.get("gitBranchLabel5")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel6", Theme.or(this.get("gitBranchLabel6")) ?? this.get("branchLabelColor"));
		this.set("gitBranchLabel7", Theme.or(this.get("gitBranchLabel7")) ?? this.get("branchLabelColor"));
		this.set("tagLabelColor", Theme.or(this.get("tagLabelColor")) ?? this.get("primaryTextColor"));
		this.set("tagLabelBackground", Theme.or(this.get("tagLabelBackground")) ?? this.get("primaryColor"));
		this.set("tagLabelBorder", Theme.or(this.get("tagBorder")) ?? this.get("primaryBorderColor"));
		this.set("tagLabelFontSize", Theme.or(this.get("tagLabelFontSize")) ?? Theme.str("10px"));
		this.set("commitLabelColor", Theme.or(this.get("commitLabelColor")) ?? this.get("secondaryTextColor"));
		this.set("commitLabelBackground", Theme.or(this.get("commitLabelBackground")) ?? this.get("secondaryColor"));
		this.set("commitLabelFontSize", Theme.or(this.get("commitLabelFontSize")) ?? Theme.str("10px"));
		this.set("emUiFill", Theme.or(this.get("emUiFill")) ?? Theme.str("white"));
		this.set("emUiStroke", Theme.or(this.get("emUiStroke")) ?? Theme.str("#dbdada"));
		this.set("emProcessorFill", Theme.or(this.get("emProcessorFill")) ?? Theme.str("#edb3f6"));
		this.set("emProcessorStroke", Theme.or(this.get("emProcessorStroke")) ?? Theme.str("#b88cbf"));
		this.set("emReadModelFill", Theme.or(this.get("emReadModelFill")) ?? Theme.str("#d3f1a2"));
		this.set("emReadModelStroke", Theme.or(this.get("emReadModelStroke")) ?? Theme.str("#a3b732"));
		this.set("emCommandFill", Theme.or(this.get("emCommandFill")) ?? Theme.str("#bcd6fe"));
		this.set("emCommandStroke", Theme.or(this.get("emCommandStroke")) ?? Theme.str("#679ac3"));
		this.set("emEventFill", Theme.or(this.get("emEventFill")) ?? Theme.str("#ffb778"));
		this.set("emEventStroke", Theme.or(this.get("emEventStroke")) ?? Theme.str("#c19a0f"));
		this.set("emSwimlaneBackgroundOdd", Theme.or(this.get("emSwimlaneBackgroundOdd")) ?? Theme.str("rgb(250,250,250)"));
		this.set("emSwimlaneBackgroundStroke", Theme.or(this.get("emSwimlaneBackgroundStroke")) ?? Theme.str("rgb(240,240,240)"));
		this.set("emArrowhead", Theme.or(this.get("emArrowhead")) ?? this.get("lineColor"));
		this.set("emRelationStroke", Theme.or(this.get("emRelationStroke")) ?? this.get("lineColor"));
		this.set("attributeBackgroundColorOdd", Theme.or(this.get("attributeBackgroundColorOdd")) ?? Theme.str("#ffffff"));
		this.set("attributeBackgroundColorEven", Theme.or(this.get("attributeBackgroundColorEven")) ?? Theme.str("#f2f2f2"));
		this.set("gradientStart", this.get("primaryBorderColor"));
		this.set("gradientStop", this.get("secondaryBorderColor"));
	}

	@override
	void afterCalculate(MermaidValue overrides) {
		if (((overrides.kind == 5) && overrides.entries.containsKey("nodeBorder")) && (!overrides.entries.containsKey("useGradient"))) {
			this.set("useGradient", MermaidValue.false_);
		}
	}
}
