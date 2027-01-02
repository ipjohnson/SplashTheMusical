using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// Lays an XY chart out with quiet lines at round steps, the bars of several series beside each other and the name of a
/// line at its end, over the same <see cref="XyChartDb"/> as <see cref="XyChartLayoutStep"/>.
/// </summary>
/// <remarks>
/// <para>
/// The axis of the categories has a slot for each category, or for each value of the longest series when the axis has
/// numbers. The value axis keeps the source's range and grows where a value is outside it. Without a range of the source
/// it starts at zero when there is a bar, or when the lowest value is half of the highest or less.
/// </para>
/// <para>
/// The chart has the size that the config gives, its frame and its margin included. It grows where that leaves too little
/// room for its plot, its bars or its texts.
/// </para>
/// </remarks>
internal static partial class XyChartEnhancedLayoutStep
{
	/// <summary>The widest name of a series at the end of its line.</summary>
	private const double WidestSeries = 160;
	private const double WidestRowName = 180;
	private const double WidestPoint = 150;

	/// <summary>The margin of a chart without a word, such as a sparkline.</summary>
	private const double BareMargin = 2;

	/// <summary>The height under which a chart that the source gives no word is drawn without its numbers.</summary>
	private const double BareHeight = 100;

	private const double LeastPlotHeight = 120;
	private const double LeastPlotWidth = 160;

	/// <summary>The widest that a plot grows for its bars and its values.</summary>
	private const double WidestPlot = 8000;
	private const double WidestPlotForTexts = 2400;

	/// <summary>The room before the first point of a line and after its last one.</summary>
	private const double LineInset = 10;

	/// <summary>The part of a slot that its bars take.</summary>
	private const double BarShare = 0.72;
	private const double WidestBar = 64;
	private const double LeastBar = 3;
	private const double WidestBarGap = 3;

	/// <summary>The least height of a bar, so a small value can be seen.</summary>
	private const double LeastLength = 1.5;

	/// <summary>The most rows that each have their name. A longer chart leaves names out.</summary>
	private const int MostNamedRows = 80;
	private const double TallRows = 620;

	private const double LabelGap = 8;
	private const double PartGap = 8;
	private const double HeaderGap = 12;

	/// <summary>The room between the plot and the names of the lines beside it.</summary>
	private const double SeriesGap = 14;
	private const double SeriesApart = 12;

	/// <summary>The least room between two markers on a line.</summary>
	private const double MarkerRoom = 24;
	private const double PointGap = 8;
	private const double PointStep = 12;
	private const double NearPoint = PointGap + PointStep;
	private const double FarthestPoint = 104;
	private const double LeaderGap = 1.5;

	/// <summary>The radius of the dot on a value that is called out, with the gap around it.</summary>
	private const double DotRadius = XyChartDot.Radius + 1;

	/// <summary>The room between two points under which their line is thinner.</summary>
	private const double DenseRoom = 5;
	private const double DenseLineWidth = 1.5;

	/// <summary>The room between a value and the end of its bar.</summary>
	private const double DataGap = 4;

	public static XyChartLayout Run(XyChartDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	public static FontSpec Font(XyChartLabelKind kind, string family) => kind switch
	{
		XyChartLabelKind.Series or XyChartLabelKind.Called => new(family, 12, 700),
		XyChartLabelKind.Data => new(family, 11),
		_ => new(family, 12),
	};

	public static double LineHeight(XyChartLabelKind kind) => kind == XyChartLabelKind.Data ? 14 : 15;

	/// <summary>A text that is measured and not placed yet.</summary>
	private sealed class Block(List<string> lines, double width, double height)
	{
		public List<string> Lines { get; } = lines;

		public double Width { get; } = width;

		public double Height { get; } = height;
	}

	/// <summary>The name of a line, or the words of a target or an event, beside the plot with the place it wants.</summary>
	/// <param name="markWidth">The width of the numbered mark that may stand for it.</param>
	private sealed class SideText(Block text, double markWidth)
	{
		/// <summary>The line it names, or <c>null</c> for a target or an event.</summary>
		public XyChartSeries? Series { get; init; }

		/// <summary>The target or the event, or <c>null</c> for a name.</summary>
		public XyChartRemark? Remark { get; init; }

		/// <summary>The text under the chart when <see cref="IsMark"/>.</summary>
		public FrameNote? Note { get; init; }

		/// <summary>Whether a numbered mark stands in its place.</summary>
		public bool IsMark { get; set; }

		public Block Text { get; } = text;

		public double Width => IsMark ? markWidth : Text.Width;

		public double Height => IsMark ? NumberedMark.Height + 4 : Text.Height;

		public double Wanted { get; set; }

		/// <summary>Its middle along the side of the plot.</summary>
		public double At { get; set; }
	}

	/// <summary>What a box at a point of a line may cover.</summary>
	private enum PlaceRule
	{
		/// <summary>Nothing, and its leader crosses no text.</summary>
		Free,

		/// <summary>Lines and bars, for a box with its own ground. Its leader crosses no text.</summary>
		OverLines,

		/// <summary>Lines and bars. It has a leader only where that crosses no text.</summary>
		OverLinesWithoutLeader,
	}

	private sealed partial class Step
	{
		private readonly XyChartDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly XyChartDb _db;
		private readonly XYChartConfig _config;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;
		private readonly string _family;
		private readonly XyChartColors _colors;
		private readonly List<XyChartSeries> _series = [];
		private readonly bool _horizontal;
		private readonly string? _title;
		private readonly XyChartDetails _details;

		/// <summary>The names of the categories, or <c>null</c> when the axis has numbers.</summary>
		private readonly List<string>? _names;

		/// <summary>Whether the source gives the axis of the categories no data, so its numbers count the values.</summary>
		private readonly bool _counted;
		private readonly int _slots;
		private readonly int _barSeries;
		private readonly bool _bare;
		private readonly bool _showNames;
		private readonly bool _showValues;
		private readonly bool _showData;
		private readonly double _low;
		private readonly double _high;
		private readonly bool _openLow;
		private readonly bool _openHigh;
		private readonly bool _reversed;

		// Places in the picture, from its top left.
		private double _width;
		private double _height;
		private double _left;
		private double _top;
		private double _plotWidth;
		private double _plotHeight;
		private double _padLow;
		private double _padHigh;
		private double _inset;
		private double _spacing;
		private XyChartSteps _steps = new(0, 1, []);
		private List<string> _stepLabels = [];
		private double _widestStep;
		private XyChartNames? _placedNames;
		private List<(double At, string Text)> _numbers = [];
		private List<Block> _rowNames = [];
		private int _everyRow = 1;

		/// <summary>The names of the lines and then the words of the targets.</summary>
		private readonly List<SideText> _ends = [];
		private double _endsSize;
		private readonly List<SideText> _events = [];
		private double _eventsSize;
		private Block? _valuesTitle;
		private Block? _namesTitle;
		private readonly List<XyChartSeries> _inLegend = [];

		/// <summary>The only series, whose name stands over the plot because it has no line that the name could end.</summary>
		private XyChartSeries? _alone;
		private Block? _aloneName;
		private double _below;

		public Step(XyChartDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_config = context.Config.XyChart;
			_db = XyChartDb.From(document, _config.ChartOrientation);
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_family = Mermaid.FontFamily(context.Config);
			_horizontal = _db.Horizontal;
			_colors = context.Styles.LayoutValue(context.Styles, static styles => Colors(styles), static value => value as XyChartColors);
			_names = _db.XAxis.Categories is { Count: > 0 } categories ? categories.ConvertAll(XyChartText.ShownOf) : null;
			_counted = _names is null && !document.Statements.Exists(s => s is XyChartAxis { Axis: XyChartAxisKind.X, Range: not null });
			ReadSeries();
			_slots = _names?.Count ?? 1;
			foreach (var series in _series)
			{
				_barSeries += series.IsBar ? 1 : 0;
				_slots = _names is null ? Math.Max(_slots, series.Values.Count) : _slots;
			}

			_details = new XyChartDetails(document, _db, _series);
			for (var i = _details.Events.Count - 1; i >= 0; i--)
			{
				if (IsOffAxis(_details.Events[i]))
				{
					_details.Notes.Insert(0, new FrameNote(_details.Events[i].Text, _details.Events[i].Name));
					_details.Events.RemoveAt(i);
				}
			}

			var title = _db.Title.Length > 0 ? XyChartText.ShownOf(_db.Title) : document.Title is { } given ? Parsing.EntityCodes.Decode(given) : null;
			_title = (_config.ShowTitle ?? true) && !string.IsNullOrWhiteSpace(title) ? title : null;
			_bare = IsBare();
			_showNames = !_bare && (_config.XAxis.ShowLabel ?? true);
			_showValues = !_bare && (_config.YAxis.ShowLabel ?? true);
			_showData = (_config.ShowDataLabel ?? false) && _barSeries > 0;
			(_low, _high, _openLow, _openHigh, _reversed) = Range();
		}

		public XyChartLayout Run()
		{
			Arrange();
			_spacing = Spacing(AxisLength, out _inset);
			var words = new List<FrameNote>();
			var frame = Framed([], out var margin);
			var drawing = Draw(frame, margin, words);
			if (words.Count > 0)
			{
				frame = Framed(words, out margin);
				drawing = Draw(frame, margin, []);
			}

			return new XyChartLayout(frame.Width, frame.Height, _config.UseMaxWidth ?? true, drawing);
		}

		private double AxisLength => _horizontal ? _plotHeight : _plotWidth;

		private double ValueLength => _horizontal ? _plotWidth : _plotHeight;

		private void ReadSeries()
		{
			var colors = XyChartPalette.Of(Theme("plotColorPalette"), _colors.Tones);
			var background = SchemeColor.FromKhroma(_colors.Background);
			var named = !IsHidden(_config.ShowLegend);
			var (bars, lines, drawnBars) = (0, 0, 0);
			for (var i = 0; i < _db.Plots.Count; i++)
			{
				var plot = _db.Plots[i];
				var color = colors[i % colors.Count];
				var line = SchemeColor.Readable(color, [background], DiagramTones.LineContrast);
				var isBar = plot.Kind == XyChartPlotKind.Bar;
				var paint = new SeriesPaint(line.Hex, SchemeColor.Mix(line, background, 0.2).Hex, background.Hex)
				{
					Texture = isBar ? (BarTexture)(drawnBars % 4) : null,
					Marker = isBar ? PointMarker.None : (PointMarker)(1 + (lines % 6)),
				};
				_series.Add(new XyChartSeries(
					plot.Kind,
					named ? XyChartText.ShownOf(plot.Title) : "",
					XyChartSeries.ValuesOf(plot, _db),
					plot.PointLabels?.ConvertAll(XyChartText.ShownOf),
					paint,
					SchemeColor.Readable(color, [background], DiagramTones.TextContrast).Hex,
					isBar ? bars : lines));
				if (isBar)
				{
					bars += plot.Data.Count;
					drawnBars++;
				}
				else
				{
					lines++;
				}
			}
		}

		private static bool IsHidden(bool? show) => show == false;

		private string? Theme(string name) => Theme(_context.Config, name);

		private static string? Theme(MermaidConfig config, string name) =>
			config.ThemeVariables?["xyChart"] is { Kind: MermaidValueKind.Mapping } chart ? AnimationRoles.Variable(chart, name) : null;

		/// <summary>The colours of the theme, and those of its <c>xyChart</c> that an author gave, each moved until it can be read.</summary>
		private static XyChartColors Colors(MermaidStyles styles)
		{
			var variables = styles.Config.ThemeVariables;
			var page = AnimationRoles.Opaque(AnimationRoles.Variable(variables, "background"), SchemeColor.White);
			var background = Khroma.TryRgba((Theme(styles.Config, "backgroundColor") ?? "").Trim(), out var r, out var g, out var b, out var a)
				? SchemeColor.Mix(SchemeColor.FromRgb(r, g, b), page, Math.Clamp(a, 0, 1))
				: page;
			var filled = background.Hex != page.Hex;
			var tones = styles.Tones;
			if (filled)
			{
				var own = variables is { Kind: MermaidValueKind.Mapping } ? new OrderedDictionary<string, MermaidValue>(variables.Entries, StringComparer.Ordinal) : new(StringComparer.Ordinal);
				own["background"] = MermaidValue.FromString(background.Hex);
				tones = DiagramTones.From(MermaidValue.FromEntries(own), styles.Key.Site.LookRoles);
			}

			var ink = SchemeColor.FromKhroma(tones[DiagramTone.Plain].Text);
			string Word(SchemeColor color) => SchemeColor.Readable(color, [background], DiagramTones.TextContrast).Hex;

			// Every theme gives the texts its text colour, which is quieter here. Another colour is an author's.
			var usual = AnimationRoles.Variable(variables, "primaryTextColor");
			string Given(string name, double weight) =>
				Theme(styles.Config, name) is { } color && color != usual && Khroma.TryRgba(color.Trim(), out var red, out var green, out var blue, out _)
					? Word(SchemeColor.FromRgb(red, green, blue))
					: Word(SchemeColor.Mix(ink, background, weight));

			return new XyChartColors(tones)
			{
				Background = background.Hex,
				Filled = filled || page.Hex != SitePage(styles).Hex,
				Text = ink.Hex,
				Names = Given("xAxisLabelColor", 0.85),
				Values = Given("yAxisLabelColor", 0.72),
				NamesTitle = Given("xAxisTitleColor", 0.85),
				ValuesTitle = Given("yAxisTitleColor", 0.85),
				Grid = SchemeColor.Mix(ink, background, 0.13).Hex,
				Baseline = SchemeColor.Readable(SchemeColor.Mix(ink, background, 0.5), [background], DiagramTones.LineContrast).Hex,
			};
		}

		/// <summary>The background of the theme that the host and the look give, which the page around the chart has.</summary>
		private static SchemeColor SitePage(MermaidStyles styles) =>
			AnimationRoles.Opaque(AnimationRoles.Variable(styles.Key.Site.Initialized.Site["themeVariables"], "background"), SchemeColor.White);

		/// <summary>
		/// Whether the chart has no word and no number: the config hides them, or the source gives none and the chart is
		/// too low for the numbers that STM would add.
		/// </summary>
		private bool IsBare()
		{
			var named = _series.Exists(s => s.Name.Length > 0 || s.Labels is not null);
			var titled = _title is not null || HasWords() || _details.HasCallouts || _details.Notes.Count > 0;
			var axes = (_db.XAxis.Title.Length > 0 && !IsHidden(_config.XAxis.ShowTitle)) || (_db.YAxis.Title.Length > 0 && !IsHidden(_config.YAxis.ShowTitle));
			if (named || titled || axes)
			{
				return false;
			}

			return (IsHidden(_config.XAxis.ShowLabel) && IsHidden(_config.YAxis.ShowLabel)) || (_names is null && !((_config.Height ?? 500) >= BareHeight));
		}

		/// <summary>Whether an annotation of the whole chart gives the frame a text.</summary>
		private bool HasWords()
		{
			foreach (var annotation in _document.DiagramAnnotations)
			{
				if (annotation is { Word: not "look", Ignored: false })
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>The ends of the value axis, which of them may move to a round step, and whether the source turns it round.</summary>
		private (double Low, double High, bool OpenLow, bool OpenHigh, bool Reversed) Range()
		{
			var (low, high) = (double.PositiveInfinity, double.NegativeInfinity);
			foreach (var series in _series)
			{
				foreach (var value in series.Values)
				{
					low = Math.Min(low, value ?? low);
					high = Math.Max(high, value ?? high);
				}
			}

			foreach (var target in _details.Targets)
			{
				(low, high) = (Math.Min(low, target.At), Math.Max(high, target.At));
			}

			XyChartRange? given = null;
			foreach (var statement in _document.Statements)
			{
				given = statement is XyChartAxis { Axis: XyChartAxisKind.Y, Range: { } range } ? range : given;
			}

			if (given is { } asked && Math.Abs(asked.Min) <= XyChartSteps.Largest && Math.Abs(asked.Max) <= XyChartSteps.Largest)
			{
				var (from, to) = (Math.Min(asked.Min, asked.Max), Math.Max(asked.Min, asked.Max));
				if (IsSpan(from, to))
				{
					var (openLow, openHigh) = (low < from, high > to);
					return (Math.Min(from, low), Math.Max(to, high), openLow, openHigh, asked.Min > asked.Max);
				}

				(low, high) = (Math.Min(from, low), Math.Max(to, high));
			}

			if (!(low <= high))
			{
				return (0, 1, false, false, false);
			}

			if (_bare && _barSeries == 0 && IsSpan(low, high))
			{
				return (low, high, false, false, false);
			}

			if (_barSeries > 0 || !IsSpan(low, high) || (low > 0 && low <= high / 2) || (high < 0 && high >= low / 2))
			{
				(low, high) = (Math.Min(low, 0), Math.Max(high, 0));
			}

			return IsSpan(low, high) ? (low, high, !_bare, !_bare, false) : (0, 1, false, false, false);
		}

		/// <summary>Whether two numbers are far enough apart for steps between them.</summary>
		private static bool IsSpan(double low, double high) => high - low > 1e-290 && high - low > 1e-9 * Math.Max(Math.Abs(low), Math.Abs(high));

		/// <summary>Finds the sizes of every part. The labels of an axis depend on the plot's size, and that on the labels.</summary>
		private void Arrange()
		{
			var margin = _bare ? BareMargin : FrameLayout.Margin;
			_width = Math.Max(_bare ? 1 : LeastPlotWidth, Size(_config.Width, 700) - (2 * margin));
			var height = Size(_config.Height, 500);
			_plotHeight = Math.Max(LeastPlotHeight, height - 140);
			if (_bare)
			{
				_plotHeight = Math.Max(1, height - (2 * margin));
			}

			for (var pass = 0; pass < 4; pass++)
			{
				_checkpoint.Check();
				var before = _plotHeight;
				ArrangeSeries();
				if (_horizontal)
				{
					ArrangeRows();
				}
				else
				{
					ArrangeColumns();
				}

				_height = _top + _plotHeight + _below;
				var least = Math.Max(_bare ? 1 : LeastPlotHeight, LeastHeight());
				_plotHeight = Math.Max(least, _plotHeight + height - Framed([], out _).Height);
				_height = _top + _plotHeight + _below;
				if (Math.Abs(_plotHeight - before) < 0.5)
				{
					break;
				}
			}
		}

		private static double Size(double? given, double fallback) => given is > 0 and <= 20000 ? given.Value : fallback;

		/// <summary>The height that the rows need, or that the texts beside a chart do.</summary>
		private double LeastHeight()
		{
			var beside = 0.0;
			foreach (var text in _horizontal ? _events : _ends)
			{
				beside += text.Height;
			}

			if (!_horizontal)
			{
				return beside;
			}

			var row = LeastSlot();
			if (_showNames && _names is not null && _slots <= MostNamedRows)
			{
				foreach (var name in _rowNames)
				{
					row = Math.Max(row, name.Height + 4);
				}
			}

			return Math.Max(beside, Math.Min(_slots * row, WidestPlot));
		}

		/// <summary>Decides where the name of each series stands: at the end of its line, in the legend, or over the plot.</summary>
		private void ArrangeSeries()
		{
			_ends.Clear();
			_inLegend.Clear();
			_alone = null;
			_aloneName = null;
			foreach (var series in _series)
			{
				if (string.IsNullOrWhiteSpace(series.Name))
				{
					continue;
				}

				if (!series.IsBar && EndsAtTheSide(series))
				{
					_ends.Add(new SideText(Text(series.Name, Math.Min(WidestSeries, _width * 0.3), XyChartLabelKind.Series), 0) { Series = series });
				}
				else if (_series.Count == 1)
				{
					_alone = series;
					_aloneName = Text(series.Name, _width, XyChartLabelKind.Series);
				}
				else
				{
					_inLegend.Add(series);
				}
			}

			ArrangeRemarks();
		}

		/// <summary>Whether a line reaches the last place of the axis, so its name can stand beside the plot.</summary>
		private bool EndsAtTheSide(XyChartSeries series) =>
			_slots > 1 && !HasNoSpan && (_names is null && !_counted ? series.Values.Count > 1 && series.Reach == series.Values.Count : series.Reach == _slots);

		/// <summary>Whether the source gives the axis of the categories one number for both ends, which puts every point in the middle.</summary>
		private bool HasNoSpan => _names is null && !_counted && !(Math.Abs(_db.XAxis.Max - _db.XAxis.Min) is > 0 and <= 2 * XyChartSteps.Largest);

		private void ArrangeColumns()
		{
			ArrangePads(XyChartLabelKind.Value);
			_valuesTitle = Title(_db.YAxis.Title, _config.YAxis.ShowTitle, _width);
			_namesTitle = Title(_db.XAxis.Title, _config.XAxis.ShowTitle, _width);
			_steps = Steps(_plotHeight - _padLow - _padHigh, _low, _high, _openLow, _openHigh, false, false);
			ReadStepLabels();
			_endsSize = 0;
			foreach (var end in _ends)
			{
				_endsSize = Math.Max(_endsSize, SeriesGap + end.Width);
			}

			var left = _showValues ? _widestStep + LabelGap : 0;
			var right = _endsSize;
			var font = Font(XyChartLabelKind.Name, _family);
			for (var pass = 0; pass < 4; pass++)
			{
				_plotWidth = _width - left - right;
				var need = Math.Max(_bare ? 1 : LeastPlotWidth, LeastWidth());
				if (_plotWidth < need)
				{
					_width += need - _plotWidth;
					_plotWidth = need;
				}

				_spacing = Spacing(_plotWidth, out _inset);
				double overLeft = 0, overRight = 0;
				_placedNames = null;
				_numbers = [];
				if (_showNames && _names is not null)
				{
					_placedNames = XyChartNames.Of(_names, _inset, _spacing, _plotWidth, Rotation, font, LineHeight(XyChartLabelKind.Name), _measurer, _checkpoint);
					(overLeft, overRight) = (_placedNames.Left, _placedNames.Right);
				}
				else if (_showNames)
				{
					_numbers = Numbers(_plotWidth, true);
					foreach (var (at, text) in _numbers)
					{
						var half = Width(text, XyChartLabelKind.Name) / 2;
						(overLeft, overRight) = (Math.Max(overLeft, half - at), Math.Max(overRight, at + half - _plotWidth));
					}
				}

				if (overLeft <= left + 0.01 && overRight <= right + 0.01)
				{
					break;
				}

				(left, right) = (Math.Max(left, Math.Ceiling(overLeft)), Math.Max(right, Math.Ceiling(overRight)));
			}

			_left = left;
			Shrink(_events, _width);
			_eventsSize = 0;
			foreach (var item in _events)
			{
				_eventsSize = Math.Max(_eventsSize, item.Height + EventGap);
			}

			_top = HeaderHeight(_valuesTitle) + _eventsSize;
			_below = _placedNames is { } names ? LabelGap + names.Height : _numbers.Count > 0 ? LabelGap + LineHeight(XyChartLabelKind.Name) : _showValues ? LineHeight(XyChartLabelKind.Value) / 2 : 0;
			_below += _namesTitle is { } title ? PartGap + title.Height : 0;
		}

		private void ArrangeRows()
		{
			ArrangePads(XyChartLabelKind.Data);
			_namesTitle = Title(_db.XAxis.Title, _config.XAxis.ShowTitle, _width);
			_valuesTitle = Title(_db.YAxis.Title, _config.YAxis.ShowTitle, _width);
			_numbers = [];
			_rowNames = [];
			_everyRow = 1;
			_plotHeight = Math.Max(_plotHeight, LeastHeight());
			var left = 0.0;
			var line = LineHeight(XyChartLabelKind.Name);
			if (_showNames && _names is not null)
			{
				foreach (var name in _names)
				{
					_checkpoint.Check();
					_rowNames.Add(Text(name, Math.Min(WidestRowName, _width * 0.35), XyChartLabelKind.Name));
				}

				_plotHeight = Math.Max(_plotHeight, LeastHeight());
				var tallest = line;
				foreach (var name in _rowNames)
				{
					tallest = Math.Max(tallest, name.Height);
				}

				_everyRow = Math.Max(1, (int)Math.Ceiling((tallest + 1) / (_plotHeight / _slots)));
				for (var i = 0; i < _rowNames.Count; i += _everyRow)
				{
					left = Math.Max(left, _rowNames[i].Width);
				}
			}
			else if (_showNames)
			{
				_numbers = Numbers(_plotHeight, false);
				foreach (var (_, text) in _numbers)
				{
					left = Math.Max(left, Width(text, XyChartLabelKind.Name));
				}
			}

			left = left > 0 ? left + LabelGap : 0;
			var right = 0.0;
			foreach (var item in _events)
			{
				right = Math.Max(right, SeriesGap + item.Width);
			}

			for (var pass = 0; pass < 3; pass++)
			{
				_plotWidth = _width - left - right;
				var least = Math.Max((_bare ? 1 : LeastPlotWidth) + _padHigh + _padLow, Math.Min(_details.Targets.Count * (RemarkMarkWidth + SeriesApart), WidestPlot));
				if (_plotWidth < least)
				{
					_width += least - _plotWidth;
					_plotWidth = least;
				}

				_steps = Steps(_plotWidth - _padLow - _padHigh, _low, _high, _openLow, _openHigh, false, true);
				ReadStepLabels();
				if (!_showValues || (left >= (_widestStep / 2) - _padLow && right >= (_widestStep / 2) - _padHigh))
				{
					break;
				}

				(left, right) = (Math.Max(left, Math.Ceiling(_widestStep / 2)), Math.Max(right, Math.Ceiling(_widestStep / 2)));
			}

			_left = left;
			ArrangeEndsUnderRows();
			_top = HeaderHeight(_namesTitle);
			if (_showValues && _plotHeight > TallRows)
			{
				_top += line + LabelGap;
			}

			_below = _endsSize + (_showValues ? LabelGap + line : 0) + (_valuesTitle is { } title ? PartGap + title.Height : 0);
		}

		/// <summary>
		/// The names of the lines and the words of the targets stand in a row under a horizontal chart. Without room for all,
		/// the names go in the legend, and then the longest words have a numbered mark.
		/// </summary>
		private void ArrangeEndsUnderRows()
		{
			var wide = 0.0;
			foreach (var end in _ends)
			{
				wide += end.Width + SeriesApart;
			}

			if (wide > _plotWidth)
			{
				if (_ends[0].Series is { } first && _series.Count == 1)
				{
					_alone = first;
					_aloneName = Text(_alone.Name, _width, XyChartLabelKind.Series);
				}
				else if (_ends[0].Series is not null)
				{
					_inLegend.Clear();
					_inLegend.AddRange(_series.FindAll(s => !string.IsNullOrWhiteSpace(s.Name)));
				}

				_ = _ends.RemoveAll(e => e.Series is not null);
				Shrink(_ends, _plotWidth);
			}

			_endsSize = 0;
			foreach (var end in _ends)
			{
				_endsSize = Math.Max(_endsSize, SeriesGap + end.Height);
			}
		}

		/// <summary>The room that the texts at the highest and the lowest values take past them.</summary>
		private void ArrangePads(XyChartLabelKind kind)
		{
			var points = _details.HasCallouts || _series.Exists(s => s.Labels is not null);
			var negative = _showData && _low < 0;
			if (!_horizontal)
			{
				var line = LineHeight(kind) + (2 * DataGap);
				_padLow = negative ? line : 0;
				_padHigh = _showData || points ? line : 0;
				_padHigh = Math.Max(_padHigh, CalloutRoom(_plotHeight - _padLow - _padHigh));
				return;
			}

			var data = _showData ? WidestData() + (2 * DataGap) : 0;
			_padLow = negative ? data : 0;
			_padHigh = points ? Math.Max(data, 40) : data;

			if (_reversed)
			{
				(_padLow, _padHigh) = (_padHigh, _padLow);
			}

			// The first pass has no width of the plot yet.
			_padHigh = Math.Max(_padHigh, CalloutRoom((_plotWidth > 0 ? _plotWidth : _width * 0.8) - _padLow - _padHigh));
		}

		private double HeaderHeight(Block? title)
		{
			var height = title?.Height ?? 0;
			if (_aloneName is { } name)
			{
				height = title is null || title.Width + name.Width + SeriesApart <= _width ? Math.Max(height, name.Height) : height + name.Height;
			}

			// The label at the top of the value axis reaches half of its height over the plot.
			return height > 0 ? height + HeaderGap : _showValues && !_horizontal ? LineHeight(XyChartLabelKind.Value) / 2 : 0;
		}

		private Block? Title(string text, bool? show, double width) =>
			text.Length > 0 && !IsHidden(show) ? Text(XyChartText.ShownOf(text), width, XyChartLabelKind.AxisTitle) : null;

		private double Rotation => _config.XAxis.LabelRotation is >= -90 and <= 90 and var turn && double.IsFinite(turn) ? turn : 0;

		private void ReadStepLabels()
		{
			_stepLabels = _steps.Labels();
			_widestStep = 0;
			foreach (var label in _stepLabels)
			{
				_widestStep = Math.Max(_widestStep, Width(label, XyChartLabelKind.Value));
			}
		}

		/// <summary>The steps that an axis of <paramref name="length"/> has room for.</summary>
		/// <param name="level">Whether the labels stand beside each other and not one over the other.</param>
		private XyChartSteps Steps(double length, double low, double high, bool openLow, bool openHigh, bool whole, bool level)
		{
			if (!level)
			{
				return XyChartSteps.Of(low, high, openLow, openHigh, Math.Clamp(length / 62, 2, 8), Math.Max(2, length / 26), whole);
			}

			var most = Math.Max(2, length / 26);
			while (most >= 1)
			{
				var steps = XyChartSteps.Of(low, high, openLow, openHigh, Math.Min(most, whole ? 12 : Math.Clamp(length / 85, 2, 10)), most, whole);
				if (steps.Values.Count < 2)
				{
					return steps;
				}

				var widest = 0.0;
				foreach (var label in steps.Labels())
				{
					widest = Math.Max(widest, Width(label, XyChartLabelKind.Value));
				}

				var room = length * (steps.Values[1] - steps.Values[0]) / (steps.High - steps.Low);
				if (room >= widest + 12)
				{
					return steps;
				}

				most *= 0.75;
			}

			var last = XyChartSteps.Of(low, high, openLow, openHigh, 1, 1, whole);
			return last.Values.Count > 0
				? new XyChartSteps(last.Low, last.High, [last.Values[0]])
				: new XyChartSteps(low, high, [low]);
		}

		/// <summary>The labels of an axis of numbers with their places on it.</summary>
		private List<(double At, string Text)> Numbers(double length, bool level)
		{
			var spacing = Spacing(length, out var inset);
			var numbers = new List<(double At, string Text)>();
			var (from, to) = _counted ? (1, _slots) : (_db.XAxis.Min, _db.XAxis.Max);
			var along = length - (2 * inset);
			if (HasNoSpan || along < 1 || !IsSpan(Math.Min(from, to), Math.Max(from, to)))
			{
				numbers.Add((length / 2, XyChartSteps.Format(from, 0, XyChartSteps.Groups(from, to))));
				return numbers;
			}

			var steps = Steps(along, Math.Min(from, to), Math.Max(from, to), false, false, _counted, level);
			var labels = steps.Labels();
			for (var i = 0; i < labels.Count; i++)
			{
				numbers.Add((inset + (along * (steps.Values[i] - from) / (to - from)), labels[i]));
			}

			return numbers;
		}

		/// <summary>The room between two places of the axis, and the room before the first.</summary>
		private double Spacing(double length, out double inset)
		{
			// Bars stand in the middle of their slots, and so does a row's name. A line alone runs from side to side, and its
			// only value stands at the start of a range of numbers.
			var ranged = _barSeries == 0 && _slots == 1 && _names is null && !_counted && !HasNoSpan;
			if (!ranged && (_barSeries > 0 || _horizontal || _slots == 1))
			{
				inset = length / _slots / 2;
				return length / _slots;
			}

			inset = _bare ? Math.Min(LineInset / 2, length / 4) : Math.Min(LineInset, length / 4);
			return (length - (2 * inset)) / Math.Max(1, _slots - 1);
		}

		/// <summary>The place of a series' value on the axis of the categories.</summary>
		private double At(XyChartSeries series, int index)
		{
			if (_names is not null || _counted)
			{
				return _inset + (index * _spacing);
			}

			var count = series.Values.Count;
			var part = HasNoSpan && !series.IsBar ? 0.5 : count == 1 ? 0 : (double)index / (count - 1);

			// The bars of a shorter series stand in the slots nearest to their numbers, so the bars of two series never meet.
			return series.IsBar
				? _inset + (Math.Round(part * (_slots - 1)) * _spacing)
				: _inset + (part * (AxisLength - (2 * _inset)));
		}

		private double LeastWidth() =>
			Math.Max(Math.Max(Math.Min(_slots * LeastSlot(), WidestPlot), Math.Min(_events.Count * (RemarkMarkWidth + SeriesApart), WidestPlot)), LeastPointWidth());

		/// <summary>The least room of a slot, for its bars and for their values.</summary>
		private double LeastSlot()
		{
			if (_barSeries == 0)
			{
				return _horizontal ? 2 : 0;
			}

			var bar = LeastBar;
			if (_showData)
			{
				var text = _horizontal ? LineHeight(XyChartLabelKind.Data) : WidestData() + 2;
				var wide = ((_barSeries * text) + ((_barSeries - 1) * WidestBarGap)) / BarShare;
				if (_slots * wide <= (_horizontal ? WidestPlot : WidestPlotForTexts))
				{
					return wide;
				}
			}

			return ((_barSeries * bar) + _barSeries - 1) / BarShare;
		}

		/// <summary>The width at which the texts of the points stand in two rows, over and under their line.</summary>
		private double LeastPointWidth()
		{
			var most = 0.0;
			foreach (var series in _series)
			{
				var width = 0.0;
				for (var i = 0; series.Labels is not null && i < series.Labels.Count; i++)
				{
					var text = Text(series.Labels[i], WidestPoint, XyChartLabelKind.Point);
					width += text.Lines.Count > 0 ? (text.Width + LabelGap) / 2 : 0;
				}

				most = Math.Max(most, width);
			}

			return Math.Min(most, WidestPlotForTexts);
		}

		private double WidestData()
		{
			var widest = 0.0;
			foreach (var series in _series)
			{
				for (var i = 0; series.IsBar && i < series.Values.Count; i++)
				{
					if (series.Values[i] is { } value)
					{
						_checkpoint.Check();
						widest = Math.Max(widest, Width(DataText(value), XyChartLabelKind.Data));
					}
				}
			}

			return widest;
		}

		private string DataText(double value) => XyChartSteps.Format(value, 0, XyChartSteps.Groups(_low, _high));

		private double Width(string text, XyChartLabelKind kind) => _measurer.Measure(text, Font(kind, _family)).Width;

		private Block Text(string text, double width, XyChartLabelKind kind)
		{
			var font = Font(kind, _family);
			var lines = WrappedText.Lines(text, width, font, _measurer, _checkpoint);
			return new Block(lines, WrappedText.Widest(lines, font, _measurer), lines.Count * LineHeight(kind));
		}

		/// <summary>The frame around the picture. A chart without a word of the frame has a margin of its own.</summary>
		private FrameLayout Framed(List<FrameNote> marks, out double margin)
		{
			var legend = _inLegend.ConvertAll(s => LegendEntry.Series(s.Name, s.Paint));
			var words = DiagramFrame.Of(_document.DiagramAnnotations, _title, legend, marks, _details.Notes);
			margin = 0;
			var frame = FrameLayout.Of(words, _width, _height, _colors.Tones, _family, _measurer, _checkpoint);
			if (frame.PictureX == 0)
			{
				margin = _bare ? BareMargin : FrameLayout.Margin;
				frame = FrameLayout.Of(words, _width + (2 * margin), _height + (2 * margin), _colors.Tones, _family, _measurer, _checkpoint);
			}

			return frame;
		}

		private double ValueAt(double value)
		{
			var part = (value - _steps.Low) / (_steps.High - _steps.Low);
			part = _reversed ? 1 - part : part;
			return _padLow + (part * (ValueLength - _padLow - _padHigh));
		}

		/// <summary>The value the bars stand on: zero, or the end of the axis that is nearest to it.</summary>
		private double Base => Math.Clamp(0, _steps.Low, _steps.High);

		private XyChartDrawing Draw(FrameLayout frame, double margin, List<FrameNote> words)
		{
			var (left, top) = (frame.PictureX + margin + _left, frame.PictureY + margin + _top);
			var (right, bottom) = (left + _plotWidth, top + _plotHeight);
			double Along(double value) => _horizontal ? left + ValueAt(value) : bottom - ValueAt(value);
			var drawing = new XyChartDrawing(frame, _colors)
			{
				CornerRadius = Math.Min(_context.Look.CornerRadius ?? 2, 3),
				Scale = new XyChartValueScale(_horizontal, Along(Base), _horizontal ? left : bottom, _horizontal ? right : top, Along),
				Measure = Width,
			};
			PathPoint Place(double at, double value) => _horizontal ? new(Along(value), top + at) : new(left + at, Along(value));

			DrawAxes(drawing, left, top, right, bottom);
			var room = new XyChartRoom(_horizontal, new ShapeBounds(left, top, right, bottom), _checkpoint);
			DrawBars(drawing, room, Place);
			var curves = DrawLines(drawing, room, Place);
			DrawEvents(drawing, room, words, frame.PictureX + margin, left, top, right, bottom);
			DrawEnds(drawing, room, curves, words, left, top, right, bottom);
			DrawCallouts(drawing, room, curves, words);
			DrawPointTexts(drawing, room, curves, words);
			DrawData(drawing, room);
			DrawTitles(drawing, left, top, right, bottom, frame.PictureX + margin, frame.PictureY + margin);
			return drawing;
		}

		private void DrawAxes(XyChartDrawing drawing, double left, double top, double right, double bottom)
		{
			XyChartStroke Across(double value) => _horizontal
				? new(left + ValueAt(value), top, left + ValueAt(value), bottom)
				: new(left, bottom - ValueAt(value), right, bottom - ValueAt(value));

			var line = LineHeight(XyChartLabelKind.Value);
			for (var i = 0; _showValues && i < _steps.Values.Count; i++)
			{
				var stroke = Across(_steps.Values[i]);
				drawing.Grid.Add(stroke);
				if (!_horizontal)
				{
					drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Value, [_stepLabels[i]], left - LabelGap, stroke.Y1, 1, _colors.Values));
					continue;
				}

				drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Value, [_stepLabels[i]], stroke.X1, bottom + _endsSize + LabelGap + (line / 2), 0, _colors.Values));
				if (_plotHeight > TallRows)
				{
					drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Value, [_stepLabels[i]], stroke.X1, top - LabelGap - (line / 2), 0, _colors.Values));
				}
			}

			var crossed = _steps.Low < 0 && _steps.High > 0;
			if (!_bare && !IsHidden(_config.XAxis.ShowAxisLine))
			{
				drawing.Baseline = Across(_barSeries > 0 || crossed ? Base : _reversed ? _steps.High : _steps.Low);
			}

			var ticked = !IsHidden(_config.XAxis.ShowTick);
			void Tick(double at) => drawing.Ticks.Add(_horizontal ? new(left - 4, top + at, left, top + at) : new(left + at, bottom, left + at, bottom + 4));

			foreach (var (at, text) in _numbers)
			{
				drawing.Labels.Add(_horizontal
					? new XyChartLabel(XyChartLabelKind.Name, [text], left - LabelGap, top + at, 1, _colors.Names)
					: new XyChartLabel(XyChartLabelKind.Name, [text], left + at, bottom + LabelGap + (LineHeight(XyChartLabelKind.Name) / 2), 0, _colors.Names));
				if (ticked)
				{
					Tick(at);
				}
			}

			for (var i = 0; _horizontal && i < _rowNames.Count; i += _everyRow)
			{
				if (_rowNames[i].Lines.Count > 0)
				{
					drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Name, _rowNames[i].Lines, left - LabelGap, top + _inset + (i * _spacing), 1, _colors.Names));
				}
			}

			if (_horizontal || _placedNames is not { } names)
			{
				return;
			}

			var (height, angle) = (LineHeight(XyChartLabelKind.Name), names.Angle * Math.PI / 180);
			for (var i = 0; i < names.Lines.Count; i++)
			{
				if (names.Lines[i].Count == 0)
				{
					continue;
				}

				var at = _inset + (i * _spacing);
				var half = names.Lines[i].Count * height / 2;
				drawing.Labels.Add(new XyChartLabel(
					XyChartLabelKind.Name,
					names.Lines[i],
					left + at,
					bottom + LabelGap + (half * InauguralSwim.JsMath.Cos(angle)),
					Math.Sign(-names.Angle),
					_colors.Names)
				{
					Angle = names.Angle,
				});
				if (ticked && (names.Every > 1 || _barSeries == 0 || names.Angle != 0))
				{
					Tick(at);
				}
			}
		}

		private void DrawBars(XyChartDrawing drawing, XyChartRoom room, Func<double, double, PathPoint> place)
		{
			if (_barSeries == 0)
			{
				return;
			}

			var gap = _barSeries == 1 ? 0 : Math.Min(WidestBarGap, _spacing * BarShare / _barSeries * 0.2);
			var width = Math.Min(WidestBar, ((_spacing * BarShare) - ((_barSeries - 1) * gap)) / _barSeries);
			var group = (_barSeries * width) + ((_barSeries - 1) * gap);
			var order = 0;
			foreach (var series in _series)
			{
				if (!series.IsBar)
				{
					continue;
				}

				for (var i = 0; i < series.Values.Count; i++)
				{
					_checkpoint.Check();
					if (series.Values[i] is not { } value)
					{
						continue;
					}

					var start = At(series, i) - (group / 2) + (order * (width + gap));
					var (foot, head) = (place(start, Base), place(start + width, value));
					var box = _horizontal
						? new ShapeBounds(Math.Min(foot.X, head.X), foot.Y, Math.Max(foot.X, head.X), head.Y)
						: new ShapeBounds(foot.X, Math.Min(foot.Y, head.Y), head.X, Math.Max(foot.Y, head.Y));
					box = AtLeast(box, IsForward(value));
					room.Add(box);
					drawing.Bars.Add(new XyChartBar(series.ElementOf(i), series.Paint, box) { Value = value });
				}

				order++;
			}
		}

		/// <summary>Whether a bar goes up, or to the right in a horizontal chart.</summary>
		private bool IsForward(double value) => value == Base ? Base < _steps.High != _reversed : value > Base != _reversed;

		private ShapeBounds AtLeast(ShapeBounds box, bool forward)
		{
			if (_horizontal)
			{
				return box.Width >= LeastLength ? box : forward ? new(box.MinX, box.MinY, box.MinX + LeastLength, box.MaxY) : new(box.MaxX - LeastLength, box.MinY, box.MaxX, box.MaxY);
			}

			return box.Height >= LeastLength ? box : forward ? new(box.MinX, box.MaxY - LeastLength, box.MaxX, box.MaxY) : new(box.MinX, box.MinY, box.MaxX, box.MinY + LeastLength);
		}

		private List<(XyChartSeries Series, XyChartCurve Curve)> DrawLines(XyChartDrawing drawing, XyChartRoom room, Func<double, double, PathPoint> place)
		{
			var curves = new List<(XyChartSeries Series, XyChartCurve Curve)>();
			var lines = _series.Count - _barSeries;
			foreach (var series in _series)
			{
				if (series.IsBar)
				{
					continue;
				}

				var count = series.Reach;
				var spacing = count < 2 ? double.PositiveInfinity : Math.Abs(At(series, 1) - At(series, 0));
				var curve = new XyChartCurve(series.ElementOf(0), series.Paint, [])
				{
					Cased = _barSeries > 0,
					Width = spacing < DenseRoom && !HasNoSpan ? DenseLineWidth : SeriesDrawing.LineWidth,
				};
				var every = HasNoSpan || count < 2 ? 1 : (int)Math.Min(count, Math.Ceiling(MarkerRoom / spacing));
				for (var i = 0; i < count; i++)
				{
					_checkpoint.Check();
					if (series.Values[i] is not { } value)
					{
						continue;
					}

					var point = place(At(series, i), value);
					curve.Points.Add(point);
					var labelled = series.Labels is { } labels && i < labels.Count && !string.IsNullOrWhiteSpace(labels[i]);

					// The markers of two lines that run together stand at different points.
					if (labelled || (!_bare && (every == 1 || (lines > 1 && i % every == series.FirstId * every / lines))) || count == 1)
					{
						curve.Marked.Add(point);
					}
				}

				if (curve.Points.Count == 0)
				{
					continue;
				}

				room.AddLine(curve.Points);
				foreach (var point in curve.Marked)
				{
					const double Radius = SeriesDrawing.MarkerRadius;
					room.Add(new ShapeBounds(point.X - Radius, point.Y - Radius, point.X + Radius, point.Y + Radius));
				}

				drawing.Lines.Add(curve);
				curves.Add((series, curve));
			}

			return curves;
		}

		/// <summary>
		/// Writes the name of each line beside its end, and draws the targets with their words there. Texts that would meet
		/// move apart as little as they can.
		/// </summary>
		private void DrawEnds(XyChartDrawing drawing, XyChartRoom room, List<(XyChartSeries Series, XyChartCurve Curve)> curves, List<FrameNote> words, double left, double top, double right, double bottom)
		{
			var placed = new List<(SideText Name, PathPoint End)>();
			var order = new List<SideText>();
			foreach (var end in _ends)
			{
				if (end.Remark is { } target)
				{
					end.Wanted = _horizontal ? left + ValueAt(target.At) : bottom - ValueAt(target.At);
					order.Add(end);
					continue;
				}

				foreach (var (series, curve) in curves)
				{
					if (series == end.Series)
					{
						var last = curve.Points[^1];
						end.Wanted = _horizontal ? last.X : last.Y;
						placed.Add((end, last));
						order.Add(end);
					}
				}
			}

			SortByPlace(order);
			double Extent(SideText name) => _horizontal ? name.Width + SeriesApart : name.Height;
			if (_horizontal)
			{
				Spread(order, Extent, left - (SeriesApart / 2), right + (SeriesApart / 2));
			}
			else
			{
				Spread(order, Extent, top - LabelGap, bottom + (LabelGap / 2));
			}

			foreach (var text in order)
			{
				if (text.Remark is not null)
				{
					DrawTarget(drawing, room, text, words, left, top, right, bottom);
				}
			}

			foreach (var (name, end) in placed)
			{
				var series = name.Series!;
				var (color, element) = (series.TextColor, series.ElementOf(0));
				const double Clear = SeriesDrawing.MarkerRadius + 2;
				if (_horizontal)
				{
					drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Series, name.Text.Lines, name.At, bottom + SeriesGap + (name.Text.Height / 2), 0, color) { Element = element });
					room.AddLine([new(end.X, end.Y + Clear), new(end.X, bottom)]);
					drawing.Leaders.Add(new XyChartLeader(series.Paint.Color, [new(end.X, end.Y + Clear), new(end.X, bottom + 2), new(name.At, bottom + SeriesGap - 3)]) { Element = element });
					continue;
				}

				drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Series, name.Text.Lines, right + SeriesGap, name.At, -1, color) { Element = element });
				if (Math.Abs(name.At - end.Y) > 1 || right - end.X > LineInset + 1)
				{
					room.AddLine([new(end.X + Clear, end.Y), new(right, end.Y)]);
					drawing.Leaders.Add(new XyChartLeader(series.Paint.Color, [new(end.X + Clear, end.Y), new(right + 2, end.Y), new(right + SeriesGap - 3, name.At)]) { Element = element });
				}
			}
		}

		private static void SortByPlace(List<SideText> names)
		{
			for (var i = 1; i < names.Count; i++)
			{
				for (var k = i; k > 0 && names[k].Wanted < names[k - 1].Wanted; k--)
				{
					(names[k], names[k - 1]) = (names[k - 1], names[k]);
				}
			}
		}

		/// <summary>Places names in their order between two ends, each as near to the place it wants as the others allow.</summary>
		private static void Spread(List<SideText> names, Func<SideText, double> extent, double low, double high)
		{
			// A group of names that touch stands at the mean of what its names want.
			var groups = new List<(int First, double Extent, double Sum, int Count)>();
			for (var i = 0; i < names.Count; i++)
			{
				var group = (First: i, Extent: extent(names[i]), Sum: names[i].Wanted - (extent(names[i]) / 2), Count: 1);
				while (groups.Count > 0 && Start(groups[^1]) + groups[^1].Extent > Start(group))
				{
					var before = groups[^1];
					groups.RemoveAt(groups.Count - 1);
					group = (before.First, before.Extent + group.Extent, before.Sum + group.Sum - (group.Count * before.Extent), before.Count + group.Count);
				}

				groups.Add(group);
			}

			foreach (var group in groups)
			{
				var at = Start(group);
				for (var i = group.First; i < group.First + group.Count; i++)
				{
					names[i].At = at + (extent(names[i]) / 2);
					at += extent(names[i]);
				}
			}

			var limit = high;
			for (var i = names.Count - 1; i >= 0; i--)
			{
				names[i].At = Math.Min(names[i].At, limit - (extent(names[i]) / 2));
				limit = names[i].At - (extent(names[i]) / 2);
			}

			limit = low;
			foreach (var name in names)
			{
				name.At = Math.Max(name.At, limit + (extent(name) / 2));
				limit = name.At + (extent(name) / 2);
			}

			static double Start((int First, double Extent, double Sum, int Count) group) => group.Sum / group.Count;
		}

		/// <summary>
		/// Writes the source's texts at the points of the lines, each in the first free place around its point.
		/// </summary>
		private void DrawPointTexts(XyChartDrawing drawing, XyChartRoom room, List<(XyChartSeries Series, XyChartCurve Curve)> curves, List<FrameNote> words)
		{
			foreach (var (series, curve) in curves)
			{
				var drawn = 0;
				for (var i = 0; series.Labels is { } labels && i < Math.Min(series.Reach, labels.Count); i++)
				{
					if (series.Values[i] is null)
					{
						continue;
					}

					var point = curve.Points[drawn];
					drawn++;
					var text = Text(labels[i], WidestPoint, XyChartLabelKind.Point);
					if (text.Lines.Count == 0)
					{
						continue;
					}

					var element = series.ElementOf(i);
					DrawNear(
						drawing,
						room,
						element,
						point,
						SeriesDrawing.MarkerRadius,
						series.Paint.Color,
						[text],
						0,
						0,
						new FrameNote(labels[i]),
						words,
						(box, _) => drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Point, text.Lines, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, 0, _series.Count > 1 ? series.TextColor : _colors.Text) { Plate = box, Element = element }));
				}
			}
		}

		/// <summary>The line from a point to the box of its text, or <c>null</c> for a box that stands beside the point.</summary>
		private static (PathPoint From, PathPoint To)? Leader(PathPoint point, ShapeBounds box, double reach)
		{
			var near = new PathPoint(Math.Clamp(point.X, box.MinX, box.MaxX), Math.Clamp(point.Y, box.MinY, box.MaxY));
			var (dx, dy) = (near.X - point.X, near.Y - point.Y);
			var away = Math.Sqrt((dx * dx) + (dy * dy));
			var (first, last) = ((reach + 1) / away, 1 - (LeaderGap / away));
			return away > PointGap * 2 ? (new PathPoint(point.X + (dx * first), point.Y + (dy * first)), new PathPoint(point.X + (dx * last), point.Y + (dy * last))) : null;
		}

		/// <summary>The free place nearest to a point for a box: over and under it first, then beside it, then further away.</summary>
		private ShapeBounds? FreePlace(XyChartRoom room, PathPoint point, double reach, double width, double height, double nearest, double farthest, PlaceRule rule = PlaceRule.Free)
		{
			for (var gap = nearest; gap <= farthest; gap += PointStep)
			{
				for (var side = 0; side < 12; side++)
				{
					// A text that starts or ends at its point passes a steep line at the side of the plot.
					var (x, y) = (_horizontal ? (side + 2) % 12 : side) switch
					{
						0 => (0, -(gap + (height / 2))),
						1 => (0, gap + (height / 2)),
						2 => (gap + (width / 2), 0),
						3 => (-gap - (width / 2), 0),
						4 => (gap + (width / 2), -(gap + (height / 2))),
						5 => (-gap - (width / 2), -(gap + (height / 2))),
						6 => (gap + (width / 2), gap + (height / 2)),
						7 => (-gap - (width / 2), gap + (height / 2)),
						8 => ((width / 2) - LineInset, -(gap + (height / 2))),
						9 => (LineInset - (width / 2), -(gap + (height / 2))),
						10 => ((width / 2) - LineInset, gap + (height / 2)),
						_ => (LineInset - (width / 2), gap + (height / 2)),
					};
					var (left, top) = (point.X + x - (width / 2), point.Y + y - (height / 2));
					var box = new ShapeBounds(left, top, left + width, top + height);
					if ((rule == PlaceRule.Free ? room.IsFree(box) : room.IsFreeOfTexts(box)) && (rule == PlaceRule.OverLinesWithoutLeader || Leader(point, box, reach) is not var (from, to) || room.IsClear(from, to)))
					{
						return box;
					}
				}
			}

			return null;
		}

		/// <summary>Writes the value of each bar in it or past its end, in the first place that no line crosses.</summary>
		private void DrawData(XyChartDrawing drawing, XyChartRoom room)
		{
			if (!_showData)
			{
				return;
			}

			var outside = _config.ShowDataLabelOutsideBar ?? false;
			var background = SchemeColor.FromKhroma(_colors.Background);
			var height = LineHeight(XyChartLabelKind.Data);
			foreach (var bar in drawing.Bars)
			{
				if (bar.IsCalled)
				{
					continue;
				}

				var text = DataText(bar.Value);
				var width = Width(text, XyChartLabelKind.Data);
				var (along, across) = _horizontal ? (width, height) : (height, width);
				var (length, thickness) = _horizontal ? (bar.Box.Width, bar.Box.Height) : (bar.Box.Height, bar.Box.Width);
				var direction = IsForward(bar.Value) ? 1 : -1;
				var inks = bar.Paint.Texture is BarTexture.Solid or BarTexture.Pale && length >= along + (2 * DataGap) && thickness >= across;
				var fill = SchemeColor.FromKhroma(bar.Paint.Texture == BarTexture.Solid ? bar.Paint.Color : bar.Paint.Pale);
				var inner = SchemeColor.Contrast(background, fill) >= DiagramTones.TextContrast
					? background.Hex
					: SchemeColor.Readable(SchemeColor.FromKhroma(_colors.Text), [fill], DiagramTones.TextContrast).Hex;

				// The places by how far the text's middle is from the end of the bar. One under zero is in the bar.
				var step = (along / 2) + DataGap;
				var inBar = length - along - (2 * DataGap);
				double[] places = outside
					? [step, -step, -step - (inBar / 2), -step - inBar, step + 12, step + 24, step + 36, step + 48]
					: [-step, -step - (inBar / 2), -step - inBar, step, step + 12, step + 24, step + 36, step + 48];
				foreach (var place in places)
				{
					if (place < 0 && !inks)
					{
						continue;
					}

					var box = DataBox(bar.Box, place * direction, direction, width, height);
					if (!room.IsFree(box, place < 0 ? bar.Box : null, overEvents: true))
					{
						continue;
					}

					room.Add(box);
					drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Data, [text], (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, 0, place < 0 ? inner : _colors.Text)
					{
						Plate = place < 0 ? null : box,
						Element = bar.Id,
					});
					break;
				}
			}
		}

		/// <summary>The box of a value whose middle is <paramref name="offset"/> from the end of its bar.</summary>
		private ShapeBounds DataBox(ShapeBounds bar, double offset, int direction, double width, double height)
		{
			var (x, y) = _horizontal
				? ((direction > 0 ? bar.MaxX : bar.MinX) + offset, (bar.MinY + bar.MaxY) / 2)
				: ((bar.MinX + bar.MaxX) / 2, (direction > 0 ? bar.MinY : bar.MaxY) - offset);
			return new ShapeBounds(x - (width / 2), y - (height / 2), x + (width / 2), y + (height / 2));
		}

		private void DrawTitles(XyChartDrawing drawing, double left, double top, double right, double bottom, double pictureX, double pictureY)
		{
			var over = _horizontal ? _namesTitle : _valuesTitle;
			var under = _horizontal ? _valuesTitle : _namesTitle;
			var (overColor, underColor) = _horizontal ? (_colors.NamesTitle, _colors.ValuesTitle) : (_colors.ValuesTitle, _colors.NamesTitle);
			if (over is not null)
			{
				drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.AxisTitle, over.Lines, pictureX, pictureY + (over.Height / 2), -1, overColor));
			}

			if (_aloneName is { } name)
			{
				var row = over is null || over.Width + name.Width + SeriesApart <= _width ? 0 : over.Height;
				drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Series, name.Lines, pictureX + _width, pictureY + row + (name.Height / 2), 1, _alone!.TextColor) { Element = _alone.IsBar ? null : _alone.ElementOf(0) });
			}

			if (under is not null)
			{
				// Centred under the plot, and moved in where that would pass the picture's side.
				var middle = Math.Clamp((left + right) / 2, pictureX + (under.Width / 2), Math.Max(pictureX + (under.Width / 2), pictureX + _width - (under.Width / 2)));
				drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.AxisTitle, under.Lines, middle, pictureY + _height - (under.Height / 2), 0, underColor));
			}
		}
	}
}
