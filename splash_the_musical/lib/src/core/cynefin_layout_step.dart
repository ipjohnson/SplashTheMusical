// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CynefinLayoutStep {
	static const double ItemHeight = 26.0;
	static const int MaxConfusionItems = 3;
	static final Int32List QuadrantDomains = Int32List.fromList([0, 1, 3, 2]);
	static final Int32List AllDomains = Int32List.fromList(<int>[...CynefinLayoutStep.QuadrantDomains, 4]);

	static CynefinLayout run(CynefinDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		CynefinDiagramConfig cynefin = config.cynefin;
		double width = cynefin.width ?? 800.0;
		double height = cynefin.height ?? 600.0;
		double padding = cynefin.padding ?? 40.0;
		bool show_ = cynefin.showDomainDescriptions ?? true;
		double amplitude = cynefin.boundaryAmplitude ?? 8.0;
		double totalWidth = width + (padding * 2.0);
		double totalHeight = height + (padding * 2.0);
		MermaidValue? theme = CynefinStyles.variables(config);
		String family = CynefinLayoutStep.fontFamily(config);
		double itemFontSize = CynefinStyles.fontSize(CynefinStyles.text((theme == null) ? null : theme!.getItem("itemFontSize")));
		double seed = CynefinBoundaries.resolveSeed(cynefin.seed, context.svgId);
		List<CynefinRect?> quadrants = List<CynefinRect?>.filled(CynefinLayoutStep.QuadrantDomains.length, null);
		List<CynefinText> labels = <CynefinText>[];
		int t8371_c = show_ ? 9 : 0;
		List<CynefinText> subtitles = <CynefinText>[];
		for (int i = 0; i < CynefinLayoutStep.QuadrantDomains.length; i++) {
			int domain = CynefinLayoutStep.QuadrantDomains[i];
			(double, double, double, double, double, double) t8372_t = CynefinLayoutStep.place(domain, width, height);
			double box_1 = t8372_t.$1;
			double box_2 = t8372_t.$2;
			double box_3 = t8372_t.$3;
			double box_4 = t8372_t.$4;
			double box_5 = t8372_t.$5;
			double box_6 = t8372_t.$6;
			quadrants[i] = CynefinRect.ofDoubleDoubleDoubleDoubleString(box_3, box_4, box_5, box_6, CynefinLayoutStep.background(theme, domain));
			labels.add(CynefinText.ofStringDoubleDoubleString(CynefinLayoutStep.domainLabel(domain), box_1, show_ ? (box_2 - 30.0) : box_2, CynefinAnimation.domainId(domain)));
		}
		labels.add(CynefinText.ofStringDoubleDoubleString("Confusion", width / 2.0, show_ ? ((height / 2.0) - 10.0) : (height / 2.0), CynefinAnimation.domainId(4)));
		if (show_) {
			Int32List t8373_a = CynefinLayoutStep.QuadrantDomains;
			int t8374_o = 0;
			int t8375_n = CynefinLayoutStep.QuadrantDomains.length;
			for (int t8376_i = 0; t8376_i < t8375_n; t8376_i++) {
				int domain = t8373_a[t8374_o + t8376_i];
				{
					(double, double, double, double, double, double) t8377_t = CynefinLayoutStep.place(domain, width, height);
					double box_1 = t8377_t.$1;
					double box_2 = t8377_t.$2;
					double box_3 = t8377_t.$3;
					double box_4 = t8377_t.$4;
					double box_5 = t8377_t.$5;
					double box_6 = t8377_t.$6;
					(String, String) t8378_t = CynefinLayoutStep.meta(domain);
					String? model = t8378_t.$1;
					String? practice = t8378_t.$2;
					subtitles.add(CynefinText.ofStringDoubleDoubleString(model!, box_1, box_2 - 10.0, CynefinAnimation.domainId(domain)));
					subtitles.add(CynefinText.ofStringDoubleDoubleString(practice!, box_1, box_2 + 5.0, CynefinAnimation.domainId(domain)));
				}
			}
			subtitles.add(CynefinText.ofStringDoubleDoubleString("Disorder", width / 2.0, (height / 2.0) + 8.0, CynefinAnimation.domainId(4)));
		}
		List<CynefinDomainBlock> domains = CynefinLayoutStep.domains(document);
		Map<int, List<(String, String)>> owners = <int, List<(String, String)>>{};
		List<(int, List<(String, String)>, String?)> t8379_l = CynefinAnimation.items(document);
		int t8380_n = t8379_l.length;
		for (int t8381_i = 0; t8381_i < t8380_n; t8381_i++) {
			(int, List<(String, String)>, String?) t8382_e = t8379_l[t8381_i];
			int domain = t8382_e.$1;
			List<(String, String)> blockItems = t8382_e.$2;
			{
				dictionaryAdd(owners, domain, blockItems!);
			}
		}
		List<CynefinItemDrawing> items = <CynefinItemDrawing>[];
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(family, itemFontSize, 400, 0);
		Int32List t8383_a = CynefinLayoutStep.AllDomains;
		int t8384_o = 0;
		int t8385_n = CynefinLayoutStep.AllDomains.length;
		for (int t8386_i = 0; t8386_i < t8385_n; t8386_i++) {
			int domain = t8383_a[t8384_o + t8386_i];
			{
				context.checkpoint.check(0, 0);
				CynefinDomainBlock? block = ListMembers.find<CynefinDomainBlock>(domains, (CynefinDomainBlock d) => d.domain == domain);
				if ((block == null) || (block!.items.length == 0)) {
					continue;
				}
				(double, double, double, double, double, double) t8387_t = CynefinLayoutStep.place(domain, width, height);
				double box_1 = t8387_t.$1;
				double box_2 = t8387_t.$2;
				double box_3 = t8387_t.$3;
				double box_4 = t8387_t.$4;
				double box_5 = t8387_t.$5;
				double box_6 = t8387_t.$6;
				bool isConfusion = domain == 4;
				int shown = isConfusion ? math.min(block!.items.length, 3) : block!.items.length;
				int overflowCount = block!.items.length - shown;
				double startY = isConfusion ? (box_2 + ((show_ ? 22 : 14).toDouble())) : (box_2 + ((show_ ? 25 : 15).toDouble()));
				String? fill = CynefinLayoutStep.background(theme, domain);
				for (int i = 0; i < shown; i++) {
					String label = block!.items[i];
					CynefinItemDrawing t8388_new = CynefinLayoutStep.badge(context.textMeasurer, font, domain, CynefinLayoutStep.encoded(label), EntityCodes.decodeCharSpan(chars(label), 0, label.length), box_1, startY + ((i.toDouble()) * 30.0), fill, false).copy();
					t8388_new.owner = (dictionaryGet<int, List<(String, String)>>(owners, domain))[i].$1;
					items.add(t8388_new);
				}
				if (overflowCount > 0) {
					String overflow = CynefinLayoutStep.overflowText(overflowCount);
					CynefinItemDrawing t8389_new = CynefinLayoutStep.badge(context.textMeasurer, font, domain, overflow, overflow, box_1, startY + ((shown.toDouble()) * 30.0), fill, true).copy();
					t8389_new.owner = "confusion/more";
					items.add(t8389_new);
				}
			}
		}
		List<CynefinArrow> arrows = <CynefinArrow>[];
		List<CynefinTransition> t8390_l = document.transitions;
		int t8391_n = t8390_l.length;
		for (int t8392_i = 0; t8392_i < t8391_n; t8392_i++) {
			CynefinTransition transition = t8390_l[t8392_i];
			{
				if (transition.from == transition.to) {
					continue;
				}
				(double, double, double, double, double, double) t8393_t = CynefinLayoutStep.place(transition.from, width, height);
				double from_1 = t8393_t.$1;
				double from_2 = t8393_t.$2;
				double from_3 = t8393_t.$3;
				double from_4 = t8393_t.$4;
				double from_5 = t8393_t.$5;
				double from_6 = t8393_t.$6;
				(double, double, double, double, double, double) t8394_t = CynefinLayoutStep.place(transition.to, width, height);
				double to_1 = t8394_t.$1;
				double to_2 = t8394_t.$2;
				double to_3 = t8394_t.$3;
				double to_4 = t8394_t.$4;
				double to_5 = t8394_t.$5;
				double to_6 = t8394_t.$6;
				double x1 = from_1;
				double y1 = from_2;
				double x2 = to_1;
				double y2 = to_2;
				double mx = (x1 + x2) / 2.0;
				double my = (y1 + y2) / 2.0;
				double dx = x2 - x1;
				double dy = y2 - y1;
				double len = math.sqrt((dx * dx) + (dy * dy));
				double offsetAmount = len * 0.15;
				double nx = (-dy) / len;
				double ny = dx / len;
				String? label = ((transition.label ?? "").isEmpty) ? null : EntityCodes.decodeCharSpan(chars(transition.label!), 0, transition.label!.length);
				CynefinArrow t8395_new = CynefinArrow(transition.from, transition.to, x1, y1, mx + (nx * offsetAmount), my + (ny * offsetAmount), x2, y2, label);
				t8395_new.owner = CynefinAnimation.transitionId(arrows.length + 1);
				arrows.add(t8395_new);
			}
		}
		String title = CynefinLayoutStep.title(document);
		double domainFontSize = CynefinStyles.fontSize(CynefinStyles.text((theme == null) ? null : theme!.getItem("domainFontSize")));
		double labelFontSize = CynefinStyles.fontSize(CynefinStyles.minus((theme == null) ? null : theme!.getItem("itemFontSize"), 1.0));
		String? accTitle = null;
		String? accDescription = null;
		CynefinLayout t8396_new = CynefinLayout(totalWidth, (cynefin.useMaxWidth ?? true) ? null : totalHeight, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, totalWidth, totalHeight));
		t8396_new.padding = padding;
		t8396_new.accessibilityTitle = (((accTitle = document.accessibilityTitle) != null) && (accTitle!.length > 0)) ? accTitle! : null;
		t8396_new.accessibilityDescription = (((accDescription = document.accessibilityDescription) != null) && (accDescription!.length > 0)) ? accDescription! : null;
		t8396_new.quadrants = quadrants.cast<CynefinRect>();
		t8396_new.boundaries = <CynefinCurve>[CynefinBoundaries.foldPath(width, height, seed, amplitude), CynefinBoundaries.horizontalBoundary(width, height, seed + 100.0, amplitude)];
		t8396_new.cliff = CynefinBoundaries.cliffPath(width, height);
		t8396_new.confusion = CynefinEllipse.ofDoubleDoubleDoubleDoubleString(width / 2.0, height / 2.0, width * 0.15, height * 0.15, CynefinLayoutStep.background(theme, 4));
		t8396_new.domainLabels = labels;
		t8396_new.subtitles = subtitles;
		t8396_new.items = items;
		t8396_new.arrows = arrows;
		t8396_new.markerId = "cynefin-arrow-${context.svgId}";
		t8396_new.title = (title.length > 0) ? (CynefinText.ofStringDoubleDoubleString(title, width / 2.0, (-padding) / 2.0, null)) : null;
		t8396_new.domainFontSize = domainFontSize;
		t8396_new.itemFontSize = itemFontSize;
		t8396_new.labelFontSize = labelFontSize;
		t8396_new.titleFontSize = CynefinStyles.fontSize(CynefinStyles.plus((theme == null) ? null : theme!.getItem("domainFontSize"), 2.0));
		t8396_new.fontFamily = family;
		t8396_new.domainExtents = CynefinLayoutStep.extents(context.textMeasurer, labels, FontSpec.ofStringDoubleIntFontStyle(family, domainFontSize, 700, 0), subtitles, FontSpec.ofStringDoubleIntFontStyle(family, labelFontSize, 400, 1));
		return t8396_new;
	}

	static String overflowText(int count) {
		return "+${JsNumber.toString_(count.toDouble())} more";
	}

	static Map<String, ShapeBounds> extents(ITextMeasurer measurer, List<CynefinText> labels, FontSpec labelFont, List<CynefinText> subtitles, FontSpec subtitleFont) {
		Map<String, ShapeBounds> extents = <String, ShapeBounds>{};
		CynefinLayoutStep.addExtents(extents, measurer, labels, labelFont);
		CynefinLayoutStep.addExtents(extents, measurer, subtitles, subtitleFont);
		return extents;
	}

	static void addExtents(Map<String, ShapeBounds> extents, ITextMeasurer measurer, List<CynefinText> texts, FontSpec font) {
		List<CynefinText> t8401_l = texts;
		int t8402_n = t8401_l.length;
		for (int t8403_i = 0; t8403_i < t8402_n; t8403_i++) {
			CynefinText text = t8401_l[t8403_i];
			{
				double width = measurer.measure(chars(text.text), 0, text.text.length, font).width;
				ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(text.x - (width / 2.0), text.y - (font.size / 2.0), text.x + (width / 2.0), text.y + (font.size / 2.0));
				List<ShapeBounds?> known = List<ShapeBounds?>.filled(1, null);
				extents[text.owner!] = (dictionaryTryGetValue<String, ShapeBounds>(extents, text.owner!, known, ShapeBounds())) ? known[0]!.union(box) : box;
			}
		}
	}

	static List<CynefinDomainBlock> domains(CynefinDocument document) {
		List<CynefinDomainBlock> domains = <CynefinDomainBlock>[];
		List<CynefinDomainBlock> t8404_l = document.domains;
		int t8405_n = t8404_l.length;
		for (int t8406_i = 0; t8406_i < t8405_n; t8406_i++) {
			CynefinDomainBlock block = t8404_l[t8406_i];
			{
				int at = domains.indexWhere((CynefinDomainBlock d) => d.domain == block.domain);
				if (at < 0) {
					domains.add(block);
				} else {
					domains[at] = block;
				}
			}
		}
		return domains;
	}

	static String title(CynefinDocument document) {
		String? title = (!((document.diagramTitle ?? "").isEmpty)) ? document.diagramTitle! : document.title;
		String t8408_c;
		if ((title ?? "").isEmpty) {
			t8408_c = "";
		} else {
			Uint16List t8407_a = chars(FlowchartLabels.sanitizedString(title!));
			t8408_c = EntityCodes.decodeCharSpan(t8407_a, 0, t8407_a.length);
		}
		return t8408_c;
	}

	static String domainLabel(int domain) {
		return (domain == 0) ? "Complex" : ((domain == 1) ? "Complicated" : ((domain == 2) ? "Clear" : ((domain == 3) ? "Chaotic" : "Confusion")));
	}

	static (String, String) meta(int domain) {
		return (domain == 0) ? ("Probe \u2192 Sense \u2192 Respond", "Emergent Practices") : ((domain == 1) ? ("Sense \u2192 Analyse \u2192 Respond", "Good Practices") : ((domain == 2) ? ("Sense \u2192 Categorise \u2192 Respond", "Best Practices") : ((domain == 3) ? ("Act \u2192 Sense \u2192 Respond", "Novel Practices") : ("", "Disorder"))));
	}

	static (double, double, double, double, double, double) place(int domain, double width, double height) {
		double hw = width / 2.0;
		double hh = height / 2.0;
		return (domain == 0) ? (hw / 2.0, hh / 2.0, 0.0, 0.0, hw, hh) : ((domain == 1) ? (hw + (hw / 2.0), hh / 2.0, hw, 0.0, hw, hh) : ((domain == 3) ? (hw / 2.0, hh + (hh / 2.0), 0.0, hh, hw, hh) : ((domain == 2) ? (hw + (hw / 2.0), hh + (hh / 2.0), hw, hh, hw, hh) : (hw, hh, hw * 0.7, hh * 0.7, hw * 0.6, hh * 0.6))));
	}

	static String? background(MermaidValue? theme, int domain) {
		return CynefinStyles.paint(theme, "${CynefinLexer.name(domain)}Bg");
	}

	static CynefinItemDrawing badge(ITextMeasurer measurer, FontSpec font, int domain, String measured, String shown, double cx, double y, String? fill, bool overflow) {
		String collapsed = PieLayoutStep.collapse(measured);
		double bboxWidth = (collapsed.length == 0) ? 0.0 : (floatRound(measurer.measure(chars(collapsed), 0, collapsed.length, font).width));
		double measuredWidth = (bboxWidth > 0.0) ? bboxWidth : ((measured.length * 7).toDouble());
		double badgeWidth = measuredWidth + 20.0;
		return CynefinItemDrawing(domain, shown, cx - (badgeWidth / 2.0), y, badgeWidth, fill, overflow);
	}

	static String encoded(String text) {
		if (!text.contains(String.fromCharCode(35))) {
			return text;
		}
		int t8411_b = text.length + 8;
		StringBuffer builder = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int end = i + 1;
			while (((text.codeUnitAt(i) == 35) && (end < text.length)) && CynefinLayoutStep.isWord(text.codeUnitAt(end))) {
				end++;
			}
			if ((((text.codeUnitAt(i) != 35) || (end == (i + 1))) || (end >= text.length)) || (text.codeUnitAt(end) != 59)) {
				(builder..writeCharCode(text.codeUnitAt(i)));
				i++;
				continue;
			}
			Uint16List inner_a = chars(text);
			int inner_o = i + 1;
			int inner_n = (end - i) - 1;
			(((((builder..write((CynefinLayoutStep.isInteger(inner_a, inner_o, inner_n) ? "\ufb02\u00b0\u00b0" : "\ufb02\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
			i = end + 1;
		}
		return builder.toString();
	}

	static bool isWord(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static bool isInteger(Uint16List text_a, int text_o, int text_n) {
		Uint16List t8412_a = text_a;
		int t8413_o = text_o;
		int t8414_n = text_n;
		for (int t8415_i = 0; t8415_i < t8414_n; t8415_i++) {
			int c = t8412_a[t8413_o + t8415_i];
			{
				if (!CharIsAscii.isAsciiDigit(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static String fontFamily(MermaidConfig config) {
		MermaidValue? variables = null;
		MermaidValue? font = null;
		return StringTrim.trimEndStringChar(((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((font = variables!.getItem("fontFamily")) != null) && (font!.kind == 3))) ? font!.string : (config.fontFamily ?? ""), 59);
	}
}
