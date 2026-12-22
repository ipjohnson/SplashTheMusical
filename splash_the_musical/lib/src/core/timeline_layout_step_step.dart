// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineLayoutStepStep {
	late final TimelineDocument _document;
	late final DiagramRenderContext _context;
	late final MermaidConfig _config;
	late final ITextMeasurer _measurer;
	FontSpec _font = FontSpec();
	FontSpec _nodeFont = FontSpec();
	double _configFontSize = 0.0;
	double _leftMargin = 0.0;
	bool _redux = false;
	bool _neo = false;
	double _colorLimit = 0.0;
	late final List<String> _sections;
	final List<TimelineLayoutStepTask> _tasks = <TimelineLayoutStepTask>[];
	final List<TimelinePart> _parts = <TimelinePart>[];
	int _nodeCount = 0;
	int _titleAt = 0;

	TimelineLayoutStepStep(TimelineDocument document, DiagramRenderContext context) {
		this._document = document;
		this._context = context;
		this._config = context.config;
		this._measurer = context.textMeasurer;
		String family = StringTrim.trimEndStringChar(TimelineLayoutStep.themeString(this._config, "fontFamily") ?? (this._config.fontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif"), 59);
		double size = TimelineLayoutStep.parseFontSize(TimelineLayoutStep.themeString(this._config, "fontSize")) ?? (this._config.fontSize ?? 16.0);
		this._font = FontSpec.ofStringDoubleIntFontStyle(family, size, 400, 0);
		this._redux = (this._config.theme != null) && this._config.theme!.contains("redux");
		this._neo = this._config.look == "neo";
		this._nodeFont = this._font;
		if (this._redux) {
			FontSpec t15768_new = this._font.copy();
			t15768_new.weight = TimelineLayoutStep.fontWeight(TimelineLayoutStep.themeValue(this._config, "fontWeight"));
			this._nodeFont = t15768_new;
		}
		this._configFontSize = this._config.fontSize ?? 16.0;
		this._leftMargin = this._config.timeline.leftMargin ?? 50.0;
		MermaidValue? limit = null;
		this._colorLimit = (((limit = TimelineLayoutStep.themeValue(this._config, "THEME_COLOR_LIMIT")) != null) && (limit!.kind == 2)) ? limit!.number : 12.0;
		this._sections = <String>[];
		List<TimelineSection> t15771_l = document.sections;
		int t15772_n = t15771_l.length;
		for (int t15773_i = 0; t15773_i < t15772_n; t15773_i++) {
			TimelineSection section = t15771_l[t15773_i];
			{
				this._sections.add(section.text);
			}
		}
		List<TimelinePeriod> t15774_l = document.periods;
		int t15775_n = t15774_l.length;
		for (int t15776_i = 0; t15776_i < t15775_n; t15776_i++) {
			TimelinePeriod period = t15774_l[t15776_i];
			{
				this._tasks.add(TimelineLayoutStepTask.ofStringTimelinePeriod("", period));
			}
		}
		List<TimelineSection> t15777_l = document.sections;
		int t15778_n = t15777_l.length;
		for (int t15779_i = 0; t15779_i < t15778_n; t15779_i++) {
			TimelineSection section = t15777_l[t15779_i];
			{
				List<TimelinePeriod> t15780_l = section.periods;
				int t15781_n = t15780_l.length;
				for (int t15782_i = 0; t15782_i < t15781_n; t15782_i++) {
					TimelinePeriod period = t15780_l[t15782_i];
					{
						this._tasks.add(TimelineLayoutStepTask.ofStringTimelinePeriod(section.text, period));
					}
				}
			}
		}
	}

	TimelineLayout run() {
		bool vertical = (this._document.direction != null) && (this._document.direction! == 1);
		String title = this.title();
		TimelineTitle? titleBox = vertical ? this.vertical(title) : this.horizontal(title);
		TimelineLayoutStepTimelineBounds bounds = TimelineLayoutStepStep.bounds(this._parts, null);
		TimelineTitle? box = null;
		if ((box = titleBox) != null) {
			bounds = bounds.union(box!.left, box!.top, box!.right, box!.bottom);
		}
		double padding = this._config.timeline.padding ?? 50.0;
		bool useMaxWidth = this._config.timeline.useMaxWidth ?? false;
		(double, double, double, double) t15783_t = bounds.box;
		double x = t15783_t.$1;
		double y = t15783_t.$2;
		double width = t15783_t.$3;
		double height = t15783_t.$4;
		String? theme = this._config.theme;
		MermaidValue? t15784_p = null;
		(String, String)? gradient = ((this._neo && ((((t15784_p = TimelineLayoutStep.themeValue(this._config, "useGradient")) != null) && (t15784_p!.kind == 1)) && (t15784_p!.boolean_ == true))) && (theme != "neutral")) ? (TimelineLayoutStep.themeString(this._config, "gradientStart") ?? "undefined", TimelineLayoutStep.themeString(this._config, "gradientStop") ?? "undefined") : null;
		bool dark = (theme != null) && theme!.contains("dark");
		TimelineLayout t15787_new = TimelineLayout(width + (padding * 2.0), useMaxWidth ? null : (height + (padding * 2.0)), SvgViewBox.ofDoubleDoubleDoubleDouble(x - padding, y - padding, width + (2.0 * padding), height + (2.0 * padding)));
		t15787_new.parts = this._parts;
		t15787_new.hasMarker = !vertical;
		t15787_new.gradient = gradient;
		t15787_new.dropShadow = ((this._neo && this._redux) && this._parts.any((TimelinePart p) => p is TimelineNode)) ? (dark ? "#FFFFFF" : "#000000", dark ? "0.2" : "0.06") : null;
		t15787_new.title = titleBox;
		t15787_new.titleAt = this._titleAt;
		return t15787_new;
	}

	TimelineTitle? horizontal(String title) {
		double masterX = 50.0 + this._leftMargin;
		double masterY = 50.0;
		double SectionBeginY = 50.0;
		double maxSectionHeight = 0.0;
		List<String> t15788_l = this._sections;
		int t15789_n = t15788_l.length;
		for (int t15790_i = 0; t15790_i < t15789_n; t15790_i++) {
			String section = t15788_l[t15790_i];
			{
				maxSectionHeight = math.max(maxSectionHeight, this.virtualHeight(section, 150.0, 20.0) + 20.0);
			}
		}
		double maxTaskHeight = 0.0;
		double maxEventLineLength = 0.0;
		List<TimelineLayoutStepTask> t15791_l = this._tasks;
		int t15792_n = t15791_l.length;
		for (int t15793_i = 0; t15793_i < t15792_n; t15793_i++) {
			TimelineLayoutStepTask task = t15791_l[t15793_i];
			{
				maxTaskHeight = math.max(maxTaskHeight, this.virtualHeight("[object Object]", 150.0, 20.0) + 20.0);
				double length = 0.0;
				List<String> t15794_l = task.period.events;
				int t15795_n = t15794_l.length;
				for (int t15796_i = 0; t15796_i < t15795_n; t15796_i++) {
					String e = t15794_l[t15796_i];
					{
						length += this.virtualHeight(e, 150.0, 20.0);
					}
				}
				if (task.period.events.length > 0) {
					length += ((task.period.events.length - 1) * 10).toDouble();
				}
				maxEventLineLength = math.max(maxEventLineLength, length);
			}
		}
		bool hasSections = this._sections.length > 0;
		if (hasSections) {
			for (int sectionNumber = 0; sectionNumber < this._sections.length; sectionNumber++) {
				String section = this._sections[sectionNumber];
				List<TimelineLayoutStepTask> tasks = this._tasks.where((TimelineLayoutStepTask t) => t.section == section).toList();
				this.node(0, section, section, sectionNumber, ((200 * math.max(tasks.length, 1)) - 50).toDouble(), 20.0, maxSectionHeight, false, null, masterX, 50.0).owner = TimelineAnimation.sectionId(sectionNumber);
				masterY += maxSectionHeight + 50.0;
				if (tasks.length > 0) {
					this.horizontalTasks(tasks, sectionNumber, masterX, masterY, maxTaskHeight, maxEventLineLength, false);
				}
				masterX += (200 * math.max(tasks.length, 1)).toDouble();
				masterY = 50.0;
			}
		} else {
			this.horizontalTasks(this._tasks, 0, masterX, masterY, maxTaskHeight, maxEventLineLength, true);
		}
		(double, double, double, double) t15797_t = TimelineLayoutStepStep.bounds(this._parts, null).box;
		double box_1 = t15797_t.$1;
		double box_2 = t15797_t.$2;
		double box_3 = t15797_t.$3;
		double box_4 = t15797_t.$4;
		TimelineTitle? drawn = null;
		if (title.length > 0) {
			drawn = this.titleText(title, this._neo ? ((box_1 * 2.0) + this._leftMargin) : ((box_3 / 2.0) - this._leftMargin));
		}
		double depthY = hasSections ? ((maxSectionHeight + maxTaskHeight) + 150.0) : (maxTaskHeight + 100.0);
		this._titleAt = this._parts.length;
		TimelineLine t15798_new = TimelineLine();
		t15798_new.x1 = this._leftMargin;
		t15798_new.y1 = depthY;
		t15798_new.x2 = box_3 + (3.0 * this._leftMargin);
		t15798_new.y2 = depthY;
		t15798_new.strokeWidth = 4.0;
		t15798_new.arrow = true;
		this._parts.add(t15798_new);
		return drawn;
	}

	void horizontalTasks(List<TimelineLayoutStepTask> tasks, int sectionColor, double masterX, double masterY, double maxTaskHeight, double maxEventLineLength, bool withoutSections) {
		List<TimelineLayoutStepTask> t15799_l = tasks;
		int t15800_n = t15799_l.length;
		for (int t15801_i = 0; t15801_i < t15800_n; t15801_i++) {
			TimelineLayoutStepTask task = t15799_l[t15801_i];
			{
				int first = this._parts.length;
				TimelineNode node = this.node(1, task.period.text, task.period.text, sectionColor, 150.0, 20.0, maxTaskHeight, false, "taskWrapper", masterX, masterY);
				maxTaskHeight = math.max(maxTaskHeight, node.height);
				TimelineLine t15802_new = TimelineLine();
				t15802_new.x1 = masterX + 95.0;
				t15802_new.y1 = masterY + maxTaskHeight;
				t15802_new.x2 = masterX + 95.0;
				t15802_new.y2 = (((masterY + maxTaskHeight) + 100.0) + maxEventLineLength) + 100.0;
				t15802_new.strokeWidth = 2.0;
				t15802_new.dashed = true;
				t15802_new.arrow = true;
				this._parts.add(t15802_new);
				double eventY = masterY + 200.0;
				List<String> t15803_l = task.period.events;
				int t15804_n = t15803_l.length;
				for (int t15805_i = 0; t15805_i < t15804_n; t15805_i++) {
					String e = t15803_l[t15805_i];
					{
						TimelineNode drawn = this.node(2, e, e, sectionColor, 150.0, 20.0, 50.0, true, "eventWrapper", masterX, eventY);
						eventY += 10.0 + drawn.height;
					}
				}
				this.own(first, task);
				masterX += 200.0;
				if (withoutSections && (!(this._config.timeline.disableMulticolor ?? false))) {
					sectionColor++;
				}
			}
		}
	}

	TimelineTitle? vertical(String title) {
		double NodeWidth = 200.0;
		double NodePadding = 5.0;
		double EventWidth = 300.0;
		double EventSpacing = 10.0;
		double SectionTaskGap = 20.0;
		double TaskAxisGap = 20.0;
		double TaskVerticalGap = 30.0;
		double EventAxisGap = 50.0;
		double LeftWidth = 230.0;
		double RightWidth = 360.0;
		double masterX = 50.0 + this._leftMargin;
		double masterY = 50.0;
		double ContentTopY = 50.0;
		bool hasSections = this._sections.length > 0;
		double timelineX = masterX + 230.0;
		double sectionWidth = math.max(50.0, 580.0);
		double maxSectionHeight = 0.0;
		List<String> t15806_l = this._sections;
		int t15807_n = t15806_l.length;
		for (int t15808_i = 0; t15808_i < t15807_n; t15808_i++) {
			String section = t15806_l[t15808_i];
			{
				maxSectionHeight = math.max(maxSectionHeight, this.virtualHeight(section, sectionWidth, 5.0));
			}
		}
		double maxTaskHeight = 0.0;
		double maxEventStackHeight = 0.0;
		List<TimelineLayoutStepTask> t15809_l = this._tasks;
		int t15810_n = t15809_l.length;
		for (int t15811_i = 0; t15811_i < t15810_n; t15811_i++) {
			TimelineLayoutStepTask task = t15809_l[t15811_i];
			{
				maxTaskHeight = math.max(maxTaskHeight, this.virtualHeight("[object Object]", 200.0, 5.0));
				double stack_ = 0.0;
				List<String> t15812_l = task.period.events;
				int t15813_n = t15812_l.length;
				for (int t15814_i = 0; t15814_i < t15813_n; t15814_i++) {
					String e = t15812_l[t15814_i];
					{
						stack_ += this.virtualHeight(e, 300.0, 5.0);
					}
				}
				if (task.period.events.length > 0) {
					stack_ += ((task.period.events.length - 1).toDouble()) * 10.0;
				}
				maxEventStackHeight = math.max(maxEventStackHeight, stack_);
			}
		}
		TimelineLine axis = TimelineLine();
		axis.x1 = timelineX;
		axis.y1 = 0.0;
		axis.x2 = timelineX;
		axis.y2 = 0.0;
		axis.strokeWidth = 4.0;
		this._parts.add(axis);
		double taskSpacing = math.max(maxTaskHeight, maxEventStackHeight) + 30.0;
		void tasksFn(List<TimelineLayoutStepTask> tasks, int sectionColor, double y, bool withoutSections) {
			double taskHeight = maxTaskHeight;
			List<TimelineLayoutStepTask> t15815_l = tasks;
			int t15816_n = t15815_l.length;
			for (int t15817_i = 0; t15817_i < t15816_n; t15817_i++) {
				TimelineLayoutStepTask task = t15815_l[t15817_i];
				{
					int first = this._parts.length;
					TimelineNode node = this.node(1, task.period.text, task.period.text, sectionColor, 200.0, 5.0, taskHeight, false, "taskWrapper", 0.0, y);
					node.x = (timelineX - 20.0) - node.width;
					taskHeight = math.max(taskHeight, node.height);
					double currentY = y;
					double eventsX = timelineX + 50.0;
					List<String> t15818_l = task.period.events;
					int t15819_n = t15818_l.length;
					for (int t15820_i = 0; t15820_i < t15819_n; t15820_i++) {
						String e = t15818_l[t15820_i];
						{
							TimelineNode drawn = this.node(2, e, e, sectionColor, 300.0, 5.0, 0.0, false, "eventWrapper", eventsX, currentY);
							double lineY = currentY + (drawn.height / 2.0);
							TimelineLine t15821_new = TimelineLine();
							t15821_new.x1 = timelineX;
							t15821_new.y1 = lineY;
							t15821_new.x2 = eventsX;
							t15821_new.y2 = lineY;
							t15821_new.strokeWidth = 2.0;
							t15821_new.dashed = true;
							this._parts.add(t15821_new);
							currentY += drawn.height + 10.0;
						}
					}
					this.own(first, task);
					y += taskSpacing;
					if (withoutSections && (!(this._config.timeline.disableMulticolor ?? false))) {
						sectionColor++;
					}
				}
			}
		}
		if (hasSections) {
			for (int sectionNumber = 0; sectionNumber < this._sections.length; sectionNumber++) {
				String section = this._sections[sectionNumber];
				List<TimelineLayoutStepTask> tasks = this._tasks.where((TimelineLayoutStepTask t) => t.section == section).toList();
				TimelineNode node = this.node(0, section, section, sectionNumber, sectionWidth, 5.0, maxSectionHeight, false, null, timelineX - 230.0, masterY);
				node.owner = TimelineAnimation.sectionId(sectionNumber);
				if (tasks.length > 0) {
					tasksFn(tasks, sectionNumber, (masterY + node.height) + 20.0, false);
				}
				masterY += ((node.height + 20.0) + (taskSpacing * (math.max(tasks.length, 1).toDouble()))) - ((tasks.length > 0) ? 60.0 : 0.0);
			}
		} else {
			tasksFn(this._tasks, 0, masterY, true);
		}
		TimelineLayoutStepTimelineBounds bounds = TimelineLayoutStepStep.bounds(this._parts, axis);
		this._titleAt = this._parts.length;
		TimelineTitle? drawn = null;
		if (title.length > 0) {
			drawn = this.titleText(title, (bounds.box.$3 / 2.0) - this._leftMargin);
			bounds = bounds.union(drawn!.left, drawn!.top, drawn!.right, drawn!.bottom);
		}
		(double, double, double, double) t15822_t = bounds.box;
		double box_1 = t15822_t.$1;
		double box_2 = t15822_t.$2;
		double box_3 = t15822_t.$3;
		double box_4 = t15822_t.$4;
		axis.y1 = 50.0 - (this._configFontSize * 2.0);
		axis.y2 = (box_2 + box_4) + ((this._configFontSize * 0.5) + 20.0);
		return drawn;
	}

	void own(int first, TimelineLayoutStepTask task) {
		String owner = TimelineAnimation.periodId(ListMembers.findIndex<TimelineLayoutStepTask>(this._tasks, (TimelineLayoutStepTask t15823_e) => t15823_e == task) - TimelineAnimation.undrawn(this._document));
		for (int i = first; i < this._parts.length; i++) {
			this._parts[i].owner = owner;
		}
	}

	TimelineNode node(int kind, String label, String text, int fullSection, double width, double padding, double maxHeight, bool isEvent, String? wrapper, double x, double y) {
		TimelineText measured = TimelineText.of(text, width, this._measurer, this._nodeFont, this._context.checkpoint);
		double height = math.max((measured.height + ((this._configFontSize * 1.1) * 0.5)) + padding, maxHeight);
		double nodeWidth = width + (2.0 * padding);
		TimelineNode node = TimelineNode();
		node.kind = kind;
		node.label = label;
		node.wrapperClass = wrapper;
		node.x = x;
		node.y = y;
		node.section = JsNumber.toString_(((fullSection.toDouble()).remainder(this._colorLimit)) - 1.0);
		node.number = this._nodeCount++;
		node.width = nodeWidth;
		node.height = height;
		node.square = this._redux;
		node.neo = this._neo;
		node.textX = nodeWidth / 2.0;
		node.textY = this._redux ? (isEvent ? ((padding / 2.0) + 3.0) : padding) : (padding / 2.0);
		node.text = measured;
		this._parts.add(node);
		return node;
	}

	double virtualHeight(String text, double width, double padding) {
		return (TimelineText.of(text, width, this._measurer, this._font, this._context.checkpoint).height + ((this._configFontSize * 1.1) * 0.5)) + padding;
	}

	TimelineTitle titleText(String title, double x) {
		double xHeight = this._measurer.measure(chars("x"), 0, 1, this._font).xHeight;
		double size = 4.0 * ((xHeight > 0.0) ? xHeight : (this._font.size / 2.0));
		FontSpec font = this._font.copy();
		font.size = size;
		font.weight = 700;
		double width = TimelineText.width(title, this._measurer, font);
		TextMetrics metrics = this._measurer.measure(chars("x"), 0, 1, font);
		double ink = 0.0;
		String t15824_l = title;
		int t15825_n = t15824_l.length;
		for (int t15826_i = 0; t15826_i < t15825_n; t15826_i++) {
			int c = t15824_l.codeUnitAt(t15826_i);
			{
				ink = math.max(ink, TimelineText.inkDescent(c) * size);
			}
		}
		double Y = 20.0;
		return TimelineTitle(TimelineText.shown(title), x, 20.0, size, x, 20.0 - JsMath.round(metrics.ascent), x + width, 20.0 + math.max(JsMath.round(metrics.descent), ink));
	}

	String title() {
		return ((this._document.diagramTitle ?? "").isEmpty) ? "" : FlowchartLabels.sanitizedString(this._document.diagramTitle!);
	}

	static TimelineLayoutStepTimelineBounds bounds(List<TimelinePart> parts, TimelinePart? skip) {
		TimelineLayoutStepTimelineBounds bounds = TimelineLayoutStepTimelineBounds();
		List<TimelinePart> t15827_l = parts;
		int t15828_n = t15827_l.length;
		for (int t15829_i = 0; t15829_i < t15828_n; t15829_i++) {
			TimelinePart part_ = t15827_l[t15829_i];
			{
				if (identical(part_, skip)) {
					continue;
				}
				TimelineNode? node = null;
				TimelineLine? line = null;
				TimelinePart t15830_s = part_;
				if ((node = t15830_s is TimelineNode ? t15830_s as TimelineNode : null) != null) {
					bounds = bounds.union(node!.x, node!.y, node!.x + node!.width, node!.y + node!.height);
					if (!node!.text.isEmpty) {
						double left = node!.x + node!.textX;
						double top = node!.y + node!.textY;
						bounds = bounds.union(left + node!.text.left, top + node!.text.top, left + node!.text.right, top + node!.text.bottom);
					}
				} else if ((line = t15830_s is TimelineLine ? t15830_s as TimelineLine : null) != null) {
					bounds = bounds.union(math.min(line!.x1, line!.x2), math.min(line!.y1, line!.y2), math.max(line!.x1, line!.x2), math.max(line!.y1, line!.y2));
				}
			}
		}
		return bounds;
	}
}
