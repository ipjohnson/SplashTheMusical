using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// Lays a git graph out with a lane for each branch of its <see cref="GitHistory"/> and its commits in order along them.
/// A branch's name stands at the start of its lane and a commit's label at its sign. A long graph from left to right wraps
/// into rows.
/// </summary>
/// <remarks>
/// <para>
/// The step places the graph in two axes: along the lanes, in the order of the commits, and across them. From left to right
/// the names stand over the lanes and the labels under them. From top to bottom and from bottom to top both stand at the
/// right of the lanes.
/// </para>
/// <para>
/// A line changes its lane only between two ranks of commits. Each lane has two strips, one on each side of its line, and a
/// strip knows how far something stands in it. Every label, every name and every line that crosses a strip comes after
/// that, so no two of them touch.
/// </para>
/// <para>
/// When every commit has a date, two commits stand at least as far apart as the time between them at the scale of the graph,
/// and further where a label or a line needs the room. A gap that is long against the others is cut short by a break, which
/// goes through every lane and names its time.
/// </para>
/// </remarks>
internal static class GitEnhancedLayoutStep
{
	/// <summary>How far a sign reaches from its middle, at most.</summary>
	public const double Reach = 9;

	/// <summary>The radius of a line's corners.</summary>
	public const double Bend = 8;

	/// <summary>The width of a row and its margins, when the config gives no <c>useWidth</c>.</summary>
	private const double PageWidth = 1020;

	/// <summary>How much wider than the page a graph may be before it wraps.</summary>
	private const double OneRowRatio = 1.25;

	/// <summary>The least room between two things that stand beside each other along a lane.</summary>
	private const double Gap = 9;

	/// <summary>The least distance between two ranks without a line between them.</summary>
	private const double LeastStep = 28;
	private const double SignGap = 5;

	/// <summary>The gap between a sign and its label beside an upright lane, where a ring around the sign stands.</summary>
	private const double BesideGap = 9;

	/// <summary>The shortest line from the name of a branch to its first commit.</summary>
	private const double LeastStart = 15;
	private const double LaneGap = 10;
	private const double RowGap = 28;
	private const double TrackWidth = 9;
	private const double NameLift = 12;
	private const double NamePaddingX = 7;
	private const double NamePaddingY = 2;
	private const double WidestName = 200;
	private const double ChipGap = 5;
	private const double ChipPadding = 7;

	/// <summary>The room at the left of a tag for its hole.</summary>
	public const double ChipHole = 11;
	private const double ChipPaddingY = 2;

	/// <summary>The lines of a label or a note that stands in the graph, at most. A longer one stands under it.</summary>
	private const int MostLines = 4;

	/// <summary>The widths a label from left to right takes, the first that gives it two lines at most.</summary>
	private const double NarrowestLabel = 84;
	private const double WidestLabel = 156;
	private const double LabelStep = 24;

	/// <summary>The lines of all notes of a commit or a branch in the graph, at most.</summary>
	private const int MostNoteLines = 6;
	public const double CardPaddingX = 7;
	public const double CardPaddingY = 4;

	/// <summary>The widths the sentence of a branch takes from left to right, the first that gives it three lines at most.</summary>
	private const double NarrowestAbout = 120;
	private const double WidestAbout = 216;
	private const int MostAboutLines = 3;

	/// <summary>How far a break reaches from its middle along the lanes.</summary>
	public const double BreakReach = 6;

	/// <summary>The room over the lanes of a row for the words of its breaks.</summary>
	private const double BreakRoom = TextLine + 4;

	private const int MostScales = 48;

	/// <summary>
	/// What counts against a scale for a broken gap, and for each time e that a gap is longer than what stands in it needs. A
	/// gap that is e times as long as its time, because of what stands in it, counts 1.
	/// </summary>
	private const double BreakCost = 2;
	private const double LengthCost = 0.3;

	/// <summary>How many times as long as the middle one a gap is before it is broken.</summary>
	private const double LongestGap = 3;

	/// <summary>The width up to which a word is not broken.</summary>
	private const double WidestWord = 200;

	/// <summary>The room that the labels beside upright lanes share.</summary>
	private const double UprightPage = 960;
	private const double OnwardWidth = 9;

	/// <summary>The room at the right of a row for the arrows of the lanes that go on.</summary>
	private const double OnwardRoom = OnwardWidth + 3;

	public static GitLayout Run(GitDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	public static FontSpec LabelFont(string family) => new(family, 12);

	public static FontSpec NameFont(string family) => new(family, 12, 700);

	public static FontSpec ChipFont(string family) => new(family, 11);

	/// <summary>The font of a date, a sentence, a note and the words of a break.</summary>
	public static FontSpec TextFont(string family) => new(family, 11);

	public static FontSpec HeadingFont(string family) => new(family, 11, 700);

	public const double LabelLine = 15;

	public const double ChipLine = 14;

	public const double TextLine = 14;

	private enum PartKind
	{
		Name,
		About,
		Date,
		Label,

		/// <summary>The number of a label or a note that stands under the picture.</summary>
		Mark,
		Chip,
		Note,
	}

	/// <summary>A text of a commit or a branch, placed from the top left of its block.</summary>
	private sealed class Part(PartKind kind, List<string> lines, double width, double height)
	{
		public PartKind Kind { get; } = kind;

		public List<string> Lines { get; } = lines;

		public double Width { get; } = width;

		public double Height { get; } = height;

		/// <summary>The number of the first line that is quiet in a label, and of the first after the heading in a note.</summary>
		public int Split { get; init; } = int.MaxValue;

		public int Number { get; init; }

		public double X { get; set; }

		public double Y { get; set; }
	}

	/// <summary>What stands at a commit: its date, its label, its tags and its notes. Or the name, the sentence and the notes of a branch.</summary>
	private sealed class Block
	{
		private readonly List<(List<Part> Parts, double Gap)> _rows = [];

		public List<Part> Parts { get; } = [];

		public double Width { get; private set; }

		public double Height { get; private set; }

		/// <summary>Adds parts in rows of <paramref name="most"/> at most, each row <paramref name="gap"/> under the one before.</summary>
		public void Add(List<Part> parts, double most, double gap)
		{
			var width = 0.0;
			for (var i = 0; i < parts.Count; i++)
			{
				if (i == 0 || width + ChipGap + parts[i].Width > most)
				{
					_rows.Add(([], gap));
					width = -ChipGap;
				}

				_rows[^1].Parts.Add(parts[i]);
				width += ChipGap + parts[i].Width;
			}
		}

		/// <summary>Places the rows under each other, in the middle of the block or at its left.</summary>
		public void Place(bool isCentred)
		{
			foreach (var (parts, _) in _rows)
			{
				Width = Math.Max(Width, WidthOf(parts));
			}

			foreach (var (parts, gap) in _rows)
			{
				var top = Parts.Count > 0 ? Height + gap : 0;
				var (x, height) = (isCentred ? (Width - WidthOf(parts)) / 2 : 0, 0.0);
				foreach (var part in parts)
				{
					height = Math.Max(height, part.Height);
				}

				foreach (var part in parts)
				{
					(part.X, part.Y) = (x, top + ((height - part.Height) / 2));
					x += part.Width + ChipGap;
					Parts.Add(part);
				}

				Height = top + height;
			}
		}

		private static double WidthOf(List<Part> parts)
		{
			var width = -ChipGap;
			foreach (var part in parts)
			{
				width += ChipGap + part.Width;
			}

			return width;
		}
	}

	/// <summary>A point of a line: a place along a row, on a lane or on a track.</summary>
	private readonly struct Stop(int row, double along, int lane, int track = -1)
	{
		public int Row { get; } = row;

		public double Along { get; } = along;

		/// <summary>The lane, or the gap of the track.</summary>
		public int Lane { get; } = lane;

		public int Track { get; } = track;

		public bool IsBeside(in Stop other) => Lane == other.Lane && Track == other.Track;
	}

	/// <summary>A part of the graph with its own lanes across it.</summary>
	private sealed class Row(int start)
	{
		public int Start { get; } = start;

		public int End { get; set; }

		public double Length { get; set; }

		/// <summary>The place of each lane across the row, from its top, and of the first track of each gap.</summary>
		public List<double> Lines { get; } = [];

		public List<double> Tracks { get; } = [];

		/// <summary>The room before the first lane for the words of the breaks.</summary>
		public double Head { get; set; }

		public double Depth { get; set; }
	}

	private sealed class Step
	{
		private readonly GitDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly GitGraphDiagramConfig _conf;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;
		private readonly string _family;
		private readonly GitColors _colors;
		private readonly GitHistory _history;
		private readonly GitDirection _direction;
		private readonly bool _upright;
		private readonly bool _hasNames;
		private readonly Block[] _blocks;
		private readonly List<FrameNote> _marks = [];

		/// <summary>The name of each branch, or <c>null</c> when the names are off.</summary>
		private readonly Part?[] _names;

		/// <summary>What stands at the start of each branch: its name, its sentence and its notes.</summary>
		private readonly Block[] _headers;
		private readonly List<GitHistoryCommit>[] _ranks;

		// What goes into each rank and out of it.
		private readonly List<GitHistoryBranch>[] _roots;
		private readonly List<GitHistoryBranch>[] _forks;
		private readonly List<GitLink>[] _into;
		private readonly List<GitLink>[] _out;

		// The places along the rows, which the last call of PlaceRows wrote.
		private readonly List<Row> _rows = [];
		private readonly double[] _at;
		private readonly int[] _rowOf;
		private readonly double[] _startAt;
		private readonly double[] _nameAt;

		/// <summary>The row that each branch starts in.</summary>
		private readonly int[] _startRow;

		/// <summary>The middle of the break before each rank that has one.</summary>
		private readonly double[] _breakAt;
		private readonly Dictionary<GitLink, double> _leaves = [];
		private readonly Dictionary<GitLink, double> _enters = [];

		/// <summary>How far something stands over each lane, and under it. From top to bottom it is the left and the right.</summary>
		private double[] _over = [];
		private double[] _under = [];

		/// <summary>The first place for a line that changes its lane, after the last commits and the lines that go before it.</summary>
		private double _floor;

		/// <summary>The last of these lines.</summary>
		private double _crossed;

		/// <summary>The place of the last commits.</summary>
		private double _last;

		/// <summary>The place that the time to the next commits counts from: the last commits, or a place before the start of the row.</summary>
		private double _since;

		/// <summary>How far the words of a break reach.</summary>
		private double _head;

		/// <summary>The length of a millisecond, or 0 when a commit has no date, and of the longest gap that is not broken.</summary>
		private double _scale;
		private double _longest;
		private double? _year;

		public Step(GitDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_conf = context.Config.GitGraph;
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_family = Mermaid.FontFamily(context.Config);
			_colors = context.Styles.LayoutValue(context.Styles, static styles => Colors(styles), static value => value as GitColors);
			_direction = document.Direction ?? GitDirection.LR;
			_upright = _direction != GitDirection.LR;
			_hasNames = _conf.ShowBranches ?? true;
			_history = GitHistory.Of(document, _conf, _checkpoint);
			_blocks = new Block[_history.Commits.Count];
			(_names, _headers) = (new Part?[_history.Branches.Count], new Block[_history.Branches.Count]);
			var ranks = _history.Ranks;
			(_ranks, _roots, _forks) = (new List<GitHistoryCommit>[ranks], new List<GitHistoryBranch>[ranks], new List<GitHistoryBranch>[ranks]);
			(_into, _out) = (new List<GitLink>[ranks], new List<GitLink>[ranks]);
			(_at, _rowOf) = (new double[ranks], new int[ranks]);
			_breakAt = new double[ranks];
			(_startAt, _nameAt, _startRow) = (new double[_history.Branches.Count], new double[_history.Branches.Count], new int[_history.Branches.Count]);
			for (var i = 0; i < ranks; i++)
			{
				(_ranks[i], _roots[i], _forks[i], _into[i], _out[i]) = ([], [], [], [], []);
			}
		}

		public GitLayout Run()
		{
			ReadHistory();
			var page = PageWidthOf();
			SetScale(page);
			PlaceRows(page);
			foreach (var row in _rows)
			{
				PlaceAcross(row);
			}

			var (length, depth) = (0.0, -RowGap);
			foreach (var row in _rows)
			{
				length = Math.Max(length, row.Length);
				depth += RowGap + row.Depth;
			}

			var (width, height) = _upright ? (depth, length) : (length, depth);
			var title = (_document.DiagramTitle ?? _document.Title) is { } given ? XyChartText.ShownOf(given) : null;
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title, Legend(), _marks, _history.LooseNotes);
			var frame = FrameLayout.Of(words, width, height, _colors.Tones, _family, _measurer, _checkpoint);
			var margin = 0.0;
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, width + (2 * margin), height + (2 * margin), _colors.Tones, _family, _measurer, _checkpoint);
			}

			var drawing = new GitLaneDrawing(frame, _colors, Math.Min(_context.Look.CornerRadius ?? 4, 10), _upright);
			Draw(drawing, frame.PictureX + margin, frame.PictureY + margin);
			return new GitLayout(frame.Width, _conf.UseMaxWidth ?? true ? null : frame.Height, new SvgViewBox(0, 0, frame.Width, frame.Height)) { Enhanced = drawing };
		}

		private static GitColors Colors(MermaidStyles styles)
		{
			var tones = styles.Tones;
			var background = AnimationRoles.Opaque(AnimationRoles.Variable(styles.Config.ThemeVariables, "background"), SchemeColor.White);
			var ink = SchemeColor.FromKhroma(tones[DiagramTone.Plain].Text);
			var branches = new GitBranchPaint[tones.Series.Length];
			for (var i = 0; i < branches.Length; i++)
			{
				var series = tones.Series[i];
				var color = SchemeColor.FromKhroma(series);
				var fill = SchemeColor.Mix(color, background, 0.16);
				branches[i] = new GitBranchPaint(series, fill.Hex, SchemeColor.Readable(color, [fill, background], DiagramTones.TextContrast).Hex);
			}

			return new GitColors(
				tones,
				background.Hex,
				SchemeColor.Readable(ink, [background], DiagramTones.TextContrast).Hex,
				SchemeColor.Readable(SchemeColor.Mix(ink, background, 0.7), [background], DiagramTones.TextContrast).Hex,
				branches);
		}

		private void ReadHistory()
		{
			var upright = Math.Clamp(UprightPage / Math.Max(1, _history.Lanes), 120, 220);
			foreach (var branch in _history.Branches)
			{
				if (branch.Lane < 0)
				{
					_headers[branch.Index] = new Block();
				}
				else if (branch.From is null)
				{
					_roots[branch.Commits.Count > 0 ? branch.Commits[0].Rank : 0].Add(branch);
				}
				else
				{
					_forks[branch.FromRank].Add(branch);
				}
			}

			foreach (var commit in _history.Commits)
			{
				_ranks[commit.Rank].Add(commit);
			}

			foreach (var link in _history.Links)
			{
				if (link.Kind is GitLinkKind.Merge or GitLinkKind.CherryPick && link.HasTrack)
				{
					_out[link.From.Rank].Add(link);
					_into[link.To.Rank].Add(link);
				}
				else if (link.Kind == GitLinkKind.Merge)
				{
					_into[link.To.Rank].Add(link);
				}
				else if (link.Kind == GitLinkKind.CherryPick)
				{
					_out[link.From.Rank].Add(link);
				}
			}

			// The branch that is furthest away leaves first and the nearest merge comes in first, so their lines do not cross.
			for (var i = 0; i < _history.Ranks; i++)
			{
				_forks[i].Sort(static (a, b) => Compare(Distance(b.From!, b), Distance(a.From!, a), a.Index, b.Index));
				_into[i].Sort(static (a, b) => Compare(Distance(a.Via, a.To.Branch), Distance(b.Via, b.To.Branch), a.Via.Index, b.Via.Index));
				_ranks[i].Sort(static (a, b) => Compare(a.Branch.Lane, b.Branch.Lane, a.Index, b.Index));
			}

			// The marks get their numbers here, so the texts are read in the order of the graph.
			for (var i = 0; i < _history.Ranks; i++)
			{
				_checkpoint.Check();
				foreach (var branch in _roots[i])
				{
					_headers[branch.Index] = HeaderOf(branch, upright);
				}

				foreach (var commit in _ranks[i])
				{
					_blocks[commit.Index] = BlockOf(commit, upright);
				}

				foreach (var branch in _forks[i])
				{
					_headers[branch.Index] = HeaderOf(branch, upright);
				}
			}
		}

		private static int Compare(int a, int b, int first, int second) => a != b ? a.CompareTo(b) : first.CompareTo(second);

		private static int Distance(GitHistoryBranch a, GitHistoryBranch b) => Math.Abs(a.Lane - b.Lane);

		private List<string> Wrap(string text, double width, in FontSpec font) => WrappedText.Lines(text, width, font, _measurer, _checkpoint);

		private double WidestWordOf(string text)
		{
			var widest = 0.0;
			foreach (var word in text.AsSpan().SplitAny(" \t\r\n"))
			{
				widest = Math.Max(widest, _measurer.Measure(text[word], LabelFont(_family)).Width);
			}

			return Math.Min(Math.Ceiling(widest), WidestWord);
		}

		/// <summary>The name of a branch, the numbers of its long notes, its sentence and its other notes.</summary>
		private Block HeaderOf(GitHistoryBranch branch, double upright)
		{
			var header = new Block();
			var first = new List<Part>();
			if (_hasNames && Wrap(XyChartText.ShownOf(branch.Name), _upright ? upright - (2 * NamePaddingX) : WidestName, NameFont(_family)) is { Count: > 0 } lines)
			{
				var name = new Part(PartKind.Name, lines, WidthOf(lines, NameFont(_family)) + (2 * NamePaddingX), (lines.Count * LabelLine) + (2 * NamePaddingY));
				_names[branch.Index] = name;
				first.Add(name);
			}

			var notes = new List<Part>();
			AddNotes(branch.Details.Notes, upright, first, notes);
			header.Add(first, _upright ? upright : WidestName, 0);
			if (branch.Details.About is { } about)
			{
				var sentence = Fitting(about, TextFont(_family), _upright ? upright : NarrowestAbout, _upright ? upright : WidestAbout, MostAboutLines);
				if (sentence.Count > 0)
				{
					header.Add([new Part(PartKind.About, sentence, WidthOf(sentence, TextFont(_family)), sentence.Count * TextLine)], 0, 2);
				}
			}

			header.Add(notes, 0, ChipGap);
			header.Place(false);
			return header;
		}

		/// <summary>
		/// The date, the label, the tags and the notes of a commit. A generated id says nothing to a reader, so it is left out.
		/// The message, which mermaid.js does not draw, stands under the id.
		/// </summary>
		private Block BlockOf(GitHistoryCommit commit, double upright)
		{
			var block = new Block();
			var data = commit.Data;
			if (commit.Details.Date is { } date)
			{
				var words = new List<string> { date.Words(date.Year != _year) };
				_year = date.Year;
				block.Add([new Part(PartKind.Date, words, WidthOf(words, TextFont(_family)), TextLine)], 0, 0);
			}

			var marks = new List<Part>();
			Part? label = null;
			if (commit.Picked is { } picked)
			{
				var parent = picked.Parent is { } of ? ", parent " + XyChartText.ShownOf(of) : "";
				label = LabelOf("", $"from {XyChartText.ShownOf(picked.Id)}{parent}", upright, marks, isQuiet: true);
			}
			else if (_conf.ShowCommitLabel ?? true)
			{
				var id = data.Id is { } own ? XyChartText.ShownOf(own).Trim() : "";
				var message = data.Message is { } text ? XyChartText.ShownOf(text).Trim() : "";
				label = LabelOf(id, id == message ? "" : message, upright, marks);
			}

			var notes = new List<Part>();
			AddNotes(commit.Details.Notes, upright, marks, notes);
			var chips = new List<Part>();
			foreach (var tag in data.Tags)
			{
				if (commit.Picked is not null)
				{
					break;
				}

				var lines = Wrap(XyChartText.ShownOf(tag), _upright ? upright - ChipHole - (2 * ChipPadding) : WidestLabel, ChipFont(_family));
				if (lines.Count > 0)
				{
					chips.Add(new Part(PartKind.Chip, lines, WidthOf(lines, ChipFont(_family)) + ChipHole + (2 * ChipPadding), (lines.Count * ChipLine) + (2 * ChipPaddingY)));
				}
			}

			// Beside an upright lane the label, the numbers and the tags stand in one line where they fit.
			List<Part> line = [.. label is null ? [] : new List<Part> { label }, .. marks, .. chips];
			var width = 0.0;
			foreach (var part in line)
			{
				width += (width > 0 ? ChipGap : 0) + part.Width;
			}

			if (_upright && width <= upright && (label is null || label.Height <= NumberedMark.Height))
			{
				block.Add(line, upright, 0);
			}
			else
			{
				var most = _upright ? upright : Math.Max(label?.Width ?? 0, 120);
				block.Add(label is null ? [] : [label], most, 0);
				block.Add(marks, most, ChipGap);
				block.Add(chips, most, ChipGap);
			}

			block.Add(notes, 0, ChipGap);
			block.Place(!_upright);
			return block;
		}

		private double WidthOf(List<string> lines, in FontSpec font) => Math.Ceiling(WrappedText.Widest(lines, font, _measurer));

		/// <summary>The lines of a text at the first width that gives it <paramref name="most"/> at most, or at the widest.</summary>
		private List<string> Fitting(string text, in FontSpec font, double narrowest, double widest, int most)
		{
			var lines = Wrap(text, narrowest, font);
			for (var width = narrowest + LabelStep; width <= widest && lines.Count > most; width += LabelStep)
			{
				lines = Wrap(text, width, font);
			}

			return lines;
		}

		/// <summary>The id and the message of a commit, or <c>null</c> for none, or when they are long and their number goes to <paramref name="marks"/>.</summary>
		private Part? LabelOf(string id, string message, double upright, List<Part> marks, bool isQuiet = false)
		{
			if (id.Length + message.Length == 0)
			{
				return null;
			}

			var widest = Math.Max(WidestWordOf(id), WidestWordOf(message));
			var most = _upright ? upright : WidestLabel;
			List<string> first = [];
			List<string> second = [];
			for (var width = _upright ? upright : NarrowestLabel; width <= most; width += LabelStep)
			{
				if (widest > width && width < most)
				{
					continue;
				}

				first = Wrap(id, Math.Max(width, widest), LabelFont(_family));
				second = Wrap(message, Math.Max(width, widest), LabelFont(_family));
				if (first.Count + second.Count <= 2)
				{
					break;
				}
			}

			List<string> lines = [.. first, .. second];
			if (lines.Count > MostLines)
			{
				marks.Add(MarkOf(id.Length > 0 && message.Length > 0 ? new FrameNote(message, id) : new FrameNote(id + message)));
				return null;
			}

			return lines.Count == 0 ? null : new Part(PartKind.Label, lines, WidthOf(lines, LabelFont(_family)), lines.Count * LabelLine)
			{
				Split = isQuiet ? 0 : first.Count > 0 ? first.Count : int.MaxValue,
			};
		}

		private Part MarkOf(FrameNote note)
		{
			_marks.Add(note);
			return new Part(PartKind.Mark, [], NumberedMark.Width(_marks.Count, _family, _measurer), NumberedMark.Height) { Number = _marks.Count };
		}

		/// <summary>Adds each note to <paramref name="cards"/>, or its number to <paramref name="marks"/> when it is long or others took the room.</summary>
		private void AddNotes(List<FrameNote> notes, double upright, List<Part> marks, List<Part> cards)
		{
			var used = 0;
			foreach (var note in notes)
			{
				var most = (_upright ? upright : WidestLabel) - (2 * CardPaddingX);
				var narrowest = _upright ? most : NarrowestLabel;
				var (heading, text) = (new List<string>(), new List<string>());
				for (var width = narrowest; width <= most; width += LabelStep)
				{
					heading = Wrap(note.Heading ?? "", width, HeadingFont(_family));
					text = Wrap(note.Text, width, TextFont(_family));
					if (heading.Count + text.Count <= 2)
					{
						break;
					}
				}

				var count = heading.Count + text.Count;
				if (count == 0)
				{
					continue;
				}

				if (count > MostLines || used + count > MostNoteLines)
				{
					marks.Add(MarkOf(note));
					continue;
				}

				used += count;
				cards.Add(new Part(
					PartKind.Note,
					[.. heading, .. text],
					Math.Max(WidthOf(heading, HeadingFont(_family)), WidthOf(text, TextFont(_family))) + (2 * CardPaddingX),
					(count * TextLine) + (2 * CardPaddingY))
				{
					Split = heading.Count,
				});
			}
		}

		/// <summary>The length of a row, or <c>null</c> for an upright graph, which has one.</summary>
		private double? PageWidthOf() => _upright ? null : Math.Clamp(_conf.UseWidth ?? PageWidth, 1, 1e6) - (2 * FrameLayout.Margin);

		/// <summary>
		/// Gives a graph whose commits have dates its scale. At a small one, what stands in the short gaps makes them as long as
		/// the long ones. At a large one the long gaps are broken and the others empty.
		/// </summary>
		private void SetScale(double? page)
		{
			if (_history.Times is not { } times)
			{
				return;
			}

			PlaceRanks(double.PositiveInfinity);
			var needed = new List<double>();
			var (gaps, scales) = (new List<(double Time, double Needed)>(), new List<double>());
			for (var rank = 1; rank < _history.Ranks; rank++)
			{
				var (time, length) = (times[rank] - times[rank - 1], _at[rank] - _at[rank - 1]);
				needed.Add(length);
				if (time > 0)
				{
					gaps.Add((time, length));
				}
			}

			if (gaps.Count == 0)
			{
				return;
			}

			needed.Sort(static (a, b) => a.CompareTo(b));
			_longest = Math.Min(LongestGap * needed[needed.Count / 2], Math.Max(2 * LeastStep, (page ?? double.PositiveInfinity) / 2));
			foreach (var (time, length) in gaps)
			{
				scales.Add(length / time);
				scales.Add(_longest / time);
			}

			scales.Sort(static (a, b) => a.CompareTo(b));
			var least = double.PositiveInfinity;
			var tries = Math.Min(MostScales, scales.Count);
			for (var i = 0; i < tries; i++)
			{
				_checkpoint.Check();
				var scale = scales[i * (scales.Count - 1) / (tries - 1)];
				var cost = 0.0;
				foreach (var (time, length) in gaps)
				{
					var stretch = JsMath.Log(length / (time * scale));
					cost += IsLong(time * scale) ? BreakCost : stretch > 0 ? stretch : -stretch * LengthCost;
				}

				if (cost < least)
				{
					(_scale, least) = (scale, cost);
				}
			}
		}

		/// <summary>The time from the rank before to <paramref name="rank"/> as a length along the lanes.</summary>
		private double TimeBefore(int rank) => _scale > 0 && rank > 0 ? (_history.Times![rank] - _history.Times[rank - 1]) * _scale : 0;

		private bool IsBroken(int rank) => IsLong(TimeBefore(rank));

		private bool IsLong(double length) => length > _longest + 0.01;

		private List<string> BreakWords(int rank) => [GitMoment.Between(_history.Times![rank - 1], _history.Times[rank])];

		/// <summary>Breaks the ranks into rows of about the same length, as few as fit.</summary>
		private void PlaceRows(double? page)
		{
			PlaceRanks(double.PositiveInfinity);
			if (page is not { } most || _rows[0].Length <= most * (_conf.UseWidth is null ? OneRowRatio : 1))
			{
				return;
			}

			PlaceRanks(most);
			var count = _rows.Count;
			var (least, width) = (most / 2, most);
			for (var i = 0; i < 6 && count > 1; i++)
			{
				var middle = (least + width) / 2;
				PlaceRanks(middle);
				var longest = 0.0;
				foreach (var row in _rows)
				{
					longest = Math.Max(longest, row.Length);
				}

				(least, width) = _rows.Count == count && longest <= most ? (least, middle) : (middle, width);
			}

			PlaceRanks(width);
		}

		private void PlaceRanks(double most)
		{
			_rows.Clear();
			StartRow(0);
			for (var rank = 0; rank < _history.Ranks; rank++)
			{
				_checkpoint.Check();
				var before = (Over: (double[])_over.Clone(), Under: (double[])_under.Clone(), Floor: _floor, Crossed: _crossed, Last: _last, Since: _since, Head: _head);
				var length = _rows[^1].Length;
				PlaceRank(rank);
				if (_rows[^1].Length + OnwardRoom <= most || _rows[^1].Start == rank)
				{
					continue;
				}

				(_over, _under, _floor, _crossed, _last, _since, _head) = before;
				_rows[^1].Length = length + OnwardRoom;
				_rows[^1].End = rank - 1;

				// The time goes on over the end of the row.
				var since = _last - (_rows[^1].Length - OnwardWidth);
				StartRow(rank);
				_since = since;
				PlaceRank(rank);
			}

			_rows[^1].End = _history.Ranks - 1;
		}

		private void StartRow(int rank)
		{
			_rows.Add(new Row(rank));
			_over = new double[_history.Lanes];
			_under = new double[_history.Lanes];
			for (var i = 0; i < _history.Lanes; i++)
			{
				(_over[i], _under[i]) = (-Gap, -Gap);
			}

			(_floor, _crossed, _last, _since, _head) = (Bend, 0, double.NegativeInfinity, 0, -Gap);
			foreach (var branch in _history.Branches)
			{
				if (rank > 0 && branch.Lane >= 0 && GoesOn(branch, rank) && _names[branch.Index] is { } name)
				{
					_over[branch.Lane] = name.Width;
					Reached(_over[branch.Lane]);
				}
			}
		}

		/// <summary>Whether the lane of a branch goes from the rank before into <paramref name="rank"/>.</summary>
		private static bool GoesOn(GitHistoryBranch branch, int rank) => branch.Start < GitHistory.Before(rank) && branch.End >= GitHistory.Before(rank);

		private void Reached(double along) => _rows[^1].Length = Math.Max(_rows[^1].Length, along);

		private double AlongOf(Block block) => _upright ? block.Height : block.Width;

		private void PlaceRank(int rank)
		{
			_rowOf[rank] = _rows.Count - 1;
			var since = _since + Math.Min(TimeBefore(rank), IsBroken(rank) ? _longest / 2 : double.PositiveInfinity);
			if (IsBroken(rank))
			{
				PlaceBreak(rank, (_since + since) / 2);
			}

			var at = Math.Max(_floor, _crossed + Bend) + Reach;
			if (_rows[^1].Start == 0 && rank == 0)
			{
				at = Reach;
			}

			foreach (var branch in _roots[rank])
			{
				var start = rank == 0 ? 0 : _last + Reach + Gap;
				PlaceName(branch, start, 0);
				at = Math.Max(at, _startAt[branch.Index] + Reach);
			}

			// On a scale a merged branch lives until the merge, so its line comes in right before the commit and its label.
			var room = Bend + Reach;
			foreach (var commit in _ranks[rank])
			{
				room = Math.Max(room, Gap + (AlongOf(_blocks[commit.Index]) / 2));
			}

			var late = _scale > 0 ? since - room - (Gap * (_into[rank].Count - 1)) : double.NegativeInfinity;
			foreach (var link in _into[rank])
			{
				var (from, to) = (link.HasTrack ? link.Gap : link.Via.Lane, link.To.Branch.Lane);
				var isDown = link.HasTrack ? from <= to : from < to;
				var v = Math.Max(late, CrossingAt(from, to, link.HasTrack, false, isDown));
				if (!link.HasTrack && link.Via.Commits.Count == 0)
				{
					v = Math.Max(v, _startAt[link.Via.Index] + (2 * Bend));
				}

				_enters[link] = v;
				Cross(from, to, link.HasTrack, false, isDown, v);
				at = Math.Max(at, v + Bend + Reach);
			}

			at = Math.Max(at, Math.Max(since, _last + LeastStep));
			foreach (var commit in _ranks[rank])
			{
				if (_blocks[commit.Index] is { Width: > 0 } block)
				{
					at = Math.Max(at, _under[commit.Branch.Lane] + Gap + (AlongOf(block) / 2));
				}
			}

			_at[rank] = at;
			(_last, _since) = (at, at);
			_floor = at + Reach + Bend;
			Reached(at + Reach);
			foreach (var commit in _ranks[rank])
			{
				if (_blocks[commit.Index] is { Width: > 0 } block)
				{
					_under[commit.Branch.Lane] = at + (AlongOf(block) / 2);
					Reached(_under[commit.Branch.Lane]);
				}
			}

			foreach (var branch in _forks[rank])
			{
				var (from, to) = (branch.From!.Lane, branch.Lane);
				var v = CrossingAt(from, to, false, false, from < to);
				Cross(from, to, false, false, from < to, v);
				_startAt[branch.Index] = v;
				PlaceName(branch, v, v);
				Reached(v + Bend);
			}

			EndLines();
			foreach (var link in _out[rank])
			{
				var (from, to) = (link.From.Branch.Lane, link.HasTrack ? link.Gap : link.To.Branch.Lane);
				var isDown = from < to;
				var v = CrossingAt(from, to, false, link.HasTrack, isDown);
				Cross(from, to, false, link.HasTrack, isDown, v);
				_leaves[link] = v;
				Reached(v + Bend);
			}

			EndLines();
		}

		/// <summary>Keeps the lines that come next after the ones there are, because one may start on a lane that another leads to.</summary>
		private void EndLines() => _floor = Math.Max(_floor, _crossed + Gap);

		/// <summary>
		/// Places the break before a rank through every lane, at <paramref name="middle"/> or after what stands there. Its words
		/// stand before the first lane.
		/// </summary>
		private void PlaceBreak(int rank, double middle)
		{
			var words = _upright ? TextLine / 2 : WidthOf(BreakWords(rank), TextFont(_family)) / 2;
			var at = Math.Max(middle, Math.Max(Math.Max(_floor, _crossed + Bend) + BreakReach, _head + Gap + words));
			for (var lane = 0; lane < _history.Lanes; lane++)
			{
				at = Math.Max(at, Math.Max(_over[lane], _under[lane]) + Gap + BreakReach);
			}

			for (var lane = 0; lane < _history.Lanes; lane++)
			{
				(_over[lane], _under[lane]) = (at + BreakReach, at + BreakReach);
			}

			_breakAt[rank] = at;
			(_floor, _crossed, _head) = (at + BreakReach + Bend, at + BreakReach, at + words);
			Reached(at + Math.Max(words, BreakReach));
		}

		/// <summary>Places the start of a branch and its name, after <paramref name="line"/>, the line that leads to it.</summary>
		private void PlaceName(GitHistoryBranch branch, double start, double line)
		{
			var (width, height) = (_headers[branch.Index].Width, _headers[branch.Index].Height);
			_startRow[branch.Index] = _rows.Count - 1;
			var isForked = branch.From is not null;
			var at = isForked ? line + 6 : start;
			if (_upright)
			{
				at = Math.Max(at, _under[branch.Lane] + Gap);
				_under[branch.Lane] = width > 0 ? at + height : _under[branch.Lane];
			}
			else
			{
				at = Math.Max(at, _over[branch.Lane] + Gap);
				_over[branch.Lane] = width > 0 ? at + width : _over[branch.Lane];
			}

			_nameAt[branch.Index] = at;
			_startAt[branch.Index] = isForked ? line : at;
			Reached(at + Math.Max(_upright ? height : width, Bend + Gap));
		}

		/// <summary>The first place along the row where a line from one lane, or track, to another crosses nothing.</summary>
		private double CrossingAt(int from, int to, bool fromTrack, bool toTrack, bool isDown)
		{
			var at = _floor;
			EachStrip(from, to, fromTrack, toTrack, isDown, (strip, lane) => at = Math.Max(at, strip[lane] + Gap));
			return at;
		}

		private void Cross(int from, int to, bool fromTrack, bool toTrack, bool isDown, double at)
		{
			EachStrip(from, to, fromTrack, toTrack, isDown, (strip, lane) => strip[lane] = at);
			_crossed = Math.Max(_crossed, at);
		}

		/// <summary>Gives the strips that a line crosses. A track of the gap <c>n</c> is over the lane <c>n</c>.</summary>
		private void EachStrip(int from, int to, bool fromTrack, bool toTrack, bool isDown, Action<double[], int> visit)
		{
			var (upper, lower) = isDown ? (from, to) : (to, from);
			var (upperTrack, lowerTrack) = isDown ? (fromTrack, toTrack) : (toTrack, fromTrack);
			if (!upperTrack)
			{
				visit(_under, upper);
			}

			for (var lane = upperTrack ? upper : upper + 1; lane < lower; lane++)
			{
				visit(_over, lane);
				visit(_under, lane);
			}

			if (!lowerTrack)
			{
				visit(_over, lower);
			}
		}

		/// <summary>Places the lanes that a row uses across it, with the tracks of its links between them.</summary>
		private void PlaceAcross(Row row)
		{
			var lanes = _history.Lanes;
			var over = new double[lanes];
			var under = new double[lanes];
			var used = new bool[lanes];
			var tracks = new int[lanes + 1];
			foreach (var branch in _history.Branches)
			{
				if (branch.Lane < 0 || branch.Start > GitHistory.After(row.End) || branch.End < GitHistory.Before(row.Start))
				{
					continue;
				}

				var lane = branch.Lane;
				used[lane] = true;
				(over[lane], under[lane]) = (Math.Max(over[lane], Reach), Math.Max(under[lane], Reach));
				var (width, height) = _startRow[branch.Index] == _rowOf[row.Start]
					? (_headers[branch.Index].Width, _headers[branch.Index].Height)
					: (_names[branch.Index]?.Width ?? 0, _names[branch.Index]?.Height ?? 0);
				if (width > 0 && _upright)
				{
					under[lane] = Math.Max(under[lane], Reach + BesideGap + width);
				}
				else if (width > 0)
				{
					over[lane] = Math.Max(over[lane], NameLift + height);
				}
			}

			for (var i = 0; i < _history.Commits.Count; i++)
			{
				var commit = _history.Commits[i];
				if (commit.Rank >= row.Start && commit.Rank <= row.End && _blocks[i].Width > 0)
				{
					under[commit.Branch.Lane] = Math.Max(under[commit.Branch.Lane], Reach + (_upright ? BesideGap + _blocks[i].Width : SignGap + _blocks[i].Height));
				}
			}

			foreach (var link in _history.Links)
			{
				if (link.HasTrack && link.From.Rank <= row.End && link.To.Rank >= row.Start)
				{
					tracks[link.Gap] = Math.Max(tracks[link.Gap], link.Track + 1);
				}
			}

			for (var rank = row.Start; rank <= row.End; rank++)
			{
				if (IsBroken(rank))
				{
					row.Head = Math.Max(row.Head, _upright ? WidthOf(BreakWords(rank), TextFont(_family)) + SignGap : BreakRoom);
				}
			}

			var y = row.Head;
			for (var lane = 0; lane <= lanes; lane++)
			{
				if (tracks[lane] > 0)
				{
					y += 1;
					row.Tracks.Add(y);
					y += tracks[lane] * TrackWidth;
				}
				else
				{
					row.Tracks.Add(y);
				}

				if (lane < lanes)
				{
					row.Lines.Add(y + over[lane]);
					y += used[lane] ? over[lane] + under[lane] + LaneGap : 0;
				}
			}

			row.Depth = Math.Max(0, y - LaneGap);
			if (tracks[lanes] > 0)
			{
				row.Depth = y;
			}
		}

		private void Draw(GitLaneDrawing drawing, double left, double top)
		{
			var tops = new List<double>();
			var length = 0.0;
			foreach (var row in _rows)
			{
				tops.Add(top);
				top += _upright ? 0 : row.Depth + RowGap;
				length = Math.Max(length, row.Length);
			}

			double Across(int row, int lane, int track) => track < 0 ? _rows[row].Lines[lane] : _rows[row].Tracks[lane] + (track * TrackWidth);

			(double X, double Y) Point(int row, double along, double across) => _direction switch
			{
				GitDirection.LR => (left + along, tops[row] + across),
				GitDirection.TB => (left + across, tops[row] + along),
				_ => (left + across, tops[row] + length - along),
			};

			var onward = new HashSet<(int Row, int Lane, int Track)>();

			void Line(GitLinkKind kind, string owner, bool isStart, string color, List<Stop> stops)
			{
				var points = new List<(double X, double Y)>();
				var path = new GitPath(kind, owner, isStart, [points], color);
				for (var i = 0; i < stops.Count; i++)
				{
					var stop = stops[i];
					if (i > 0 && stop.Row > stops[i - 1].Row)
					{
						for (var row = stops[i - 1].Row; row < stop.Row; row++)
						{
							var end = Point(row, _rows[row].Length - OnwardWidth, Across(row, stop.Lane, stop.Track));
							points.Add(end);
							path.Onward.Add((end.X, end.Y, !onward.Add((row, stop.Lane, stop.Track))));
							points = [Point(row + 1, 0, Across(row + 1, stop.Lane, stop.Track))];
							path.Runs.Add(points);
						}
					}

					points.Add(Point(stop.Row, stop.Along, Across(stop.Row, stop.Lane, stop.Track)));
				}

				drawing.Paths.Add(path);
			}

			Stop Dot(GitHistoryCommit commit) => new(_rowOf[commit.Rank], _at[commit.Rank], commit.Branch.Lane);

			// The lines on the lanes go last, over the start of a branch and the end of a merge.
			foreach (var kind in (ReadOnlySpan<GitLinkKind>)[GitLinkKind.CherryPick, GitLinkKind.Merge, GitLinkKind.Fork, GitLinkKind.Lane])
			{
				foreach (var link in _history.Links)
				{
					if (link.Kind != kind)
					{
						continue;
					}

					_checkpoint.Check();
					var (from, to) = (Dot(link.From), Dot(link.To));
					var stops = new List<Stop> { from };
					if (link.HasTrack)
					{
						stops.Add(new(from.Row, _leaves[link], from.Lane));
						stops.Add(new(from.Row, _leaves[link], link.Gap, link.Track));
						stops.Add(new(to.Row, _enters[link], link.Gap, link.Track));
						stops.Add(new(to.Row, _enters[link], to.Lane));
					}
					else if (kind == GitLinkKind.CherryPick)
					{
						stops.Add(new(from.Row, _leaves[link], from.Lane));
						stops.Add(new(from.Row, _leaves[link], to.Lane));
					}
					else if (kind != GitLinkKind.Lane)
					{
						var lane = link.Via.Lane;
						if (lane != from.Lane)
						{
							var row = _rowOf[link.Via.FromRank];
							stops.Add(new(row, _startAt[link.Via.Index], from.Lane));
							stops.Add(new(row, _startAt[link.Via.Index], lane));
						}

						if (kind == GitLinkKind.Merge)
						{
							stops.Add(new(to.Row, _enters[link], lane));
							stops.Add(new(to.Row, _enters[link], to.Lane));
						}
					}

					stops.Add(to);
					Line(kind, GitAnimation.ArrowId(link.From.Data.DrawnId, link.To.Data.DrawnId), false, _colors.Of(link.Via).Line, stops);
				}
			}

			for (var rank = 1; rank < _history.Ranks; rank++)
			{
				if (!IsBroken(rank))
				{
					continue;
				}

				var row = _rowOf[rank];
				var (from, to) = (Point(row, _breakAt[rank], _rows[row].Head), Point(row, _breakAt[rank], _rows[row].Depth));
				var words = BreakWords(rank);
				drawing.Breaks.Add(new GitBreak(_ranks[rank][0].Data.DrawnId, from, to, _upright
					? new GitText(GitTextKind.Break, words, from.X - SignGap - (WidthOf(words, TextFont(_family)) / 2), from.Y, true)
					: new GitText(GitTextKind.Break, words, from.X, from.Y - 2 - (TextLine / 2), true)));
			}

			var lanes = new GitLane?[_history.Branches.Count];
			foreach (var branch in _history.Branches)
			{
				if (branch.Lane < 0)
				{
					continue;
				}

				DrawStart(branch, Line);
				lanes[branch.Index] = LaneOf(branch, (row, along, across) => Point(row, along, across));
				drawing.Lanes.Add(lanes[branch.Index]!);
			}

			for (var i = 0; i < _history.Commits.Count; i++)
			{
				var commit = _history.Commits[i];
				var row = _rowOf[commit.Rank];
				var (x, y) = Point(row, _at[commit.Rank], _rows[row].Lines[commit.Branch.Lane]);
				var dot = new GitDot(commit.Data.DrawnId, SignOf(commit.Data), x, y, _colors.Of(commit.Branch).Line);
				drawing.Dots.Add(dot);
				lanes[commit.Branch.Index]?.Dots.Add(dot);
				var block = _blocks[i];
				var (blockLeft, blockTop) = _upright ? (x + Reach + BesideGap, y - (block.Height / 2)) : (x - (block.Width / 2), y + Reach + SignGap);
				DrawBlock(dot.Parts, block, blockLeft, blockTop, commit.Branch);
			}
		}

		/// <summary>The line of a branch from its name to its first commit, or under the name of a branch without one.</summary>
		private void DrawStart(GitHistoryBranch branch, Action<GitLinkKind, string, bool, string, List<Stop>> draw)
		{
			var start = _startAt[branch.Index];
			var stops = new List<Stop>();
			var row = _rowOf[branch.From is null ? (branch.Commits.Count > 0 ? branch.Commits[0].Rank : 0) : branch.FromRank];
			if (branch.From is null)
			{
				stops.Add(new(row, start, branch.Lane));
				if (branch.Commits.Count > 0)
				{
					var first = _at[branch.Commits[0].Rank];
					if (first - start < LeastStart)
					{
						return;
					}

					stops.Add(new(row, first, branch.Lane));
				}
			}
			else if (branch.Commits.Count == 0 && branch.End == branch.Start)
			{
				stops.Add(new(row, _at[branch.FromRank], branch.From.Lane));
				stops.Add(new(row, start, branch.From.Lane));
				stops.Add(new(row, start, branch.Lane));
			}
			else
			{
				return;
			}

			if (branch.Commits.Count == 0)
			{
				var length = _names[branch.Index] is { } name ? _upright ? name.Height : name.Width : 0;
				stops.Add(new(row, Math.Max(start + Bend + Gap, _nameAt[branch.Index] + length), branch.Lane));
			}

			draw(branch.Commits.Count == 0 || branch.From is not null ? GitLinkKind.Fork : GitLinkKind.Lane, branch.Commits.Count > 0 ? branch.Commits[0].Data.DrawnId : GitAnimation.BranchId(branch.Name), true, _colors.Of(branch).Line, stops);
		}

		/// <summary>Draws what stands at the start of a branch, and its name again in every row its lane goes on in.</summary>
		private GitLane LaneOf(GitHistoryBranch branch, Func<int, double, double, (double X, double Y)> point)
		{
			var lane = new GitLane(GitAnimation.BranchId(branch.Name), LineOf(branch, point));
			var first = _startRow[branch.Index];
			for (var row = first; row < _rows.Count; row++)
			{
				if (row > first && !GoesOn(branch, _rows[row].Start))
				{
					break;
				}

				var header = _headers[branch.Index];
				var along = row > first ? 0 : _nameAt[branch.Index];
				var line = _rows[row].Lines[branch.Lane];
				if (row > first)
				{
					if (_names[branch.Index] is { } name)
					{
						var (left, bottom) = point(row, along, line - NameLift);
						lane.Later.Add(new GitName(name.Lines, new ShapeBounds(left, bottom - name.Height, left + name.Width, bottom), _colors.Of(branch)));
					}

					continue;
				}

				if (_upright)
				{
					var (x, y) = point(row, along + (header.Height / 2), line + Reach + BesideGap);
					DrawBlock(lane.Parts, header, x, y - (header.Height / 2), branch);
				}
				else
				{
					var (x, y) = point(row, along, line - NameLift);
					DrawBlock(lane.Parts, header, x, y - header.Height, branch);
				}
			}

			return lane;
		}

		/// <summary>The box of the line of a lane, from the start of its branch to its last commit or its merge.</summary>
		private ShapeBounds LineOf(GitHistoryBranch branch, Func<int, double, double, (double X, double Y)> point)
		{
			var box = ShapeBounds.None;
			var first = _startRow[branch.Index];
			for (var row = first; row < _rows.Count && (row == first || GoesOn(branch, _rows[row].Start)); row++)
			{
				var end = branch.End > GitHistory.After(_rows[row].End) ? _rows[row].Length : _at[Math.Clamp(branch.End / 3, _rows[row].Start, _rows[row].End)];
				foreach (var along in (ReadOnlySpan<double>)[row == first ? _startAt[branch.Index] : 0, end])
				{
					var (x, y) = point(row, along, _rows[row].Lines[branch.Lane]);
					box = box.Add(x, y);
				}
			}

			return box;
		}

		private void DrawBlock(GitParts drawing, Block block, double left, double top, GitHistoryBranch branch)
		{
			foreach (var part in block.Parts)
			{
				DrawPart(drawing, part, left + part.X, top + part.Y, branch);
			}
		}

		private void DrawPart(GitParts drawing, Part part, double left, double top, GitHistoryBranch branch)
		{
			var box = new ShapeBounds(left, top, left + part.Width, top + part.Height);
			var middle = top + (part.Height / 2);
			drawing.Boxes.Add(box);
			switch (part.Kind)
			{
				case PartKind.Name:
					drawing.Name = new GitName(part.Lines, box, _colors.Of(branch));
					break;
				case PartKind.Mark:
					drawing.Marks.Add((part.Number, left + (part.Width / 2), middle));
					break;
				case PartKind.Chip:
					drawing.Chips.Add(new GitChip(part.Lines, box));
					break;
				case PartKind.Note:
					drawing.Cards.Add(new GitCard(part.Lines[..part.Split], part.Lines[part.Split..], box));
					break;
				case PartKind.About:
					drawing.Texts.Add(new GitText(GitTextKind.About, part.Lines, left, middle, false));
					break;
				default:
					var kind = part.Kind == PartKind.Date ? GitTextKind.Date : GitTextKind.Label;
					drawing.Texts.Add(new GitText(kind, part.Lines, _upright ? left : left + (part.Width / 2), middle, !_upright) { QuietFrom = part.Split });
					break;
			}
		}

		private static GitSign SignOf(GitDataCommit commit) => commit.CustomType switch
		{
			GitCommitType.Highlight => GitSign.HighlightMerge,
			GitCommitType.Reverse => GitSign.Reverse,
			_ => commit.Kind switch
			{
				GitCommitKind.Merge => GitSign.Merge,
				GitCommitKind.CherryPick => GitSign.CherryPick,
				GitCommitKind.Highlight => GitSign.Highlight,
				GitCommitKind.Reverse => GitSign.Reverse,
				_ => GitSign.Commit,
			},
		};

		private List<LegendEntry> Legend()
		{
			var used = new HashSet<GitSign>();
			foreach (var commit in _history.Commits)
			{
				used.Add(SignOf(commit.Data));
			}

			var legend = new List<LegendEntry>();
			(GitSign Sign, string Text)[] entries =
			[
				(GitSign.Merge, "Merge"),
				(GitSign.CherryPick, "Cherry-pick"),
				(GitSign.Highlight, "Highlight"),
				(GitSign.HighlightMerge, "Highlighted merge"),
				(GitSign.Reverse, "Reverse"),
			];
			foreach (var (sign, text) in entries)
			{
				if (used.Contains(sign))
				{
					legend.Add(LegendEntry.Drawing(text, 2 * Reach, (svg, x, middle) =>
						GitEnhancedRenderer.WriteSign(svg, sign, x + Reach, middle, _colors.Quiet, _colors.Background)));
				}
			}

			return legend;
		}
	}
}
