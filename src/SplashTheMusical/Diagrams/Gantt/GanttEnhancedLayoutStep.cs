using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// Lays a gantt chart out with the names of its sections and tasks in a column at the left and its bars at the right on
/// one <see cref="GanttClock"/>, over the same <see cref="GanttDb"/> as <see cref="GanttLayoutStep"/>.
/// </summary>
/// <remarks>
/// <para>
/// The chart takes the page's width, and more when its names leave the clock less than <see cref="LeastClock"/>. Every
/// text beside a bar or a marker stands at its right, and the clock ends early enough for the last of them.
/// </para>
/// <para>
/// In compact mode several tasks share a row, so a task's name stands in its bar, or beside it when it does not fit. A
/// row takes a task only where its bar and its name are free.
/// </para>
/// </remarks>
internal static class GanttEnhancedLayoutStep
{
	public const double SignRadius = 5.5;

	/// <summary>The least room for the bars and the texts beside them.</summary>
	private const double LeastClock = 340;

	private const double WidestName = 220;
	private const double WidestNamePart = 0.25;

	/// <summary>The widest name that is one word, which is broken only over this.</summary>
	private const double WidestWord = 300;

	private const double WidestMarker = 170;
	private const double Indent = 16;
	private const double ColumnGap = 12;
	private const double ClockInset = 8;
	private const double BarHeight = 14;
	private const double CompactBarHeight = 18;
	private const double MilestoneRadius = 7;
	private const double LeastBar = 3;
	private const double BarTextInset = 6;
	private const double TextGap = 5;
	private const double ClockRow = 20;
	private const double LanePadding = 2;
	private const double RowPadding = 11;
	private const double CompactRowPadding = 7;

	/// <summary>The height of the rows over which the clock is repeated under them.</summary>
	private const double TallRows = 620;

	/// <summary>How far before its task a waiting line comes down, which leaves room for its arrow.</summary>
	private const double WaitStep = 7;

	/// <summary>The days of the longest chart that shows its excluded days. In a longer one a weekend is too narrow to see.</summary>
	private const double MostBandDays = 200;

	public static GanttLayout Run(GanttDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var now = GanttLayoutStep.LocalTime(context.Now);
		var db = GanttDb.ResolveOrRefuse(document, now);
		try
		{
			return new Step(document, db, context, now).Run();
		}
		catch (GanttScriptException e)
		{
			// The excluded days are formatted in the dateFormat, which throws on a token whose dayjs plugin mermaid does not load.
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
	}

	public static FontSpec Font(GanttLabelKind kind, string family) => kind switch
	{
		GanttLabelKind.Head => new(family, 11, 700),
		GanttLabelKind.Section => new(family, 12, 700),
		GanttLabelKind.Task => new(family, 12),
		_ => new(family, 11),
	};

	public static double LineHeight(GanttLabelKind kind) => kind is GanttLabelKind.Section or GanttLabelKind.Task ? 16 : 15;

	/// <summary>A task with where it stands. A task without a start, which waits for itself, has no bar.</summary>
	private sealed class Row(GanttDbTask task, string id, List<string> name)
	{
		public GanttDbTask Task { get; } = task;

		public string Id { get; } = id;

		public List<string> Name { get; } = name;

		public double Top { get; set; }

		public double Height { get; set; }

		public double Middle => Top + (Height / 2);

		public bool Placed { get; set; }

		public double Left { get; set; }

		public double Right { get; set; }

		/// <summary>Whether the name stands beside the bar, in compact mode.</summary>
		public bool Beside { get; set; }

		/// <summary>The row of its section, in compact mode.</summary>
		public int Lane { get; set; }
	}

	private sealed class Section(string name, List<string> lines)
	{
		public string Name { get; } = name;

		public List<string> Lines { get; } = lines;

		public List<Row> Rows { get; } = [];
	}

	/// <summary>A marker before it is placed: today, or a <c>vert</c> task.</summary>
	private sealed class Flag(double time, List<string> lines, double width, bool today, string? id)
	{
		public double Time { get; } = time;

		public List<string> Lines { get; } = lines;

		public double Width { get; } = width;

		public bool Today { get; } = today;

		public string? Id { get; } = id;

		public int Lane { get; set; }
	}

	private sealed class Step
	{
		private readonly GanttDocument _document;
		private readonly GanttDb _db;
		private readonly GanttDiagramConfig _conf;
		private readonly DiagramRenderContext _context;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;
		private readonly double _now;
		private readonly string _family;
		private readonly bool _compact;
		private readonly bool _topAxis;
		private readonly double _page;
		private double _widestName;
		private readonly GanttColors _colors;
		private readonly SchemeColor _background;
		private readonly SchemeColor _ink;
		private readonly List<Section> _sections = [];
		private readonly List<Flag> _flags = [];
		private readonly Dictionary<GanttDbTask, Row> _rows = [];
		private GanttDates _dates = null!;
		private GanttClock? _clock;
		private double _start;
		private double _end;
		private double _column;
		private double _clockLeft;
		private double _right;
		private double _rowsTop;
		private double _rowsBottom;
		private double _indent;
		private double[] _laneTops = [];

		public Step(GanttDocument document, GanttDb db, DiagramRenderContext context, double now)
		{
			_document = document;
			_db = db;
			_conf = context.Config.Gantt;
			_context = context;
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_now = now;
			_family = Mermaid.FontFamily(context.Config);
			_compact = document.DisplayMode == "compact" || _conf.DisplayMode == "compact";
			_topAxis = _conf.TopAxis ?? false;
			_page = (_conf.UseWidth ?? GanttLayoutStep.PageWidth) - (2 * FrameLayout.Margin);
			_widestName = Math.Max(WidestName, WidestNamePart * _page);
			var tones = DiagramTones.Of(context);
			_background = AnimationRoles.Opaque(AnimationRoles.Variable(context.Config.ThemeVariables, "background"), SchemeColor.White);
			_ink = SchemeColor.FromKhroma(tones[DiagramTone.Plain].Text);
			_colors = Colors(context.Config.ThemeVariables, tones, _background, _ink);
		}

		public GanttLayout Run()
		{
			ReadTasks();
			if (_start <= _end)
			{
				ReadFlags();
			}

			MeasureColumn();
			var legend = Legend();
			var title = EntityCodes.Decode(_db.Title);

			// A chart with a title or a legend has the frame's margin, and any other one the same margin of its own.
			var bare = legend.Count == 0 && string.IsNullOrWhiteSpace(title);
			var margin = bare ? FrameLayout.Margin : 0;
			_right = Math.Max(_page, _clockLeft + LeastClock);
			if (_start <= _end)
			{
				PlaceClock();
			}

			PlaceRows();
			var height = _rowsBottom + (RepeatsClock ? (_clock!.Heads.Count > 0 ? 2 : 1) * ClockRow : 0);
			if (_sections.Count == 0 && _clock is null)
			{
				_right = 0;
				height = 0;
			}

			var frame = FrameLayout.Of(new DiagramFrame { Title = title, Legend = legend }, _right + (2 * margin), height + (2 * margin), _context);
			var drawing = new GanttEnhancedDrawing(frame, frame.Width, frame.Height, _colors);
			Draw(drawing, frame.PictureX + margin, frame.PictureY + margin);
			var marker = _document.TodayMarker ?? "";
			IReadOnlyList<CssRule> rules = marker.Length > 0 && marker != "off" ? [GanttLayoutStep.TodayRule(marker)] : [];
			return new GanttLayout(
				drawing.Width,
				!(_conf.UseMaxWidth ?? true) ? drawing.Height : null,
				new SvgViewBox(0, 0, drawing.Width, drawing.Height),
				GanttDrawing.Empty,
				rules,
				drawing)
			{
				Sections = _db.Sections,
			};
		}

		private bool RepeatsClock => _clock is not null && (_topAxis || _rowsBottom - _rowsTop > TallRows);

		private static GanttColors Colors(MermaidValue? variables, DiagramTones tones, SchemeColor behind, SchemeColor text)
		{
			string Mixed(double weight) => SchemeColor.Mix(text, behind, weight).Hex;
			SchemeColor Of(string name, DiagramTone tone) => AnimationRoles.Opaque(AnimationRoles.Variable(variables, name), SchemeColor.FromKhroma(tones[tone].Outline));
			string Line(SchemeColor color) => SchemeColor.Readable(color, [behind], DiagramTones.LineContrast).Hex;
			string Word(SchemeColor color) => SchemeColor.Readable(color, [behind], DiagramTones.TextContrast).Hex;
			var today = Of("todayLineColor", DiagramTone.Fail);
			var marker = Of("vertLineColor", DiagramTone.Active);

			// The sign takes the stronger of a critical bar's two colours, which a theme may give to its fill or its border.
			var (fill, border) = (Of("critBkgColor", DiagramTone.Fail), Of("critBorderColor", DiagramTone.Fail));
			var critical = SchemeColor.Contrast(fill, behind) > SchemeColor.Contrast(border, behind) ? fill : border;
			return new GanttColors
			{
				Background = behind.Hex,
				Text = text.Hex,
				Quiet = Word(SchemeColor.Mix(text, behind, 0.72)),
				Grid = Mixed(0.11),
				Rule = Mixed(0.3),
				Band = Mixed(0.06),
				Wait = Line(SchemeColor.Mix(text, behind, 0.6)),
				Today = Line(today),
				TodayText = Word(today),
				Marker = Line(marker),
				MarkerText = Word(marker),
				Critical = Sign(critical, behind),
			};
		}

		private static TonePaint Sign(SchemeColor color, SchemeColor behind)
		{
			var disc = SchemeColor.Readable(color, [behind], DiagramTones.TextContrast).Hex;
			return new TonePaint(behind.Hex, disc, disc, disc, ToneSign.Important);
		}

		/// <summary>The sections with their tasks in the source's order, and the span of the chart.</summary>
		private void ReadTasks()
		{
			MeasureWords();
			var times = new List<double>();
			foreach (var task in _db.Tasks)
			{
				if (task.StartTime is { } starts && double.IsFinite(starts))
				{
					times.Add(starts);
				}

				if (task.EndTime is { } ends && double.IsFinite(ends))
				{
					times.Add(ends);
				}

				if (task.Vert)
				{
					continue;
				}

				// A compact chart gathers the sections of one name, as mermaid.js does. Any other one keeps the source's order.
				var section = _compact ? _sections.Find(s => s.Name == task.Section) : _sections.Count > 0 && _sections[^1].Name == task.Section ? _sections[^1] : null;
				if (section is null)
				{
					section = new Section(task.Section, Wrapped(EntityCodes.Decode(task.Section), GanttLabelKind.Section, _widestName));
					_sections.Add(section);
				}

				var name = Wrapped(EntityCodes.Decode(task.Name), GanttLabelKind.Task, _compact ? WidestName : _widestName - Indent);
				var row = new Row(task, _context.SvgId + "-" + (task.Id ?? "undefined"), name);
				section.Rows.Add(row);
				_rows[task] = row;
			}

			_start = double.PositiveInfinity;
			_end = double.NegativeInfinity;
			foreach (var time in times)
			{
				_start = Math.Min(_start, time);
				_end = Math.Max(_end, time);
			}

			if (times.Count == 0)
			{
				return;
			}

			_dates = new GanttDates(_document.DateFormat, times);
			if (_start == _end)
			{
				// A chart of one moment shows the day or the hour around it.
				var around = _dates.Finest == GanttUnit.Day ? JsDate.MsPerDay : 3_600_000;
				_start -= around;
				_end += around;
			}
		}

		/// <summary>Widens the column for a long word, such as a name with underscores.</summary>
		private void MeasureWords()
		{
			if (_compact)
			{
				return;
			}

			foreach (var task in _db.Tasks)
			{
				_checkpoint.Check();
				var name = EntityCodes.Decode(task.Name).AsSpan();
				foreach (var range in name.Split(' '))
				{
					var word = name[range];
					if (word.Length > 20 && !word.Contains('<'))
					{
						_widestName = Math.Max(_widestName, Math.Min(WidestWord, Math.Ceiling(Indent + _measurer.Measure(word, Font(GanttLabelKind.Task, _family)).Width)));
					}
				}
			}
		}

		private void ReadFlags()
		{
			foreach (var task in _db.Tasks)
			{
				if (task.Vert && task.StartTime is { } time && double.IsFinite(time))
				{
					AddFlag(time, EntityCodes.Decode(task.Name), today: false, _context.SvgId + "-" + (task.Id ?? "undefined"));
				}
			}

			// A line outside the chart's time would say nothing, and mermaid.js draws it outside the canvas.
			if (_document.TodayMarker != "off" && _now >= _start && _now <= _end)
			{
				AddFlag(_now, (_dates.Finest == GanttUnit.Day ? "Today, " : "Now, ") + _dates.Text(_now), today: true, null);
			}
		}

		private void AddFlag(double time, string text, bool today, string? id)
		{
			var lines = Wrapped(text, GanttLabelKind.Marker, WidestMarker);

			// mermaid's own examples repeat a marker in every section, and draw it over itself.
			foreach (var flag in _flags)
			{
				if (flag.Time == time && !flag.Today && flag.Lines.Count == lines.Count && string.Join('\n', flag.Lines) == string.Join('\n', lines))
				{
					return;
				}
			}

			_flags.Add(new Flag(time, lines, Widest(lines, GanttLabelKind.Marker), today, id));
		}

		private void MeasureColumn()
		{
			var widest = 0.0;
			var indents = false;
			foreach (var section in _sections)
			{
				_checkpoint.Check();
				widest = Math.Max(widest, Widest(section.Lines, GanttLabelKind.Section));
				indents |= section.Lines.Count > 0;
				if (_compact)
				{
					continue;
				}

				foreach (var row in section.Rows)
				{
					indents |= row.Task.Crit;
				}
			}

			_indent = indents ? Indent : 0;
			if (!_compact)
			{
				foreach (var section in _sections)
				{
					foreach (var row in section.Rows)
					{
						widest = Math.Max(widest, _indent + Widest(row.Name, GanttLabelKind.Task));
					}
				}
			}

			_column = Math.Ceiling(widest);
			_clockLeft = _column > 0 ? _column + ColumnGap : 0;
		}

		/// <summary>An entry for each kind of task, when the chart has more than the plain kind, and one for each other sign.</summary>
		private List<LegendEntry> Legend()
		{
			GanttDbTask? plain = null;
			GanttDbTask? active = null;
			GanttDbTask? done = null;
			GanttDbTask? milestone = null;
			GanttDbTask? critical = null;
			var waits = false;
			foreach (var section in _sections)
			{
				foreach (var row in section.Rows)
				{
					var task = row.Task;
					critical = task.Crit && (critical is null || Plainer(task, critical)) ? task : critical;
					waits |= WaitsFor(row).Count > 0;
					if (task.Milestone)
					{
						milestone = milestone is null || (milestone.Crit && !task.Crit) ? task : milestone;
					}
					else if (task.Active)
					{
						active ??= task;
					}
					else if (task.Done)
					{
						done ??= task;
					}
					else if (!task.Crit)
					{
						plain ??= task;
					}
				}
			}

			var legend = new List<LegendEntry>();
			void Add(GanttDbTask? task, string text)
			{
				if (task is not null)
				{
					legend.Add(LegendEntry.Bar(text, Fill(task).Hex, Outline(task, crit: false)));
				}
			}

			Add(done, "Done");
			Add(active, "Active");
			if (done is not null || active is not null || critical is not null)
			{
				Add(plain, "Task");
			}

			if (critical is not null)
			{
				legend.Add(LegendEntry.Bar("Critical", Fill(critical).Hex, Outline(critical, crit: true), sign: _colors.Critical));
			}

			if (milestone is not null)
			{
				legend.Add(LegendEntry.Diamond("Milestone", Fill(milestone).Hex, Outline(milestone, milestone.Crit)));
			}

			if (waits)
			{
				legend.Add(LegendEntry.Line("Starts after", _colors.Wait));
			}

			if (_start <= _end && ExcludedDays())
			{
				legend.Add(LegendEntry.Bar("Excluded days", _colors.Band, _colors.Rule));
			}

			return legend;
		}

		/// <summary>Whether a critical task shows the colours of one better, because it is not also done or active.</summary>
		private static bool Plainer(GanttDbTask task, GanttDbTask other) => !task.Done && !task.Active && (other.Done || other.Active);

		private bool ExcludedDays()
		{
			if (_db.Excludes.Count == 0 || _end - _start > MostBandDays * JsDate.MsPerDay)
			{
				return false;
			}

			for (var day = GanttTimeInterval.DayInterval.Floor(_start); day < _end; day += JsDate.MsPerDay)
			{
				if (_db.IsInvalidDate(day))
				{
					return true;
				}
			}

			return false;
		}

		private SchemeColor Fill(GanttDbTask task) => AnimationRoles.Opaque(GanttAnimation.Fill(task, _context.Config), _background);

		private string Outline(GanttDbTask task, bool crit)
		{
			var name = crit ? "critBorderColor" : task.Active ? "activeTaskBorderColor" : task.Done ? "doneTaskBorderColor" : "taskBorderColor";
			var color = AnimationRoles.Opaque(AnimationRoles.Variable(_context.Config.ThemeVariables, name), _ink);
			return SchemeColor.Readable(color, [_background], DiagramTones.LineContrast).Hex;
		}

		/// <summary>The rows of the tasks that <paramref name="row"/>'s start names with <c>after</c>.</summary>
		private List<Row> WaitsFor(Row row)
		{
			var waits = new List<Row>();
			foreach (var id in row.Task.After ?? [])
			{
				if (_db.FindTask(id) is { } task && _rows.TryGetValue(task, out var before) && before != row && !waits.Contains(before))
				{
					waits.Add(before);
				}
			}

			return waits;
		}

		/// <summary>The clock as wide as the texts at the right of the bars, the milestones and the markers leave it, with the bars on it.</summary>
		private void PlaceClock()
		{
			var width = _right - _clockLeft - (2 * ClockInset);
			var span = _end - _start;
			void Keep(double time, double after)
			{
				// The text starts at the time's place and is as wide as what comes after it.
				var part = (time - _start) / span;
				if (part > 0)
				{
					width = Math.Min(width, (_right - _clockLeft - ClockInset - after) / part);
				}
			}

			foreach (var flag in _flags)
			{
				Keep(flag.Time, TextGap + flag.Width);
			}

			foreach (var (_, row) in _rows)
			{
				if (row.Task.Milestone && Start(row.Task) is { } start)
				{
					Keep((start + End(row.Task)) / 2, MilestoneRadius + TextGap + BesideWidth(row));
				}
			}

			// A name that no longer fits in its bar moves beside it, which may ask for more room. The set only grows.
			for (var changed = _compact; changed;)
			{
				_checkpoint.Check();
				changed = false;
				foreach (var (_, row) in _rows)
				{
					if (row.Beside || row.Task.Milestone || Start(row.Task) is not { } start)
					{
						continue;
					}

					var end = End(row.Task);
					if ((end - start) / span * width < (2 * BarTextInset) + BesideWidth(row) || row.Name.Count > 1)
					{
						row.Beside = true;
						changed = true;
						Keep(end, TextGap + BesideWidth(row));
					}
				}
			}

			var axisFormat = _document.AxisFormat is { Length: > 0 } own ? own : _conf.AxisFormat is { Length: > 0 } set && set != "%Y-%m-%d" ? set : null;
			_clock = GanttClock.Of(
				_start,
				_end,
				_clockLeft + ClockInset,
				Math.Max(width, 1),
				_dates,
				Font(GanttLabelKind.Tick, _family),
				_measurer,
				_checkpoint,
				axisFormat,
				_document.TickInterval is { Length: > 0 } tick ? tick : _conf.TickInterval,
				_document.Weekday);
			foreach (var (_, row) in _rows)
			{
				if (Start(row.Task) is not { } start)
				{
					continue;
				}

				row.Placed = true;
				row.Left = _clock.X(start);
				row.Right = Math.Max(_clock.X(End(row.Task)), row.Left + LeastBar);
				if (row.Task.Milestone)
				{
					var middle = _clock.X((start + End(row.Task)) / 2);
					(row.Left, row.Right) = (middle - MilestoneRadius, middle + MilestoneRadius);
					row.Beside = _compact;
				}
			}
		}

		private static double? Start(GanttDbTask task) => task.StartTime is { } start && double.IsFinite(start) ? start : null;

		/// <summary>The end that mermaid.js draws, which leaves out the excluded days after the last one that counts.</summary>
		private static double End(GanttDbTask task)
		{
			var end = task.RenderEndTime ?? task.EndTime ?? double.NaN;
			return double.IsFinite(end) ? Math.Max(end, task.StartTime!.Value) : task.StartTime!.Value;
		}

		/// <summary>The width of what stands beside a task: a milestone's date, and in compact mode the sign and the name.</summary>
		private double BesideWidth(Row row)
		{
			var date = row.Task.Milestone ? Width(_dates.Text(row.Task.StartTime!.Value), GanttLabelKind.Date) : 0;
			if (!_compact)
			{
				return date;
			}

			var sign = row.Task.Crit ? (2 * SignRadius) + 4 : 0;
			return sign + Widest(row.Name, GanttLabelKind.Task) + (date > 0 ? TextGap + date : 0);
		}

		private void PlaceRows()
		{
			var y = _clock is null ? 0 : (_clock.Heads.Count > 0 ? 2 : 1) * ClockRow;
			y = PlaceFlags(y);
			_rowsTop = y;
			foreach (var section in _sections)
			{
				_checkpoint.Check();
				if (_compact)
				{
					y = PlaceCompact(section, y);
					continue;
				}

				if (section.Lines.Count > 0)
				{
					y += SectionHeight(section);
				}

				foreach (var row in section.Rows)
				{
					row.Top = y;
					row.Height = (Math.Max(1, row.Name.Count) * LineHeight(GanttLabelKind.Task)) + RowPadding;
					y += row.Height;
				}
			}

			_rowsBottom = y;
		}

		private static double SectionHeight(Section section) => (section.Lines.Count * LineHeight(GanttLabelKind.Section)) + RowPadding;

		/// <summary>
		/// Gives each marker a lane over the rows, where its text stands at the right of its line. A text that a later line
		/// would cross stands in a lane over that line's start.
		/// </summary>
		private double PlaceFlags(double top)
		{
			if (_clock is null || _flags.Count == 0)
			{
				return top;
			}

			_flags.Sort((a, b) => a.Time.CompareTo(b.Time));
			var heights = new List<double>();
			for (var i = 0; i < _flags.Count; i++)
			{
				_checkpoint.Check();
				var flag = _flags[i];
				var x = _clock.X(flag.Time);
				for (var j = 0; j < i; j++)
				{
					if (_clock.X(_flags[j].Time) + (2 * TextGap) + _flags[j].Width > x)
					{
						flag.Lane = Math.Max(flag.Lane, _flags[j].Lane + 1);
					}
				}

				while (heights.Count <= flag.Lane)
				{
					heights.Add(0);
				}

				heights[flag.Lane] = Math.Max(heights[flag.Lane], (Math.Max(1, flag.Lines.Count) * LineHeight(GanttLabelKind.Marker)) + (2 * LanePadding));
			}

			_laneTops = new double[heights.Count];
			for (var i = 0; i < heights.Count; i++)
			{
				_laneTops[i] = top;
				top += heights[i];
			}

			return top;
		}

		/// <summary>Puts each task of the section, by its start, on the first row where its bar, its name and the line to it are free.</summary>
		private double PlaceCompact(Section section, double top)
		{
			var order = new List<Row>(section.Rows);
			order.Sort((a, b) =>
			{
				var c = a.Left.CompareTo(b.Left);
				return c != 0 ? c : a.Task.Order - b.Task.Order;
			});
			var rights = new List<double>();
			var heights = new List<double>();
			foreach (var row in order)
			{
				_checkpoint.Check();
				var waits = WaitsFor(row);
				var left = row.Left;
				foreach (var before in waits)
				{
					left = before.Placed ? Math.Min(left, before.Right - WaitStep) : left;
				}

				var right = row.Right + (row.Beside ? TextGap + BesideWidth(row) + TextGap : 0);
				var lane = 0;
				while (lane < rights.Count && !Free(row, lane, rights[lane], left, waits))
				{
					lane++;
				}

				if (lane == rights.Count)
				{
					rights.Add(double.NegativeInfinity);
					heights.Add(0);
				}

				row.Lane = lane;
				rights[lane] = Math.Max(rights[lane], right);
				heights[lane] = Math.Max(heights[lane], Math.Max(CompactBarHeight, row.Name.Count * LineHeight(GanttLabelKind.Task)) + CompactRowPadding);
			}

			var least = section.Lines.Count > 0 ? SectionHeight(section) : 0;
			var tops = new double[heights.Count];
			var y = top;
			for (var i = 0; i < tops.Length; i++)
			{
				tops[i] = y;
				y += heights[i];
			}

			foreach (var row in section.Rows)
			{
				row.Top = tops[row.Lane];
				row.Height = heights[row.Lane];
			}

			return Math.Max(y, top + least);
		}

		/// <summary>A task may follow one it waits for on its row, when nothing stands between the two.</summary>
		private static bool Free(Row row, int lane, double right, double left, List<Row> waits)
		{
			foreach (var before in waits)
			{
				if (before.Lane == lane && before.Task.Section == row.Task.Section && right == before.Right && right <= row.Left + 0.01)
				{
					return true;
				}
			}

			return right <= left;
		}

		private void Draw(GanttEnhancedDrawing drawing, double x, double y)
		{
			if (_clock is { } clock)
			{
				DrawClock(drawing, clock, x, y);
			}

			DrawRules(drawing, x, y);
			DrawWaits(drawing, x, y);
			DrawFlags(drawing, x, y);
			foreach (var section in _sections)
			{
				_checkpoint.Check();
				DrawSection(drawing, section, x, y);
			}
		}

		private void DrawClock(GanttEnhancedDrawing drawing, GanttClock clock, double x, double y)
		{
			var tickTop = y + (clock.Heads.Count > 0 ? ClockRow : 0);
			var bottom = y + _rowsBottom;
			if (_db.Excludes.Count > 0 && _end - _start <= MostBandDays * JsDate.MsPerDay)
			{
				foreach (var (left, right) in clock.Bands(_db.IsInvalidDate, _checkpoint))
				{
					drawing.Bands.Add(new ShapeBox(x + left, y + _rowsTop, x + right, bottom));
				}
			}

			foreach (var tick in clock.Ticks)
			{
				AddLine(drawing, x + tick.X, tickTop + (tick.Label is null ? ClockRow - 3 : 3), tickTop + ClockRow, y);
			}

			for (var i = 1; i < clock.Heads.Count; i++)
			{
				// The line leaves out the row of the ticks, whose labels may reach over it.
				drawing.Rules.Add(new GanttRule(x + clock.Heads[i].Left, y + 3, x + clock.Heads[i].Left, tickTop, strong: true));
				drawing.Rules.Add(new GanttRule(x + clock.Heads[i].Left, y + _rowsTop, x + clock.Heads[i].Left, bottom, strong: true));
			}

			drawing.Rules.Add(new GanttRule(x, tickTop + ClockRow, x + _right, tickTop + ClockRow, strong: true));
			ClockLabels(drawing, clock, x, y, tickTop);
			if (RepeatsClock)
			{
				ClockLabels(drawing, clock, x, bottom + ClockRow, bottom);
			}
		}

		/// <summary>A tick's line, which leaves out the lanes of the markers' texts.</summary>
		private void AddLine(GanttEnhancedDrawing drawing, double x, double top, double clockBottom, double y)
		{
			if (_flags.Count > 0)
			{
				drawing.Rules.Add(new GanttRule(x, top, x, clockBottom, strong: false));
				top = y + _rowsTop;
			}

			drawing.Rules.Add(new GanttRule(x, top, x, y + _rowsBottom, strong: false));
		}

		private void ClockLabels(GanttEnhancedDrawing drawing, GanttClock clock, double x, double headTop, double tickTop)
		{
			foreach (var tick in clock.Ticks)
			{
				if (tick.Label is { } label)
				{
					drawing.Labels.Add(new GanttLabel(GanttLabelKind.Tick, [label], x + tick.LabelX, tickTop + (ClockRow / 2), _colors.Quiet));
				}
			}

			foreach (var head in clock.Heads)
			{
				if (head.Label is { } label)
				{
					drawing.Labels.Add(new GanttLabel(GanttLabelKind.Head, [label], x + head.Left + GanttClock.LabelInset, headTop + (ClockRow / 2), _colors.Text));
				}
			}
		}

		/// <summary>The line under each row, and the stronger one over each section.</summary>
		private void DrawRules(GanttEnhancedDrawing drawing, double x, double y)
		{
			var top = y + _rowsTop;
			for (var i = 0; i < _sections.Count; i++)
			{
				var section = _sections[i];
				if (i > 0)
				{
					drawing.Rules.Add(new GanttRule(x, top, x + _right, top, strong: true));
				}

				var bottom = top;
				foreach (var row in section.Rows)
				{
					bottom = Math.Max(bottom, y + row.Top + row.Height);
					if (!_compact && (row != section.Rows[0] || section.Lines.Count > 0))
					{
						drawing.Rules.Add(new GanttRule(x + _indent, y + row.Top, x + _right, y + row.Top, strong: false));
					}
				}

				top = _compact && section.Lines.Count > 0 ? Math.Max(bottom, top + SectionHeight(section)) : bottom;
			}

			if (_sections.Count > 0)
			{
				drawing.Rules.Add(new GanttRule(x, y + _rowsBottom, x + _right, y + _rowsBottom, strong: true));
			}
		}

		private void DrawWaits(GanttEnhancedDrawing drawing, double x, double y)
		{
			foreach (var section in _sections)
			{
				foreach (var row in section.Rows)
				{
					_checkpoint.Check();
					if (!row.Placed)
					{
						continue;
					}

					foreach (var before in WaitsFor(row))
					{
						if (before.Placed && Line(before, row) is { } line)
						{
							for (var i = 0; i < line.Count; i++)
							{
								line[i] = (x + line[i].X, y + line[i].Y);
							}

							drawing.Waits.Add(new GanttWait(line));
						}
					}
				}
			}
		}

		private double HalfHeight(Row row) => row.Task.Milestone ? MilestoneRadius : (_compact ? CompactBarHeight : BarHeight) / 2;

		/// <summary>
		/// The line from the end of <paramref name="before"/> to the start of <paramref name="row"/>. It leaves the bar near
		/// its end, and comes into the waiting one from the left, or from above or below when there is no room for that.
		/// </summary>
		private List<(double X, double Y)>? Line(Row before, Row row)
		{
			if (before.Top == row.Top)
			{
				return row.Left - before.Right >= WaitStep ? [(before.Right, before.Middle), (row.Left, row.Middle)] : null;
			}

			var down = row.Middle > before.Middle ? 1 : -1;
			var middle = (before.Left + before.Right) / 2;
			var edge = before.Middle + (down * HalfHeight(before));
			var x = Math.Max(middle, before.Right - WaitStep);
			if (before.Task.Milestone)
			{
				x = middle;
			}

			x = Math.Max(middle, Math.Min(x, row.Left - WaitStep));
			if (row.Left - x >= WaitStep - 1)
			{
				return [(x, edge), (x, row.Middle), (row.Left, row.Middle)];
			}

			if (x > row.Right)
			{
				return [(x, edge), (x, row.Middle), (row.Right, row.Middle)];
			}

			// The waiting bar starts under the end of the other one, so the line comes in from above it.
			var target = row.Middle - (down * HalfHeight(row));
			if (row.Task.Milestone)
			{
				var tip = (row.Left + row.Right) / 2;
				return tip <= before.Right ? [(Math.Max(tip, before.Left), edge), (Math.Max(tip, before.Left), target)] : [(before.Right, before.Middle), (tip, before.Middle), (tip, target)];
			}

			var inside = row.Left + Math.Min(4, (row.Right - row.Left) / 2);
			if (!before.Task.Milestone)
			{
				return inside <= before.Right ? [(inside, edge), (inside, target)] : [(before.Right, before.Middle), (inside, before.Middle), (inside, target)];
			}

			// The lower right side of the diamond.
			var along = Math.Clamp(inside - middle, 0, MilestoneRadius);
			return [(middle + along, before.Middle + (down * (MilestoneRadius - along))), (middle + along, target)];
		}

		private void DrawFlags(GanttEnhancedDrawing drawing, double x, double y)
		{
			foreach (var flag in _flags)
			{
				var at = x + _clock!.X(flag.Time);
				var top = y + _laneTops[flag.Lane];
				var style = flag.Today && _document.TodayMarker is { Length: > 0 } ? GanttLayoutStep.TodayStyleClass : null;
				drawing.Markers.Add(new GanttMarker(flag.Id, at, top + LanePadding, y + _rowsBottom, flag.Today, style));
				drawing.Labels.Add(new GanttLabel(
					GanttLabelKind.Marker,
					flag.Lines,
					at + TextGap,
					top + LanePadding + (LineHeight(GanttLabelKind.Marker) / 2),
					flag.Today ? _colors.TodayText : _colors.MarkerText,
					flag.Id));
			}
		}

		private void DrawSection(GanttEnhancedDrawing drawing, Section section, double x, double y)
		{
			if (section.Rows.Count > 0 && section.Lines.Count > 0)
			{
				var top = _compact ? section.Rows[0].Top : section.Rows[0].Top - SectionHeight(section);
				foreach (var row in section.Rows)
				{
					top = Math.Min(top, row.Top);
				}

				var middle = y + top + ((RowPadding + LineHeight(GanttLabelKind.Section)) / 2);
				drawing.Labels.Add(new GanttLabel(GanttLabelKind.Section, section.Lines, x, middle, _colors.Text));
			}

			foreach (var row in section.Rows)
			{
				if (row.Placed)
				{
					var half = HalfHeight(row);
					var box = new ShapeBox(x + row.Left, y + row.Middle - half, x + row.Right, y + row.Middle + half);
					drawing.Bars.Add(new GanttEnhancedBar(row.Task, row.Id, box, Fill(row.Task).Hex, Outline(row.Task, row.Task.Crit)));
				}

				if (!_compact)
				{
					if (row.Task.Crit)
					{
						drawing.Signs.Add(new GanttSign(x + SignRadius, y + row.Middle, _colors.Critical));
					}

					drawing.Labels.Add(new GanttLabel(GanttLabelKind.Task, row.Name, x + _indent, FirstMiddle(row, y), _colors.Text, row.Id));
				}
				else if (row.Placed)
				{
					DrawName(drawing, row, x, y);
				}

				if (row.Placed && row.Task.Milestone)
				{
					DrawDate(drawing, row, x, y);
				}
			}
		}

		private static double FirstMiddle(Row row, double y) => y + row.Middle - ((row.Name.Count - 1) * LineHeight(GanttLabelKind.Task) / 2);

		/// <summary>A task's sign and name in compact mode, in its bar or beside it.</summary>
		private void DrawName(GanttEnhancedDrawing drawing, Row row, double x, double y)
		{
			var left = x + (row.Beside ? row.Right + TextGap : row.Left + BarTextInset);
			var color = _ink;
			if (row.Beside)
			{
				AddPlate(drawing, row, left, BesideWidth(row), y);
			}
			else
			{
				color = SchemeColor.Readable(_ink, [Fill(row.Task)], DiagramTones.TextContrast);
			}

			if (row.Task.Crit)
			{
				var paint = row.Beside ? _colors.Critical : Sign(color, Fill(row.Task));
				drawing.Signs.Add(new GanttSign(left + SignRadius, y + row.Middle, paint));
				left += (2 * SignRadius) + 4;
			}

			drawing.Labels.Add(new GanttLabel(GanttLabelKind.Task, row.Name, left, FirstMiddle(row, y), color.Hex, row.Id));
		}

		/// <summary>A milestone's date at its right, or at its left when only the right is crossed by a line.</summary>
		private void DrawDate(GanttEnhancedDrawing drawing, Row row, double x, double y)
		{
			var text = _dates.Text(row.Task.StartTime!.Value);
			var width = Width(text, GanttLabelKind.Date);
			var left = x + row.Right + TextGap;
			if (_compact)
			{
				left += BesideWidth(row) - width;
			}
			else
			{
				var other = x + row.Left - TextGap - width;
				if (Crossed(drawing, Plate(row, left, width, y)) && other >= x + _clockLeft && !Crossed(drawing, Plate(row, other, width, y)))
				{
					left = other;
				}

				AddPlate(drawing, row, left, width, y);
			}

			drawing.Labels.Add(new GanttLabel(GanttLabelKind.Date, [text], left, y + row.Middle, _colors.Quiet));
		}

		private void AddPlate(GanttEnhancedDrawing drawing, Row row, double left, double width, double y)
		{
			var plate = Plate(row, left, width, y);
			if (Crossed(drawing, plate) || OnGrid(drawing, plate))
			{
				drawing.Plates.Add(plate);
			}
		}

		private ShapeBox Plate(Row row, double left, double width, double y)
		{
			var half = Math.Max(1, _compact ? row.Name.Count : 1) * LineHeight(GanttLabelKind.Task) / 2;
			return new ShapeBox(left - 2, y + row.Middle - half, left + width + 2, y + row.Middle + half);
		}

		/// <summary>Whether a marker or the line of a waiting task goes through the box.</summary>
		private bool Crossed(GanttEnhancedDrawing drawing, ShapeBox box)
		{
			foreach (var marker in drawing.Markers)
			{
				if (marker.X > box.Left && marker.X < box.Right)
				{
					return true;
				}
			}

			foreach (var wait in drawing.Waits)
			{
				_checkpoint.Check();
				for (var i = 1; i < wait.Points.Count; i++)
				{
					var (ax, ay) = wait.Points[i - 1];
					var (bx, by) = wait.Points[i];
					if (Math.Max(ax, bx) > box.Left && Math.Min(ax, bx) < box.Right && Math.Max(ay, by) > box.Top && Math.Min(ay, by) < box.Bottom)
					{
						return true;
					}
				}
			}

			return false;
		}

		private static bool OnGrid(GanttEnhancedDrawing drawing, ShapeBox box)
		{
			foreach (var rule in drawing.Rules)
			{
				if (rule.X1 == rule.X2 && rule.X1 > box.Left && rule.X1 < box.Right)
				{
					return true;
				}
			}

			return false;
		}

		private List<string> Wrapped(string text, GanttLabelKind kind, double width) =>
			WrappedText.Lines(text, width, Font(kind, _family), _measurer, _checkpoint);

		private double Widest(List<string> lines, GanttLabelKind kind) => WrappedText.Widest(lines, Font(kind, _family), _measurer);

		private double Width(string text, GanttLabelKind kind) => _measurer.Measure(text, Font(kind, _family)).Width;
	}
}
