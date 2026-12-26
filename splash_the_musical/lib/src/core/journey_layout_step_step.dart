// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLayoutStepStep {
	late JourneyDocument document;
	late DiagramRenderContext context;
	late final JourneyDiagramConfig _conf;
	late final ITextMeasurer _measurer;
	FontSpec _font = FontSpec();
	final Map<String, (int, String?)> _actors = <String, (int, String?)>{};

	JourneyLayoutStepStep(JourneyDocument document, DiagramRenderContext context) {
		this.document = document;
		this.context = context;
		this._conf = context.config.journey;
		this._measurer = context.textMeasurer;
		this._font = JourneyLayoutStep.rootFont(context.config);
	}

	JourneyLayout run() {
		List<JourneyLayoutStepDbTask> tasks = this.tasks();
		Set<String> seen = <String>{};
		List<String> names = <String>[];
		List<JourneyLayoutStepDbTask> t12598_l = tasks;
		int t12599_n = t12598_l.length;
		for (int t12600_i = 0; t12600_i < t12599_n; t12600_i++) {
			JourneyLayoutStepDbTask t = t12598_l[t12600_i];
			{
				List<String> t12601_l = t.people;
				int t12602_n = t12601_l.length;
				for (int t12603_i = 0; t12603_i < t12602_n; t12603_i++) {
					String person = t12601_l[t12603_i];
					{
						if (seen.add(person)) {
							names.add(person);
						}
					}
				}
			}
		}
		names.sort((String t12604_a, String t12605_b) => StringCompareOrdinal.compareOrdinalStringString(t12604_a, t12605_b));
		List<String>? colours = this._conf.actorColours;
		for (int i = 0; i < names.length; i++) {
			this._actors[names[i]] = (i, ((colours != null) && (colours!.length > 0)) ? JourneyLayoutStep.paint(colours![i.remainder(colours!.length)]) : null);
		}
		double leftMarginConf = this._conf.leftMargin ?? 150.0;
		(List<JourneyLegendEntry>, double) t12607_t = this.legend(names, leftMarginConf);
		List<JourneyLegendEntry>? legend = t12607_t.$1;
		double maxWidth = t12607_t.$2;
		double leftMargin = leftMarginConf + maxWidth;
		JourneyLayoutStepBounds bounds = JourneyLayoutStepBounds();
		bounds.insert(0.0, 0.0, leftMargin, (this._actors.length * 50).toDouble());
		List<IJourneyPart> parts = this.parts(tasks, leftMargin, bounds);
		String? title = this.document.diagramTitle ?? this.document.title;
		double diagramMarginX = this._conf.diagramMarginX ?? 50.0;
		double diagramMarginY = this._conf.diagramMarginY ?? 10.0;
		double height = (bounds.stopY - bounds.startY) + (2.0 * diagramMarginY);
		double width = (leftMargin + bounds.stopX) + (2.0 * diagramMarginX);
		double lineY = (this._conf.height ?? 50.0) * 4.0;
		int extraVertForTitle = ((title ?? "").isEmpty) ? 0 : 70;
		MermaidValue? size = null;
		MermaidValue? size_2 = null;
		MermaidValue? t12608_s;
		JourneyDrawing drawing = JourneyDrawing("${this.context.svgId}-arrowhead", JourneyLayoutStep.placement(this._conf.textPlacement), (((size = t12608_s = this._conf.taskFontSize) != null) && (size!.kind == 2)) ? JsNumber.toString_(size!.number) : ((((size_2 = t12608_s) != null) && (size_2!.kind == 3)) ? size_2!.string : null), this._conf.taskFontFamily, legend!, parts, ((title ?? "").isEmpty) ? null : this.title(title!, leftMargin), JourneyActivityLine.ofDoubleDoubleDouble(leftMargin, lineY, (width - leftMargin) - 4.0));
		return JourneyLayout(width, (height + (extraVertForTitle.toDouble())) + 25.0, SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.startX, -25.0, width, height + (extraVertForTitle.toDouble())), drawing);
	}

	List<JourneyLayoutStepDbTask> tasks() {
		List<JourneyLayoutStepDbTask> tasks = <JourneyLayoutStepDbTask>[];
		String section = "";
		List<JourneyStatement> t12611_l = this.document.statements;
		int t12612_n = t12611_l.length;
		for (int t12613_i = 0; t12613_i < t12612_n; t12613_i++) {
			JourneyStatement statement = t12611_l[t12613_i];
			{
				JourneySection? s = null;
				if ((s = statement is JourneySection ? statement as JourneySection : null) != null) {
					section = XyChartEntities.encode(s!.name);
				} else {
					JourneyTask? task = null;
					if ((task = statement is JourneyTask ? statement as JourneyTask : null) != null) {
						tasks.add(JourneyLayoutStepDbTask(section, XyChartEntities.encode(task!.name), JsDate.toNumber(chars(task!.score), 0, task!.score.length), JourneyLayoutStepStep.encode(task!.people)));
					}
				}
			}
		}
		return tasks;
	}

	static List<String> encode(List<String> people) {
		List<String> encoded = <String>[];
		List<String> t12614_l = people;
		int t12615_n = t12614_l.length;
		for (int t12616_i = 0; t12616_i < t12615_n; t12616_i++) {
			String person = t12614_l[t12616_i];
			{
				encoded.add(XyChartEntities.encode(person));
			}
		}
		return encoded;
	}

	(List<JourneyLegendEntry>, double) legend(List<String> names, double leftMargin) {
		double maxLabelWidth = this._conf.maxLabelWidth ?? 360.0;
		double textMargin = this._conf.boxTextMargin ?? 5.0;
		double maxWidth = 0.0;
		double yPos = 60.0;
		List<JourneyLegendEntry> legend = <JourneyLegendEntry>[];
		List<String> t12617_l = GanttLayoutStep.jsKeyOrder<String>(names, (String k) => k);
		int t12618_n = t12617_l.length;
		for (int t12619_i = 0; t12619_i < t12618_n; t12619_i++) {
			String person = t12617_l[t12619_i];
			{
				this.context.checkpoint.check(0, 0);
				(int, String?) t12620_t = dictionaryGet<String, (int, String?)>(this._actors, person);
				int position = t12620_t.$1;
				String? colour = t12620_t.$2;
				List<String> lines = (this.width(person) <= maxLabelWidth) ? (<String>[person]) : this.wrap(person, maxLabelWidth);
				List<JourneyLegendLine> drawn = <JourneyLegendLine>[];
				for (int index = 0; index < lines.length; index++) {
					String text = JourneyLayoutStep.breaksAsSpaces(lines[index]);
					double y = (yPos + 7.0) + ((index * 20).toDouble());
					double x = 40.0 + (textMargin * 2.0);
					String shown = JourneyLayoutStep.shown(text);
					double lineWidth = this.width(text);
					if ((lineWidth > maxWidth) && (lineWidth > (leftMargin - lineWidth))) {
						maxWidth = lineWidth;
					}
					drawn.add(JourneyLegendLine(shown, 40.0, y, x, this.textBox(shown, this._font, x, y)));
				}
				legend.add(JourneyLegendEntry(JourneyLayoutStep.shown(person), JourneyActor(20.0, yPos, position, colour, null), drawn));
				yPos += math.max(20, lines.length * 20).toDouble();
			}
		}
		return (legend, maxWidth);
	}

	List<String> wrap(String person, double maxLabelWidth) {
		List<String> lines = <String>[];
		StringBuffer currentLine = StringBuffer();
		JourneyLayoutStepCollapsedWidth lineWidth = JourneyLayoutStepCollapsedWidth.ofITextMeasurerFontSpec(this._measurer, this._font);
		List<String?> t12621_a = person.split(String.fromCharCode(32));
		int t12622_o = 0;
		int t12623_n = t12621_a.length;
		for (int t12624_i = 0; t12624_i < t12623_n; t12624_i++) {
			String word = t12621_a[t12622_o + t12624_i]!;
			{
				this.context.checkpoint.check(0, 0);
				JourneyLayoutStepCollapsedWidth testWidth = lineWidth.copy();
				testWidth.append((currentLine.length > 0) ? " " : "");
				testWidth.append(word);
				if (testWidth.width <= maxLabelWidth) {
					if (currentLine.length > 0) {
						((currentLine..writeCharCode(32))..write(word ?? ""));
					} else {
						(currentLine..write(word ?? ""));
					}
					lineWidth = testWidth.copy();
					continue;
				}
				if (currentLine.length > 0) {
					lines.add(currentLine.toString());
				}
				((currentLine..clear())..write(word ?? ""));
				lineWidth = JourneyLayoutStepCollapsedWidth.ofITextMeasurerFontSpec(this._measurer, this._font);
				lineWidth.append(word);
				if (lineWidth.width > maxLabelWidth) {
					StringBuffer brokenWord = StringBuffer();
					JourneyLayoutStepCollapsedWidth brokenWidth = JourneyLayoutStepCollapsedWidth.ofITextMeasurerFontSpec(this._measurer, this._font);
					String t12625_t = word;
					int t12626_i = 0;
					while (t12626_i < t12625_t.length) {
						Rune rune = Rune.enumeratedAt(t12625_t, t12626_i);
						t12626_i = t12626_i + rune.utf16SequenceLength;
						{
							this.context.checkpoint.check(0, 0);
							String character = rune.toUtf16String();
							(brokenWord..write(character ?? ""));
							brokenWidth.append(character);
							if (brokenWidth.widthWithHyphen > maxLabelWidth) {
								lines.add("${JourneyLayoutStep.withoutLastUnit(brokenWord.toString())}-");
								((brokenWord..clear())..write(character ?? ""));
								brokenWidth = JourneyLayoutStepCollapsedWidth.ofITextMeasurerFontSpec(this._measurer, this._font);
								brokenWidth.append(character);
							}
						}
					}
					((currentLine..clear())..write(brokenWord ?? ""));
					lineWidth = brokenWidth.copy();
				}
			}
		}
		if (currentLine.length > 0) {
			lines.add(currentLine.toString());
		}
		return lines;
	}

	List<IJourneyPart> parts(List<JourneyLayoutStepDbTask> tasks, double leftMargin, JourneyLayoutStepBounds bounds) {
		double width = this._conf.width ?? 150.0;
		double height = this._conf.height ?? 50.0;
		double taskMargin = this._conf.taskMargin ?? 50.0;
		double diagramMarginX = this._conf.diagramMarginX ?? 50.0;
		double diagramMarginY = this._conf.diagramMarginY ?? 10.0;
		double taskPos = (height * 2.0) + diagramMarginY;
		List<String>? fills = this._conf.sectionFills;
		List<String>? textColours = this._conf.sectionColours;
		int placement = JourneyLayoutStep.placement(this._conf.textPlacement);
		List<IJourneyPart> parts = <IJourneyPart>[];
		String lastSection = "";
		int sectionNumber = 0;
		String? fill = "#CCC";
		String? colour = "black";
		String num_ = "0";
		for (int i = 0; i < tasks.length; i++) {
			this.context.checkpoint.check(0, 0);
			JourneyLayoutStepDbTask task = tasks[i];
			double x = (((i.toDouble()) * taskMargin) + ((i.toDouble()) * width)) + leftMargin;
			if (lastSection != task.section) {
				fill = ((fills != null) && (fills!.length > 0)) ? JourneyLayoutStep.paint(fills![sectionNumber.remainder(fills!.length)]) : null;
				num_ = ((fills != null) && (fills!.length > 0)) ? JsNumber.toString_((sectionNumber.remainder(fills!.length)).toDouble()) : "NaN";
				colour = ((textColours != null) && (textColours!.length > 0)) ? textColours![sectionNumber.remainder(textColours!.length)] : null;
				int taskCount = 0;
				for (int j = i; (j < tasks.length) && (tasks[j].section == task.section); j++) {
					taskCount++;
				}
				JourneyRect rect = JourneyRect(x, 50.0, (width * (taskCount.toDouble())) + (diagramMarginX * ((taskCount - 1).toDouble())), height, fill, "journey-section section-type-${num_}");
				parts.add(JourneySectionPart(task.section, rect, this.label(task.section, rect, "journey-section section-type-${num_}", null, placement)));
				lastSection = task.section;
				sectionNumber++;
			}
			double center = x + (width / 2.0);
			double cy = 300.0 + ((5.0 - task.score) * 30.0);
			int mood = (task.score > 3.0) ? 0 : ((task.score < 3.0) ? 1 : 2);
			JourneyRect card = JourneyRect(x, taskPos, width, height, fill, "task task-type-${num_}");
			List<JourneyActor> people = <JourneyActor>[];
			double xPos = x + 14.0;
			List<String> t12630_l = task.people;
			int t12631_n = t12630_l.length;
			for (int t12632_i = 0; t12632_i < t12631_n; t12632_i++) {
				String person = t12630_l[t12632_i];
				{
					(int, String?) t12633_t = dictionaryGet<String, (int, String?)>(this._actors, person);
					int position = t12633_t.$1;
					String? actorColour = t12633_t.$2;
					people.add(JourneyActor(xPos, taskPos, position, actorColour, JourneyLayoutStep.shown(person)));
					xPos += 10.0;
				}
			}
			parts.add(JourneyTaskPart(task.section, task.name, "${this.context.svgId}-task${JsNumber.toString_(i.toDouble())}", center, taskPos, 450.0, JourneyFace(center, cy, mood), card, people, this.label(task.name, card, "task", colour, placement)));
			bounds.insert(x, taskPos, (x + diagramMarginX) + taskMargin, 450.0);
		}
		return parts;
	}

	JourneyLabel label(String content, JourneyRect box, String cls, String? colour, int placement) {
		String shown = JourneyLayoutStep.shown(content);
		double middle = box.x + (box.width / 2.0);
		if (placement == 2) {
			return JourneyLabel(shown, middle, box.y, box.width, box.height, cls, null, <JourneyLabelLine>[JourneyLabelLine.ofStringDoubleDouble(shown, (box.y + (box.height / 2.0)) + 5.0, 0.0)]);
		} else if (placement == 1) {
			MermaidValue? number = null;
			double size = (((number = this._conf.taskFontSize) != null) && (number!.kind == 2)) ? number!.number : double.nan;
			List<String> parts = JourneyLayoutStep.splitBreaks(shown);
			List<JourneyLabelLine> lines = <JourneyLabelLine>[];
			for (int i = 0; i < parts.length; i++) {
				lines.add(JourneyLabelLine.ofStringDoubleDouble(parts[i], box.y + (box.height / 2.0), ((i.toDouble()) * size) - ((size * ((parts.length - 1).toDouble())) / 2.0)));
			}
			return JourneyLabel(shown, middle, box.y, box.width, box.height, cls, (colour == null) ? null : JourneyLayoutStep.paint(colour!), lines);
		} else {
			return this.htmlLabel(shown, box, cls);
		}
	}

	JourneyLabel htmlLabel(String text, JourneyRect box, String cls) {
		List<String> words = <String>[];
		Uint16List t12636_a = chars(text);
		int t12637_o = 0;
		int t12638_n = text.length;
		Uint16List t12639_a = chars(" \t\n\u000c\r");
		int t12640_o = 0;
		int t12641_n = 5;
		int t12642_s = 0;
		int t12643_e = CharSpan.splitAnyEnd(t12636_a, t12637_o, t12638_n, t12642_s, t12639_a, t12640_o, t12641_n);
		for (; t12642_s <= t12638_n; t12642_s = t12643_e + 1, t12643_e = CharSpan.splitAnyEnd(t12636_a, t12637_o, t12638_n, t12642_s, t12639_a, t12640_o, t12641_n)) {
			{
				if (text.substring(t12642_s, t12643_e).length > 0) {
					words.add(text.substring(t12642_s, t12643_e));
				}
			}
		}
		List<String> lines = <String>[];
		String line = "";
		double tableWidth = box.width;
		List<String> t12644_l = words;
		int t12645_n = t12644_l.length;
		for (int t12646_i = 0; t12646_i < t12645_n; t12646_i++) {
			String word = t12644_l[t12646_i];
			{
				tableWidth = math.max(tableWidth, this._measurer.measure(chars(word), 0, word.length, this._font).width);
				String candidate = (line.length == 0) ? word : "${line} ${word}";
				if ((line.length > 0) && (this._measurer.measure(chars(candidate), 0, candidate.length, this._font).width > box.width)) {
					lines.add(line);
					line = word;
				} else {
					line = candidate;
				}
			}
		}
		if (line.length > 0) {
			lines.add(line);
		}
		TextMetrics metrics = this._measurer.measure(chars(""), 0, 0, this._font);
		double ascent = JsMath.round(metrics.ascent);
		double lineHeight = ascent + JsMath.round(metrics.descent);
		double top = box.y + math.max(0.0, (box.height - ((lines.length.toDouble()) * lineHeight)) / 2.0);
		List<JourneyLabelLine> drawn = <JourneyLabelLine>[];
		for (int i = 0; i < lines.length; i++) {
			drawn.add(JourneyLabelLine.ofStringDoubleDouble(lines[i], (top + ((i.toDouble()) * lineHeight)) + ascent, 0.0));
		}
		return JourneyLabel(text, box.x + (tableWidth / 2.0), box.y, box.width, box.height, cls, null, drawn);
	}

	JourneyTitle title(String title, double leftMargin) {
		double size = this.titleFontSize(this._conf.titleFontSize);
		String? family = this._conf.titleFontFamily;
		String shown = JourneyLayoutStep.shown(XyChartEntities.encode(title));
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(family ?? this._font.family, size, 700, 0);
		String collapsed = JourneyLayoutStep.collapse(shown);
		JourneyBox box = (collapsed.length == 0) ? (JourneyBox()) : this.textBox(collapsed, font, leftMargin, 25.0);
		String? color = null;
		String? fill = (((color = this._conf.titleColor) != null) && (color!.length > 0)) ? JourneyLayoutStep.paint(color!) : null;
		return JourneyTitle(shown, leftMargin, 25.0, size, fill, family, box);
	}

	double titleFontSize(String? value) {
		if (value == null) {
			return this._font.size;
		}
		String text = StringTrim.trimString(value!);
		String keyword = InvariantCase.toLowerInvariantString(text);
		double? t12649_p = null;
		double? t12650_p = null;
		double? size = (keyword == "xx-small") ? 9.0 : ((keyword == "x-small") ? 10.0 : ((keyword == "small") ? 13.0 : ((keyword == "medium") ? 16.0 : ((keyword == "large") ? 18.0 : ((keyword == "x-large") ? 24.0 : ((keyword == "xx-large") ? 32.0 : ((keyword == "xxx-large") ? 48.0 : ((keyword == "smaller") ? (this._font.size / 1.2) : ((keyword == "larger") ? (this._font.size * 1.2) : (text.endsWith(String.fromCharCode(37)) ? (((t12649_p = AttributeStyles.length(chars(text), 0, text.length - 1, this._font.size)) != null) ? ((t12649_p! / 100.0) * this._font.size) : null) : (StringIgnoreCase.endsWithIgnoreCase(text, "ex") ? (((t12650_p = AttributeStyles.length(chars(text), 0, text.length - 2, this._font.size)) != null) ? (t12650_p! * this.xHeight()) : null) : AttributeStyles.length(chars(text), 0, text.length, this._font.size))))))))))));
		return ((size != null) && (size! >= 0.0)) ? size! : this._font.size;
	}

	double xHeight() {
		TextMetrics metrics = this._measurer.measure(chars(""), 0, 0, this._font);
		return (metrics.xHeight > 0.0) ? metrics.xHeight : (this._font.size / 2.0);
	}

	double width(String text) {
		Uint16List t12651_a = chars(JourneyLayoutStep.collapse(text));
		return this._measurer.measure(t12651_a, 0, t12651_a.length, this._font).width;
	}

	JourneyBox textBox(String text, FontSpec font, double x, double baseline) {
		Uint16List t12652_a = chars(JourneyLayoutStep.collapse(text));
		TextMetrics metrics = this._measurer.measure(t12652_a, 0, t12652_a.length, font);
		double ascent = JsMath.round(metrics.ascent);
		return JourneyBox.ofDoubleDoubleDoubleDouble(x, baseline - ascent, metrics.width, ascent + JsMath.round(metrics.descent));
	}
}
