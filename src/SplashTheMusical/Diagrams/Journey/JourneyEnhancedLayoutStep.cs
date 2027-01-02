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
/// task's name and the marks of its people. Each quote is a card near its point, which <see cref="JourneyQuotes"/> finds the
/// place of. The fixes and then the lanes stand under the marks. A long journey wraps into rows.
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
	private const double NarrowestColumn = 96;
	private const double WideColumn = 160;
	private const double ColumnStep = 16;
	private const double NamePadding = 12;
	private const double BandGap = 6;
	private const double BandPaddingX = 8;
	private const double BandPaddingY = 5;
	private const double PartGap = 8;
	private const double RowGap = 28;

	/// <summary>How far under a row the leader of a callout turns right.</summary>
	private const double TurnGap = 8;
	private const double AxisGap = 8;
	private const double MarkHeight = 20;
	private const double MarkGap = 4;

	/// <summary>The room between the name of a section and the numbered marks beside it.</summary>
	private const double BesideGap = 6;

	private const int MostDetailLines = 5;

	/// <summary>The most lines of a quote or a fix where a narrower column keeps the journey in one row.</summary>
	private const int MostDetailLinesInOneRow = 9;
	private const double CardPaddingX = 7;
	private const double CardPaddingY = 5;
	private const double CellPaddingY = 4;
	private const double LaneGap = 2;
	private const string FixHeading = "Fix";
	private const string NoScore = "No score";

	/// <summary>The widest column of a journey in one row, when its quotes, fixes or lanes need it.</summary>
	private const double WidestColumn = 224;

	/// <summary>The room at the right for the arrow of a curve that goes on in the next row.</summary>
	private const double OnwardWidth = 10;

	public static JourneyLayout Run(JourneyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	public static FontSpec Font(JourneyTextKind kind, string family) => kind switch
	{
		JourneyTextKind.Section or JourneyTextKind.Score => new(family, 12, 700),
		JourneyTextKind.FixHeading or JourneyTextKind.Lane => new(family, 11, 700),
		JourneyTextKind.Task => new(family, 12),
		_ => new(family, 11),
	};

	public static double LineHeight(JourneyTextKind kind) => kind is JourneyTextKind.Section or JourneyTextKind.Task or JourneyTextKind.Score ? 15 : 14;

	public static FontSpec InitialsFont(string family) => new(family, 10, 700);

	/// <summary>The sections with the same name that follow each other, which have one band.</summary>
	private sealed class Section(string name, string shown, string? id)
	{
		public string Name { get; } = name;

		public string Shown { get; } = shown;

		public string? Id { get; } = id;

		/// <summary>The numbers of the notes about the section.</summary>
		public List<int> Notes { get; } = [];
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
		public List<int> MarkLines { get; set; } = [];

		public JourneyTaskDetails Details { get; init; } = new();

		/// <summary>The numbers of the notes about the task.</summary>
		public List<int> Notes { get; } = [];

		/// <summary>The numbers in each line of them.</summary>
		public List<int> NoteLines { get; set; } = [];

		public List<string> FixLines { get; set; } = [];

		public JourneyQuote? Quote { get; set; }
	}

	/// <summary>The name of a section in one row, and the numbers of its notes beside it or under it.</summary>
	private sealed class BandText(int section, int start, int end, List<string> lines, List<int> noteLines, bool isBeside)
	{
		public int Section { get; } = section;

		public int Start { get; } = start;

		public int End { get; } = end;

		public List<string> Lines { get; } = lines;

		public List<int> NoteLines { get; } = noteLines;

		public bool IsBeside { get; } = isBeside;
	}

	/// <summary>The texts of a lane in one row, by column. A text without lines is an empty cell.</summary>
	private sealed class LaneSize(List<string> name, List<List<string>> cells)
	{
		public List<string> Name { get; } = name;

		public List<List<string>> Cells { get; } = cells;

		public double CellHeight { get; set; }

		public double Height => (Name.Count * LineHeight(JourneyTextKind.Lane)) + LaneGap + CellHeight;
	}

	/// <summary>A row's columns and the heights of its parts.</summary>
	private sealed class RowSize(int start, int end)
	{
		public int Start { get; } = start;

		public int End { get; } = end;

		public List<BandText> Bands { get; } = [];

		public double BandHeight { get; set; }

		/// <summary>The room over the lines of the scores.</summary>
		public double Over { get; set; }

		/// <summary>The room under them.</summary>
		public double Under { get; set; }

		/// <summary>The height of the names and the numbers of the notes under them.</summary>
		public double NameHeight { get; set; }

		public double MarkHeight { get; set; }

		public double FixHeight { get; set; }

		public List<LaneSize> Lanes { get; } = [];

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
		private readonly JourneyDetails _details = new();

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
			_colors = context.Styles.LayoutValue(context.Styles, static styles => Colors(styles), static value => value as JourneyColors);
		}

		public JourneyLayout Run()
		{
			ReadStatements();
			if (_columns.Count > 0)
			{
				PlaceScores();
				FindCurve();
				PlaceColumns();
			}

			var title = (_document.DiagramTitle ?? _document.Title) is { } given ? XyChartText.ShownOf(given) : null;
			var legend = _people.ConvertAll(person => LegendEntry.Drawing(
				person.Name,
				person.Width,
				(svg, x, middle) => JourneyEnhancedRenderer.WritePerson(svg, person, x, middle, _family, _measurer)));
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title, legend, _details.Notes, []);
			var frame = FrameLayout.Of(words, _width, _height, _colors.Tones, _family, _measurer, _checkpoint);
			var margin = 0.0;
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, _width + (2 * margin), _height + (2 * margin), _colors.Tones, _family, _measurer, _checkpoint);
			}

			var drawing = new JourneyCurveDrawing(frame, _colors, Math.Min(_context.Look.CornerRadius ?? 4, 10));
			var top = frame.PictureY + margin;
			var hasWordsUnder = frame.Height > top + _height + margin + FrameLayout.Margin + 1;
			for (var i = 0; i < _rows.Count; i++)
			{
				_checkpoint.Check();
				var drawn = Draw(_rows[i], frame.PictureX + margin, top);
				drawing.Rows.Add(drawn);
				Name(drawing, drawn);
				top += _rows[i].Height;
				if (hasWordsUnder || i < _rows.Count - 1)
				{
					foreach (var stop in drawn.Stops)
					{
						stop.Turn = top + TurnGap;
					}
				}

				top += RowGap;
			}

			return new JourneyLayout(frame.Width, _conf.UseMaxWidth ?? true ? null : frame.Height, new SvgViewBox(0, 0, frame.Width, frame.Height), drawing);
		}

		/// <summary>Keeps the tasks and the sections of a row by their ids, which an animation names.</summary>
		private static void Name(JourneyCurveDrawing drawing, JourneyRow row)
		{
			foreach (var stop in row.Stops)
			{
				drawing.Stops[stop.Id] = stop;
			}

			foreach (var band in row.Bands)
			{
				if (band.Id is not { } id)
				{
					continue;
				}

				if (!drawing.Sections.TryGetValue(id, out var bands))
				{
					drawing.Sections[id] = bands = [];
				}

				bands.Add(band);
			}
		}

		private static JourneyColors Colors(MermaidStyles styles)
		{
			var tones = styles.Tones;
			var background = AnimationRoles.Opaque(AnimationRoles.Variable(styles.Config.ThemeVariables, "background"), SchemeColor.White);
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
					if (section < 0 || _sections[section].Name != named.Name)
					{
						Close();
						_sections.Add(new Section(named.Name, XyChartText.ShownOf(named.Name), JourneyAnimation.SectionId(sectionNames, named.Name)));
						section = _sections.Count - 1;
					}

					_details.AddNotes(named, _sections[section].Notes);
				}
				else if (statement is JourneyTask task)
				{
					var score = JsDate.ToNumber(task.Score);
					_columns.Add(new Column(section)
					{
						Id = JourneyAnimation.TaskId(tasks++),
						Name = XyChartText.ShownOf(task.Name),
						Score = Math.Abs(score) <= XyChartSteps.Largest ? score : null,
						Details = _details.Read(task),
					});
					_details.AddNotes(task, _columns[^1].Notes);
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
				var reach = Reach();
				_padTop = Math.Max(_padTop, (score == _highest ? reach : RadiusOf(score) + FaceGap) - y);
				_padBottom = Math.Max(_padBottom, (score == _lowest ? reach : RadiusOf(score) + FaceGap) - (_scoresHeight - y));
			}

			var half = LineHeight(JourneyTextKind.Axis) / 2;
			(_padTop, _padBottom) = (Math.Max(_padTop, half), Math.Max(_padBottom, half));
			_axisWidth = Math.Ceiling(WrappedText.Widest(_stepLabels, Font(JourneyTextKind.Axis, _family), _measurer)) + AxisGap;
		}

		/// <summary>How far a point that stands out reaches from its middle, with its score.</summary>
		private static double Reach() => LargeRadius + ScoreGap + LineHeight(JourneyTextKind.Score);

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
			var width = NarrowestColumn;
			while (true)
			{
				// The widest column that keeps the journey in one row may have longer texts.
				var isLast = _columns.Count * width <= page && _columns.Count * (width + ColumnStep) > page;
				if (Fits(width, isLast ? MostNameLinesInOneRow : MostNameLines) && DetailsFit(width, isLast ? MostDetailLinesInOneRow : MostDetailLines))
				{
					break;
				}

				var next = width + ColumnStep;
				if (next > WideColumn && (next > WidestColumn || _columns.Count * next > page || !HasDetails()))
				{
					break;
				}

				width = next;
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
				column.FixLines = Wrap(column.Details.Fix ?? "", width - BandGap - (2 * CardPaddingX), JourneyTextKind.Fix);
				column.MarkLines = LinesOf(column.People.ConvertAll(static p => p.Width), width - NamePadding);
				column.NoteLines = LinesOf(column.Notes.ConvertAll(NoteWidth), width - NamePadding);
			}

			var breaks = JourneyRows.Breaks(numbers, most, _checkpoint);
			var quotes = Quotes();
			for (var i = 1; i < breaks.Count; i++)
			{
				PlaceQuotes(quotes, breaks[i - 1], breaks[i]);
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

		private bool HasDetails()
		{
			if (_details.Lanes.Count > 0)
			{
				return true;
			}

			foreach (var column in _columns)
			{
				if (column.Details.Quote is not null || column.Details.Fix is not null)
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>Whether a column's width breaks no word of a quote, a fix or a lane, and gives none more than <paramref name="lines"/> lines.</summary>
		private bool DetailsFit(double width, int lines)
		{
			foreach (var column in _columns)
			{
				_checkpoint.Check();
				var (quote, fix) = (column.Details.Quote, column.Details.Fix);
				if ((quote is not null && !Fits(JourneyQuotes.Marked(quote), width - (2 * JourneyQuotes.Inset) - (2 * JourneyQuotes.PaddingX), JourneyTextKind.Quote, lines))
					|| (fix is not null && !Fits(fix, width - BandGap - (2 * CardPaddingX), JourneyTextKind.Fix, lines)))
				{
					return false;
				}

				for (var i = 0; i < _details.Lanes.Count; i++)
				{
					if (column.Details.Cells.TryGetValue(i, out var cell) && !Fits(cell, width - BandGap - (2 * CardPaddingX), JourneyTextKind.Cell, lines))
					{
						return false;
					}
				}
			}

			return true;
		}

		private double NoteWidth(int number) => NumberedMark.Width(number, _family, _measurer);

		/// <summary>How many marks stand in each line of them, each line as long as it can be.</summary>
		private static List<int> LinesOf(List<double> widths, double most)
		{
			var lines = new List<int>();
			var used = 0.0;
			foreach (var width in widths)
			{
				if (lines.Count == 0 || used + MarkGap + width > most)
				{
					lines.Add(0);
					used = -MarkGap;
				}

				used += MarkGap + width;
				lines[^1]++;
			}

			return lines;
		}

		private static double HeightOfLines(List<int> lines, double height) => lines.Count == 0 ? 0 : (lines.Count * (height + MarkGap)) - MarkGap;

		/// <summary>What the quotes keep off and lead to, or <c>null</c> when the journey has none.</summary>
		private JourneyQuotes? Quotes()
		{
			if (!_columns.Exists(static c => c.Details.Quote is not null))
			{
				return null;
			}

			var quotes = new JourneyQuotes(_columns.Count, _columnWidth, _curve, Font(JourneyTextKind.Quote, _family), _measurer, _checkpoint);
			for (var i = 0; i < _columns.Count; i++)
			{
				var column = _columns[i];
				var center = (i + 0.5) * _columnWidth;
				JourneyAnchor anchor;
				if (column.Score is { } score)
				{
					var (y, radius) = (HeightOf(score), RadiusOf(score));
					var (above, below) = (score == _highest ? Reach() : radius, score == _lowest ? Reach() : radius);
					quotes.Block(i, new ShapeBounds(center - radius, y - radius, center + radius, y + radius));
					if (Stands(score))
					{
						var half = (WidthOf(ScoreText(score), JourneyTextKind.Score) / 2) + 3;
						quotes.Block(i, new ShapeBounds(center - half, y - above, center + half, y + below));
					}

					anchor = new JourneyAnchor(y - above, y + below, score >= Middle);
				}
				else if (column.Id is not null)
				{
					var (y, half) = (_scoresHeight / 2, LineHeight(JourneyTextKind.Missing) / 2);
					var side = (WidthOf(NoScore, JourneyTextKind.Missing) / 2) + 3;
					anchor = new JourneyAnchor(y - half, y + half, true);
					quotes.Block(i, new ShapeBounds(center - side, anchor.Top, center + side, anchor.Bottom));
				}
				else
				{
					continue;
				}

				if (column.Details.Quote is not null)
				{
					quotes.Add(i, anchor);
				}
			}

			return quotes;
		}

		private void PlaceQuotes(JourneyQuotes? quotes, int start, int end)
		{
			for (var i = start; quotes is not null && i < end; i++)
			{
				if (_columns[i].Details.Quote is { } quote)
				{
					_columns[i].Quote = quotes.Place(i, quote, start, end, _padTop, _padBottom, _scoresHeight);
				}
			}
		}

		private RowSize Measured(int start, int end)
		{
			var row = new RowSize(start, end) { Over = _padTop, Under = _padBottom };
			for (var i = start; i < end; i++)
			{
				var column = _columns[i];
				row.NameHeight = Math.Max(row.NameHeight, NameHeightOf(column) + HeightOfLines(column.NoteLines, NumberedMark.Height));
				row.MarkHeight = Math.Max(row.MarkHeight, HeightOfLines(column.MarkLines, MarkHeight));
				if (column.FixLines.Count > 0)
				{
					row.FixHeight = Math.Max(row.FixHeight, FixHeightOf(column));
				}

				if (column.Quote is { } quote)
				{
					row.Over = Math.Max(row.Over, -quote.Box.MinY);
					row.Under = Math.Max(row.Under, quote.Box.MaxY - _scoresHeight);
				}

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
					var band = BandOf(column.Section, i, last);
					row.Bands.Add(band);
					row.BandHeight = Math.Max(row.BandHeight, BandTextHeight(band) + (2 * BandPaddingY));
				}
			}

			MeasureLanes(row);
			row.Height = (row.BandHeight > 0 ? row.BandHeight + PartGap : 0) + row.Over + _scoresHeight + row.Under;
			foreach (var part in (ReadOnlySpan<double>)[row.NameHeight, row.MarkHeight, row.FixHeight])
			{
				row.Height += part > 0 ? PartGap + part : 0;
			}

			foreach (var lane in row.Lanes)
			{
				row.Height += PartGap + lane.Height;
			}

			return row;
		}

		/// <summary>The height of a name, with the room between it and the numbers under it.</summary>
		private static double NameHeightOf(Column column) =>
			(column.Lines.Count * LineHeight(JourneyTextKind.Task)) + (column.Lines.Count > 0 && column.NoteLines.Count > 0 ? MarkGap : 0);

		private static double FixHeightOf(Column column) =>
			LineHeight(JourneyTextKind.FixHeading) + (column.FixLines.Count * LineHeight(JourneyTextKind.Fix)) + (2 * CardPaddingY);

		/// <summary>The name of a section in a row. The numbers of its notes stand beside it unless the name needs more lines then.</summary>
		private BandText BandOf(int section, int start, int end)
		{
			var room = ((end - start) * _columnWidth) - BandGap - (2 * BandPaddingX);
			var shown = _sections[section].Shown;
			var lines = Wrap(shown, room, JourneyTextKind.Section);

			// A section that goes on in another row has its notes where it starts.
			if (_sections[section].Notes.Count == 0 || (start > 0 && _columns[start - 1].Section == section))
			{
				return new BandText(section, start, end, lines, [], false);
			}

			var widths = _sections[section].Notes.ConvertAll(NoteWidth);
			if (LinesOf(widths, room) is { Count: 1 } one && lines.Count > 0)
			{
				var narrow = room - BesideGap - WidthOf(widths, 0, widths.Count);
				if (narrow >= WidestWord(shown) && Wrap(shown, narrow, JourneyTextKind.Section) is var beside && beside.Count == lines.Count)
				{
					return new BandText(section, start, end, beside, one, true);
				}
			}

			return new BandText(section, start, end, lines, LinesOf(widths, room), false);
		}

		private double WidestWord(string text)
		{
			var widest = 0.0;
			foreach (var word in text.AsSpan().SplitAny(" \t\r\n"))
			{
				widest = Math.Max(widest, WidthOf(text[word], JourneyTextKind.Section));
			}

			return widest;
		}

		/// <summary>The width of some marks in one line.</summary>
		private static double WidthOf(List<double> widths, int start, int end)
		{
			var width = -MarkGap;
			for (var i = start; i < end; i++)
			{
				width += MarkGap + widths[i];
			}

			return width;
		}

		private static double BandTextHeight(BandText band)
		{
			var name = Math.Max(1, band.Lines.Count) * LineHeight(JourneyTextKind.Section);
			var notes = HeightOfLines(band.NoteLines, NumberedMark.Height);
			return band.IsBeside ? Math.Max(name, notes)
				: band.Lines.Count == 0 && notes > 0 ? notes
				: name + (notes > 0 ? MarkGap + notes : 0);
		}

		private void MeasureLanes(RowSize row)
		{
			for (var i = 0; i < _details.Lanes.Count; i++)
			{
				var cells = new List<List<string>>();
				var most = 1;
				for (var column = row.Start; column < row.End; column++)
				{
					_checkpoint.Check();
					var lines = _columns[column].Details.Cells.TryGetValue(i, out var cell) ? Wrap(cell, _columnWidth - BandGap - (2 * CardPaddingX), JourneyTextKind.Cell) : [];
					cells.Add(lines);
					most = Math.Max(most, lines.Count);
				}

				var name = Wrap(_details.Lanes[i], ((row.End - row.Start) * _columnWidth) - BandGap, JourneyTextKind.Lane);
				row.Lanes.Add(new LaneSize(name, cells) { CellHeight = (most * LineHeight(JourneyTextKind.Cell)) + (2 * CellPaddingY) });
			}
		}

		/// <summary>The curve through the points, as <c>d3.curveMonotoneX</c> finds its slopes.</summary>
		private void FindCurve()
		{
			var points = new List<(double X, double Y, string Task)>();
			for (var i = 0; i <= _columns.Count; i++)
			{
				var column = i < _columns.Count ? _columns[i] : null;
				if (column?.Score is { } score)
				{
					points.Add((i + 0.5, HeightOf(score), column.Id!));
				}

				// An empty section has no task, so the curve goes past it.
				if (column is null || (column.Id is not null && column.Score is null))
				{
					AddCurve(points);
					points.Clear();
				}
			}
		}

		private void AddCurve(List<(double X, double Y, string Task)> points)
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
					points[i].Y,
					points[i].Task));
			}
		}

		private static double Rise(List<(double X, double Y, string Task)> points, int at) => (points[at].Y - points[at - 1].Y) / (points[at].X - points[at - 1].X);

		private JourneyRow Draw(RowSize size, double left, double top)
		{
			var row = new JourneyRow();
			var start = left + _axisWidth;
			var right = start + ((size.End - size.Start) * _columnWidth);
			var bottom = top + size.Height;
			double CenterOf(int column) => start + ((column - size.Start + 0.5) * _columnWidth);
			foreach (var band in size.Bands)
			{
				var (section, from, to) = (band.Section, band.Start, band.End);
				var opens = from == 0 || _columns[from - 1].Section != section;
				var closes = to == _columns.Count || _columns[to].Section != section;
				var box = new ShapeBounds(
					start + ((from - size.Start) * _columnWidth) + (BandGap / 2),
					top,
					start + ((to - size.Start) * _columnWidth) - (BandGap / 2),
					top + size.BandHeight);
				var drawn = new JourneyBand(_sections[section].Id, box, opens, closes);
				row.Bands.Add(drawn);
				DrawBandText(drawn, band, box);
			}

			var scores = top + (size.BandHeight > 0 ? size.BandHeight + PartGap : 0) + size.Over;
			var floor = scores + _scoresHeight + size.Under;
			var names = floor + PartGap;
			var marks = names + (size.NameHeight > 0 ? size.NameHeight + PartGap : 0);
			var fixes = marks + (size.MarkHeight > 0 ? size.MarkHeight + PartGap : 0);
			var stops = new JourneyStop?[size.End - size.Start];
			for (var i = size.Start; i < size.End; i++)
			{
				stops[i - size.Start] = StopOf(_columns[i], CenterOf(i), scores);
				if (stops[i - size.Start] is { } stop)
				{
					row.Stops.Add(stop);
				}
			}

			var cards = DrawQuotes(stops, size, start, scores);
			var gaps = new List<ShapeBounds>(cards);
			for (var i = size.Start; i < size.End; i++)
			{
				_checkpoint.Check();
				if (stops[i - size.Start] is not { } stop)
				{
					continue;
				}

				var column = _columns[i];
				var center = CenterOf(i);
				var end = names;
				DrawScore(stop, column, scores, floor, gaps, cards);
				if (column.Lines.Count > 0)
				{
					var height = column.Lines.Count * LineHeight(JourneyTextKind.Task);
					stop.Texts.Add(new JourneyText(JourneyTextKind.Task, column.Lines, center, names + (height / 2), _colors.Text));
					end = names + height;
				}

				if (column.NoteLines.Count > 0)
				{
					DrawNotes(stop.Notes, column.Notes, column.NoteLines, center, names + NameHeightOf(column));
					end = names + NameHeightOf(column) + HeightOfLines(column.NoteLines, NumberedMark.Height);
				}

				if (column.MarkLines.Count > 0)
				{
					DrawMarks(stop, column, center, marks);
					end = marks + HeightOfLines(column.MarkLines, MarkHeight);
				}

				if (column.FixLines.Count > 0)
				{
					DrawFix(stop, column, center, fixes);
					end = fixes + FixHeightOf(column);
				}

				var half = (_columnWidth - BandGap) / 2;
				stop.Foot = new ShapeBounds(center - half, names, center + half, end);
			}

			var lanes = DrawLanes(row, stops, size, start, fixes + (size.FixHeight > 0 ? size.FixHeight + PartGap : 0));
			for (var i = size.Start + 1; i < size.End; i++)
			{
				if (_columns[i].Section != _columns[i - 1].Section)
				{
					var x = start + ((i - size.Start) * _columnWidth);
					AddUpright(row.Borders, x, top + size.BandHeight, bottom, [.. cards, .. lanes], 0);
				}
			}

			DrawGrid(row, gaps, start, right, scores);
			DrawCurve(row, size, start, scores);
			return row;
		}

		/// <summary>A task with its face, or with the words that it has no score. <c>null</c> for a section without a task.</summary>
		private JourneyStop? StopOf(Column column, double center, double top)
		{
			if (column.Id is not { } id)
			{
				return null;
			}

			if (column.Score is not { } score)
			{
				var words = new JourneyText(JourneyTextKind.Missing, [NoScore], center, top + (_scoresHeight / 2), _colors.Quiet);
				return new JourneyStop(id, BoundsOf(words)) { Missing = words };
			}

			var y = top + HeightOf(score);
			var mood = score > Middle ? JourneyMood.Smile : score < Middle ? JourneyMood.Sad : JourneyMood.Ambivalent;
			var radius = RadiusOf(score);
			var full = (score == _highest && mood != JourneyMood.Sad) || (score == _lowest && mood != JourneyMood.Smile);
			return new JourneyStop(id, new ShapeBounds(center - radius, y - radius, center + radius, y + radius))
			{
				Point = new JourneyPoint(center, y, radius, mood, full),
			};
		}

		/// <summary>The place of a text of one line, with the room that a line keeps from it.</summary>
		private ShapeBounds BoundsOf(JourneyText text)
		{
			var half = (WidthOf(text.Lines[0], text.Kind) / 2) + 3;
			var height = LineHeight(text.Kind) / 2;
			return new ShapeBounds(text.X - half, text.Middle - height, text.X + half, text.Middle + height);
		}

		/// <summary>The name of a section in its band, with the numbers of its notes.</summary>
		private void DrawBandText(JourneyBand drawn, BandText band, ShapeBounds box)
		{
			var (center, middle) = ((box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2);
			var top = middle - (BandTextHeight(band) / 2);
			var notes = _sections[band.Section].Notes;
			var height = band.Lines.Count * LineHeight(JourneyTextKind.Section);
			if (band.IsBeside)
			{
				var marks = WidthOf(notes.ConvertAll(NoteWidth), 0, notes.Count);
				var half = (WrappedText.Widest(band.Lines, Font(JourneyTextKind.Section, _family), _measurer) + BesideGap + marks) / 2;
				DrawNotes(drawn.Notes, notes, band.NoteLines, center + half - (marks / 2), middle - (NumberedMark.Height / 2));
				center -= (BesideGap + marks) / 2;
			}
			else
			{
				DrawNotes(drawn.Notes, notes, band.NoteLines, center, top + (height > 0 ? height + MarkGap : 0));
				middle = top + (height / 2);
			}

			if (band.Lines.Count > 0)
			{
				drawn.Name = new JourneyText(JourneyTextKind.Section, band.Lines, center, middle, _colors.Tones[DiagramTone.Plain].Text);
			}
		}

		/// <summary>The numbered marks of some notes, in lines around <paramref name="center"/>.</summary>
		private void DrawNotes(List<(int Number, double X, double Y)> marks, List<int> numbers, List<int> lines, double center, double top)
		{
			var widths = numbers.ConvertAll(NoteWidth);
			var at = 0;
			foreach (var count in lines)
			{
				var x = center - (WidthOf(widths, at, at + count) / 2);
				for (var end = at + count; at < end; at++)
				{
					marks.Add((numbers[at], x + (widths[at] / 2), top + (NumberedMark.Height / 2)));
					x += widths[at] + MarkGap;
				}

				top += NumberedMark.Height + MarkGap;
			}
		}

		/// <summary>Draws the quotes of a row and gives the places of their cards.</summary>
		private List<ShapeBounds> DrawQuotes(JourneyStop?[] stops, RowSize size, double left, double top)
		{
			var cards = new List<ShapeBounds>();
			left -= size.Start * _columnWidth;
			for (var i = size.Start; i < size.End; i++)
			{
				if (_columns[i].Quote is not { } quote || stops[i - size.Start] is not { } stop)
				{
					continue;
				}

				var card = new ShapeBounds(left + quote.Box.MinX, top + quote.Box.MinY, left + quote.Box.MaxX, top + quote.Box.MaxY);
				var x = left + quote.StemX;
				var end = top + quote.StemY;
				cards.Add(card);
				stop.Quote = card;
				stop.Panels.Add(new JourneyPanel(JourneyPanelKind.Quote, card));
				stop.Stem = quote.IsAbove ? new JourneyStroke(x, card.MaxY, x, end - 2) : new JourneyStroke(x, end + 2, x, card.MinY);
				stop.Texts.Add(new JourneyText(JourneyTextKind.Quote, quote.Lines, (card.MinX + card.MaxX) / 2, (card.MinY + card.MaxY) / 2, _colors.Text));
			}

			return cards;
		}

		private void DrawFix(JourneyStop stop, Column column, double center, double top)
		{
			var half = (_columnWidth - BandGap) / 2;
			var heading = LineHeight(JourneyTextKind.FixHeading);
			var color = _colors.Tones[DiagramTone.Good].Text;
			stop.Panels.Add(new JourneyPanel(JourneyPanelKind.Fix, new ShapeBounds(center - half, top, center + half, top + FixHeightOf(column))));
			top += CardPaddingY;
			stop.Texts.Add(new JourneyText(JourneyTextKind.FixHeading, [FixHeading], center, top + (heading / 2), _colors.Tones[DiagramTone.Good].Label));
			stop.Texts.Add(new JourneyText(JourneyTextKind.Fix, column.FixLines, center, top + heading + (column.FixLines.Count * LineHeight(JourneyTextKind.Fix) / 2), color));
		}

		/// <summary>Draws a cell of each lane under each task, and gives the places that no upright line crosses.</summary>
		private List<ShapeBounds> DrawLanes(JourneyRow row, JourneyStop?[] stops, RowSize size, double left, double top)
		{
			var names = new List<ShapeBounds>();
			foreach (var lane in size.Lanes)
			{
				var height = lane.Name.Count * LineHeight(JourneyTextKind.Lane);
				if (height > 0)
				{
					var x = left + (BandGap / 2);
					row.Texts.Add(new JourneyText(JourneyTextKind.Lane, lane.Name, x, top + (height / 2), _colors.Quiet));
					names.Add(new ShapeBounds(x, top, x + WrappedText.Widest(lane.Name, Font(JourneyTextKind.Lane, _family), _measurer), top + height));
				}

				top += height + LaneGap;
				for (var i = size.Start; i < size.End; i++)
				{
					if (stops[i - size.Start] is not { } stop)
					{
						continue;
					}

					var lines = lane.Cells[i - size.Start];
					var box = new ShapeBounds(
						left + ((i - size.Start) * _columnWidth) + (BandGap / 2),
						top,
						left + ((i + 1 - size.Start) * _columnWidth) - (BandGap / 2),
						top + lane.CellHeight);
					stop.Foot = stop.Foot.Union(box);
					stop.Panels.Add(new JourneyPanel(lines.Count > 0 ? JourneyPanelKind.Cell : JourneyPanelKind.EmptyCell, box));
					if (lines.Count > 0)
					{
						stop.Texts.Add(new JourneyText(JourneyTextKind.Cell, lines, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, _colors.Tones[DiagramTone.Plain].Text));
					}
				}

				top += lane.CellHeight + PartGap;
			}

			return names;
		}

		/// <summary>Adds the parts of an upright line that none of <paramref name="boxes"/> covers, each of <paramref name="least"/> or longer.</summary>
		private static void AddUpright(List<JourneyStroke> lines, double x, double top, double bottom, List<ShapeBounds> boxes, double least)
		{
			var over = boxes.FindAll(b => b.MinX < x && b.MaxX > x && b.MaxY > top && b.MinY < bottom);
			over.Sort(static (a, b) => a.MinY.CompareTo(b.MinY));
			foreach (var box in over)
			{
				if (box.MinY - top > least)
				{
					lines.Add(new JourneyStroke(x, top, x, box.MinY));
				}

				top = Math.Max(top, box.MaxY);
			}

			if (bottom - top > least)
			{
				lines.Add(new JourneyStroke(x, top, x, bottom));
			}
		}

		/// <summary>Draws the number of a score that stands out and the line down to the name, and adds the places that the grid leaves free.</summary>
		private void DrawScore(JourneyStop stop, Column column, double top, double floor, List<ShapeBounds> gaps, List<ShapeBounds> cards)
		{
			if (stop.Missing is not null)
			{
				gaps.Add(stop.Head);
				return;
			}

			if (stop.Point is not { } point || column.Score is not { } score)
			{
				return;
			}

			var end = point.Y + point.Radius;
			if (Stands(score))
			{
				var away = point.Radius + ScoreGap + (LineHeight(JourneyTextKind.Score) / 2);
				var below = score == _lowest;
				var color = point.Mood == JourneyMood.Ambivalent ? _colors.Text : _colors.Paint(point.Mood).Label;
				var text = new JourneyText(JourneyTextKind.Score, [ScoreText(score)], point.X, below ? point.Y + away : point.Y - away, color);
				stop.Texts.Add(text);
				stop.Score = BoundsOf(text);
				gaps.Add(stop.Score);
				end = below ? point.Y + Reach() : end;
			}

			// The line to the quote takes the place of the one to the task, down to the card.
			var from = column.Quote is { IsAbove: false } quote ? top + quote.Box.MaxY : end + 2;
			AddUpright(stop.Drops, point.X, from, floor, cards, LeastDrop - 2 - 1e-6);
		}

		private static void DrawMarks(JourneyStop stop, Column column, double center, double top)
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
					stop.Marks.Add(new JourneyPersonMark(column.People[at], x, middle));
					x += column.People[at].Width + MarkGap;
					at++;
				}

				middle += MarkHeight + MarkGap;
			}
		}

		private void DrawGrid(JourneyRow row, List<ShapeBounds> gaps, double left, double right, double top)
		{
			gaps.Sort(static (a, b) => a.MinX.CompareTo(b.MinX));
			for (var i = 0; i < _steps.Count; i++)
			{
				var y = top + HeightOf(_steps[i]);
				var from = left;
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
					top + part.Y2,
					piece.Task);
				if (row.Curves.Count == 0 || row.Curves[^1][^1].X2 != placed.X1)
				{
					row.Curves.Add([]);
				}

				row.Curves[^1].Add(placed);
				AddAreas(row, placed, middle);
				if (piece.X2 > size.End)
				{
					row.Onward = (placed.X2, placed.Y2, piece.Task);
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
