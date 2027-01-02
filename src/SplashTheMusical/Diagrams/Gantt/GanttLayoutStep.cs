// Upstream: packages/mermaid/src/diagrams/gantt/ganttRenderer.js
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The arithmetic of <c>ganttRenderer.js</c>'s <c>draw</c> at mermaid 12.3.0: the rows of the tasks, in compact mode
/// packed by <c>getMaxIntersections</c>, the height, the time scale over the tasks' dates, the excluded days, the
/// axes and their ticks, the section bands, the task bars and texts, the section titles, the today marker and the
/// title.
/// </summary>
/// <remarks>
/// mermaid.js sizes the chart to the width of the SVG's parent element. STM has none, so it takes the 784 pixels of
/// the body of mermaid-cli's and the oracle's 800 pixel page, unless <c>gantt.useWidth</c> is set. A task's text is
/// placed by its width in the 11 pixel regular face, which is what <c>getBBox</c> measures before the text has its
/// class, and boxed in the face and size its classes give it.
/// </remarks>
internal static class GanttLayoutStep
{
	/// <summary>The width of the oracle page's body: puppeteer's 800 pixel viewport less the body's 8 pixel margins.</summary>
	public const double PageWidth = 784;

	internal const string TodayStyleClass = "stm-style-0";

	private const int MaxTickCount = 10000;

	public static GanttLayout Run(GanttDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var now = LocalTime(context.Now);
		var db = GanttDb.ResolveOrRefuse(document, now);
		var step = new Step(document, db, config, context, now);
		try
		{
			return step.Run();
		}
		catch (GanttScriptException e)
		{
			// drawExcludeDays formats each day in the dateFormat, which throws on a token whose dayjs plugin mermaid does not load.
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
	}

	/// <summary>The wall-clock time of <paramref name="now"/> in its offset, which <see cref="JsDate"/> reads as local time.</summary>
	internal static double LocalTime(DateTimeOffset now) => now.ToUnixTimeMilliseconds() + now.Offset.TotalMilliseconds;

	/// <summary>
	/// The interval of <c>/^([1-9]\d*)(millisecond|second|minute|hour|day|week|month)$/</c>, or <c>null</c> for d3's
	/// automatic ticks when the text does not match or the interval would give more than 10,000 ticks.
	/// <paramref name="unit"/> is the text's unit.
	/// </summary>
	internal static GanttTimeInterval? TickInterval(string? text, double min, double max, DayOfWeek? weekday, out string unit)
	{
		unit = "";
		if (text is null || text.Length == 0 || text[0] is < '1' or > '9')
		{
			return null;
		}

		var digits = 1;
		while (digits < text.Length && char.IsAsciiDigit(text[digits]))
		{
			digits++;
		}

		unit = text[digits..];
		double? unitMs = unit switch
		{
			"millisecond" => 1,
			"second" => 1000,
			"minute" => 60_000,
			"hour" => 3_600_000,
			"day" => JsDate.MsPerDay,
			"week" => JsDate.MsPerDay * 7,
			"month" => JsDate.MsPerDay * 365 / 12,
			_ => null,
		};
		if (unitMs is not { } ms)
		{
			return null;
		}

		var every = double.Parse(text.AsSpan(0, digits), NumberStyles.None, CultureInfo.InvariantCulture);
		var estimated = min > max || double.IsNaN(min) || double.IsNaN(max) ? double.PositiveInfinity : Math.Ceiling((max - min) / (every * ms));
		if (estimated > MaxTickCount)
		{
			return null;
		}

		return unit switch
		{
			"millisecond" => GanttTimeInterval.Millisecond.Every(every),
			"second" => GanttTimeInterval.SecondInterval.Every(every),
			"minute" => GanttTimeInterval.MinuteInterval.Every(every),
			"hour" => GanttTimeInterval.HourInterval.Every(every),
			"day" => GanttTimeInterval.DayInterval.Every(every),
			"week" => GanttTimeInterval.WeekStartingOn((int)(weekday ?? DayOfWeek.Sunday)).Every(every),
			_ => GanttTimeInterval.MonthInterval.Every(every),
		};
	}

	/// <summary>The rule of the style a <c>todayMarker</c> statement gives, on a line with the class <see cref="TodayStyleClass"/>.</summary>
	internal static CssStyleRule TodayRule(string marker) =>
		new([CssSelector.Parse("line." + TodayStyleClass)], Flowchart.FlowchartStyles.Declarations(marker.Replace(',', ';'), important: false, colorAsFill: false));

	private sealed class Step
	{
		private readonly GanttDocument _document;
		private readonly GanttDb _db;
		private readonly GanttDiagramConfig _conf;
		private readonly DiagramRenderContext _context;
		private readonly double _now;
		private readonly ITextMeasurer _measurer;
		private readonly string _family;
		private readonly double _barHeight;
		private readonly double _gap;
		private readonly double _topPadding;
		private readonly double _leftPadding;
		private readonly double _rightPadding;
		private readonly double _gridLineStartPadding;
		private readonly double _titleTopMargin;
		private readonly double _fontSize;
		private readonly double _numberSectionStyles;
		private readonly List<string> _categories = [];
		private readonly List<(string Name, double Height)> _categoryHeights = [];
		private double _width;
		private double _height;
		private GanttTimeScale _scale = null!;

		public Step(GanttDocument document, GanttDb db, MermaidConfig config, DiagramRenderContext context, double now)
		{
			_document = document;
			_db = db;
			_conf = config.Gantt;
			_context = context;
			_now = now;
			_measurer = context.TextMeasurer;
			_family = config.ThemeVariables?["fontFamily"] is { Kind: MermaidValueKind.String } family ? family.String! : "sans-serif";
			_barHeight = _conf.BarHeight ?? 20;
			_gap = _barHeight + (_conf.BarGap ?? 4);
			_topPadding = _conf.TopPadding ?? 50;
			_leftPadding = _conf.LeftPadding ?? 75;
			_rightPadding = _conf.RightPadding ?? 75;
			_gridLineStartPadding = _conf.GridLineStartPadding ?? 35;
			_titleTopMargin = _conf.TitleTopMargin ?? 25;
			_fontSize = _conf.FontSize ?? 11;
			_numberSectionStyles = _conf.NumberSectionStyles ?? 4;
		}

		public GanttLayout Run()
		{
			_width = _conf.UseWidth ?? PageWidth;
			var tasks = new List<GanttDbTask>(_db.Tasks);
			var withoutVert = WithoutVert(tasks);
			foreach (var task in withoutVert)
			{
				if (!_categories.Contains(task.Section))
				{
					_categories.Add(task.Section);
				}
			}

			_height = 2 * _topPadding;
			if (_document.DisplayMode == "compact" || _conf.DisplayMode == "compact")
			{
				var bySection = new List<(string Section, List<GanttDbTask> Tasks)>();
				foreach (var task in withoutVert)
				{
					var index = bySection.FindIndex(s => s.Section == task.Section);
					if (index < 0)
					{
						bySection.Add((task.Section, [task]));
					}
					else
					{
						bySection[index].Tasks.Add(task);
					}
				}

				var intersections = 0;
				foreach (var (section, list) in JsKeyOrder(bySection, s => s.Section))
				{
					var categoryHeight = MaxIntersections(list, intersections) + 1;
					intersections += categoryHeight;
					_height += categoryHeight * _gap;
					SetHeight(section, categoryHeight);
				}
			}
			else
			{
				_height += withoutVert.Count * _gap;
				foreach (var category in _categories)
				{
					var count = 0;
					foreach (var task in withoutVert)
					{
						if (task.Section == category)
						{
							count++;
						}
					}

					SetHeight(category, count);
				}
			}

			_context.Checkpoint.Check();
			_scale = new GanttTimeScale(Min(tasks, t => t.StartTime), Max(tasks, t => t.EndTime), 0, _width - _leftPadding - _rightPadding);
			var sorted = StableSorted(tasks, TaskCompare);
			var excludes = ExcludeDays(sorted);
			var (bottom, top) = Grid();
			var vertLast = WithoutVert(sorted);
			foreach (var task in sorted)
			{
				if (task.Vert)
				{
					vertLast.Add(task);
				}
			}

			sorted = vertLast;
			var (bands, bars) = Rects(sorted);
			var titles = SectionTitles();
			var today = Today(out var todayRules);
			var title = Title();

			// The chart starts at the highest thing it draws when the frame has the title, unless it has an axis on top.
			var start = _context.TitleInFrame && !(_conf.TopAxis ?? false) ? Math.Max(0, Top(excludes, bottom, bands, bars, titles)) : 0;
			var drawing = new GanttDrawing(excludes, bottom, top, bands, bars, titles, today, title);
			return new GanttLayout(
				_width,
				!(_conf.UseMaxWidth ?? true) ? _height - start : null,
				new SvgViewBox(0, start, _width, _height - start),
				drawing,
				todayRules)
			{
				Time = new GanttTimeAxis(_scale, _leftPadding, _titleTopMargin, _height - _titleTopMargin),
				Sections = _db.Sections,
			};
		}

		/// <summary>The top of what the chart draws under its title: the today line's, or that of a mark or a text above it.</summary>
		/// <remarks>The box of a text has its ascent rounded, which can be half a pixel low.</remarks>
		private double Top(List<GanttExcludeRange> excludes, GanttAxis axis, List<GanttBand> bands, List<GanttBar> bars, List<GanttSectionTitle> titles)
		{
			var top = Math.Min(_titleTopMargin, axis.TranslateY + Math.Min(0, axis.TickSize));
			foreach (var range in excludes)
			{
				top = Math.Min(top, range.Y);
			}

			foreach (var band in bands)
			{
				top = Math.Min(top, band.Y);
			}

			foreach (var bar in bars)
			{
				// A milestone is the bar's square on its corner, which is higher than the bar, and a bar's stroke is two wide.
				top = Math.Min(top, bar.Y - 1 - (bar.Task.Milestone ? 0.07 * bar.Height : 0));
				if (bar.Text.Box.Width > 0)
				{
					top = Math.Min(top, bar.Text.Box.Y - 0.5);
				}
			}

			foreach (var title in titles)
			{
				if (title.Box.Width > 0)
				{
					top = Math.Min(top, title.Box.Y - 0.5);
				}
			}

			return top;
		}

		/// <summary><c>categoryHeights[name] = height</c>, which keeps the place of a name it already has.</summary>
		private void SetHeight(string name, double height)
		{
			var index = _categoryHeights.FindIndex(c => c.Name == name);
			if (index < 0)
			{
				_categoryHeights.Add((name, height));
			}
			else
			{
				_categoryHeights[index] = (name, height);
			}
		}

		/// <summary>
		/// <c>getMaxIntersections</c>: each task, by start, on the first row whose last task ends by its start, from
		/// <paramref name="orderOffset"/> on. It returns the last row it used, less the offset.
		/// </summary>
		private static int MaxIntersections(List<GanttDbTask> tasks, int orderOffset)
		{
			var timeline = new double[tasks.Count];
			Array.Fill(timeline, double.NegativeInfinity);
			var sorted = StableSorted(tasks, (a, b) =>
			{
				var byStart = (a.StartTime ?? double.NaN) - (b.StartTime ?? double.NaN);
				var compare = byStart != 0 && !double.IsNaN(byStart) ? byStart : a.Order - b.Order;
				return compare < 0 ? -1 : compare > 0 ? 1 : 0;
			});
			var max = 0;
			foreach (var task in sorted)
			{
				for (var j = 0; j < timeline.Length; j++)
				{
					if ((task.StartTime ?? double.NaN) >= timeline[j])
					{
						timeline[j] = task.EndTime ?? double.NaN;
						task.Order = j + orderOffset;
						max = Math.Max(max, j);
						break;
					}
				}
			}

			return max;
		}

		/// <summary>The tasks sorted by <paramref name="compare"/>, in their order where it ties.</summary>
		private static List<GanttDbTask> StableSorted(List<GanttDbTask> tasks, Comparison<GanttDbTask> compare)
		{
			var order = new int[tasks.Count];
			for (var i = 0; i < order.Length; i++)
			{
				order[i] = i;
			}

			Array.Sort(order, (a, b) =>
			{
				var c = compare(tasks[a], tasks[b]);
				return c != 0 ? c : a - b;
			});
			var sorted = new List<GanttDbTask>(order.Length);
			foreach (var i in order)
			{
				sorted.Add(tasks[i]);
			}

			return sorted;
		}

		private static List<GanttDbTask> WithoutVert(List<GanttDbTask> tasks)
		{
			var without = new List<GanttDbTask>(tasks.Count);
			foreach (var task in tasks)
			{
				if (!task.Vert)
				{
					without.Add(task);
				}
			}

			return without;
		}

		private static int CountWithoutVert(IReadOnlyList<GanttDbTask> tasks)
		{
			var count = 0;
			foreach (var task in tasks)
			{
				if (!task.Vert)
				{
					count++;
				}
			}

			return count;
		}

		private static int TaskCompare(GanttDbTask a, GanttDbTask b)
		{
			var x = a.StartTime ?? double.NaN;
			var y = b.StartTime ?? double.NaN;
			return x > y ? 1 : x < y ? -1 : 0;
		}

		/// <summary>d3's <c>min</c>, which skips <c>undefined</c> and NaN, or NaN when every value is.</summary>
		private static double Min(List<GanttDbTask> tasks, Func<GanttDbTask, double?> value)
		{
			var min = double.NaN;
			foreach (var task in tasks)
			{
				if (value(task) is { } v && !double.IsNaN(v) && (double.IsNaN(min) || v < min))
				{
					min = v;
				}
			}

			return min;
		}

		private static double Max(List<GanttDbTask> tasks, Func<GanttDbTask, double?> value)
		{
			var max = double.NaN;
			foreach (var task in tasks)
			{
				if (value(task) is { } v && !double.IsNaN(v) && (double.IsNaN(max) || v > max))
				{
					max = v;
				}
			}

			return max;
		}

		/// <summary>
		/// <c>drawExcludeDays</c>: a rect over each run of excluded days from the first start to the last end, when the
		/// chart spans no more than five years. A run that reaches the last day is not drawn, as mermaid.js closes a run
		/// only at a day that is not excluded.
		/// </summary>
		private List<GanttExcludeRange> ExcludeDays(List<GanttDbTask> tasks)
		{
			var ranges = new List<GanttExcludeRange>();
			if (_db.Excludes.Count == 0 && _db.Includes.Count == 0)
			{
				return ranges;
			}

			double? minTime = null;
			double? maxTime = null;
			foreach (var task in tasks)
			{
				var start = task.StartTime ?? double.NaN;
				var end = task.EndTime ?? double.NaN;
				if (minTime is null || start < minTime)
				{
					minTime = start;
				}

				if (maxTime is null || end > maxTime)
				{
					maxTime = end;
				}
			}

			if (minTime is not { } first || maxTime is not { } last || YearDiff(last, first) > 5)
			{
				return ranges;
			}

			(double Start, double End)? range = null;
			var runs = new List<(double Start, double End)>();
			for (var d = first; d <= last; d = GanttDayjs.Add(d, 1, "d"))
			{
				if (_db.IsInvalidDate(d))
				{
					range = range is { } open ? (open.Start, d) : (d, d);
				}
				else if (range is { } closed)
				{
					runs.Add(closed);
					range = null;
				}
			}

			var y = _gridLineStartPadding;
			var height = _height - _topPadding - _gridLineStartPadding;
			foreach (var (start, end) in runs)
			{
				var dayStart = StartOfDay(start);
				var dayEnd = StartOfDay(end) + JsDate.MsPerDay - 1;
				ranges.Add(new GanttExcludeRange(
					_context.SvgId + "-exclude-" + GanttDayjs.Format(start, "YYYY-MM-DD"),
					_scale[dayStart] + _leftPadding,
					y,
					_scale[dayEnd] - _scale[dayStart],
					height));
			}

			return ranges;
		}

		private static double StartOfDay(double time) => JsDate.TimeClip(JsDate.MakeDate(JsDate.Day(time), 0));

		/// <summary>dayjs's <c>diff(other, 'year')</c>: the months between the dates, as <c>monthDiff</c> counts them, over 12, toward zero.</summary>
		private static double YearDiff(double a, double b)
		{
			var months = MonthDiff(a, b) / 12;
			return months < 0 ? Math.Ceiling(months) + 0.0 : Math.Floor(months);
		}

		private static double MonthDiff(double a, double b)
		{
			if (JsDate.Date(a) < JsDate.Date(b))
			{
				return -MonthDiff(b, a);
			}

			var whole = ((JsDate.Year(b) - JsDate.Year(a)) * 12) + (JsDate.Month(b) - JsDate.Month(a));
			var anchor = GanttDayjs.Add(a, whole, "M");
			var before = b - anchor < 0;
			var anchor2 = GanttDayjs.Add(a, whole + (before ? -1 : 1), "M");
			var result = -(whole + ((b - anchor) / (before ? anchor - anchor2 : anchor2 - anchor)));
			return double.IsNaN(result) ? 0 : result + 0.0;
		}

		/// <summary><c>makeGrid</c>: the bottom axis, and the top axis when <c>gantt.topAxis</c> is set.</summary>
		private (GanttAxis Bottom, GanttAxis? Top) Grid()
		{
			var axisFormat = _document.AxisFormat is { Length: > 0 } user ? user
				: _document.DateFormat == "D" ? "%d"
				: _conf.AxisFormat ?? "%Y-%m-%d";
			var tickSize = -_height + _topPadding + _gridLineStartPadding;
			var intervalText = _document.TickInterval is { Length: > 0 } tick ? tick : _conf.TickInterval;
			var interval = TickInterval(intervalText, _scale.DomainStart, _scale.DomainEnd, _document.Weekday, out _);
			var ticks = _scale.Ticks(interval);
			var bottom = Axis(top: false, _leftPadding, _height - 50, tickSize, ticks, axisFormat);
			var top = (_conf.TopAxis ?? false) ? Axis(top: true, _leftPadding, _topPadding, tickSize, ticks, axisFormat) : null;
			return (bottom, top);
		}

		/// <summary>
		/// d3's <c>axisBottom</c> or <c>axisTop</c> with <c>tickSize(size)</c>: a tick half a pixel right of each date's
		/// place, and the domain path with ends as long as the ticks.
		/// </summary>
		private GanttAxis Axis(bool top, double x, double y, double tickSize, List<double> ticks, string format)
		{
			const double Offset = 0.5;
			var k = top ? -1 : 1;
			var range0 = JsNumber.ToString(_scale.RangeStart + Offset);
			var range1 = JsNumber.ToString(_scale.RangeEnd + Offset);
			var outer = JsNumber.ToString(k * tickSize);
			var domain = tickSize != 0
				? string.Concat("M", range0, ",", outer, "V", JsNumber.ToString(Offset), "H", range1, "V", outer)
				: string.Concat("M", range0, ",", JsNumber.ToString(Offset), "H", range1);
			var list = new List<GanttTick>(ticks.Count);
			foreach (var tick in ticks)
			{
				list.Add(new GanttTick(_scale[tick] + Offset, GanttTimeFormat.Format(format, tick)));
			}

			return new GanttAxis(top, x, y, tickSize, domain, list);
		}

		/// <summary><c>drawRects</c>: a band for each row, then a bar and a text for each task.</summary>
		private (List<GanttBand> Bands, List<GanttBar> Bars) Rects(List<GanttDbTask> tasks)
		{
			var withoutVert = WithoutVert(tasks);
			var bands = new List<GanttBand>();
			var seen = new HashSet<int>();
			foreach (var task in withoutVert)
			{
				if (!seen.Add(task.Order))
				{
					continue;
				}

				var index = _categories.IndexOf(task.Section);
				var cls = index < 0 ? "section section0" : "section section" + JsNumber.ToString(index % _numberSectionStyles);
				bands.Add(new GanttBand((task.Order * _gap) + _topPadding - 2, _width - (_rightPadding / 2), _gap, cls));
			}

			var bars = new List<GanttBar>(tasks.Count);
			var measureFont = new FontSpec(_family, _fontSize);
			foreach (var task in tasks)
			{
				var start = _scale[task.StartTime ?? double.NaN];
				var end = _scale[task.EndTime ?? double.NaN];
				var renderEnd = _scale[task.RenderEndTime ?? task.EndTime ?? double.NaN];
				var x = task.Milestone ? start + _leftPadding + (0.5 * (end - start)) - (0.5 * _barHeight) : start + _leftPadding;
				var y = task.Vert ? _gridLineStartPadding : (task.Order * _gap) + _topPadding;
				var width = task.Milestone ? _barHeight : task.Vert ? 0.08 * _barHeight : renderEnd - start;
				var height = task.Vert ? (withoutVert.Count * _gap) + (_barHeight * 2) : _barHeight;
				var centerX = start + _leftPadding + (0.5 * (end - start));
				var centerY = (task.Order * _gap) + _topPadding + (0.5 * _barHeight);
				var secNum = SectionNumber(task.Section);
				var id = _context.SvgId + "-" + (task.Id ?? "undefined");
				var text = EntityCodes.Decode(task.Name);
				var textWidth = _measurer.Measure(Collapse(text), measureFont).Width;
				bars.Add(new GanttBar(task, id, x, y, width, height, centerX, centerY, BarClass(task, secNum), Text(task, id, text, textWidth, secNum, start, end, renderEnd)));
			}

			return (bands, bars);
		}

		/// <summary>The index of the section among the sections with tasks, modulo <c>numberSectionStyles</c>.</summary>
		private double SectionNumber(string section)
		{
			var secNum = 0.0;
			for (var i = 0; i < _categories.Count; i++)
			{
				if (_categories[i] == section)
				{
					secNum = i % _numberSectionStyles;
				}
			}

			return secNum;
		}

		private static string BarClass(GanttDbTask task, double secNum)
		{
			var taskClass = "";
			if (task.Active)
			{
				taskClass = task.Crit ? " activeCrit" : " active";
			}
			else if (task.Done)
			{
				taskClass = task.Crit ? " doneCrit" : " done";
			}
			else if (task.Crit)
			{
				taskClass = " crit";
			}

			if (taskClass.Length == 0)
			{
				taskClass = " task";
			}

			if (task.Milestone)
			{
				taskClass = " milestone " + taskClass;
			}

			if (task.Vert)
			{
				taskClass = " vert " + taskClass;
			}

			return string.Concat("task", taskClass, JsNumber.ToString(secNum), " ", string.Join(' ', task.Classes));
		}

		/// <summary>
		/// The task's text: in the bar's middle when it fits, else after the bar, or before it when it would pass the
		/// chart's right edge. A <c>vert</c> marker's text is under its line.
		/// </summary>
		private GanttBarText Text(GanttDbTask task, string id, string text, double textWidth, double secNum, double start, double end, double renderEnd)
		{
			var startX = start;
			var endX = renderEnd;
			if (task.Milestone)
			{
				startX += (0.5 * (end - start)) - (0.5 * _barHeight);
				endX = startX + _barHeight;
			}

			double x;
			if (task.Vert)
			{
				x = start + _leftPadding;
			}
			else if (textWidth > endX - startX)
			{
				x = endX + textWidth + (1.5 * _leftPadding) > _width ? startX + _leftPadding - 5 : endX + _leftPadding + 5;
			}
			else
			{
				x = ((endX - startX) / 2) + startX + _leftPadding;
			}

			var y = task.Vert
				? _gridLineStartPadding + (CountWithoutVert(_db.Tasks) * _gap) + 60
				: (task.Order * _gap) + (_barHeight / 2) + ((_fontSize / 2) - 2) + _topPadding;

			var classEnd = task.Milestone ? start + _barHeight : end;
			var classStr = string.Join(' ', task.Classes);
			var num = JsNumber.ToString(secNum);
			var taskType = "";
			if (task.Active)
			{
				taskType = (task.Crit ? "activeCritText" : "activeText") + num;
			}

			if (task.Done)
			{
				taskType += (task.Crit ? " doneCritText" : " doneText") + num;
			}
			else if (task.Crit)
			{
				taskType += " critText" + num;
			}

			if (task.Milestone)
			{
				taskType += " milestoneText";
			}

			if (task.Vert)
			{
				taskType += " vertText";
			}

			string cls;
			string anchor;
			var widthText = JsNumber.ToString(textWidth);
			if (textWidth > classEnd - start)
			{
				if (classEnd + textWidth + (1.5 * _leftPadding) > _width)
				{
					cls = string.Concat(classStr, " taskTextOutsideLeft taskTextOutside", num, " ", taskType);
					anchor = "end";
				}
				else
				{
					cls = string.Concat(classStr, " taskTextOutsideRight taskTextOutside", num, " ", taskType, " width-", widthText);
					anchor = "start";
				}
			}
			else
			{
				cls = string.Concat(classStr, " taskText taskText", num, " ", taskType, " width-", widthText);
				anchor = "middle";
			}

			// .vertText comes after the text-anchor rules and sets its own size.
			var size = task.Vert ? 15 : _fontSize;
			if (task.Vert)
			{
				anchor = "middle";
			}

			var font = new FontSpec(
				_family,
				size,
				task.Classes.Contains("clickable") ? 700 : 400,
				task.Milestone ? FontStyle.Italic : FontStyle.Normal);
			var box = TextBox(Collapse(text), font, x, y, anchor);
			return new GanttBarText(id + "-text", text, x, y, _fontSize, cls, box);
		}

		/// <summary>The box Chromium gives a line of SVG text: its advance, and its ascent and descent each rounded to whole pixels.</summary>
		private GanttBox TextBox(string text, FontSpec font, double x, double baseline, string anchor)
		{
			var metrics = _measurer.Measure(text, font);
			var ascent = JsMathRound(metrics.Ascent);
			var left = anchor switch
			{
				"middle" => x - (metrics.Width / 2),
				"end" => x - metrics.Width,
				_ => x,
			};
			return new GanttBox(left, baseline - ascent, metrics.Width, ascent + JsMathRound(metrics.Descent));
		}

		/// <summary>
		/// <c>vertLabels</c>: a title for each section with tasks, centered on its rows, each line of
		/// <c>/&lt;br\s*\/?&gt;/gi</c> one em below the one before.
		/// </summary>
		private List<GanttSectionTitle> SectionTitles()
		{
			var titles = new List<GanttSectionTitle>();
			var ordered = JsKeyOrder(_categoryHeights, c => c.Name);
			var fontSizeValue = _conf.SectionFontSize;
			var fontSize = fontSizeValue is null || fontSizeValue.Kind == MermaidValueKind.Null ? "undefined" : PreambleParser.ToJsString(fontSizeValue);
			var size = JsDate.ToNumber(fontSize);
			var font = new FontSpec(_family, double.IsFinite(size) && size > 0 ? size : 16);
			var prevGap = 0.0;
			for (var i = 0; i < ordered.Count; i++)
			{
				var (name, rows) = ordered[i];
				double y;
				if (i > 0)
				{
					prevGap += ordered[i - 1].Height;
					y = (rows * _gap / 2) + (prevGap * _gap) + _topPadding;
				}
				else
				{
					y = (rows * _gap / 2) + _topPadding;
				}

				var lines = SplitLines(EntityCodes.Decode(name));
				var dy = -(lines.Count - 1) / 2.0;
				var index = _categories.IndexOf(name);
				var cls = index < 0 ? "sectionTitle" : "sectionTitle sectionTitle" + JsNumber.ToString(index % _numberSectionStyles);
				titles.Add(new GanttSectionTitle(name, lines, y, dy, fontSize, cls, TitleBox(lines, font, y, dy)));
			}

			return titles;
		}

		/// <summary>The box of a section title whose lines are centered on their baselines, as <c>alignment-baseline: central</c> sets them.</summary>
		private GanttBox TitleBox(List<string> lines, FontSpec font, double y, double dy)
		{
			var width = 0.0;
			var anyText = false;
			foreach (var line in lines)
			{
				var collapsed = Collapse(line);
				anyText |= collapsed.Length > 0;
				width = Math.Max(width, _measurer.Measure(collapsed, font).Width);
			}

			if (!anyText)
			{
				return default;
			}

			var metrics = _measurer.Measure("x", font);
			var lineHeight = JsMathRound(metrics.Ascent) + JsMathRound(metrics.Descent);
			var first = y + (dy * font.Size);
			return new GanttBox(10, first - (lineHeight / 2), width, ((lines.Count - 1) * font.Size) + lineHeight);
		}

		/// <summary><c>drawToday</c>: the line at the render's time, unless <c>todayMarker off</c>.</summary>
		private GanttTodayLine? Today(out List<CssRule> rules)
		{
			rules = [];
			var marker = _document.TodayMarker ?? "";
			if (marker == "off")
			{
				return null;
			}

			string? styleClass = null;
			if (marker.Length > 0)
			{
				styleClass = TodayStyleClass;
				rules.Add(TodayRule(marker));
			}

			var x = _scale[_now] + _leftPadding;
			return new GanttTodayLine(x, _titleTopMargin, _height - _titleTopMargin, styleClass);
		}

		private GanttTitle Title()
		{
			var text = EntityCodes.Decode(_context.OwnTitle(_db.Title) ?? "");
			var x = _width / 2;
			var font = new FontSpec(_family, 18);
			var collapsed = Collapse(text);
			var box = collapsed.Length == 0 ? default : TextBox(collapsed, font, x, _titleTopMargin, "middle");
			return new GanttTitle(text, x, _titleTopMargin, box);
		}

		/// <summary>The lines of a section name between the <c>br</c> tags of <c>common.lineBreakRegex</c>.</summary>
		private static List<string> SplitLines(string text)
		{
			var lines = new List<string>();
			var start = 0;
			var at = 0;
			while (at < text.Length)
			{
				var length = BreakLength(text, at);
				if (length > 0)
				{
					lines.Add(text[start..at]);
					at += length;
					start = at;
				}
				else
				{
					at++;
				}
			}

			lines.Add(text[start..]);
			return lines;
		}

		/// <summary>The length of <c>/&lt;br\s*\/?&gt;/i</c> at <paramref name="at"/>, or 0.</summary>
		private static int BreakLength(string text, int at)
		{
			if (at + 3 > text.Length || text[at] != '<' || char.ToLowerInvariant(text[at + 1]) != 'b' || char.ToLowerInvariant(text[at + 2]) != 'r')
			{
				return 0;
			}

			var end = at + 3;
			while (end < text.Length && PreambleParser.IsSpace(text[end]))
			{
				end++;
			}

			if (end < text.Length && text[end] == '/')
			{
				end++;
			}

			return end < text.Length && text[end] == '>' ? end + 1 - at : 0;
		}

		/// <summary>The text SVG draws: runs of white space as one space, without the space at the ends.</summary>
		private static string Collapse(string text)
		{
			var builder = new System.Text.StringBuilder(text.Length);
			var space = false;
			foreach (var c in text)
			{
				if (c is ' ' or '\t' or '\n' or '\r')
				{
					space = builder.Length > 0;
					continue;
				}

				if (space)
				{
					builder.Append(' ');
					space = false;
				}

				builder.Append(c);
			}

			return builder.ToString();
		}

		private static double JsMathRound(double value) => JsMath.Round(value);
	}

	/// <summary>
	/// The order of JavaScript's <c>Object.keys</c> over keys added in the list's order: the keys that are array
	/// indexes first, in numeric order, then the others as added.
	/// </summary>
	internal static List<T> JsKeyOrder<T>(IEnumerable<T> items, Func<T, string> key)
	{
		var indexed = new List<T>();
		var indexes = new List<(uint Index, int At)>();
		var others = new List<T>();
		foreach (var item in items)
		{
			var name = key(item);
			if (IsArrayIndex(name))
			{
				indexes.Add((uint.Parse(name, CultureInfo.InvariantCulture), indexed.Count));
				indexed.Add(item);
			}
			else
			{
				others.Add(item);
			}
		}

		indexes.Sort((a, b) =>
		{
			var c = a.Index.CompareTo(b.Index);
			return c != 0 ? c : a.At - b.At;
		});
		var ordered = new List<T>(indexes.Count + others.Count);
		foreach (var (_, at) in indexes)
		{
			ordered.Add(indexed[at]);
		}

		ordered.AddRange(others);
		return ordered;
	}

	private static bool IsArrayIndex(string key) =>
		key.Length > 0 && key.AsSpan().IndexOfAnyExceptInRange('0', '9') < 0 && (key == "0" || key[0] != '0')
		&& uint.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value != uint.MaxValue;
}
