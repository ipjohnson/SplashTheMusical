// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttLayoutStepStep {
	late final GanttDocument _document;
	late final GanttDb _db;
	late final GanttDiagramConfig _conf;
	late final DiagramRenderContext _context;
	double _now = 0.0;
	late final ITextMeasurer _measurer;
	late final String _family;
	double _barHeight = 0.0;
	double _gap = 0.0;
	double _topPadding = 0.0;
	double _leftPadding = 0.0;
	double _rightPadding = 0.0;
	double _gridLineStartPadding = 0.0;
	double _titleTopMargin = 0.0;
	double _fontSize = 0.0;
	double _numberSectionStyles = 0.0;
	final List<String> _categories = <String>[];
	final List<(String, double)> _categoryHeights = <(String, double)>[];
	double _width = 0.0;
	double _height = 0.0;
	late GanttTimeScale _scale;

	GanttLayoutStepStep(GanttDocument document, GanttDb db, MermaidConfig config, DiagramRenderContext context, double now) {
		this._document = document;
		this._db = db;
		this._conf = config.gantt;
		this._context = context;
		this._now = now;
		this._measurer = context.textMeasurer;
		MermaidValue? family = null;
		this._family = (((family = (config.themeVariables == null) ? null : config.themeVariables!.getItem("fontFamily")) != null) && (family!.kind == 3)) ? family!.string : "sans-serif";
		this._barHeight = this._conf.barHeight ?? 20.0;
		this._gap = this._barHeight + (this._conf.barGap ?? 4.0);
		this._topPadding = this._conf.topPadding ?? 50.0;
		this._leftPadding = this._conf.leftPadding ?? 75.0;
		this._rightPadding = this._conf.rightPadding ?? 75.0;
		this._gridLineStartPadding = this._conf.gridLineStartPadding ?? 35.0;
		this._titleTopMargin = this._conf.titleTopMargin ?? 25.0;
		this._fontSize = this._conf.fontSize ?? 11.0;
		this._numberSectionStyles = this._conf.numberSectionStyles ?? 4.0;
	}

	GanttLayout run() {
		this._width = this._conf.useWidth ?? 784.0;
		List<GanttDbTask> tasks = List.of(this._db.tasks);
		List<GanttDbTask> withoutVert = GanttLayoutStepStep.withoutVert(tasks);
		List<GanttDbTask> t11731_l = withoutVert;
		int t11732_n = t11731_l.length;
		for (int t11733_i = 0; t11733_i < t11732_n; t11733_i++) {
			GanttDbTask task = t11731_l[t11733_i];
			{
				if (!this._categories.contains(task.section)) {
					this._categories.add(task.section);
				}
			}
		}
		this._height = 2.0 * this._topPadding;
		if ((this._document.displayMode == "compact") || (this._conf.displayMode == "compact")) {
			List<(String, List<GanttDbTask>)> bySection = <(String, List<GanttDbTask>)>[];
			List<GanttDbTask> t11734_l = withoutVert;
			int t11735_n = t11734_l.length;
			for (int t11736_i = 0; t11736_i < t11735_n; t11736_i++) {
				GanttDbTask task = t11734_l[t11736_i];
				{
					int index = bySection.indexWhere(((String, List<GanttDbTask>) s) => s.$1 == task.section);
					if (index < 0) {
						bySection.add((task.section, <GanttDbTask>[task]));
					} else {
						bySection[index].$2.add(task);
					}
				}
			}
			int intersections = 0;
			List<(String, List<GanttDbTask>)> t11737_l = GanttLayoutStep.jsKeyOrder<(String, List<GanttDbTask>)>(bySection, ((String, List<GanttDbTask>) s) => s.$1);
			int t11738_n = t11737_l.length;
			for (int t11739_i = 0; t11739_i < t11738_n; t11739_i++) {
				(String, List<GanttDbTask>) t11740_e = t11737_l[t11739_i];
				String section = t11740_e.$1;
				List<GanttDbTask> list = t11740_e.$2;
				{
					int categoryHeight = GanttLayoutStepStep.maxIntersections(list!, intersections) + 1;
					intersections += categoryHeight;
					this._height += (categoryHeight.toDouble()) * this._gap;
					this.setHeight(section!, categoryHeight.toDouble());
				}
			}
		} else {
			this._height += (withoutVert.length.toDouble()) * this._gap;
			List<String> t11741_l = this._categories;
			int t11742_n = t11741_l.length;
			for (int t11743_i = 0; t11743_i < t11742_n; t11743_i++) {
				String category = t11741_l[t11743_i];
				{
					int count = 0;
					List<GanttDbTask> t11744_l = withoutVert;
					int t11745_n = t11744_l.length;
					for (int t11746_i = 0; t11746_i < t11745_n; t11746_i++) {
						GanttDbTask task = t11744_l[t11746_i];
						{
							if (task.section == category) {
								count++;
							}
						}
					}
					this.setHeight(category, count.toDouble());
				}
			}
		}
		this._context.checkpoint.check(0, 0);
		this._scale = GanttTimeScale(GanttLayoutStepStep.min(tasks, (GanttDbTask t) => t.startTime), GanttLayoutStepStep.max(tasks, (GanttDbTask t) => t.endTime), 0.0, (this._width - this._leftPadding) - this._rightPadding);
		List<GanttDbTask> sorted = GanttLayoutStepStep.stableSorted(tasks, GanttLayoutStepStep.taskCompare);
		List<GanttExcludeRange> excludes = this.excludeDays(sorted);
		(GanttAxis, GanttAxis?) t11747_t = this.grid();
		GanttAxis? bottom = t11747_t.$1;
		GanttAxis? top = t11747_t.$2;
		List<GanttDbTask> vertLast = GanttLayoutStepStep.withoutVert(sorted);
		List<GanttDbTask> t11748_l = sorted;
		int t11749_n = t11748_l.length;
		for (int t11750_i = 0; t11750_i < t11749_n; t11750_i++) {
			GanttDbTask task = t11748_l[t11750_i];
			{
				if (task.vert) {
					vertLast.add(task);
				}
			}
		}
		sorted = vertLast;
		(List<GanttBand>, List<GanttBar>) t11751_t = this.rects(sorted);
		List<GanttBand>? bands = t11751_t.$1;
		List<GanttBar>? bars = t11751_t.$2;
		List<GanttSectionTitle> titles = this.sectionTitles();
		List<List<CssRule>?> todayRules = List<List<CssRule>?>.filled(1, null);
		GanttTodayLine? today = this.today(todayRules);
		GanttTitle title = this.title();
		GanttDrawing drawing = GanttDrawing(excludes, bottom!, top, bands!, bars!, titles, today, title);
		GanttLayout t11752_new = GanttLayout(this._width, (!(this._conf.useMaxWidth ?? true)) ? this._height : null, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, this._width, this._height), drawing, todayRules[0]!);
		t11752_new.time = GanttTimeAxis(this._scale, this._leftPadding, this._titleTopMargin, this._height - this._titleTopMargin);
		t11752_new.sections = this._db.sections;
		return t11752_new;
	}

	void setHeight(String name, double height) {
		int index = this._categoryHeights.indexWhere(((String, double) c) => c.$1 == name);
		if (index < 0) {
			this._categoryHeights.add((name, height));
		} else {
			this._categoryHeights[index] = (name, height);
		}
	}

	static int maxIntersections(List<GanttDbTask> tasks, int orderOffset) {
		Float64List timeline = Float64List(tasks.length);
		timeline.fillRange(0, timeline.length, double.negativeInfinity);
		List<GanttDbTask> sorted = GanttLayoutStepStep.stableSorted(tasks, (GanttDbTask a, GanttDbTask b) {
			double byStart = (a.startTime ?? double.nan) - (b.startTime ?? double.nan);
			double compare = ((byStart != 0.0) && (!byStart.isNaN)) ? byStart : ((a.order - b.order).toDouble());
			return (compare < 0.0) ? (-1) : ((compare > 0.0) ? 1 : 0);
		});
		int max = 0;
		List<GanttDbTask> t11753_l = sorted;
		int t11754_n = t11753_l.length;
		for (int t11755_i = 0; t11755_i < t11754_n; t11755_i++) {
			GanttDbTask task = t11753_l[t11755_i];
			{
				for (int j = 0; j < timeline.length; j++) {
					if ((task.startTime ?? double.nan) >= timeline[j]) {
						timeline[j] = task.endTime ?? double.nan;
						task.order = j + orderOffset;
						max = math.max(max, j);
						break;
					}
				}
			}
		}
		return max;
	}

	static List<GanttDbTask> stableSorted(List<GanttDbTask> tasks, int Function(GanttDbTask, GanttDbTask) compare) {
		Int32List order = Int32List(tasks.length);
		for (int i = 0; i < order.length; i++) {
			order[i] = i;
		}
		ArraySort.sortIntSpanComparison(order, 0, order.length, (int a, int b) {
			int c = compare(tasks[a], tasks[b]);
			return (c != 0) ? c : (a - b);
		});
		List<GanttDbTask> sorted = <GanttDbTask>[];
		Int32List t11756_a = order;
		int t11757_o = 0;
		int t11758_n = order.length;
		for (int t11759_i = 0; t11759_i < t11758_n; t11759_i++) {
			int i = t11756_a[t11757_o + t11759_i];
			{
				sorted.add(tasks[i]);
			}
		}
		return sorted;
	}

	static List<GanttDbTask> withoutVert(List<GanttDbTask> tasks) {
		List<GanttDbTask> without = <GanttDbTask>[];
		List<GanttDbTask> t11760_l = tasks;
		int t11761_n = t11760_l.length;
		for (int t11762_i = 0; t11762_i < t11761_n; t11762_i++) {
			GanttDbTask task = t11760_l[t11762_i];
			{
				if (!task.vert) {
					without.add(task);
				}
			}
		}
		return without;
	}

	static int countWithoutVert(List<GanttDbTask> tasks) {
		int count = 0;
		List<GanttDbTask> t11763_l = tasks;
		int t11764_n = t11763_l.length;
		for (int t11765_i = 0; t11765_i < t11764_n; t11765_i++) {
			GanttDbTask task = t11763_l[t11765_i];
			{
				if (!task.vert) {
					count++;
				}
			}
		}
		return count;
	}

	static int taskCompare(GanttDbTask a, GanttDbTask b) {
		double x = a.startTime ?? double.nan;
		double y = b.startTime ?? double.nan;
		return (x > y) ? 1 : ((x < y) ? (-1) : 0);
	}

	static double min(List<GanttDbTask> tasks, double? Function(GanttDbTask) value) {
		double min = double.nan;
		List<GanttDbTask> t11766_l = tasks;
		int t11767_n = t11766_l.length;
		for (int t11768_i = 0; t11768_i < t11767_n; t11768_i++) {
			GanttDbTask task = t11766_l[t11768_i];
			{
				double? t11769_p;
				if ((((t11769_p = value(task)) != null) && (!t11769_p!.isNaN)) && (min.isNaN || (t11769_p! < min))) {
					min = t11769_p!;
				}
			}
		}
		return min;
	}

	static double max(List<GanttDbTask> tasks, double? Function(GanttDbTask) value) {
		double max = double.nan;
		List<GanttDbTask> t11770_l = tasks;
		int t11771_n = t11770_l.length;
		for (int t11772_i = 0; t11772_i < t11771_n; t11772_i++) {
			GanttDbTask task = t11770_l[t11772_i];
			{
				double? t11773_p;
				if ((((t11773_p = value(task)) != null) && (!t11773_p!.isNaN)) && (max.isNaN || (t11773_p! > max))) {
					max = t11773_p!;
				}
			}
		}
		return max;
	}

	List<GanttExcludeRange> excludeDays(List<GanttDbTask> tasks) {
		List<GanttExcludeRange> ranges = <GanttExcludeRange>[];
		if ((this._db.excludes.length == 0) && (this._db.includes.length == 0)) {
			return ranges;
		}
		double? minTime = null;
		double? maxTime = null;
		List<GanttDbTask> t11774_l = tasks;
		int t11775_n = t11774_l.length;
		for (int t11776_i = 0; t11776_i < t11775_n; t11776_i++) {
			GanttDbTask task = t11774_l[t11776_i];
			{
				double start = task.startTime ?? double.nan;
				double end = task.endTime ?? double.nan;
				if ((minTime == null) || ((minTime != null) && (start < minTime!))) {
					minTime = start;
				}
				if ((maxTime == null) || ((maxTime != null) && (end > maxTime!))) {
					maxTime = end;
				}
			}
		}
		double? t11777_p;
		double? t11778_p = null;
		if ((((t11777_p = minTime) == null) || ((t11778_p = maxTime) == null)) || (GanttLayoutStepStep.yearDiff(t11778_p!, t11777_p!) > 5.0)) {
			return ranges;
		}
		(double, double)? range = null;
		List<(double, double)> runs = <(double, double)>[];
		for (double d = t11777_p!; d <= t11778_p!; d = GanttDayjs.add(d, 1.0, "d")) {
			if (this._db.isInvalidDate(d)) {
				(double, double)? t11779_p;
				range = ((t11779_p = range) != null) ? (t11779_p!.$1, d) : (d, d);
			} else {
				(double, double)? t11780_p;
				if ((t11780_p = range) != null) {
					runs.add(t11780_p!);
					range = null;
				}
			}
		}
		double y = this._gridLineStartPadding;
		double height = (this._height - this._topPadding) - this._gridLineStartPadding;
		List<(double, double)> t11781_l = runs;
		int t11782_n = t11781_l.length;
		for (int t11783_i = 0; t11783_i < t11782_n; t11783_i++) {
			(double, double) t11784_e = t11781_l[t11783_i];
			double start = t11784_e.$1;
			double end = t11784_e.$2;
			{
				double dayStart = GanttLayoutStepStep.startOfDay(start);
				double dayEnd = (GanttLayoutStepStep.startOfDay(end) + 86400000.0) - 1.0;
				ranges.add(GanttExcludeRange("${this._context.svgId}-exclude-${GanttDayjs.format(start, "YYYY-MM-DD")}", this._scale.getItem(dayStart) + this._leftPadding, y, this._scale.getItem(dayEnd) - this._scale.getItem(dayStart), height));
			}
		}
		return ranges;
	}

	static double startOfDay(double time) {
		return JsDate.timeClip(JsDate.makeDate(JsDate.day(time), 0.0));
	}

	static double yearDiff(double a, double b) {
		double months = GanttLayoutStepStep.monthDiff(a, b) / 12.0;
		return (months < 0.0) ? (months.ceilToDouble() + 0.0) : months.floorToDouble();
	}

	static double monthDiff(double a, double b) {
		if (JsDate.date(a) < JsDate.date(b)) {
			return -GanttLayoutStepStep.monthDiff(b, a);
		}
		double whole = ((JsDate.year(b) - JsDate.year(a)) * 12.0) + (JsDate.month(b) - JsDate.month(a));
		double anchor = GanttDayjs.add(a, whole, "M");
		bool before = (b - anchor) < 0.0;
		double anchor2 = GanttDayjs.add(a, whole + ((before ? (-1) : 1).toDouble()), "M");
		double result = -(whole + ((b - anchor) / (before ? (anchor - anchor2) : (anchor2 - anchor))));
		return result.isNaN ? 0.0 : (result + 0.0);
	}

	(GanttAxis, GanttAxis?) grid() {
		String? user = null;
		String axisFormat = (((user = this._document.axisFormat) != null) && (user!.length > 0)) ? user! : ((this._document.dateFormat == "D") ? "%d" : (this._conf.axisFormat ?? "%Y-%m-%d"));
		double tickSize = ((-this._height) + this._topPadding) + this._gridLineStartPadding;
		String? tick = null;
		String? intervalText = (((tick = this._document.tickInterval) != null) && (tick!.length > 0)) ? tick! : this._conf.tickInterval;
		GanttTimeInterval? interval = this.tickInterval(intervalText);
		List<double> ticks = this._scale.ticks(interval);
		GanttAxis bottom = this.axis(false, this._leftPadding, this._height - 50.0, tickSize, ticks, axisFormat);
		GanttAxis? top = (this._conf.topAxis ?? false) ? this.axis(true, this._leftPadding, this._topPadding, tickSize, ticks, axisFormat) : null;
		return (bottom, top);
	}

	GanttTimeInterval? tickInterval(String? text) {
		int t11789_p = 0;
		if (((text == null) || (text!.length == 0)) || (((t11789_p = text!.codeUnitAt(0)) < 49) || (t11789_p > 57))) {
			return null;
		}
		int digits = 1;
		while ((digits < text!.length) && CharIsAscii.isAsciiDigit(text!.codeUnitAt(digits))) {
			digits++;
		}
		String unit = text!.substring(digits, text!.length);
		double? unitMs = (unit == "millisecond") ? 1.0 : ((unit == "second") ? 1000.0 : ((unit == "minute") ? 60000.0 : ((unit == "hour") ? 3600000.0 : ((unit == "day") ? 86400000.0 : ((unit == "week") ? 604800000.0 : ((unit == "month") ? 2628000000.0 : null))))));
		if (unitMs == null) {
			return null;
		}
		double every = doubleParse(text!.substring(0, 0 + digits), 0);
		double min = this._scale.domainStart;
		double max = this._scale.domainEnd;
		double estimated = (((min > max) || min.isNaN) || max.isNaN) ? double.infinity : ((max - min) / (every * unitMs!)).ceilToDouble();
		if (estimated > 10000.0) {
			return null;
		}
		return (unit == "millisecond") ? GanttTimeInterval.millisecond.every(every) : ((unit == "second") ? GanttTimeInterval.secondInterval.every(every) : ((unit == "minute") ? GanttTimeInterval.minuteInterval.every(every) : ((unit == "hour") ? GanttTimeInterval.hourInterval.every(every) : ((unit == "day") ? GanttTimeInterval.dayInterval.every(every) : ((unit == "week") ? GanttTimeInterval.weekStartingOn(this._document.weekday ?? 0).every(every) : GanttTimeInterval.monthInterval.every(every))))));
	}

	GanttAxis axis(bool top, double x, double y, double tickSize, List<double> ticks, String format) {
		double Offset = 0.5;
		int k = top ? (-1) : 1;
		String range0 = JsNumber.toString_(this._scale.rangeStart + 0.5);
		String range1 = JsNumber.toString_(this._scale.rangeEnd + 0.5);
		String outer = JsNumber.toString_((k.toDouble()) * tickSize);
		String domain = (tickSize != 0.0) ? "M${range0},${outer}V${JsNumber.toString_(0.5)}H${range1}V${outer}" : "M${range0},${JsNumber.toString_(0.5)}H${range1}";
		List<GanttTick> list = <GanttTick>[];
		List<double> t11790_l = ticks;
		int t11791_n = t11790_l.length;
		for (int t11792_i = 0; t11792_i < t11791_n; t11792_i++) {
			double tick = t11790_l[t11792_i];
			{
				list.add(GanttTick(this._scale.getItem(tick) + 0.5, GanttTimeFormat.format(format, tick)));
			}
		}
		return GanttAxis(top, x, y, tickSize, domain, list);
	}

	(List<GanttBand>, List<GanttBar>) rects(List<GanttDbTask> tasks) {
		List<GanttDbTask> withoutVert = GanttLayoutStepStep.withoutVert(tasks);
		List<GanttBand> bands = <GanttBand>[];
		Set<int> seen = <int>{};
		List<GanttDbTask> t11793_l = withoutVert;
		int t11794_n = t11793_l.length;
		for (int t11795_i = 0; t11795_i < t11794_n; t11795_i++) {
			GanttDbTask task = t11793_l[t11795_i];
			{
				if (!seen.add(task.order)) {
					continue;
				}
				int index = this._categories.indexOf(task.section);
				String cls = (index < 0) ? "section section0" : "section section${JsNumber.toString_((index.toDouble()).remainder(this._numberSectionStyles))}";
				bands.add(GanttBand((((task.order.toDouble()) * this._gap) + this._topPadding) - 2.0, this._width - (this._rightPadding / 2.0), this._gap, cls));
			}
		}
		List<GanttBar> bars = <GanttBar>[];
		FontSpec measureFont = FontSpec.ofStringDoubleIntFontStyle(this._family, this._fontSize, 400, 0);
		List<GanttDbTask> t11796_l = tasks;
		int t11797_n = t11796_l.length;
		for (int t11798_i = 0; t11798_i < t11797_n; t11798_i++) {
			GanttDbTask task = t11796_l[t11798_i];
			{
				double start = this._scale.getItem(task.startTime ?? double.nan);
				double end = this._scale.getItem(task.endTime ?? double.nan);
				double renderEnd = this._scale.getItem(task.renderEndTime ?? (task.endTime ?? double.nan));
				double x = task.milestone ? (((start + this._leftPadding) + (0.5 * (end - start))) - (0.5 * this._barHeight)) : (start + this._leftPadding);
				double y = task.vert ? this._gridLineStartPadding : (((task.order.toDouble()) * this._gap) + this._topPadding);
				double width = task.milestone ? this._barHeight : (task.vert ? (0.08 * this._barHeight) : (renderEnd - start));
				double height = task.vert ? (((withoutVert.length.toDouble()) * this._gap) + (this._barHeight * 2.0)) : this._barHeight;
				double centerX = (start + this._leftPadding) + (0.5 * (end - start));
				double centerY = (((task.order.toDouble()) * this._gap) + this._topPadding) + (0.5 * this._barHeight);
				double secNum = this.sectionNumber(task.section);
				String id = "${this._context.svgId}-${task.id ?? "undefined"}";
				String text = EntityCodes.decodeCharSpan(chars(task.name), 0, task.name.length);
				Uint16List t11799_a = chars(GanttLayoutStepStep.collapse(text));
				double textWidth = this._measurer.measure(t11799_a, 0, t11799_a.length, measureFont).width;
				bars.add(GanttBar(task, id, x, y, width, height, centerX, centerY, GanttLayoutStepStep.barClass(task, secNum), this.text(task, id, text, textWidth, secNum, start, end, renderEnd)));
			}
		}
		return (bands, bars);
	}

	double sectionNumber(String section) {
		double secNum = 0.0;
		for (int i = 0; i < this._categories.length; i++) {
			if (this._categories[i] == section) {
				secNum = (i.toDouble()).remainder(this._numberSectionStyles);
			}
		}
		return secNum;
	}

	static String barClass(GanttDbTask task, double secNum) {
		String taskClass = "";
		if (task.active) {
			taskClass = task.crit ? " activeCrit" : " active";
		} else if (task.done) {
			taskClass = task.crit ? " doneCrit" : " done";
		} else if (task.crit) {
			taskClass = " crit";
		}
		if (taskClass.length == 0) {
			taskClass = " task";
		}
		if (task.milestone) {
			taskClass = " milestone ${taskClass}";
		}
		if (task.vert) {
			taskClass = " vert ${taskClass}";
		}
		return "task${taskClass}${JsNumber.toString_(secNum)} ${StringJoin.joinCharIEnumerable(32, task.classes)}";
	}

	GanttBarText text(GanttDbTask task, String id, String text, double textWidth, double secNum, double start, double end, double renderEnd) {
		double startX = start;
		double endX = renderEnd;
		if (task.milestone) {
			startX += (0.5 * (end - start)) - (0.5 * this._barHeight);
			endX = startX + this._barHeight;
		}
		double x;
		if (task.vert) {
			x = start + this._leftPadding;
		} else if (textWidth > (endX - startX)) {
			x = (((endX + textWidth) + (1.5 * this._leftPadding)) > this._width) ? ((startX + this._leftPadding) - 5.0) : ((endX + this._leftPadding) + 5.0);
		} else {
			x = (((endX - startX) / 2.0) + startX) + this._leftPadding;
		}
		double y = task.vert ? ((this._gridLineStartPadding + ((GanttLayoutStepStep.countWithoutVert(this._db.tasks).toDouble()) * this._gap)) + 60.0) : (((((task.order.toDouble()) * this._gap) + (this._barHeight / 2.0)) + ((this._fontSize / 2.0) - 2.0)) + this._topPadding);
		double classEnd = task.milestone ? (start + this._barHeight) : end;
		String classStr = StringJoin.joinCharIEnumerable(32, task.classes);
		String num_ = JsNumber.toString_(secNum);
		String taskType = "";
		if (task.active) {
			taskType = "${task.crit ? "activeCritText" : "activeText"}${num_}";
		}
		if (task.done) {
			taskType = "${taskType}${"${task.crit ? " doneCritText" : " doneText"}${num_}"}";
		} else if (task.crit) {
			taskType = "${taskType}${" critText${num_}"}";
		}
		if (task.milestone) {
			taskType = "${taskType} milestoneText";
		}
		if (task.vert) {
			taskType = "${taskType} vertText";
		}
		String cls;
		String anchor;
		String widthText = JsNumber.toString_(textWidth);
		if (textWidth > (classEnd - start)) {
			if (((classEnd + textWidth) + (1.5 * this._leftPadding)) > this._width) {
				cls = "${classStr} taskTextOutsideLeft taskTextOutside${num_} ${taskType}";
				anchor = "end";
			} else {
				cls = "${classStr} taskTextOutsideRight taskTextOutside${num_} ${taskType} width-${widthText}";
				anchor = "start";
			}
		} else {
			cls = "${classStr} taskText taskText${num_} ${taskType} width-${widthText}";
			anchor = "middle";
		}
		double size = task.vert ? 15.0 : this._fontSize;
		if (task.vert) {
			anchor = "middle";
		}
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(this._family, size, task.classes.contains("clickable") ? 700 : 400, task.milestone ? 1 : 0);
		GanttBox box = this.textBox(GanttLayoutStepStep.collapse(text), font, x, y, anchor);
		return GanttBarText("${id}-text", text, x, y, this._fontSize, cls, box);
	}

	GanttBox textBox(String text, FontSpec font, double x, double baseline, String anchor) {
		TextMetrics metrics = this._measurer.measure(chars(text), 0, text.length, font);
		double ascent = GanttLayoutStepStep.jsMathRound(metrics.ascent);
		double left = (anchor == "middle") ? (x - (metrics.width / 2.0)) : ((anchor == "end") ? (x - metrics.width) : x);
		return GanttBox.ofDoubleDoubleDoubleDouble(left, baseline - ascent, metrics.width, ascent + GanttLayoutStepStep.jsMathRound(metrics.descent));
	}

	List<GanttSectionTitle> sectionTitles() {
		List<GanttSectionTitle> titles = <GanttSectionTitle>[];
		List<(String, double)> ordered = GanttLayoutStep.jsKeyOrder<(String, double)>(this._categoryHeights, ((String, double) c) => c.$1);
		MermaidValue? fontSizeValue = this._conf.sectionFontSize;
		String fontSize = ((fontSizeValue == null) || (fontSizeValue!.kind == 0)) ? "undefined" : PreambleParser.toJsString(fontSizeValue!);
		double size = JsDate.toNumber(chars(fontSize), 0, fontSize.length);
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(this._family, (size.isFinite && (size > 0.0)) ? size : 16.0, 400, 0);
		double prevGap = 0.0;
		for (int i = 0; i < ordered.length; i++) {
			(String, double) t11800_t = ordered[i];
			String? name = t11800_t.$1;
			double rows = t11800_t.$2;
			double y;
			if (i > 0) {
				prevGap += ordered[i - 1].$2;
				y = (((rows * this._gap) / 2.0) + (prevGap * this._gap)) + this._topPadding;
			} else {
				y = ((rows * this._gap) / 2.0) + this._topPadding;
			}
			List<String> lines = GanttLayoutStepStep.splitLines(EntityCodes.decodeCharSpan(chars(name!), 0, name!.length));
			double dy = ((-(lines.length - 1)).toDouble()) / 2.0;
			int index = this._categories.indexOf(name!);
			String cls = (index < 0) ? "sectionTitle" : "sectionTitle sectionTitle${JsNumber.toString_((index.toDouble()).remainder(this._numberSectionStyles))}";
			titles.add(GanttSectionTitle(name!, lines, y, dy, fontSize, cls, this.titleBox(lines, font, y, dy)));
		}
		return titles;
	}

	GanttBox titleBox(List<String> lines, FontSpec font, double y, double dy) {
		double width = 0.0;
		bool anyText = false;
		List<String> t11801_l = lines;
		int t11802_n = t11801_l.length;
		for (int t11803_i = 0; t11803_i < t11802_n; t11803_i++) {
			String line = t11801_l[t11803_i];
			{
				String collapsed = GanttLayoutStepStep.collapse(line);
				anyText |= collapsed.length > 0;
				width = math.max(width, this._measurer.measure(chars(collapsed), 0, collapsed.length, font).width);
			}
		}
		if (!anyText) {
			return GanttBox();
		}
		TextMetrics metrics = this._measurer.measure(chars("x"), 0, 1, font);
		double lineHeight = GanttLayoutStepStep.jsMathRound(metrics.ascent) + GanttLayoutStepStep.jsMathRound(metrics.descent);
		double first = y + (dy * font.size);
		return GanttBox.ofDoubleDoubleDoubleDouble(10.0, first - (lineHeight / 2.0), width, (((lines.length - 1).toDouble()) * font.size) + lineHeight);
	}

	GanttTodayLine? today(List<List<CssRule>?> rules) {
		rules[0] = <CssRule>[];
		String marker = this._document.todayMarker ?? "";
		if (marker == "off") {
			return null;
		}
		String? styleClass = null;
		if (marker.length > 0) {
			styleClass = "stm-style-0";
			List<CssDeclaration?> declarations = FlowchartStyles.declarations(StringReplace.replaceStringCharChar(marker, 44, 59), false, false);
			rules[0]!.add(CssStyleRule.ofIReadOnlyListCssDeclarationSpan(<CssSelector>[CssSelector.parse("line.${styleClass!}")], declarations, 0, declarations.length));
		}
		double x = this._scale.getItem(this._now) + this._leftPadding;
		return GanttTodayLine(x, this._titleTopMargin, this._height - this._titleTopMargin, styleClass);
	}

	GanttTitle title() {
		String text = EntityCodes.decodeCharSpan(chars(this._db.title), 0, this._db.title.length);
		double x = this._width / 2.0;
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(this._family, 18.0, 400, 0);
		String collapsed = GanttLayoutStepStep.collapse(text);
		GanttBox box = (collapsed.length == 0) ? (GanttBox()) : this.textBox(collapsed, font, x, this._titleTopMargin, "middle");
		return GanttTitle(text, x, this._titleTopMargin, box);
	}

	static List<String> splitLines(String text) {
		List<String> lines = <String>[];
		int start = 0;
		int at = 0;
		while (at < text.length) {
			int length = GanttLayoutStepStep.breakLength(text, at);
			if (length > 0) {
				lines.add(text.substring(start, at));
				at += length;
				start = at;
			} else {
				at++;
			}
		}
		lines.add(text.substring(start, text.length));
		return lines;
	}

	static int breakLength(String text, int at) {
		if (((((at + 3) > text.length) || (text.codeUnitAt(at) != 60)) || (InvariantCase.toLowerInvariantChar(text.codeUnitAt(at + 1)) != 98)) || (InvariantCase.toLowerInvariantChar(text.codeUnitAt(at + 2)) != 114)) {
			return 0;
		}
		int end = at + 3;
		while ((end < text.length) && PreambleParser.isSpace(text.codeUnitAt(end))) {
			end++;
		}
		if ((end < text.length) && (text.codeUnitAt(end) == 47)) {
			end++;
		}
		return ((end < text.length) && (text.codeUnitAt(end) == 62)) ? ((end + 1) - at) : 0;
	}

	static String collapse(String text) {
		int t11804_b = text.length;
		StringBuffer builder = StringBuffer();
		bool space = false;
		String t11805_l = text;
		int t11806_n = t11805_l.length;
		for (int t11807_i = 0; t11807_i < t11806_n; t11807_i++) {
			int c = t11805_l.codeUnitAt(t11807_i);
			{
				if ((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) {
					space = builder.length > 0;
					continue;
				}
				if (space) {
					(builder..writeCharCode(32));
					space = false;
				}
				(builder..writeCharCode(c));
			}
		}
		return builder.toString();
	}

	static double jsMathRound(double value) {
		return JsMath.round(value);
	}
}
