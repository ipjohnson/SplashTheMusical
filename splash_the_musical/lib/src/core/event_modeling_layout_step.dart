// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EventModelingLayoutStep {
	static const double SwimlaneMinHeight = 70.0;
	static const double SwimlanePadding = 15.0;
	static const double SwimlaneGap = 10.0;
	static const double BoxPadding = 10.0;
	static const double BoxOverlap = 90.0;
	static const double BoxMinWidth = 80.0;
	static const double BoxMaxWidth = 450.0;
	static const double BoxMinHeight = 80.0;
	static const double BoxMaxHeight = 750.0;
	static const double ContentStartX = 250.0;
	static const double TextMaxWidth = 430.0;
	static const double BoxTextPadding = 10.0;
	static const String MeasureFamily = "\"trebuchet ms\", verdana, arial, sans-serif";
	static const double FontSize = 16.0;
	static const double LineHeight = 18.0;
	static const double CodeMaxWidth = 430.0;

	static EventModelingLayout run(EventModelingDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		if (EventModelingText.refuses(document)) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "svg element not in render tree", 0, 0));
		}
		MermaidConfig config = context.config;
		ITextMeasurer measurer = context.textMeasurer;
		Checkpoint checkpoint = context.checkpoint;
		EventModelingState state = EventModelingState.of(document);
		List<EventModelingFrame> frames = document.frames;
		FontSpec measureFont = FontSpec.ofStringDoubleIntFontStyle("\"trebuchet ms\", verdana, arial, sans-serif", 16.0, 700, 0);
		String drawFamily = EventModelingLayoutStep.fontFamily(config);
		Map<int, EventModelingLayoutStepLane> lanes = <int, EventModelingLayoutStepLane>{};
		List<EventModelingLayoutStepPlaced> boxes = <EventModelingLayoutStepPlaced>[];
		EventModelingLayoutStepLane? previousLane = null;
		double maxR = 0.0;
		for (int i = 0; i < frames.length; i++) {
			checkpoint.check(0, 0);
			EventModelingFrame frame = frames[i];
			(String, double, double) t9141_t = EventModelingLayoutStep.textProps(document, frame, config, measurer, measureFont, checkpoint);
			String text_1 = t9141_t.$1;
			double text_2 = t9141_t.$2;
			double text_3 = t9141_t.$3;
			int laneIndex = state.boxLanes[i];
			List<EventModelingLayoutStepLane?> lane = List<EventModelingLayoutStepLane?>.filled(1, null);
			if (!(dictionaryTryGetValue<int, EventModelingLayoutStepLane>(lanes, laneIndex, lane, null))) {
				lane[0] = EventModelingLayoutStepLane(laneIndex, ListMembers.find<EventModelingLane>(state.lanes, (EventModelingLane l) => l.index == laneIndex)!.label);
			}
			double width = math.max(80.0, math.min(450.0, text_2 + 20.0)) + 20.0;
			double height = math.max(80.0, math.min(750.0, text_3 + 20.0)) + 20.0;
			double x = (previousLane == null) ? 250.0 : (((previousLane!.index == lane[0]!.index) && (lane[0]!.r != 0.0)) ? (lane[0]!.r + 10.0) : ((boxes.length == 0) ? 250.0 : ((boxes[boxes.length - 1].r - 90.0) + 10.0)));
			double r = (x + width) + 10.0;
			maxR = r;
			for (final EventModelingLayoutStepLane other in lanes.values) {
				{
					maxR = math.max(maxR, other.r);
				}
			}
			lane[0]!.r = x + width;
			lane[0]!.maxHeight = math.max(lane[0]!.maxHeight, height);
			lane[0]!.height = math.max(70.0, lane[0]!.maxHeight) + 30.0;
			lanes[laneIndex] = lane[0]!;
			boxes.add(EventModelingLayoutStepPlaced(i, x, r, width, height, lane[0]!, text_1));
			previousLane = lane[0]!;
		}
		List<EventModelingLayoutStepLane> sorted = List.of(<EventModelingLayoutStepLane>[...(lanes.values)]);
		sorted.sort((EventModelingLayoutStepLane a, EventModelingLayoutStepLane b) => a.index.compareTo(b.index));
		double laneY = 0.0;
		List<EventModelingLayoutStepLane> t9142_l = sorted;
		int t9143_n = t9142_l.length;
		for (int t9144_i = 0; t9144_i < t9143_n; t9144_i++) {
			EventModelingLayoutStepLane lane = t9142_l[t9144_i];
			{
				lane.y = laneY;
				laneY += lane.height + 10.0;
			}
		}
		double laneWidth = maxR + 15.0;
		EventModelingLayoutStepBounds bounds = EventModelingLayoutStepBounds();
		FontSpec laneFont = FontSpec.ofStringDoubleIntFontStyle(drawFamily, 16.0, 700, 0);
		List<EventModelingLaneDrawing> laneDrawings = <EventModelingLaneDrawing>[];
		List<EventModelingLayoutStepLane> t9145_l = sorted;
		int t9146_n = t9145_l.length;
		for (int t9147_i = 0; t9147_i < t9146_n; t9147_i++) {
			EventModelingLayoutStepLane lane = t9145_l[t9147_i];
			{
				laneDrawings.add(EventModelingLaneDrawing(lane.index, lane.label, lane.y, lane.height));
				bounds.add(0.0, lane.y, laneWidth, lane.height);
				TextMetrics metrics = measurer.measure(chars(lane.label), 0, lane.label.length, laneFont);
				bounds.add(30.0, (lane.y + 30.0) - metrics.ascent, metrics.width, metrics.ascent + metrics.descent);
			}
		}
		MermaidValue? theme = config.themeVariables;
		List<EventModelingBoxDrawing> boxDrawings = <EventModelingBoxDrawing>[];
		List<EventModelingLayoutStepPlaced> t9148_l = boxes;
		int t9149_n = t9148_l.length;
		for (int t9150_i = 0; t9150_i < t9149_n; t9150_i++) {
			EventModelingLayoutStepPlaced box = t9148_l[t9150_i];
			{
				checkpoint.check(0, 0);
				double y = box.lane.y + 15.0;
				(String?, String?) t9151_t = EventModelingLayoutStep.colours(theme, frames[box.index].entityType);
				String? fill = t9151_t.$1;
				String? stroke = t9151_t.$2;
				List<EventModelingTextLine> lines = EventModelingLayoutStep.lines(box.html, box.x + 10.0, y + 10.0, box.width - 20.0, box.height - 20.0, measurer, drawFamily);
				boxDrawings.add(EventModelingBoxDrawing(box.index, frames[box.index].name, box.x, y, box.width, box.height, fill, stroke, lines));
				bounds.add(box.x, y, box.width, box.height);
			}
		}
		List<EventModelingRelationDrawing> relations = <EventModelingRelationDrawing>[];
		List<EventModelingRelation> t9152_l = state.relations;
		int t9153_n = t9152_l.length;
		for (int t9154_i = 0; t9154_i < t9153_n; t9154_i++) {
			EventModelingRelation relation = t9152_l[t9154_i];
			{
				EventModelingBoxDrawing source = boxDrawings[relation.source];
				EventModelingBoxDrawing target = boxDrawings[relation.target];
				double sourceX = source.x + ((source.width * 2.0) / 3.0);
				double targetX = target.x + (target.width / 3.0);
				(double, double) t9155_t = (source.y > target.y) ? (source.y, target.y + target.height) : (source.y + source.height, target.y);
				double sourceY = t9155_t.$1;
				double targetY = t9155_t.$2;
				relations.add(EventModelingRelationDrawing.ofIntIntDoubleDoubleDoubleDouble(relation.source, relation.target, sourceX, sourceY, targetX, targetY));
				bounds.add(math.min(sourceX, targetX), math.min(sourceY, targetY), (targetX - sourceX).abs(), (targetY - sourceY).abs());
			}
		}
		double padding = config.eventmodeling.padding ?? 30.0;
		(double, double, double, double) t9156_t = bounds.box();
		double minX = t9156_t.$1;
		double minY = t9156_t.$2;
		double drawnWidth = t9156_t.$3;
		double drawnHeight = t9156_t.$4;
		double svgWidth = drawnWidth + (padding * 2.0);
		double svgHeight = drawnHeight + (padding * 2.0);
		EventModelingLayout t9157_new = EventModelingLayout(svgWidth, (config.eventmodeling.useMaxWidth ?? true) ? null : svgHeight);
		t9157_new.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(minX - padding, minY - padding, svgWidth, svgHeight);
		t9157_new.lanes = laneDrawings;
		t9157_new.laneWidth = laneWidth;
		t9157_new.boxes = boxDrawings;
		t9157_new.relations = relations;
		t9157_new.markerId = "em-arrowhead-${context.svgId}";
		t9157_new.arrowheadFill = EventModelingLayoutStep.paint(theme, "emArrowhead") ?? "#000000";
		t9157_new.relationStroke = EventModelingLayoutStep.paint(theme, "emRelationStroke") ?? "#000";
		t9157_new.laneFill = EventModelingLayoutStep.paint(theme, "emSwimlaneBackgroundOdd") ?? "rgb(250,250,250)";
		t9157_new.laneStroke = EventModelingLayoutStep.paint(theme, "emSwimlaneBackgroundStroke") ?? "rgb(240,240,240)";
		return t9157_new;
	}

	static (String, double, double) textProps(EventModelingDocument document, EventModelingFrame frame, MermaidConfig config, ITextMeasurer measurer, FontSpec font, Checkpoint checkpoint) {
		String name = EventModelingLayoutStep.sanitizeText(EventModelingLayoutStep.extractName(frame.entityIdentifier), config);
		String content = "<b>${MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(name, 430.0, font, measurer, checkpoint, "<br/>")}</b>";
		String? toHtml = null;
		String? inline = null;
		if (((inline = frame.dataInline) != null) && (inline!.length > 0)) {
			String text = EventModelingLayoutStep.encoded(inline!);
			text = EventModelingLayoutStep.jsSubstring(text, text.indexOf(String.fromCharCode(123)) + 1, text.length);
			text = EventModelingLayoutStep.jsSubstring(text, 0, text.lastIndexOf(String.fromCharCode(125)) - 1);
			toHtml = EventModelingLayoutStep.data(text, config, measurer, font, checkpoint);
		}
		String? reference = null;
		EventModelingData? data = null;
		if (((reference = frame.dataReference) != null) && ((data = ListMembers.find<EventModelingData>(document.data, (EventModelingData d) => d.name == reference!)) != null)) {
			String text = EventModelingLayoutStep.encoded(data!.block);
			text = EventModelingLayoutStep.jsSubstring(text, text.indexOf("{\n") + 2, text.length);
			text = EventModelingLayoutStep.jsSubstring(text, 0, text.lastIndexOf(String.fromCharCode(125)) - 1);
			toHtml = "${EventModelingLayoutStep.data(text, config, measurer, font, checkpoint)}<br/>";
		}
		if (toHtml != null) {
			content = "${content}${"<br/><br/><code style=\"text-align: left; display: block;max-width:430px\">${toHtml!}</code>"}";
		}
		TextDimensions dimensions = MermaidText.calculateTextDimensions(chars(content), 0, content.length, font, measurer);
		String t9163_c;
		if (toHtml == null) {
			t9163_c = content;
		} else {
			int t9162_s = content.indexOf("<br/><br/><code");
			t9163_c = "${content.substring(0, t9162_s)}\n${toHtml!}";
		}
		String html = t9163_c;
		return (html, (toHtml == null) ? dimensions.width : (dimensions.width / 3.0), dimensions.height);
	}

	static String data(String text, MermaidConfig config, ITextMeasurer measurer, FontSpec font, Checkpoint checkpoint) {
		text = EventModelingLayoutStep.sanitizeText(text, config);
		text = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(text, 430.0, font, measurer, checkpoint, "<br/>");
		return StringReplace.replaceStringStringString(text, " ", "&nbsp;");
	}

	static List<EventModelingTextLine> lines(String html, double x, double y, double width, double height, ITextMeasurer measurer, String family) {
		FontSpec bold = FontSpec.ofStringDoubleIntFontStyle(family, 16.0, 700, 0);
		FontSpec regular = FontSpec.ofStringDoubleIntFontStyle(family, 16.0, 400, 0);
		int split = html.indexOf(String.fromCharCode(10));
		String nameHtml = (split < 0) ? html : html.substring(0, split);
		List<String> names = <String>[];
		MermaidTextLineEnumerator t9164_e = MermaidText.splitBreaks(chars(nameHtml), 3, nameHtml.length - 7).getEnumerator();
		while (t9164_e.moveNext()) {
			Uint16List line_a = t9164_e.current_a;
			int line_o = t9164_e.current_o;
			int line_n = t9164_e.current_n;
			{
				names.add(EventModelingLayoutStep.shown(line_a, line_o, line_n));
			}
		}
		double minContent = 0.0;
		List<String> t9165_l = names;
		int t9166_n = t9165_l.length;
		for (int t9167_i = 0; t9167_i < t9166_n; t9167_i++) {
			String name = t9165_l[t9167_i];
			{
				minContent = math.max(minContent, EventModelingLayoutStep.width(name, bold, measurer));
			}
		}
		List<List<String>> segments = <List<String>>[];
		if (split >= 0) {
			String code = html.substring(split + 1, html.length);
			List<String> codeLines = <String>[];
			MermaidTextLineEnumerator t9168_e = MermaidText.splitBreaks(chars(code), 0, code.length).getEnumerator();
			while (t9168_e.moveNext()) {
				Uint16List line_a = t9168_e.current_a;
				int line_o = t9168_e.current_o;
				int line_n = t9168_e.current_n;
				{
					codeLines.add(EventModelingLayoutStep.shown(line_a, line_o, line_n));
				}
			}
			if ((codeLines.length > 0) && (codeLines[codeLines.length - 1].length == 0)) {
				codeLines.removeAt(codeLines.length - 1);
			}
			double widest = 0.0;
			List<String> t9169_l = codeLines;
			int t9170_n = t9169_l.length;
			for (int t9171_i = 0; t9171_i < t9170_n; t9171_i++) {
				String line = t9169_l[t9171_i];
				{
					List<String> words = EventModelingLayoutStep.words(line);
					List<String> t9172_l = words;
					int t9173_n = t9172_l.length;
					for (int t9174_i = 0; t9174_i < t9173_n; t9174_i++) {
						String word = t9172_l[t9174_i];
						{
							widest = math.max(widest, EventModelingLayoutStep.width(word, regular, measurer));
						}
					}
					segments.add(words);
				}
			}
			minContent = math.max(minContent, math.min(widest, 430.0));
		}
		double cellWidth = math.max(width, minContent);
		double codeWidth = math.min(cellWidth, 430.0);
		List<(String, bool)> drawn = <(String, bool)>[];
		List<String> t9175_l = names;
		int t9176_n = t9175_l.length;
		for (int t9177_i = 0; t9177_i < t9176_n; t9177_i++) {
			String name = t9175_l[t9177_i];
			{
				drawn.add((name, true));
			}
		}
		if (split >= 0) {
			drawn.add(("", false));
			List<List<String>> t9178_l = segments;
			int t9179_n = t9178_l.length;
			for (int t9180_i = 0; t9180_i < t9179_n; t9180_i++) {
				List<String> words = t9178_l[t9180_i];
				{
					if (words.length == 0) {
						drawn.add(("", false));
						continue;
					}
					String current = words[0];
					for (int i = 1; i < words.length; i++) {
						String candidate = "${current} ${words[i]}";
						if (EventModelingLayoutStep.width(candidate, regular, measurer) <= codeWidth) {
							current = candidate;
						} else {
							drawn.add((current, false));
							current = words[i];
						}
					}
					drawn.add((current, false));
				}
			}
		}
		double contentHeight = (drawn.length.toDouble()) * 18.0;
		double top = y + (math.max(0.0, height - contentHeight) / 2.0);
		TextMetrics metrics = measurer.measure(chars(""), 0, 0, regular);
		double ascent = MathRound.roundIn(metrics.ascent, 0, 1);
		double descent = MathRound.roundIn(metrics.descent, 0, 1);
		double baseline = (((18.0 - ascent) - descent) / 2.0).floorToDouble() + ascent;
		List<EventModelingTextLine> lines = <EventModelingTextLine>[];
		for (int i = 0; i < drawn.length; i++) {
			(String, bool) t9181_t = drawn[i];
			String? text = t9181_t.$1;
			bool isBold = t9181_t.$2;
			if (text!.length > 0) {
				lines.add(EventModelingTextLine.ofStringDoubleDoubleBool(text!, isBold ? (x + (cellWidth / 2.0)) : x, (top + ((i.toDouble()) * 18.0)) + baseline, isBold));
			}
		}
		return lines;
	}

	static String shown(Uint16List html_a, int html_o, int html_n) {
		String text = String.fromCharCodes(html_a, html_o, html_o + html_n);
		if (text.contains(String.fromCharCode(64258))) {
			text = StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(text, "\ufb02\u00b0\u00b0", "&#"), "\ufb02\u00b0", "&"), "\u00b6\u00df", ";");
		}
		return FlowchartLabels.htmlText(chars(text), 0, text.length);
	}

	static List<String> words(String line) {
		List<String> words = <String>[];
		int start = -1;
		for (int i = 0; i <= line.length; i++) {
			int t9182_p = 0;
			bool space = (i == line.length) || ((((((t9182_p = line.codeUnitAt(i)) == 32) || (t9182_p == 9)) || (t9182_p == 10)) || (t9182_p == 13)) || (t9182_p == 12));
			if (space && (start >= 0)) {
				words.add(line.substring(start, i));
				start = -1;
			} else if ((!space) && (start < 0)) {
				start = i;
			}
		}
		return words;
	}

	static double width(String text, FontSpec font, ITextMeasurer measurer) {
		Uint16List t9183_a = chars(StringReplace.replaceStringCharChar(text, 160, 32));
		return measurer.measure(t9183_a, 0, t9183_a.length, font).width;
	}

	static String extractName(String identifier) {
		int dot = identifier.indexOf(String.fromCharCode(46));
		return ((dot >= 0) && (identifier.indexOf(String.fromCharCode(46), dot + 1) < 0)) ? identifier.substring(dot + 1, identifier.length) : identifier;
	}

	static String sanitizeText(String text, MermaidConfig config) {
		if (text.length == 0) {
			return text;
		}
		if (config.htmlLabels ?? (config.flowchart.htmlLabels ?? true)) {
			String? level = config.securityLevel;
			if (((level == "antiscript") || (level == "strict")) || (level == "sandbox")) {
				text = FlowchartLabels.sanitizedString(text);
			} else if (level != "loose") {
				int t9184_b = text.length;
				StringBuffer escaped = StringBuffer();
				int lines = 0;
				MermaidTextLineEnumerator t9185_e = MermaidText.splitBreaks(chars(text), 0, text.length).getEnumerator();
				while (t9185_e.moveNext()) {
					Uint16List line_a = t9185_e.current_a;
					int line_o = t9185_e.current_o;
					int line_n = t9185_e.current_n;
					{
						if ((lines++) > 0) {
							(escaped..write("<br/>" ?? ""));
						}
						Uint16List t9186_a = line_a;
						int t9187_o = line_o;
						int t9188_n = line_n;
						for (int t9189_i = 0; t9189_i < t9188_n; t9189_i++) {
							int c = t9186_a[t9187_o + t9189_i];
							{
								if (c == 60) {
									(escaped..write("&lt;" ?? ""));
								} else if (c == 62) {
									(escaped..write("&gt;" ?? ""));
								} else if (c == 61) {
									(escaped..write("&equals;" ?? ""));
								} else {
									(escaped..writeCharCode(c));
								}
							}
						}
					}
				}
				text = escaped.toString();
			}
		}
		return FlowchartLabels.sanitizedString(text);
	}

	static String encoded(String text) {
		if (!text.contains(String.fromCharCode(35))) {
			return text;
		}
		int t9190_b = text.length + 8;
		StringBuffer encoded = StringBuffer();
		int at = 0;
		while (at < text.length) {
			int end = at + 1;
			while (((text.codeUnitAt(at) == 35) && (end < text.length)) && FlowchartText.isWordChar(text.codeUnitAt(end))) {
				end++;
			}
			if ((((text.codeUnitAt(at) == 35) && (end > (at + 1))) && (end < text.length)) && (text.codeUnitAt(end) == 59)) {
				Uint16List name_a = chars(text);
				int name_o = at + 1;
				int name_n = (end - at) - 1;
				(((((encoded..write((CharSpan.containsAnyExceptInRange(name_a, name_o, name_n, 48, 57) ? "\ufb02\u00b0" : "\ufb02\u00b0\u00b0") ?? "")))..write((String.fromCharCodes(name_a, name_o, name_o + name_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
				at = end + 1;
				continue;
			}
			(encoded..writeCharCode(text.codeUnitAt(at)));
			at++;
		}
		return encoded.toString();
	}

	static (String?, String?) colours(MermaidValue? theme, int type) {
		(String, String) t9191_t = (type == 2) ? (EventModelingLayoutStep.paint(theme, "emUiFill") ?? "white", EventModelingLayoutStep.paint(theme, "emUiStroke") ?? "#dbdada") : (((type == 7) || (type == 8)) ? (EventModelingLayoutStep.paint(theme, "emProcessorFill") ?? "#edb3f6", EventModelingLayoutStep.paint(theme, "emProcessorStroke") ?? "#b88cbf") : (((type == 0) || (type == 1)) ? (EventModelingLayoutStep.paint(theme, "emReadModelFill") ?? "#d3f1a2", EventModelingLayoutStep.paint(theme, "emReadModelStroke") ?? "#a3b732") : (((type == 3) || (type == 4)) ? (EventModelingLayoutStep.paint(theme, "emCommandFill") ?? "#bcd6fe", EventModelingLayoutStep.paint(theme, "emCommandStroke") ?? "#679ac3") : (EventModelingLayoutStep.paint(theme, "emEventFill") ?? "#ffb778", EventModelingLayoutStep.paint(theme, "emEventStroke") ?? "#c19a0f"))));
		return (t9191_t.$1, t9191_t.$2);
	}

	static String? paint(MermaidValue? theme, String name) {
		MermaidValue? value = null;
		int t9194_p = 0;
		String t9195_p;
		return (((((theme != null) && (theme!.kind == 5)) && (((value = theme!.getItem(name)) != null) && (((t9194_p = value!.kind) == 3) || (t9194_p == 2)))) && ((identical(t9195_p = PreambleParser.toJsString(value!), t9195_p)) || true)) && SvgValues.isAllowedPaint(chars(t9195_p), 0, t9195_p.length)) ? t9195_p : null;
	}

	static String fontFamily(MermaidConfig config) {
		MermaidValue? variables = null;
		MermaidValue? font = null;
		return StringTrim.trimEndStringChar(((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((font = variables!.getItem("fontFamily")) != null) && (font!.kind == 3))) ? font!.string : (config.fontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif"), 59);
	}

	static String jsSubstring(String text, int start, int end) {
		start = start.clamp(0, text.length);
		end = end.clamp(0, text.length);
		return (start <= end) ? text.substring(start, end) : text.substring(end, start);
	}
}
