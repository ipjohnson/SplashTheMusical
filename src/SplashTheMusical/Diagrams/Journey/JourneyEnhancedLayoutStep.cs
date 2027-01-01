using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// Lays a user journey out as one curve through the scores of its tasks, under a band for each section and over each
/// task's name and the marks of its people. A long journey wraps into rows.
/// </summary>
/// <remarks>
/// <para>
/// Every task has a column of the same width, and a section without a task has an empty one. The scores go from 1 to 5, and
/// further where a score is outside that. A score that is not a number has no point, and the curve has a gap there.
/// </para>
/// <para>
/// Between two points the curve is the monotone cubic of <c>d3.curveMonotoneX</c>, so it is never over or under both of
/// them. A row that ends between two points cuts it there, and the next row starts with the rest.
/// </para>
/// </remarks>
internal static class JourneyEnhancedLayoutStep
{
	/// <summary>The width of a row and its margins, when the config gives no <c>useWidth</c>.</summary>
	private const double PageWidth = 1020;

	/// <summary>The score of a face that neither smiles nor is sad.</summary>
	private const double Middle = 3;
	private const double UsualLow = 1;
	private const double UsualHigh = 5;

	/// <summary>The most scores between the lowest and the highest that each have a line.</summary>
	private const double MostUnits = 10;
	private const double WideUnit = 34;
	private const double NarrowUnit = 24;
	private const double StepsHeight = 200;

	private const double Radius = 10;
	private const double LargeRadius = 14;
	private const double FaceGap = 4;
	private const double LeastDrop = 12;
	private const double ScoreGap = 2;

	private const int MostNameLines = 3;

	/// <summary>The most lines of a name where a narrower column keeps the journey in one row.</summary>
	private const int MostNameLinesInOneRow = 5;
	private const double ColumnStep = 16;
	private const double NamePadding = 12;
	private const double BandGap = 6;
	private const double BandPaddingX = 8;
	private const double BandPaddingY = 5;
	private const double PartGap = 8;
	private const double RowGap = 28;
	private const double AxisGap = 8;
	private const double MarkHeight = 20;
	private const double MarkGap = 4;

	/// <summary>The room at the right for the arrow of a curve that goes on in the next row.</summary>
	private const double OnwardWidth = 10;

	/// <summary>The widths of a column to choose from.</summary>
	private static readonly double[] ColumnWidths = BuildColumnWidths();

	public static JourneyLayout Run(JourneyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	public static FontSpec Font(JourneyTextKind kind, string family) => kind switch
	{
		JourneyTextKind.Section or JourneyTextKind.Score => new(family, 12, 700),
		JourneyTextKind.Task => new(family, 12),
		_ => new(family, 11),
	};

	public static double LineHeight(JourneyTextKind kind) => kind is JourneyTextKind.Axis or JourneyTextKind.Missing ? 14 : 15;

	public static FontSpec InitialsFont(string family) => new(family, 10, 700);

	private static double[] BuildColumnWidths() => [96, 96 + ColumnStep, 96 + (2 * ColumnStep), 96 + (3 * ColumnStep), 96 + (4 * ColumnStep)];

	/// <summary>The sections with the same name that follow each other, which have one band.</summary>
	private sealed class Section(string name, string shown, string? id)
	{
		public string Name { get; } = name;

		public string Shown { get; } = shown;

		public string? Id { get; } = id;
	}

	/// <summary>A task, or the place of a section that has none.</summary>
	private sealed class Column(int section)
	{
		/// <summary>The number of the section, or -1 before the first one.</summary>
		public int Section { get; } = section;

		public string? Id { get; init; }

		public string Name { get; init; } = "";

		public double? Score { get; init; }

		public List<JourneyPerson> People { get; } = [];

		public List<string> Lines { get; set; } = [];

		/// <summary>The marks in each line of marks.</summary>
		public List<int> MarkLines { get; } = [];
	}

	/// <summary>A row's columns and the heights of its parts.</summary>
	private sealed class RowSize(int start, int end)
	{
		public int Start { get; } = start;

		public int End { get; } = end;

		public List<(int Section, int Start, int End, List<string> Lines)> Bands { get; } = [];

		public double BandHeight { get; set; }

		public double Height { get; set; }
	}

	private sealed class Step
	{
		private readonly JourneyDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly JourneyDiagramConfig _conf;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;
		private readonly string _family;
		private readonly JourneyColors _colors;
		private readonly List<Section> _sections = [];
		private readonly List<Column> _columns = [];
		private readonly List<JourneyPerson> _people = [];
		private readonly List<RowSize> _rows = [];

		/// <summary>The curve, in columns across and from the top of the scores down.</summary>
		private readonly List<JourneyBezier> _curve = [];

		private double _low = UsualLow;
		private double _high = UsualHigh;
		private double? _lowest;
		private double? _highest;
		private List<double> _steps = [];
		private List<string> _stepLabels = [];
		private double _scoresHeight;
		private double _padTop;
		private double _padBottom;
		private double _axisWidth;
		private double _columnWidth;
		private double _width;
		private double _height;

		public Step(JourneyDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_conf = context.Config.Journey;
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_family = Mermaid.FontFamily(context.Config);
			_colors = Colors(context);
		}

		public JourneyLayout Run()
		{
			ReadStatements();
			if (_columns.Count > 0)
			{
				PlaceScores();
				PlaceColumns();
				FindCurve();
			}

			var title = (_document.DiagramTitle ?? _document.Title) is { } given ? XyChartText.ShownOf(given) : null;
			var legend = _people.ConvertAll(person => LegendEntry.Drawing(
				person.Name,
				person.Width,
				(svg, x, middle) => JourneyEnhancedRenderer.WritePerson(svg, person, x, middle, _family, _measurer)));
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title, legend, [], []);
			var frame = FrameLayout.Of(words, _width, _height, _colors.Tones, _family, _measurer, _checkpoint);
			var margin = 0.0;
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, _width + (2 * margin), _height + (2 * margin), _colors.Tones, _family, _measurer, _checkpoint);
			}

			var drawing = new JourneyCurveDrawing(frame, _colors, Math.Min(_context.Look.CornerRadius ?? 4, 10));
			var top = frame.PictureY + margin;
			foreach (var row in _rows)
			{
				_checkpoint.Check();
				drawing.Rows.Add(Draw(row, frame.PictureX + margin, top));
				top += row.Height + RowGap;
			}

			return new JourneyLayout(frame.Width, _conf.UseMaxWidth ?? true ? null : frame.Height, new SvgViewBox(0, 0, frame.Width, frame.Height), drawing);
		}

		private static JourneyColors Colors(DiagramRenderContext context)
		{
			var tones = DiagramTones.Of(context);
			var background = AnimationRoles.Opaque(AnimationRoles.Variable(context.Config.ThemeVariables, "background"), SchemeColor.White);
			var ink = SchemeColor.FromKhroma(tones[DiagramTone.Plain].Text);
			SchemeColor[] areas = [background, SchemeColor.FromKhroma(tones[DiagramTone.Good].Fill), SchemeColor.FromKhroma(tones[DiagramTone.Fail].Fill)];
			return new JourneyColors(tones, background.Hex)
			{
				Text = SchemeColor.Readable(ink, areas, DiagramTones.TextContrast).Hex,
				Quiet = SchemeColor.Readable(SchemeColor.Mix(ink, background, 0.7), [background], DiagramTones.TextContrast).Hex,
				Curve = SchemeColor.Readable(SchemeColor.Mix(ink, background, 0.7), areas, DiagramTones.LineContrast).Hex,
				Grid = SchemeColor.Mix(ink, background, 0.13).Hex,
				Middle = SchemeColor.Mix(ink, background, 0.35).Hex,
			};
		}

		private void ReadStatements()
		{
			var sectionNames = JourneyAnimation.Sections(_document);
			var people = new Dictionary<string, int>(StringComparer.Ordinal);
			var names = new List<string>();
			var present = new List<List<int>>();
			var section = -1;
			var tasks = 0;

			// A section gets its empty column only when another one, or the end, follows it.
			void Close()
			{
				if (section >= 0 && (_columns.Count == 0 || _columns[^1].Section != section))
				{
					_columns.Add(new Column(section));
					present.Add([]);
				}
			}

			foreach (var statement in _document.Statements)
			{
				_checkpoint.Check();
				if (statement is JourneySection named)
				{
					if (section >= 0 && _sections[section].Name == named.Name)
					{
						continue;
					}

					Close();
					_sections.Add(new Section(named.Name, XyChartText.ShownOf(named.Name), JourneyAnimation.SectionId(sectionNames, named.Name)));
					section = _sections.Count - 1;
				}
				else if (statement is JourneyTask task)
				{
					var score = JsDate.ToNumber(task.Score);
					_columns.Add(new Column(section)
					{
						Id = JourneyAnimation.TaskId(tasks++),
						Name = XyChartText.ShownOf(task.Name),
						Score = Math.Abs(score) <= XyChartSteps.Largest ? score : null,
					});
					var marks = new List<int>();
					foreach (var person in task.People)
					{
						var name = XyChartText.ShownOf(person).Trim();
						if (name.Length == 0)
						{
							continue;
						}

						if (!people.TryGetValue(name, out var index))
						{
							index = names.Count;
							people[name] = index;
							names.Add(name);
						}

						if (!marks.Contains(index))
						{
							marks.Add(index);
						}
					}

					marks.Sort();
					present.Add(marks);
				}
			}

			Close();
			ReadPeople(names);
			for (var i = 0; i < _columns.Count; i++)
			{
				foreach (var index in present[i])
				{
					_columns[i].People.Add(_people[index]);
				}
			}
		}

		/// <summary>Gives each person initials and a colour.</summary>
		private void ReadPeople(List<string> names)
		{
			var background = SchemeColor.FromKhroma(_colors.Background);
			var colors = _colors.Tones.Series;
			var initials = JourneyInitials.Of(names);
			for (var i = 0; i < names.Count; i++)
			{
				var color = SchemeColor.FromKhroma(colors[i % colors.Length]);
				var fill = SchemeColor.Mix(color, background, 0.2);
				var width = Math.Max(MarkHeight, Math.Ceiling(_measurer.Measure(initials[i], InitialsFont(_family)).Width) + 8);
				_people.Add(new JourneyPerson(
					names[i],
					initials[i],
					width,
					fill.Hex,
					SchemeColor.Readable(color, [background, fill], DiagramTones.LineContrast).Hex,
					SchemeColor.Readable(color, [fill], DiagramTones.TextContrast).Hex));
			}
		}

		/// <summary>Finds the lines of the scores, and the room over and under them that the faces and their scores need.</summary>
		private void PlaceScores()
		{
			foreach (var column in _columns)
			{
				if (column.Score is { } score)
				{
					_lowest = _lowest is { } low ? Math.Min(low, score) : score;
					_highest = _highest is { } high ? Math.Max(high, score) : score;
				}
			}

			(_low, _high) = (Math.Min(_low, _lowest ?? _low), Math.Max(_high, _highest ?? _high));

			// With one score for every task, none stands out.
			if (_lowest == _highest)
			{
				(_lowest, _highest) = (null, null);
			}

			var (from, to) = (Math.Floor(_low), Math.Ceiling(_high));
			if (to - from <= MostUnits)
			{
				(_low, _high) = (from, to);
				_scoresHeight = (to - from) * (to - from > UsualHigh ? NarrowUnit : WideUnit);
				for (var score = from; score <= to; score++)
				{
					_steps.Add(score);
				}

				_stepLabels = _steps.ConvertAll(static s => JsNumber.ToString(s));
			}
			else
			{
				var steps = XyChartSteps.Of(_low, _high, true, true, 5, 7, false);
				(_low, _high) = (steps.Low, steps.High);
				(_steps, _stepLabels) = (steps.Values, steps.Labels());
				_scoresHeight = StepsHeight;
			}

			foreach (var column in _columns)
			{
				if (column.Score is not { } score)
				{
					continue;
				}

				var y = HeightOf(score);
				var reach = Reach(score);
				_padTop = Math.Max(_padTop, (score == _highest ? reach : RadiusOf(score) + FaceGap) - y);
				_padBottom = Math.Max(_padBottom, (score == _lowest ? reach : RadiusOf(score) + FaceGap) - (_scoresHeight - y));
			}

			var half = LineHeight(JourneyTextKind.Axis) / 2;
			(_padTop, _padBottom) = (Math.Max(_padTop, half), Math.Max(_padBottom, half));
			_axisWidth = Math.Ceiling(WrappedText.Widest(_stepLabels, Font(JourneyTextKind.Axis, _family), _measurer)) + AxisGap;
		}

		/// <summary>How far a point that stands out reaches from its middle, with its score.</summary>
		private static double Reach(double score) => LargeRadius + ScoreGap + LineHeight(JourneyTextKind.Score);

		private bool Stands(double score) => score == _lowest || score == _highest;

		private double RadiusOf(double score) => Stands(score) ? LargeRadius : Radius;

		/// <summary>How far under the highest line a score is.</summary>
		private double HeightOf(double score) => _scoresHeight * ((_high - score) / (_high - _low));

		private static string ScoreText(double score) =>
			XyChartSteps.Format(Math.Abs(score) < 1e12 ? Math.Floor((score * 100) + 0.5) / 100 : score, 0, XyChartSteps.Groups(score, score));

		private double WidthOf(string text, JourneyTextKind kind) => _measurer.Measure(text, Font(kind, _family)).Width;

		private List<string> Wrap(string text, double width, JourneyTextKind kind) =>
			WrappedText.Lines(text, width, Font(kind, _family), _measurer, _checkpoint);

		/// <summary>Chooses the width of the columns, breaks them into rows and wraps their texts.</summary>
		private void PlaceColumns()
		{
			var numbers = _columns.ConvertAll(static c => c.Section);
			var page = Math.Min(_conf.UseWidth ?? PageWidth, 1e6) - (2 * FrameLayout.Margin) - _axisWidth - OnwardWidth;
			var width = ColumnWidths[^1];
			foreach (var candidate in ColumnWidths)
			{
				if (Fits(candidate, _columns.Count * candidate <= page && _columns.Count * (candidate + ColumnStep) > page ? MostNameLinesInOneRow : MostNameLines))
				{
					width = candidate;
					break;
				}
			}

			foreach (var column in _columns)
			{
				if (column.Score is { } score && Stands(score))
				{
					width = Math.Max(width, Math.Ceiling(WidthOf(ScoreText(score), JourneyTextKind.Score)) + NamePadding);
				}
			}

			var most = Math.Max(1, (int)Math.Floor(page / width));
			if (_columns.Count <= most)
			{
				width = Math.Max(width, (FrameLayout.LeastWidth - _axisWidth) / _columns.Count);
			}

			_columnWidth = width;
			foreach (var column in _columns)
			{
				column.Lines = Wrap(column.Name, width - NamePadding, JourneyTextKind.Task);
				PlaceMarks(column);
			}

			var breaks = JourneyRows.Breaks(numbers, most, _checkpoint);
			for (var i = 1; i < breaks.Count; i++)
			{
				var row = Measured(breaks[i - 1], breaks[i]);
				_rows.Add(row);
				_width = Math.Max(_width, _axisWidth + ((row.End - row.Start) * width) + (i + 1 < breaks.Count ? OnwardWidth : 0));
				_height += row.Height + (i > 1 ? RowGap : 0);
			}
		}

		/// <summary>Whether a column's width breaks no word and gives no name more than <paramref name="lines"/> lines.</summary>
		private bool Fits(double width, int lines)
		{
			for (var i = 0; i < _columns.Count; i++)
			{
				_checkpoint.Check();
				var column = _columns[i];
				if (!Fits(column.Name, width - NamePadding, JourneyTextKind.Task, lines))
				{
					return false;
				}

				var alone = column.Section >= 0 && (i == 0 || _columns[i - 1].Section != column.Section) && (i + 1 == _columns.Count || _columns[i + 1].Section != column.Section);
				if (alone && !Fits(_sections[column.Section].Shown, width - BandGap - (2 * BandPaddingX), JourneyTextKind.Section, lines))
				{
					return false;
				}
			}

			return true;
		}

		private bool Fits(string text, double width, JourneyTextKind kind, int lines)
		{
			foreach (var word in text.AsSpan().SplitAny(" \t\r\n"))
			{
				if (text[word].Length > 0 && WidthOf(text[word], kind) > width)
				{
					return false;
				}
			}

			return Wrap(text, width, kind).Count <= lines;
		}

		private void PlaceMarks(Column column)
		{
			var used = 0.0;
			foreach (var person in column.People)
			{
				if (column.MarkLines.Count == 0 || used + MarkGap + person.Width > _columnWidth - NamePadding)
				{
					column.MarkLines.Add(0);
					used = -MarkGap;
				}

				used += MarkGap + person.Width;
				column.MarkLines[^1]++;
			}
		}

		private RowSize Measured(int start, int end)
		{
			var row = new RowSize(start, end);
			var (names, marks) = (0, 0);
			for (var i = start; i < end; i++)
			{
				var column = _columns[i];
				names = Math.Max(names, column.Lines.Count);
				marks = Math.Max(marks, column.MarkLines.Count);
				if (row.Bands.Count > 0 && row.Bands[^1].Section == column.Section)
				{
					continue;
				}

				var last = i + 1;
				while (last < end && _columns[last].Section == column.Section)
				{
					last++;
				}

				if (column.Section >= 0)
				{
					var lines = Wrap(_sections[column.Section].Shown, ((last - i) * _columnWidth) - BandGap - (2 * BandPaddingX), JourneyTextKind.Section);
					row.Bands.Add((column.Section, i, last, lines));
					row.BandHeight = Math.Max(row.BandHeight, (Math.Max(1, lines.Count) * LineHeight(JourneyTextKind.Section)) + (2 * BandPaddingY));
				}
			}

			row.Height = (row.BandHeight > 0 ? row.BandHeight + PartGap : 0) + _padTop + _scoresHeight + _padBottom
				+ (names > 0 ? PartGap + (names * LineHeight(JourneyTextKind.Task)) : 0)
				+ (marks > 0 ? PartGap + (marks * (MarkHeight + MarkGap)) - MarkGap : 0);
			return row;
		}

		/// <summary>The curve through the points, as <c>d3.curveMonotoneX</c> finds its slopes.</summary>
		private void FindCurve()
		{
			var points = new List<(double X, double Y)>();
			for (var i = 0; i <= _columns.Count; i++)
			{
				var column = i < _columns.Count ? _columns[i] : null;
				if (column?.Score is { } score)
				{
					points.Add((i + 0.5, HeightOf(score)));
				}

				// An empty section has no task, so the curve goes past it.
				if (column is null || (column.Id is not null && column.Score is null))
				{
					AddCurve(points);
					points.Clear();
				}
			}
		}

		private void AddCurve(List<(double X, double Y)> points)
		{
			if (points.Count < 2)
			{
				return;
			}

			var slopes = new double[points.Count];
			for (var i = 1; i + 1 < points.Count; i++)
			{
				var (before, after) = (Rise(points, i), Rise(points, i + 1));
				var (wide, next) = (points[i].X - points[i - 1].X, points[i + 1].X - points[i].X);
				var mean = ((before * next) + (after * wide)) / (wide + next);
				slopes[i] = before * after <= 0 ? 0 : Math.Sign(before) * Math.Min(Math.Min(2 * Math.Abs(before), 2 * Math.Abs(after)), Math.Abs(mean));
			}

			var last = points.Count - 1;
			slopes[0] = last == 1 ? Rise(points, 1) : ((3 * Rise(points, 1)) - slopes[1]) / 2;
			slopes[last] = last == 1 ? Rise(points, 1) : ((3 * Rise(points, last)) - slopes[last - 1]) / 2;
			for (var i = 1; i < points.Count; i++)
			{
				var third = (points[i].X - points[i - 1].X) / 3;
				_curve.Add(new JourneyBezier(
					points[i - 1].X,
					points[i - 1].Y,
					points[i - 1].Y + (third * slopes[i - 1]),
					points[i].Y - (third * slopes[i]),
					points[i].X,
					points[i].Y));
			}
		}

		private static double Rise(List<(double X, double Y)> points, int at) => (points[at].Y - points[at - 1].Y) / (points[at].X - points[at - 1].X);

		private JourneyRow Draw(RowSize size, double left, double top)
		{
			var row = new JourneyRow();
			var start = left + _axisWidth;
			var right = start + ((size.End - size.Start) * _columnWidth);
			var bottom = top + size.Height;
			double CenterOf(int column) => start + ((column - size.Start + 0.5) * _columnWidth);
			foreach (var (section, from, to, lines) in size.Bands)
			{
				var opens = from == 0 || _columns[from - 1].Section != section;
				var closes = to == _columns.Count || _columns[to].Section != section;
				var box = new ShapeBounds(
					start + ((from - size.Start) * _columnWidth) + (BandGap / 2),
					top,
					start + ((to - size.Start) * _columnWidth) - (BandGap / 2),
					top + size.BandHeight);
				row.Bands.Add(new JourneyBand(_sections[section].Id, box, opens, closes));
				if (lines.Count > 0)
				{
					row.Texts.Add(new JourneyText(JourneyTextKind.Section, lines, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, _colors.Tones[DiagramTone.Plain].Text));
				}
			}

			var scores = top + (size.BandHeight > 0 ? size.BandHeight + PartGap : 0) + _padTop;
			for (var i = size.Start + 1; i < size.End; i++)
			{
				if (_columns[i].Section != _columns[i - 1].Section)
				{
					var x = start + ((i - size.Start) * _columnWidth);
					row.Borders.Add(new JourneyStroke(x, top + size.BandHeight, x, bottom));
				}
			}

			var names = scores + _scoresHeight + _padBottom + PartGap;
			var nameLines = 0;
			for (var i = size.Start; i < size.End; i++)
			{
				nameLines = Math.Max(nameLines, _columns[i].Lines.Count);
			}

			var nameHeight = LineHeight(JourneyTextKind.Task);
			var marks = names + (nameLines > 0 ? (nameLines * nameHeight) + PartGap : 0);
			var gaps = new List<ShapeBounds>();
			for (var i = size.Start; i < size.End; i++)
			{
				_checkpoint.Check();
				var column = _columns[i];
				DrawScore(row, column, CenterOf(i), scores, gaps);
				if (column.Lines.Count > 0)
				{
					row.Texts.Add(new JourneyText(JourneyTextKind.Task, column.Lines, CenterOf(i), names + (column.Lines.Count * nameHeight / 2), _colors.Text));
				}

				DrawMarks(row, column, CenterOf(i), marks);
			}

			DrawGrid(row, gaps, start, right, scores);
			DrawCurve(row, size, start, scores);
			return row;
		}

		private void DrawScore(JourneyRow row, Column column, double center, double top, List<ShapeBounds> gaps)
		{
			var line = LineHeight(JourneyTextKind.Score);
			if (column.Score is not { } score)
			{
				if (column.Id is not null)
				{
					Text(JourneyTextKind.Missing, "No score", top + (_scoresHeight / 2), _colors.Quiet);
				}

				return;
			}

			var y = top + HeightOf(score);
			var mood = score > Middle ? JourneyMood.Smile : score < Middle ? JourneyMood.Sad : JourneyMood.Ambivalent;
			var radius = RadiusOf(score);
			var full = (score == _highest && mood != JourneyMood.Sad) || (score == _lowest && mood != JourneyMood.Smile);
			row.Points.Add(new JourneyPoint(column.Id!, center, y, radius, mood, full));
			var end = y + radius;
			if (Stands(score))
			{
				var away = radius + ScoreGap + (line / 2);
				var below = score == _lowest;
				Text(JourneyTextKind.Score, ScoreText(score), below ? y + away : y - away, mood == JourneyMood.Ambivalent ? _colors.Text : _colors.Paint(mood).Label);
				end = below ? y + Reach(score) : end;
			}

			var floor = top + _scoresHeight + _padBottom;
			if (floor - end >= LeastDrop)
			{
				row.Drops.Add(new JourneyStroke(center, end + 2, center, floor));
			}

			void Text(JourneyTextKind kind, string text, double middle, string color)
			{
				var half = (WidthOf(text, kind) / 2) + 3;
				var height = LineHeight(kind) / 2;
				gaps.Add(new ShapeBounds(center - half, middle - height, center + half, middle + height));
				row.Texts.Add(new JourneyText(kind, [text], center, middle, color));
			}
		}

		private static void DrawMarks(JourneyRow row, Column column, double center, double top)
		{
			var at = 0;
			var middle = top + (MarkHeight / 2);
			foreach (var count in column.MarkLines)
			{
				var width = (count - 1) * MarkGap;
				for (var i = 0; i < count; i++)
				{
					width += column.People[at + i].Width;
				}

				var x = center - (width / 2);
				for (var i = 0; i < count; i++)
				{
					row.Marks.Add(new JourneyPersonMark(column.People[at], x, middle));
					x += column.People[at].Width + MarkGap;
					at++;
				}

				middle += MarkHeight + MarkGap;
			}
		}

		private void DrawGrid(JourneyRow row, List<ShapeBounds> gaps, double left, double right, double top)
		{
			for (var i = 0; i < _steps.Count; i++)
			{
				var y = top + HeightOf(_steps[i]);
				var from = left;

				// The texts stand in columns from left to right, so the parts do too.
				foreach (var gap in gaps)
				{
					if (gap.MinY < y && gap.MaxY > y)
					{
						row.Grid.Add(new JourneyStroke(from, y, gap.MinX, y, _steps[i] == Middle));
						from = gap.MaxX;
					}
				}

				row.Grid.Add(new JourneyStroke(from, y, right, y, _steps[i] == Middle));
				row.Texts.Add(new JourneyText(JourneyTextKind.Axis, [_stepLabels[i]], left - AxisGap, y, _colors.Quiet));
			}
		}

		/// <summary>Takes the part of the curve that is in a row, and the areas between it and the score 3.</summary>
		private void DrawCurve(JourneyRow row, RowSize size, double left, double top)
		{
			var middle = top + HeightOf(Middle);
			foreach (var piece in _curve)
			{
				if (piece.X2 <= size.Start)
				{
					continue;
				}

				if (piece.X1 >= size.End)
				{
					break;
				}

				var length = piece.X2 - piece.X1;
				var part = piece.Part((size.Start - piece.X1) / length, (size.End - piece.X1) / length);
				var placed = new JourneyBezier(
					left + ((part.X1 - size.Start) * _columnWidth),
					top + part.Y1,
					top + part.C1,
					top + part.C2,
					left + ((part.X2 - size.Start) * _columnWidth),
					top + part.Y2);
				if (row.Curves.Count == 0 || row.Curves[^1][^1].X2 != placed.X1)
				{
					row.Curves.Add([]);
				}

				row.Curves[^1].Add(placed);
				AddAreas(row, placed, middle);
				if (piece.X2 > size.End)
				{
					row.Onward = (placed.X2, placed.Y2);
				}
			}
		}

		private static void AddAreas(JourneyRow row, in JourneyBezier piece, double middle)
		{
			if ((piece.Y1 - middle) * (piece.Y2 - middle) >= 0)
			{
				AddArea(row, piece, middle);
				return;
			}

			// The curve rises or falls all the way, so it meets the middle once.
			var (from, to) = (0.0, 1.0);
			for (var i = 0; i < 30; i++)
			{
				var half = (from + to) / 2;
				if ((piece.HeightAt(half) - middle) * (piece.Y1 - middle) > 0)
				{
					from = half;
				}
				else
				{
					to = half;
				}
			}

			AddArea(row, piece.Part(0, from), middle);
			AddArea(row, piece.Part(from, 1), middle);
		}

		private static void AddArea(JourneyRow row, in JourneyBezier piece, double middle)
		{
			var over = ((piece.Y1 + piece.Y2) / 2) - middle;
			if (Math.Abs(over) < 0.01)
			{
				return;
			}

			if (row.Areas.Count == 0 || row.Areas[^1].IsGood != over < 0 || row.Areas[^1].Edge[^1].X2 != piece.X1)
			{
				row.Areas.Add(new JourneyArea(over < 0, middle));
			}

			row.Areas[^1].Edge.Add(piece);
		}
	}
}
