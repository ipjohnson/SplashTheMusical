// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DefaultTheme extends Theme {

	@override
	String get name {
		return "default";
	}

	@override
	void construct() {
		this.set("background", Theme.str("#f4f4f4"));
		this.set("primaryColor", Theme.str("#ECECFF"));
		this.set("secondaryColor", Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("secondaryColor", Theme.str("#ffffde"));
		this.set("tertiaryColor", Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-160.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("primaryBorderColor", Theme.mkBorder(this.get("primaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("secondaryBorderColor", Theme.mkBorder(this.get("secondaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("tertiaryBorderColor", Theme.mkBorder(this.get("tertiaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("primaryTextColor", Theme.invert(this.get("primaryColor")));
		this.set("secondaryTextColor", Theme.invert(this.get("secondaryColor")));
		this.set("tertiaryTextColor", Theme.invert(this.get("tertiaryColor")));
		this.set("lineColor", Theme.invert(this.get("background")));
		this.set("textColor", Theme.invert(this.get("background")));
		this.set("background", Theme.str("white"));
		this.set("mainBkg", Theme.str("#ECECFF"));
		this.set("secondBkg", Theme.str("#ffffde"));
		this.set("lineColor", Theme.str("#333333"));
		this.set("border1", Theme.str("#9370DB"));
		this.set("primaryBorderColor", Theme.mkBorder(this.get("primaryColor"), Theme.truthy(this.get("darkMode"))));
		this.set("border2", Theme.str("#aaaa33"));
		this.set("arrowheadColor", Theme.str("#333333"));
		this.set("fontFamily", Theme.str("\"trebuchet ms\", verdana, arial, sans-serif"));
		this.set("fontSize", Theme.str("16px"));
		this.set("labelBackground", Theme.str("rgba(232,232,232, 0.8)"));
		this.set("textColor", Theme.str("#333"));
		this.set("THEME_COLOR_LIMIT", Theme.num_(12.0));
		this.set("radius", Theme.num_(5.0));
		this.set("strokeWidth", Theme.num_(1.0));
		this.set("nodeBkg", Theme.str("calculated"));
		this.set("nodeBorder", Theme.str("calculated"));
		this.set("clusterBkg", Theme.str("calculated"));
		this.set("clusterBorder", Theme.str("calculated"));
		this.set("defaultLinkColor", Theme.str("calculated"));
		this.set("titleColor", Theme.str("calculated"));
		this.set("edgeLabelBackground", Theme.str("calculated"));
		this.set("actorBorder", Theme.str("calculated"));
		this.set("actorBkg", Theme.str("calculated"));
		this.set("actorTextColor", Theme.str("black"));
		this.set("actorLineColor", Theme.str("calculated"));
		this.set("signalColor", Theme.str("calculated"));
		this.set("signalTextColor", Theme.str("calculated"));
		this.set("labelBoxBkgColor", Theme.str("calculated"));
		this.set("labelBoxBorderColor", Theme.str("calculated"));
		this.set("labelTextColor", Theme.str("calculated"));
		this.set("loopTextColor", Theme.str("calculated"));
		this.set("noteBorderColor", Theme.str("calculated"));
		this.set("noteBkgColor", Theme.str("#fff5ad"));
		this.set("noteTextColor", Theme.str("calculated"));
		this.set("activationBorderColor", Theme.str("#666"));
		this.set("activationBkgColor", Theme.str("#f4f4f4"));
		this.set("sequenceNumberColor", Theme.str("white"));
		this.set("clusterBkg", Theme.str("#FBFBFF"));
		this.set("sectionBkgColor", Theme.str("calculated"));
		this.set("altSectionBkgColor", Theme.str("calculated"));
		this.set("sectionBkgColor2", Theme.str("calculated"));
		this.set("excludeBkgColor", Theme.str("#eeeeee"));
		this.set("taskBorderColor", Theme.str("calculated"));
		this.set("taskBkgColor", Theme.str("calculated"));
		this.set("taskTextLightColor", Theme.str("calculated"));
		this.set("taskTextColor", this.get("taskTextLightColor"));
		this.set("taskTextDarkColor", Theme.str("calculated"));
		this.set("taskTextOutsideColor", this.get("taskTextDarkColor"));
		this.set("taskTextClickableColor", Theme.str("calculated"));
		this.set("activeTaskBorderColor", Theme.str("calculated"));
		this.set("activeTaskBkgColor", Theme.str("calculated"));
		this.set("gridColor", Theme.str("calculated"));
		this.set("doneTaskBkgColor", Theme.str("calculated"));
		this.set("doneTaskBorderColor", Theme.str("calculated"));
		this.set("critBorderColor", Theme.str("calculated"));
		this.set("critBkgColor", Theme.str("calculated"));
		this.set("todayLineColor", Theme.str("calculated"));
		this.set("vertLineColor", Theme.str("calculated"));
		this.set("sectionBkgColor", Theme.rgbaDoubleDoubleDoubleDouble(102.0, 102.0, 255.0, 0.49));
		this.set("altSectionBkgColor", Theme.str("white"));
		this.set("sectionBkgColor2", Theme.str("#fff400"));
		this.set("taskBorderColor", Theme.str("#534fbc"));
		this.set("taskBkgColor", Theme.str("#8a90dd"));
		this.set("taskTextLightColor", Theme.str("white"));
		this.set("taskTextColor", Theme.str("calculated"));
		this.set("taskTextDarkColor", Theme.str("black"));
		this.set("taskTextOutsideColor", Theme.str("calculated"));
		this.set("taskTextClickableColor", Theme.str("#003163"));
		this.set("activeTaskBorderColor", Theme.str("#534fbc"));
		this.set("activeTaskBkgColor", Theme.str("#bfc7ff"));
		this.set("gridColor", Theme.str("lightgrey"));
		this.set("doneTaskBkgColor", Theme.str("lightgrey"));
		this.set("doneTaskBorderColor", Theme.str("grey"));
		this.set("critBorderColor", Theme.str("#ff8888"));
		this.set("critBkgColor", Theme.str("red"));
		this.set("todayLineColor", Theme.str("red"));
		this.set("vertLineColor", Theme.str("navy"));
		this.set("noteFontWeight", Theme.or(this.get("noteFontWeight")) ?? Theme.str("normal"));
		this.set("fontWeight", Theme.or(this.get("fontWeight")) ?? Theme.str("normal"));
		this.set("personBorder", this.get("primaryBorderColor"));
		this.set("personBkg", this.get("mainBkg"));
		this.set("archEdgeColor", Theme.str("calculated"));
		this.set("archEdgeArrowColor", Theme.str("calculated"));
		this.set("archEdgeWidth", Theme.str("3"));
		this.set("archGroupBorderColor", this.get("primaryBorderColor"));
		this.set("archGroupBorderWidth", Theme.str("2px"));
		this.set("rowOdd", Theme.str("calculated"));
		this.set("rowEven", Theme.str("calculated"));
		this.set("labelColor", Theme.str("black"));
		this.set("errorBkgColor", Theme.str("#552222"));
		this.set("errorTextColor", Theme.str("#552222"));
		this.set("useGradient", MermaidValue.false_);
		this.set("gradientStart", this.get("primaryBorderColor"));
		this.set("gradientStop", this.get("secondaryBorderColor"));
		this.set("dropShadow", Theme.str("drop-shadow(1px 2px 2px rgba(185, 185, 185, 1))"));
		this.updateColors();
	}

	@override
	void updateColors() {
		this.set("cScale0", Theme.or(this.get("cScale0")) ?? this.get("primaryColor"));
		this.set("cScale1", Theme.or(this.get("cScale1")) ?? this.get("secondaryColor"));
		this.set("cScale2", Theme.or(this.get("cScale2")) ?? this.get("tertiaryColor"));
		this.set("cScale3", Theme.or(this.get("cScale3")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(30.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale4", Theme.or(this.get("cScale4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale5", Theme.or(this.get("cScale5")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(90.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale6", Theme.or(this.get("cScale6")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale7", Theme.or(this.get("cScale7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(150.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale8", Theme.or(this.get("cScale8")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(210.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale9", Theme.or(this.get("cScale9")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(270.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale10", Theme.or(this.get("cScale10")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(300.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("cScale11", Theme.or(this.get("cScale11")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(330.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set(Theme.key("cScalePeer", 1), Theme.or(this.get(Theme.key("cScalePeer", 1))) ?? Theme.darken(this.get("secondaryColor"), 45.0));
		this.set(Theme.key("cScalePeer", 2), Theme.or(this.get(Theme.key("cScalePeer", 2))) ?? Theme.darken(this.get("tertiaryColor"), 40.0));
		for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
			this.set(Theme.key("cScale", i), Theme.darken(this.get(Theme.key("cScale", i)), 10.0));
			this.set(Theme.key("cScalePeer", i), Theme.or(this.get(Theme.key("cScalePeer", i))) ?? Theme.darken(this.get(Theme.key("cScale", i)), 25.0));
		}
		for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
			this.set(Theme.key("cScaleInv", i), Theme.or(this.get(Theme.key("cScaleInv", i))) ?? Theme.adjust(this.get(Theme.key("cScale", i)), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(180.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		}
		for (int i = 0; i < 5; i++) {
			this.set(Theme.key("surface", i), Theme.or(this.get(Theme.key("surface", i))) ?? Theme.adjust(this.get("mainBkg"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(30.0, 0.0, (-(5 + (i * 5))).toDouble(), 0.0, 0.0, 0.0, 0.0)));
			this.set(Theme.key("surfacePeer", i), Theme.or(this.get(Theme.key("surfacePeer", i))) ?? Theme.adjust(this.get("mainBkg"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(30.0, 0.0, (-(7 + (i * 5))).toDouble(), 0.0, 0.0, 0.0, 0.0)));
		}
		this.set("scaleLabelColor", ((!Theme.strictEquals(this.get("scaleLabelColor"), Theme.str("calculated"))) && Theme.truthy(this.get("scaleLabelColor"))) ? this.get("scaleLabelColor") : this.get("labelTextColor"));
		if (!Theme.strictEquals(this.get("labelTextColor"), Theme.str("calculated"))) {
			this.set("cScaleLabel0", Theme.or(this.get("cScaleLabel0")) ?? Theme.invert(this.get("labelTextColor")));
			this.set("cScaleLabel3", Theme.or(this.get("cScaleLabel3")) ?? Theme.invert(this.get("labelTextColor")));
			for (int i = 0; (i.toDouble()) < Theme.toNumber(this.get("THEME_COLOR_LIMIT")); i++) {
				this.set(Theme.key("cScaleLabel", i), Theme.or(this.get(Theme.key("cScaleLabel", i))) ?? this.get("labelTextColor"));
			}
		}
		this.set("nodeBkg", this.get("mainBkg"));
		this.set("nodeBorder", this.get("border1"));
		this.set("clusterBkg", this.get("secondBkg"));
		this.set("clusterBorder", this.get("border2"));
		this.set("defaultLinkColor", this.get("lineColor"));
		this.set("titleColor", this.get("textColor"));
		this.set("edgeLabelBackground", this.get("labelBackground"));
		this.set("flowContainerStroke", Theme.or(this.get("flowContainerStroke")) ?? this.get("secondaryBorderColor"));
		this.set("actorBorder", this.get("border1"));
		this.set("actorBkg", this.get("mainBkg"));
		this.set("labelBoxBkgColor", this.get("actorBkg"));
		this.set("signalColor", this.get("textColor"));
		this.set("signalTextColor", this.get("textColor"));
		this.set("labelBoxBorderColor", this.get("actorBorder"));
		this.set("labelTextColor", this.get("actorTextColor"));
		this.set("loopTextColor", this.get("actorTextColor"));
		this.set("noteBorderColor", this.get("border2"));
		this.set("noteTextColor", this.get("actorTextColor"));
		this.set("actorLineColor", this.get("actorBorder"));
		this.set("rectBkgColor", Theme.or(this.get("rectBkgColor")) ?? this.get("tertiaryColor"));
		this.set("taskTextColor", this.get("taskTextLightColor"));
		this.set("taskTextOutsideColor", this.get("taskTextDarkColor"));
		this.set("archEdgeColor", this.get("lineColor"));
		this.set("archEdgeArrowColor", this.get("lineColor"));
		this.set("rowOdd", Theme.or(Theme.or(this.get("rowOdd")) ?? Theme.lighten(this.get("primaryColor"), 75.0)) ?? Theme.str("#ffffff"));
		this.set("rowEven", Theme.or(this.get("rowEven")) ?? Theme.lighten(this.get("primaryColor"), 1.0));
		this.set("transitionColor", Theme.or(this.get("transitionColor")) ?? this.get("lineColor"));
		this.set("transitionLabelColor", Theme.or(this.get("transitionLabelColor")) ?? this.get("textColor"));
		this.set("stateLabelColor", Theme.or(Theme.or(this.get("stateLabelColor")) ?? this.get("stateBkg")) ?? this.get("primaryTextColor"));
		this.set("stateBkg", Theme.or(this.get("stateBkg")) ?? this.get("mainBkg"));
		this.set("labelBackgroundColor", Theme.or(this.get("labelBackgroundColor")) ?? this.get("stateBkg"));
		this.set("compositeBackground", Theme.or(Theme.or(this.get("compositeBackground")) ?? this.get("background")) ?? this.get("tertiaryColor"));
		this.set("altBackground", Theme.or(this.get("altBackground")) ?? Theme.str("#f0f0f0"));
		this.set("compositeTitleBackground", Theme.or(this.get("compositeTitleBackground")) ?? this.get("mainBkg"));
		this.set("compositeBorder", Theme.or(this.get("compositeBorder")) ?? this.get("nodeBorder"));
		this.set("innerEndBackground", this.get("nodeBorder"));
		this.set("specialStateColor", this.get("lineColor"));
		this.set("errorBkgColor", Theme.or(this.get("errorBkgColor")) ?? this.get("tertiaryColor"));
		this.set("errorTextColor", Theme.or(this.get("errorTextColor")) ?? this.get("tertiaryTextColor"));
		this.set("transitionColor", Theme.or(this.get("transitionColor")) ?? this.get("lineColor"));
		this.set("classText", this.get("primaryTextColor"));
		this.set("fillType0", this.get("primaryColor"));
		this.set("fillType1", this.get("secondaryColor"));
		this.set("fillType2", Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType3", Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType4", Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType5", Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-64.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType6", Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(128.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("fillType7", Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(128.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie1", Theme.or(this.get("pie1")) ?? this.get("primaryColor"));
		this.set("pie2", Theme.or(this.get("pie2")) ?? this.get("secondaryColor"));
		this.set("pie3", Theme.or(this.get("pie3")) ?? Theme.adjust(this.get("tertiaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -40.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie4", Theme.or(this.get("pie4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie5", Theme.or(this.get("pie5")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie6", Theme.or(this.get("pie6")) ?? Theme.adjust(this.get("tertiaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -20.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie7", Theme.or(this.get("pie7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -20.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie8", Theme.or(this.get("pie8")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-60.0, 0.0, -40.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie9", Theme.or(this.get("pie9")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -40.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie10", Theme.or(this.get("pie10")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -40.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie11", Theme.or(this.get("pie11")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-90.0, 0.0, -40.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("pie12", Theme.or(this.get("pie12")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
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
		this.set("venn3", Theme.nullish(this.get("venn3")) ?? Theme.adjust(this.get("tertiaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, 0.0, -40.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn4", Theme.nullish(this.get("venn4")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn5", Theme.nullish(this.get("venn5")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(-60.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn6", Theme.nullish(this.get("venn6")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(60.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn7", Theme.nullish(this.get("venn7")) ?? Theme.adjust(this.get("primaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("venn8", Theme.nullish(this.get("venn8")) ?? Theme.adjust(this.get("secondaryColor"), KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(120.0, 0.0, -30.0, 0.0, 0.0, 0.0, 0.0)));
		this.set("vennTitleTextColor", Theme.nullish(this.get("vennTitleTextColor")) ?? this.get("titleColor"));
		this.set("vennSetTextColor", Theme.nullish(this.get("vennSetTextColor")) ?? this.get("textColor"));
		this.set("cynefin", Theme.obj(<(String, MermaidValue?)?>[("domainFontSize", Theme.or(Theme.member(this.get("cynefin"), "domainFontSize")) ?? Theme.num_(16.0)), ("itemFontSize", Theme.or(Theme.member(this.get("cynefin"), "itemFontSize")) ?? Theme.num_(12.0)), ("boundaryColor", Theme.or(Theme.member(this.get("cynefin"), "boundaryColor")) ?? this.get("lineColor")), ("boundaryWidth", Theme.or(Theme.member(this.get("cynefin"), "boundaryWidth")) ?? Theme.num_(2.0)), ("cliffColor", Theme.or(Theme.member(this.get("cynefin"), "cliffColor")) ?? Theme.str("#8B0000")), ("cliffWidth", Theme.or(Theme.member(this.get("cynefin"), "cliffWidth")) ?? Theme.num_(4.0)), ("arrowColor", Theme.or(Theme.member(this.get("cynefin"), "arrowColor")) ?? this.get("lineColor")), ("arrowWidth", Theme.or(Theme.member(this.get("cynefin"), "arrowWidth")) ?? Theme.num_(2.0)), ("complexBg", Theme.or(Theme.member(this.get("cynefin"), "complexBg")) ?? Theme.str("#E8F5E9")), ("complicatedBg", Theme.or(Theme.member(this.get("cynefin"), "complicatedBg")) ?? Theme.str("#E3F2FD")), ("chaoticBg", Theme.or(Theme.member(this.get("cynefin"), "chaoticBg")) ?? Theme.str("#FBE9E7")), ("clearBg", Theme.or(Theme.member(this.get("cynefin"), "clearBg")) ?? Theme.str("#FFF8E1")), ("confusionBg", Theme.or(Theme.member(this.get("cynefin"), "confusionBg")) ?? Theme.str("#F3E5F5")), ("textColor", Theme.or(Theme.member(this.get("cynefin"), "textColor")) ?? this.get("textColor")), ("labelColor", Theme.or(Theme.member(this.get("cynefin"), "labelColor")) ?? this.get("primaryTextColor"))], 0, 15));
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
		this.set("radar", Theme.obj(<(String, MermaidValue?)?>[("axisColor", Theme.or(Theme.member(this.get("radar"), "axisColor")) ?? this.get("lineColor")), ("axisStrokeWidth", Theme.or(Theme.member(this.get("radar"), "axisStrokeWidth")) ?? Theme.num_(2.0)), ("axisLabelFontSize", Theme.or(Theme.member(this.get("radar"), "axisLabelFontSize")) ?? Theme.num_(12.0)), ("curveOpacity", Theme.or(Theme.member(this.get("radar"), "curveOpacity")) ?? Theme.num_(0.5)), ("curveStrokeWidth", Theme.or(Theme.member(this.get("radar"), "curveStrokeWidth")) ?? Theme.num_(2.0)), ("graticuleColor", Theme.or(Theme.member(this.get("radar"), "graticuleColor")) ?? Theme.str("#DEDEDE")), ("graticuleStrokeWidth", Theme.or(Theme.member(this.get("radar"), "graticuleStrokeWidth")) ?? Theme.num_(1.0)), ("graticuleOpacity", Theme.or(Theme.member(this.get("radar"), "graticuleOpacity")) ?? Theme.num_(0.3)), ("legendBoxSize", Theme.or(Theme.member(this.get("radar"), "legendBoxSize")) ?? Theme.num_(12.0)), ("legendFontSize", Theme.or(Theme.member(this.get("radar"), "legendFontSize")) ?? Theme.num_(12.0))], 0, 10));
		this.set("wardleyEvolutionColor", Theme.or(this.get("wardleyEvolutionColor")) ?? Theme.str("#dc3545"));
		this.set("wardley", Theme.obj(<(String, MermaidValue?)?>[("backgroundColor", Theme.or(Theme.member(this.get("wardley"), "backgroundColor")) ?? this.get("background")), ("axisColor", Theme.or(Theme.member(this.get("wardley"), "axisColor")) ?? this.get("lineColor")), ("axisTextColor", Theme.or(Theme.member(this.get("wardley"), "axisTextColor")) ?? this.get("primaryTextColor")), ("gridColor", Theme.or(Theme.member(this.get("wardley"), "gridColor")) ?? this.get("gridColor")), ("componentFill", Theme.or(Theme.member(this.get("wardley"), "componentFill")) ?? this.get("background")), ("componentStroke", Theme.or(Theme.member(this.get("wardley"), "componentStroke")) ?? this.get("lineColor")), ("componentLabelColor", Theme.or(Theme.member(this.get("wardley"), "componentLabelColor")) ?? this.get("primaryTextColor")), ("linkStroke", Theme.or(Theme.member(this.get("wardley"), "linkStroke")) ?? this.get("lineColor")), ("evolutionStroke", Theme.or(Theme.member(this.get("wardley"), "evolutionStroke")) ?? this.get("wardleyEvolutionColor")), ("annotationStroke", Theme.or(Theme.member(this.get("wardley"), "annotationStroke")) ?? this.get("lineColor")), ("annotationTextColor", Theme.or(Theme.member(this.get("wardley"), "annotationTextColor")) ?? this.get("primaryTextColor")), ("annotationFill", Theme.or(Theme.member(this.get("wardley"), "annotationFill")) ?? this.get("background"))], 0, 12));
		this.set("xyChart", Theme.obj(<(String, MermaidValue?)?>[("backgroundColor", Theme.or(Theme.member(this.get("xyChart"), "backgroundColor")) ?? this.get("background")), ("titleColor", Theme.or(Theme.member(this.get("xyChart"), "titleColor")) ?? this.get("primaryTextColor")), ("dataLabelColor", Theme.or(Theme.member(this.get("xyChart"), "dataLabelColor")) ?? this.get("primaryTextColor")), ("legendTextColor", Theme.or(Theme.member(this.get("xyChart"), "legendTextColor")) ?? this.get("primaryTextColor")), ("xAxisTitleColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisTitleColor")) ?? this.get("primaryTextColor")), ("xAxisLabelColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisLabelColor")) ?? this.get("primaryTextColor")), ("xAxisTickColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisTickColor")) ?? this.get("primaryTextColor")), ("xAxisLineColor", Theme.or(Theme.member(this.get("xyChart"), "xAxisLineColor")) ?? this.get("primaryTextColor")), ("yAxisTitleColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisTitleColor")) ?? this.get("primaryTextColor")), ("yAxisLabelColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisLabelColor")) ?? this.get("primaryTextColor")), ("yAxisTickColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisTickColor")) ?? this.get("primaryTextColor")), ("yAxisLineColor", Theme.or(Theme.member(this.get("xyChart"), "yAxisLineColor")) ?? this.get("primaryTextColor")), ("plotColorPalette", Theme.or(Theme.member(this.get("xyChart"), "plotColorPalette")) ?? Theme.str("#ECECFF,#8493A6,#FFC3A0,#DCDDE1,#B8E994,#D1A36F,#C3CDE6,#FFB6C1,#496078,#F8F3E3"))], 0, 13));
		this.set("requirementBackground", Theme.or(this.get("requirementBackground")) ?? this.get("primaryColor"));
		this.set("requirementBorderColor", Theme.or(this.get("requirementBorderColor")) ?? this.get("primaryBorderColor"));
		this.set("requirementBorderSize", Theme.or(this.get("requirementBorderSize")) ?? Theme.str("1"));
		this.set("requirementTextColor", Theme.or(this.get("requirementTextColor")) ?? this.get("primaryTextColor"));
		this.set("relationColor", Theme.or(this.get("relationColor")) ?? this.get("lineColor"));
		this.set("relationLabelBackground", Theme.or(this.get("relationLabelBackground")) ?? this.get("labelBackground"));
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
		this.set("gitInv0", Theme.or(this.get("gitInv0")) ?? Theme.darken(Theme.invert(this.get("git0")), 25.0));
		this.set("gitInv1", Theme.or(this.get("gitInv1")) ?? Theme.invert(this.get("git1")));
		this.set("gitInv2", Theme.or(this.get("gitInv2")) ?? Theme.invert(this.get("git2")));
		this.set("gitInv3", Theme.or(this.get("gitInv3")) ?? Theme.invert(this.get("git3")));
		this.set("gitInv4", Theme.or(this.get("gitInv4")) ?? Theme.invert(this.get("git4")));
		this.set("gitInv5", Theme.or(this.get("gitInv5")) ?? Theme.invert(this.get("git5")));
		this.set("gitInv6", Theme.or(this.get("gitInv6")) ?? Theme.invert(this.get("git6")));
		this.set("gitInv7", Theme.or(this.get("gitInv7")) ?? Theme.invert(this.get("git7")));
		this.set("gitBranchLabel0", Theme.or(this.get("gitBranchLabel0")) ?? Theme.invert(this.get("labelTextColor")));
		this.set("gitBranchLabel1", Theme.or(this.get("gitBranchLabel1")) ?? this.get("labelTextColor"));
		this.set("gitBranchLabel2", Theme.or(this.get("gitBranchLabel2")) ?? this.get("labelTextColor"));
		this.set("gitBranchLabel3", Theme.or(this.get("gitBranchLabel3")) ?? Theme.invert(this.get("labelTextColor")));
		this.set("gitBranchLabel4", Theme.or(this.get("gitBranchLabel4")) ?? this.get("labelTextColor"));
		this.set("gitBranchLabel5", Theme.or(this.get("gitBranchLabel5")) ?? this.get("labelTextColor"));
		this.set("gitBranchLabel6", Theme.or(this.get("gitBranchLabel6")) ?? this.get("labelTextColor"));
		this.set("gitBranchLabel7", Theme.or(this.get("gitBranchLabel7")) ?? this.get("labelTextColor"));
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
	}

	@override
	void beforeCalculate() {
		List<String> t21765_l = List.of(this.names);
		int t21766_n = t21765_l.length;
		for (int t21767_i = 0; t21767_i < t21766_n; t21767_i++) {
			String name = t21765_l[t21767_i];
			{
				if (Theme.strictEquals(this.get(name), Theme.str("calculated"))) {
					this.set(name, null);
				}
			}
		}
	}
}
