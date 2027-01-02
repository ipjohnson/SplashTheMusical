using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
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
/// The annotations of <see cref="GanttDetails"/> add to a task's row: its owner in a second column, its progress in the
/// bar, its plan behind the bar, and its numbers, what it waits for and its notes as texts beside or under the bar. A
/// text that has no free place there is a <see cref="NumberedMark"/>, and the frame holds the text.
/// </para>
/// <para>
/// In compact mode several tasks share a row, so a task's name stands in its bar, or beside it when it does not fit. A
/// row takes a task only where its bar and its name are free.
/// </para>
/// </remarks>
internal static partial class GanttEnhancedLayoutStep
{
	public const double SignRadius = 5.5;

	/// <summary>The dashes of a plan's outline.</summary>
	public const string PlanDash = "3 2";

	/// <summary>The least room for the bars and the texts beside them.</summary>
	private const double LeastClock = 340;

	/// <summary>The least room for the bars alone, when the texts beside them are long.</summary>
	private const double LeastBars = 100;

	private const double WidestOwner = 110;

	/// <summary>How far a plan's outline stands out over and under the bar.</summary>
	private const double PlanOutset = 3;

	private const double MarkGap = 5;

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

	/// <summary>The room a text keeps to a line at each side.</summary>
	private const double TextInset = 2;

	private const double LanePadding = 2;
	private const double RowPadding = 11;
	private const double CompactRowPadding = 7;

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

	/// <summary>A note, or what a task waits for. It is a text at its place, or a mark with a number over 0.</summary>
	private sealed class Remark(FrameNote note, string text)
	{
		public FrameNote Note { get; } = note;

		public string Text { get; } = text;

		public int Number { get; set; }

		public List<string> Lines { get; set; } = [];

		/// <summary>The left of the text, or the middle of the mark.</summary>
		public double X { get; set; }

		/// <summary>The middle of the first line, from the middle of the bar.</summary>
		public double Offset { get; set; }
	}

	public static double LineHeight(GanttLabelKind kind) => kind is GanttLabelKind.Section or GanttLabelKind.Task ? 16 : 15;

	/// <summary>A task with where it stands. A task without a start, which waits for itself, has no bar.</summary>
	private sealed class Row(GanttDbTask task, string id, List<string> name, GanttDetails details, List<string> owner)
	{
		public GanttDbTask Task { get; } = task;

		public string Id { get; } = id;

		public List<string> Name { get; } = name;

		public GanttDetails Details { get; } = details;

		public List<string> Owner { get; } = owner;

		public List<Remark> Remarks { get; } = [];

		/// <summary>What stands first beside the bar: a milestone's date, the progress and the difference to the plan.</summary>
		public string Values { get; set; } = "";

		public double ValuesWidth { get; set; }

		public double ValuesX { get; set; }

		/// <summary>The middle of the values from the middle of the bar, which is not 0 when they stand under it.</summary>
		public double ValuesOffset { get; set; }

		/// <summary>The left of the next text or mark beside the bar.</summary>
		public double NextX { get; set; }

		public double Top { get; set; }

		public double Height { get; set; }

		/// <summary>The height without the notes under the bar, which the bar stands in the middle of.</summary>
		public double MainHeight { get; set; }

		/// <summary>The height of the notes under the bar.</summary>
		public double UnderHeight { get; set; }

		public double Middle => Top + (MainHeight / 2);

		public bool Placed { get; set; }

		public double Left { get; set; }

		public double Right { get; set; }

		/// <summary>Where the plan ends, or the middle of a milestone's planned place.</summary>
		public double? PlannedX { get; set; }

		/// <summary>The left of the bar or the diamond and its plan.</summary>
		public double FirstX => Task.Milestone && PlannedX is { } x ? Math.Min(Left, x - MilestoneRadius - PlanOutset) : Left;

		/// <summary>The right of the bar or the diamond and its plan.</summary>
		public double LastX => PlannedX is { } x ? Math.Max(Right, Task.Milestone ? x + MilestoneRadius + PlanOutset : x) : Right;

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

		public List<Remark> Remarks { get; } = [];
	}

	/// <summary>A marker before it is placed: today or the day of <c>@asof</c>, or a <c>vert</c> task.</summary>
	private sealed class Flag(double time, List<string> lines, double width, bool today)
	{
		public double Time { get; } = time;

		public List<string> Lines { get; } = lines;

		public double Width { get; } = width;

		public List<Remark> Remarks { get; } = [];

		public bool Today { get; } = today;

		/// <summary>The <c>vert</c> tasks that the marker stands for, the one that it is drawn as first.</summary>
		public List<GanttDbTask> Tasks { get; } = [];

		public int Lane { get; set; }
	}

	private sealed partial class Step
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
		private readonly DiagramTones _tones;
		private double _widestName;
		private readonly GanttColors _colors;
		private readonly SchemeColor _background;
		private readonly SchemeColor _ink;
		private readonly List<Section> _sections = [];
		private readonly List<Flag> _flags = [];
		private readonly Dictionary<GanttDbTask, Row> _rows = [];
		private readonly List<GanttWait> _waits = [];
		private readonly List<FrameNote> _marks = [];

		/// <summary>The notes of a statement that the picture does not draw.</summary>
		private readonly List<FrameNote> _strayNotes = [];
		private GanttDates _dates = null!;
		private GanttClock? _clock;
		private double _start;
		private double _end;
		private double? _asOf;
		private double _markWidth;
		private double _column;
		private double _ownerLeft;
		private bool _hasOwners;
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
			_tones = DiagramTones.Of(context);
			_background = AnimationRoles.Opaque(AnimationRoles.Variable(context.Config.ThemeVariables, "background"), SchemeColor.White);
			_ink = SchemeColor.FromKhroma(_tones[DiagramTone.Plain].Text);
			_colors = context.Styles.LayoutValue(
				(Variables: context.Config.ThemeVariables, Tones: _tones, Background: _background, Ink: _ink),
				static s => Colors(s.Variables, s.Tones, s.Background, s.Ink),
				static value => value as GanttColors);
		}

		public GanttLayout Run()
		{
			ReadTasks();
			if (_start <= _end)
			{
				ReadFlags();
			}

			ReadNotes();
			MeasureColumn();
			_right = Math.Max(_page, _clockLeft + Math.Max(LeastClock, WidestBeside() + LeastBars));
			if (_start <= _end)
			{
				PlaceClock();
			}

			PlaceRows();
			PlaceTexts();
			var height = _rowsBottom + (RepeatsClock ? _clock!.Height : 0);
			if (_sections.Count == 0 && _clock is null)
			{
				_right = 0;
				height = 0;
			}

			// A chart with any part of the frame has the frame's margin, and any other one the same margin of its own.
			var words = DiagramFrame.Of(_document.DiagramAnnotations, EntityCodes.Decode(_db.Title), Legend(), _marks, _strayNotes);
			var margin = 0.0;
			var frame = FrameLayout.Of(words, _right, height, _context);
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, _right + (2 * margin), height + (2 * margin), _context);
			}

			var drawing = new GanttEnhancedDrawing(frame, frame.Width, frame.Height, _colors, _tones);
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

		private const string OwnerHead = "Owner";

		private bool RepeatsClock => _clock is not null && (_topAxis || _rowsBottom - _rowsTop > GanttClock.TallRows);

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
				Plan = Line(SchemeColor.Mix(text, behind, 0.75)),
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
				var details = GanttDetails.Of(task, _db, _checkpoint);
				if (details.PlannedEnd is { } planned)
				{
					times.Add(planned);
				}

				var row = new Row(task, ElementId(task), name, details, Wrapped(details.Owner, GanttLabelKind.Owner, WidestOwner));
				section.Rows.Add(row);
				_rows[task] = row;
			}

			if (times.Count > 0 && AsOf() is { } asOf)
			{
				_asOf = asOf;
				times.Add(asOf);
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

		private string ElementId(GanttDbTask task) => _context.SvgId + "-" + (task.Id ?? "undefined");

		/// <summary>The time of the chart's <c>@asof</c>, or <c>null</c>.</summary>
		private double? AsOf()
		{
			foreach (var annotation in _document.DiagramAnnotations)
			{
				if (annotation is { Word: "asof", Ignored: false, Value: { } value })
				{
					return _db.TimeOf(value);
				}
			}

			return null;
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
					AddFlag(time, EntityCodes.Decode(task.Name), today: false, task, GanttDetails.NotesOf(task.Annotations));
				}
			}

			if (_asOf is { } asOf)
			{
				AddFlag(asOf, "As of " + _dates.Text(asOf), today: true, null);
				return;
			}

			// A line outside the chart's time would say nothing, and mermaid.js draws it outside the canvas.
			if (_document.TodayMarker != "off" && _now >= _start && _now <= _end)
			{
				AddFlag(_now, (_dates.Finest == GanttUnit.Day ? "Today, " : "Now, ") + _dates.Text(_now), today: true, null);
			}
		}

		private void AddFlag(double time, string text, bool today, GanttDbTask? task, List<string>? notes = null)
		{
			var lines = Wrapped(text, GanttLabelKind.Marker, WidestMarker);

			// mermaid's own examples repeat a marker in every section, and draw it over itself.
			foreach (var flag in _flags)
			{
				if (flag.Time == time && !flag.Today && flag.Lines.Count == lines.Count && string.Join('\n', flag.Lines) == string.Join('\n', lines))
				{
					AddRemarks(flag.Remarks, notes ?? []);
					flag.Tasks.Add(task!);
					return;
				}
			}

			var added = new Flag(time, lines, Widest(lines, GanttLabelKind.Marker), today);
			if (task is not null)
			{
				added.Tasks.Add(task);
			}

			AddRemarks(added.Remarks, notes ?? []);
			_flags.Add(added);
		}

		private void MeasureColumn()
		{
			var widest = 0.0;
			var indents = false;
			foreach (var section in _sections)
			{
				_checkpoint.Check();
				widest = Math.Max(widest, Widest(section.Lines, GanttLabelKind.Section) + MarksWidth(section.Remarks.Count));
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
			var owners = 0.0;
			if (!_compact)
			{
				foreach (var section in _sections)
				{
					foreach (var row in section.Rows)
					{
						widest = Math.Max(widest, _indent + Widest(row.Name, GanttLabelKind.Task));
						owners = Math.Max(owners, Widest(row.Owner, GanttLabelKind.Owner));
					}
				}
			}

			_column = Math.Ceiling(widest);
			if (owners > 0)
			{
				_hasOwners = true;
				_ownerLeft = _column + ColumnGap;
				_column = _ownerLeft + Math.Ceiling(Math.Max(owners, Width(OwnerHead, GanttLabelKind.Head)));
			}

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
			Row? waiting = null;
			Row? progress = null;
			var planned = false;
			var waits = false;
			foreach (var section in _sections)
			{
				foreach (var row in section.Rows)
				{
					var task = row.Task;
					critical = task.Crit && (critical is null || Plainer(task, critical)) ? task : critical;
					waits |= WaitsFor(row).Count > 0;
					planned |= row.PlannedX is not null;
					progress ??= row.Placed && !task.Milestone && row.Details.Progress > 0 ? row : null;
					if (Hatched(row))
					{
						waiting ??= row;
					}
					else if (task.Milestone)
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
			if (done is not null || active is not null || critical is not null || waiting is not null)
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

			if (waiting is not null)
			{
				legend.Add(LegendEntry.Hatch("Waiting", WaitPaint(waiting.Task)));
			}

			if (progress is not null)
			{
				var (filled, rest) = ProgressPaint(progress);
				legend.Add(LegendEntry.Bar("Progress", rest, Outline(progress.Task, progress.Task.Crit), done: filled));
			}

			if (planned)
			{
				legend.Add(LegendEntry.Bar("Planned", "none", _colors.Plan, PlanDash));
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

		/// <summary>Whether the task is a wait with a bar. A milestone has no length to hatch.</summary>
		private static bool Hatched(Row row) => row.Placed && row.Details.Wait is not null && !row.Task.Milestone;

		private TonePaint WaitPaint(GanttDbTask task)
		{
			var fill = SchemeColor.Mix(Fill(task), _background, 0.3);
			var line = SchemeColor.Readable(SchemeColor.FromKhroma(Outline(task, task.Crit)), [fill, _background], DiagramTones.LineContrast).Hex;
			return new TonePaint(fill.Hex, line, _colors.Text, _colors.Text, ToneSign.None);
		}

		/// <summary>
		/// The colours of the done part of a bar and of the rest. The done part is the one that stands out from the
		/// background, so on a dark one a light bar keeps its colour there and is dimmed after it.
		/// </summary>
		private (string Done, string Left) ProgressPaint(Row row)
		{
			var task = row.Task;
			if (Hatched(row))
			{
				var wait = WaitPaint(task);
				return (wait.Outline, wait.Fill);
			}

			// A critical task that is also active or done is filled as that, and its progress is in that kind's colour.
			var fill = Fill(task);
			var line = SchemeColor.FromKhroma(Outline(task, task is { Crit: true, Active: false, Done: false }));
			var done = SchemeColor.Readable(line, [fill], DiagramTones.LineContrast);
			return SchemeColor.Contrast(done, _background) > SchemeColor.Contrast(fill, _background)
				? (done.Hex, fill.Hex)
				: (fill.Hex, SchemeColor.Mix(fill, _background, 0.25).Hex);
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
				Keep(flag.Time, TextGap + flag.Width + MarksWidth(flag.Remarks.Count));
			}

			foreach (var (_, row) in _rows)
			{
				if (Start(row.Task) is not { } start)
				{
					continue;
				}

				var beside = BesideWidth(row);
				if (row.Task.Milestone)
				{
					Keep((start + End(row.Task)) / 2, MilestoneRadius + TextGap + beside);
					if (PlannedTime(row) is { } planned)
					{
						Keep(planned, MilestoneRadius + PlanOutset + TextGap + beside);
					}
				}
				else if (!_compact && beside > 0)
				{
					Keep(Math.Max(End(row.Task), PlannedTime(row) ?? start), LeastBar + TextGap + beside);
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
					if ((end - start) / span * width < (2 * BarTextInset) + BesideWidth(row) || row.Name.Count > 1 || row.Task.Annotations.Count > 0)
					{
						// What an annotation draws in the bar leaves no room for the name.
						row.Beside = true;
						changed = true;
						Keep(Math.Max(end, PlannedTime(row) ?? end), TextGap + BesideWidth(row));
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
				row.PlannedX = PlannedTime(row) is { } planned ? _clock.X(planned) : null;
				if (row.Task.Milestone)
				{
					var middle = _clock.X((start + End(row.Task)) / 2);
					(row.Left, row.Right) = (middle - MilestoneRadius, middle + MilestoneRadius);
					row.Beside = _compact;
				}
			}
		}

		/// <summary>When the plan ends, or for a milestone the time that its planned place is drawn at.</summary>
		private static double? PlannedTime(Row row) =>
			row.Details.PlannedEnd is not { } planned ? null
				: row.Task.Milestone ? planned + ((End(row.Task) - row.Task.StartTime!.Value) / 2)
				: planned;

		private static double? Start(GanttDbTask task) => task.StartTime is { } start && double.IsFinite(start) ? start : null;

		/// <summary>The end that mermaid.js draws, which leaves out the excluded days after the last one that counts.</summary>
		private static double End(GanttDbTask task)
		{
			var end = task.RenderEndTime ?? task.EndTime ?? double.NaN;
			return double.IsFinite(end) ? Math.Max(end, task.StartTime!.Value) : task.StartTime!.Value;
		}

		/// <summary>The width of what stands beside a task: its values and a mark for each note, and in compact mode the sign and the name first.</summary>
		private double BesideWidth(Row row)
		{
			var width = row.ValuesWidth;
			if (_compact)
			{
				width = NameWidth(row) + (width > 0 ? TextGap + width : 0);
			}

			return width + MarksWidth(row.Remarks.Count);
		}

		private double NameWidth(Row row) => (row.Task.Crit ? (2 * SignRadius) + 4 : 0) + Widest(row.Name, GanttLabelKind.Task);

		private void PlaceRows()
		{
			var y = _clock is null ? 0 : _clock.Height;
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
					var lines = Math.Max(Math.Max(1, row.Name.Count) * LineHeight(GanttLabelKind.Task), row.Owner.Count * LineHeight(GanttLabelKind.Owner));
					row.MainHeight = lines + RowPadding;
					row.Height = row.UnderHeight > 0 ? Math.Max(row.MainHeight, (row.MainHeight / 2) + UnderTop(row) + row.UnderHeight + (RowPadding / 2)) : row.MainHeight;
					y += row.Height;
				}
			}

			_rowsBottom = y;
		}

		/// <summary>The distance from a bar's middle to the first note under it.</summary>
		private double UnderTop(Row row) => HalfHeight(row) + PlanOutset + 1;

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
					if (_clock.X(_flags[j].Time) + (2 * TextGap) + _flags[j].Width + MarksWidth(_flags[j].Remarks.Count) > x)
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
				var left = row.FirstX;
				foreach (var before in waits)
				{
					left = before.Placed ? Math.Min(left, before.Right - WaitStep) : left;
				}

				var right = row.LastX + (row.Beside ? TextGap + BesideWidth(row) + TextGap : 0);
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
				row.MainHeight = row.Height;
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
				drawing.Clock = new GanttClockPlace(clock, x, y + _rowsTop, y + _rowsBottom);
				DrawClock(drawing, clock, x, y);
			}

			DrawRules(drawing, x, y);
			foreach (var wait in _waits)
			{
				var points = new List<(double X, double Y)>(wait.Points.Count);
				foreach (var (px, py) in wait.Points)
				{
					points.Add((x + px, y + py));
				}

				drawing.Waits.Add(new GanttWait(wait.Task, points));
			}

			DrawFlags(drawing, x, y);
			var after = 0;
			foreach (var section in _sections)
			{
				_checkpoint.Check();
				DrawSection(drawing, section, SectionId(section.Name, ref after), x, y);
			}
		}

		private void DrawClock(GanttEnhancedDrawing drawing, GanttClock clock, double x, double y)
		{
			var tickTop = y + (clock.Heads.Count > 0 ? GanttClock.RowHeight : 0);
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
				AddLine(drawing, x + tick.X, tickTop + tick.Top, tickTop + GanttClock.RowHeight, y);
			}

			for (var i = 1; i < clock.Heads.Count; i++)
			{
				// The line leaves out the row of the ticks, whose labels may reach over it.
				drawing.Rules.Add(new GanttRule(x + clock.Heads[i].Left, y + 3, x + clock.Heads[i].Left, tickTop, strong: true));
				drawing.Rules.Add(new GanttRule(x + clock.Heads[i].Left, y + _rowsTop, x + clock.Heads[i].Left, bottom, strong: true));
			}

			drawing.Rules.Add(new GanttRule(x, tickTop + GanttClock.RowHeight, x + _right, tickTop + GanttClock.RowHeight, strong: true));
			var texts = new GanttTexts(null, null);
			drawing.Texts.Add(texts);
			ClockLabels(texts, clock, x, y, tickTop);
			if (_hasOwners)
			{
				texts.Labels.Add(new GanttLabel(GanttLabelKind.Head, [OwnerHead], x + _ownerLeft, tickTop + (GanttClock.RowHeight / 2), _colors.Quiet));
			}

			if (RepeatsClock)
			{
				ClockLabels(texts, clock, x, bottom + GanttClock.RowHeight, bottom);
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

		private void ClockLabels(GanttTexts texts, GanttClock clock, double x, double headTop, double tickTop)
		{
			foreach (var tick in clock.Ticks)
			{
				if (tick.Label is { } label)
				{
					texts.Labels.Add(new GanttLabel(GanttLabelKind.Tick, [label], x + tick.LabelX, tickTop + (GanttClock.RowHeight / 2), _colors.Quiet));
				}
			}

			foreach (var head in clock.Heads)
			{
				if (head.Label is { } label)
				{
					texts.Labels.Add(new GanttLabel(GanttLabelKind.Head, [label], x + head.Left + GanttClock.LabelInset, headTop + (GanttClock.RowHeight / 2), _colors.Text));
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

		/// <summary>Finds the line of each waiting task, from the chart's own top left.</summary>
		private void TraceWaits()
		{
			_waits.Clear();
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
							_waits.Add(new GanttWait(row.Task.Id, line));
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
				var style = flag.Today && _document.TodayMarker is { Length: > 0 } and not "off" ? GanttLayoutStep.TodayStyleClass : null;
				var task = flag.Tasks.Count > 0 ? flag.Tasks[0] : null;
				var id = task is null ? null : ElementId(task);
				var middle = top + LanePadding + (LineHeight(GanttLabelKind.Marker) / 2);
				drawing.Markers.Add(new GanttMarker(id, task?.Id, at, top + LanePadding, y + _rowsBottom, flag.Today, style));
				var label = new GanttLabel(GanttLabelKind.Marker, flag.Lines, at + TextGap, middle, flag.Today ? _colors.TodayText : _colors.MarkerText, id);
				var texts = new GanttTexts(task?.Id, task?.Id);
				drawing.Texts.Add(texts);
				texts.Labels.Add(label);
				DrawMarks(texts, flag.Remarks, x, middle);
				if (task is null)
				{
					continue;
				}

				var box = flag.Lines.Count > 0 ? BoxOf(label) : new ShapeBounds(at, top + LanePadding, at, y + _rowsBottom);
				texts.Extent = box;
				foreach (var drawn in flag.Tasks)
				{
					AddPlace(drawing, drawn.Id, new GanttPlace(drawn, box, box, box));
				}
			}
		}

		private void DrawSection(GanttEnhancedDrawing drawing, Section section, string? sectionId, double x, double y)
		{
			if (section.Rows.Count > 0 && section.Lines.Count > 0)
			{
				var top = _compact ? section.Rows[0].Top : section.Rows[0].Top - SectionHeight(section);
				foreach (var row in section.Rows)
				{
					top = Math.Min(top, row.Top);
				}

				var middle = y + top + ((RowPadding + LineHeight(GanttLabelKind.Section)) / 2);
				var label = new GanttLabel(GanttLabelKind.Section, section.Lines, x, middle, _colors.Text);
				var title = new GanttTexts(sectionId, null) { Extent = BoxOf(label) };
				drawing.Texts.Add(title);
				title.Labels.Add(label);
				AddPlace(drawing, sectionId, new GanttPlace(null, BoxOf(label), BoxOf(label), BoxOf(label)));
				if (section.Remarks.Count > 0)
				{
					var notes = new GanttTexts(Follower(sectionId), null);
					drawing.Texts.Add(notes);
					DrawMarks(notes, section.Remarks, x, middle);
					DrawNotes(drawing, notes, section.Remarks, x, y, middle - y);
				}
			}

			foreach (var row in section.Rows)
			{
				var texts = new GanttTexts(Follower(row.Task.Id), row.Task.Id);
				drawing.Texts.Add(texts);
				GanttEnhancedBar? bar = null;
				if (row.Placed)
				{
					var half = HalfHeight(row);
					var box = new ShapeBox(x + row.Left, y + row.Middle - half, x + row.Right, y + row.Middle + half);
					bar = Bar(row, box);
					drawing.Bars.Add(bar);
					if (row.PlannedX is { } planned)
					{
						var (left, right) = row.Task.Milestone ? (planned - half - PlanOutset, planned + half + PlanOutset) : (row.Left, Math.Max(planned, row.Left + LeastBar));
						drawing.Plans.Add(new GanttPlan(row.Task.Id, new ShapeBox(x + left, box.Top - PlanOutset, x + right, box.Bottom + PlanOutset), row.Task.Milestone));
					}
				}

				if (!_compact)
				{
					if (row.Task.Crit)
					{
						texts.Signs.Add(new GanttSign(x + SignRadius, y + row.Middle, _colors.Critical));
					}

					texts.Labels.Add(new GanttLabel(GanttLabelKind.Task, row.Name, x + _indent, FirstMiddle(row, y), _colors.Text, row.Id));
					if (row.Owner.Count > 0)
					{
						var first = y + row.Middle - ((row.Owner.Count - 1) * LineHeight(GanttLabelKind.Owner) / 2);
						texts.Labels.Add(new GanttLabel(GanttLabelKind.Owner, row.Owner, x + _ownerLeft, first, _colors.Quiet));
					}
				}
				else if (row.Placed)
				{
					DrawName(drawing, texts, row, x, y);
				}

				if (row.Values.Length > 0 && (row.Placed || !_compact))
				{
					if (!_compact)
					{
						AddPlate(drawing, texts, Plate(row, row.ValuesX, row.ValuesWidth, row.ValuesOffset), x, y);
					}

					// What stands off the plan is what a reader looks for first.
					var color = row.Details.Difference is null ? _colors.Quiet : _colors.Text;
					texts.Labels.Add(new GanttLabel(ValuesKind(row), [row.Values], x + row.ValuesX, y + row.Middle + row.ValuesOffset, color));
				}

				DrawMarks(texts, row.Remarks, x, y + row.Middle);
				DrawNotes(drawing, texts, row.Remarks, x, y, row.Middle);
				if (PlaceOf(row.Task, bar, texts) is { } place)
				{
					AddPlace(drawing, row.Task.Id, place);
				}
			}
		}

		private static string? Follower(string? element) => element is null ? null : AnimationFollowers.TextsId(element);

		/// <summary>
		/// The animation id of a drawn section: <c>section:&lt;n&gt;</c> of its statement, the next one of its name after
		/// <paramref name="after"/> statements, or the first one.
		/// </summary>
		private string? SectionId(string name, ref int after)
		{
			for (var i = after; i < _db.Sections.Count; i++)
			{
				if (_db.Sections[i] == name)
				{
					after = i + 1;
					return GanttAnimation.SectionId(i);
				}
			}

			for (var i = 0; i < after; i++)
			{
				if (_db.Sections[i] == name)
				{
					return GanttAnimation.SectionId(i);
				}
			}

			return null;
		}

		/// <summary>A task of an id that an earlier one has is no target of its own.</summary>
		private static void AddPlace(GanttEnhancedDrawing drawing, string? id, GanttPlace place)
		{
			if (id is not null)
			{
				drawing.Places.TryAdd(id, place);
			}
		}

		/// <summary>Where a task stands, or <c>null</c> for one with no bar in a chart that then draws no name either.</summary>
		private GanttPlace? PlaceOf(GanttDbTask task, GanttEnhancedBar? bar, GanttTexts texts)
		{
			var shape = ShapeBounds.None;
			if (bar is not null)
			{
				shape = new ShapeBounds(bar.Box.Left, bar.Box.Top, bar.Box.Right, bar.Box.Bottom);
			}
			else if (texts.Labels.Count > 0)
			{
				shape = BoxOf(texts.Labels[0]);
			}

			if (shape.IsEmpty)
			{
				return null;
			}

			var (anchor, all) = (shape, shape);
			void Add(ShapeBounds box)
			{
				all = all.Union(box);
				if (box.MinX >= shape.MinX && box.MinY < shape.MaxY && box.MaxY > shape.MinY)
				{
					anchor = anchor.Union(box);
				}
			}

			foreach (var label in texts.Labels)
			{
				Add(BoxOf(label));
			}

			foreach (var mark in texts.Marks)
			{
				Add(new ShapeBounds(mark.X - (_markWidth / 2), mark.Y - (NumberedMark.Height / 2), mark.X + (_markWidth / 2), mark.Y + (NumberedMark.Height / 2)));
			}

			foreach (var sign in texts.Signs)
			{
				Add(new ShapeBounds(sign.X - SignRadius, sign.Y - SignRadius, sign.X + SignRadius, sign.Y + SignRadius));
			}

			// A leader meets the shape in the middle of its height, with room to the texts beside it for its dot.
			anchor = new ShapeBounds(anchor.MinX, shape.MinY, anchor.MaxX + (anchor.MaxX > shape.MaxX ? TextGap : 0), shape.MaxY);
			return new GanttPlace(task, shape, anchor, all) { Bar = bar };
		}

		private ShapeBounds BoxOf(GanttLabel label)
		{
			var top = label.Middle - (LineHeight(label.Kind) / 2);
			return new ShapeBounds(label.X, top, label.X + Widest(label.Lines, label.Kind), top + (label.Lines.Count * LineHeight(label.Kind)));
		}

		/// <summary>The bar with its progress and the hatch of a wait.</summary>
		private GanttEnhancedBar Bar(Row row, ShapeBox box)
		{
			var task = row.Task;
			var wait = Hatched(row) ? WaitPaint(task) : null;
			var progress = task.Milestone ? null : row.Details.Progress;
			var (done, left) = ProgressPaint(row);
			var rest = progress is null ? wait?.Fill ?? Fill(task).Hex : left;
			return new GanttEnhancedBar(task, row.Id, box, rest, wait?.Outline ?? Outline(task, task.Crit))
			{
				Wait = wait,
				Progress = progress is > 0 ? progress.Value : 0,
				ProgressFill = progress is > 0 ? done : null,
			};
		}

		private static double FirstMiddle(Row row, double y) => y + row.Middle - ((row.Name.Count - 1) * LineHeight(GanttLabelKind.Task) / 2);

		/// <summary>A task's sign and name in compact mode, in its bar or beside it.</summary>
		private void DrawName(GanttEnhancedDrawing drawing, GanttTexts texts, Row row, double x, double y)
		{
			var left = x + (row.Beside ? row.LastX + TextGap : row.Left + BarTextInset);
			var color = _ink;
			if (row.Beside)
			{
				AddPlate(drawing, texts, Plate(row, left - x, BesideWidth(row)), x, y);
			}
			else
			{
				color = SchemeColor.Readable(_ink, [Fill(row.Task)], DiagramTones.TextContrast);
			}

			if (row.Task.Crit)
			{
				var paint = row.Beside ? _colors.Critical : Sign(color, Fill(row.Task));
				texts.Signs.Add(new GanttSign(left + SignRadius, y + row.Middle, paint));
				left += (2 * SignRadius) + 4;
			}

			texts.Labels.Add(new GanttLabel(GanttLabelKind.Task, row.Name, left, FirstMiddle(row, y), color.Hex, row.Id));
		}

		/// <summary>Adds a background under a text at <paramref name="box"/> of the chart when a line goes through it.</summary>
		private void AddPlate(GanttEnhancedDrawing drawing, GanttTexts texts, ShapeBox box, double x, double y)
		{
			var plate = new ShapeBox(x + box.Left, y + box.Top, x + box.Right, y + box.Bottom);
			if (Crossed(box) || OnGrid(drawing, plate))
			{
				texts.Plates.Add(plate);
			}
		}

		private ShapeBox Plate(Row row, double left, double width, double offset = 0)
		{
			var half = Math.Max(1, _compact ? row.Name.Count : 1) * LineHeight(GanttLabelKind.Task) / 2;
			return new ShapeBox(left - TextInset, row.Middle + offset - half, left + width + TextInset, row.Middle + offset + half);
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

		private List<string> Wrapped(string? text, GanttLabelKind kind, double width) =>
			WrappedText.Lines(text, width, Font(kind, _family), _measurer, _checkpoint);

		private double Widest(List<string> lines, GanttLabelKind kind) => WrappedText.Widest(lines, Font(kind, _family), _measurer);

		private double Width(string text, GanttLabelKind kind) => _measurer.Measure(text, Font(kind, _family)).Width;
	}
}
