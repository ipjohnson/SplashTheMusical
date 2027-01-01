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

	/// <summary>The lines of a label that stands in the graph, at most. A longer one stands under it.</summary>
	private const int MostLines = 4;

	/// <summary>The widths a label from left to right takes, the first that gives it two lines at most.</summary>
	private const double NarrowestLabel = 84;
	private const double WidestLabel = 156;
	private const double LabelStep = 24;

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

	public const double LabelLine = 15;

	public const double ChipLine = 14;

	/// <summary>The label and the tags of a commit, from the top left of their block.</summary>
	private sealed class Block
	{
		public List<string> Lines { get; set; } = [];

		public int QuietFrom { get; set; }

		/// <summary>The middle of the label, or its left from top to bottom, and its middle height.</summary>
		public (double X, double Y) Label { get; set; }

		public int? Mark { get; set; }

		public (double X, double Y) MarkAt { get; set; }

		public List<(List<string> Lines, ShapeBounds Box)> Chips { get; } = [];

		public double Width { get; set; }

		public double Height { get; set; }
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
		private readonly List<(List<string> Lines, double Width, double Height)> _names = [];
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

		public Step(GitDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_conf = context.Config.GitGraph;
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_family = Mermaid.FontFamily(context.Config);
			_colors = Colors(context);
			_direction = document.Direction ?? GitDirection.LR;
			_upright = _direction != GitDirection.LR;
			_hasNames = _conf.ShowBranches ?? true;
			_history = GitHistory.Of(document, _conf, _checkpoint);
			_blocks = new Block[_history.Commits.Count];
			var ranks = _history.Ranks;
			(_ranks, _roots, _forks) = (new List<GitHistoryCommit>[ranks], new List<GitHistoryBranch>[ranks], new List<GitHistoryBranch>[ranks]);
			(_into, _out) = (new List<GitLink>[ranks], new List<GitLink>[ranks]);
			(_at, _rowOf) = (new double[ranks], new int[ranks]);
			(_startAt, _nameAt) = (new double[_history.Branches.Count], new double[_history.Branches.Count]);
			for (var i = 0; i < ranks; i++)
			{
				(_ranks[i], _roots[i], _forks[i], _into[i], _out[i]) = ([], [], [], [], []);
			}
		}

		public GitLayout Run()
		{
			ReadHistory();
			PlaceRows(PageWidthOf());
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
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title, Legend(), _marks, []);
			var frame = FrameLayout.Of(words, width, height, _colors.Tones, _family, _measurer, _checkpoint);
			var margin = 0.0;
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, width + (2 * margin), height + (2 * margin), _colors.Tones, _family, _measurer, _checkpoint);
			}

			var drawing = new GitLaneDrawing(frame, _colors, Math.Min(_context.Look.CornerRadius ?? 4, 10));
			Draw(drawing, frame.PictureX + margin, frame.PictureY + margin);
			return new GitLayout(frame.Width, _conf.UseMaxWidth ?? true ? null : frame.Height, new SvgViewBox(0, 0, frame.Width, frame.Height)) { Enhanced = drawing };
		}

		private static GitColors Colors(DiagramRenderContext context)
		{
			var tones = DiagramTones.Of(context);
			var background = AnimationRoles.Opaque(AnimationRoles.Variable(context.Config.ThemeVariables, "background"), SchemeColor.White);
			var ink = SchemeColor.FromKhroma(tones[DiagramTone.Plain].Text);
			var branches = new List<GitBranchPaint>();
			foreach (var series in tones.Series)
			{
				var color = SchemeColor.FromKhroma(series);
				var fill = SchemeColor.Mix(color, background, 0.16);
				branches.Add(new GitBranchPaint(series, fill.Hex, SchemeColor.Readable(color, [fill, background], DiagramTones.TextContrast).Hex));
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
				var lines = _hasNames ? Wrap(XyChartText.ShownOf(branch.Name), _upright ? upright - (2 * NamePaddingX) : WidestName, NameFont(_family)) : [];
				_names.Add((
					lines,
					lines.Count == 0 ? 0 : Math.Ceiling(WrappedText.Widest(lines, NameFont(_family), _measurer)) + (2 * NamePaddingX),
					lines.Count == 0 ? 0 : (lines.Count * LabelLine) + (2 * NamePaddingY)));
				if (branch.Lane < 0)
				{
					continue;
				}

				if (branch.From is null)
				{
					_roots[branch.Commits.Count > 0 ? branch.Commits[0].Rank : 0].Add(branch);
				}
				else
				{
					_forks[branch.FromRank].Add(branch);
				}
			}

			for (var i = 0; i < _history.Commits.Count; i++)
			{
				_checkpoint.Check();
				var commit = _history.Commits[i];
				_ranks[commit.Rank].Add(commit);
				_blocks[i] = BlockOf(commit, upright);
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

		/// <summary>
		/// The label and the tags of a commit. A generated id says nothing to a reader, so it is left out. The message, which
		/// mermaid.js does not draw, stands under the id.
		/// </summary>
		private Block BlockOf(GitHistoryCommit commit, double upright)
		{
			var block = new Block();
			var data = commit.Data;
			if (commit.Picked is { } picked)
			{
				var parent = picked.Parent is { } of ? ", parent " + XyChartText.ShownOf(of) : "";
				SetLabel(block, "", $"from {XyChartText.ShownOf(picked.Id)}{parent}", upright);
				block.QuietFrom = 0;
			}
			else if (_conf.ShowCommitLabel ?? true)
			{
				var id = data.Id is { } own ? XyChartText.ShownOf(own).Trim() : "";
				var message = data.Message is { } text ? XyChartText.ShownOf(text).Trim() : "";
				SetLabel(block, id, id == message ? "" : message, upright);
			}

			var chips = new List<(List<string> Lines, double Width, double Height)>();
			foreach (var tag in data.Tags)
			{
				if (commit.Picked is not null)
				{
					break;
				}

				var lines = Wrap(XyChartText.ShownOf(tag), _upright ? upright - ChipHole - (2 * ChipPadding) : WidestLabel, ChipFont(_family));
				if (lines.Count > 0)
				{
					chips.Add((lines, Math.Ceiling(WrappedText.Widest(lines, ChipFont(_family), _measurer)) + ChipHole + (2 * ChipPadding), (lines.Count * ChipLine) + (2 * ChipPaddingY)));
				}
			}

			Arrange(block, chips, upright);
			return block;
		}

		private void SetLabel(Block block, string id, string message, double upright)
		{
			if (id.Length + message.Length == 0)
			{
				return;
			}

			var widest = Math.Max(WidestWordOf(id), WidestWordOf(message));
			var most = _upright ? upright : WidestLabel;
			for (var width = _upright ? upright : NarrowestLabel; width <= most; width += LabelStep)
			{
				if (widest > width && width < most)
				{
					continue;
				}

				var first = Wrap(id, Math.Max(width, widest), LabelFont(_family));
				var second = Wrap(message, Math.Max(width, widest), LabelFont(_family));
				block.QuietFrom = first.Count > 0 ? first.Count : int.MaxValue;
				block.Lines = [.. first, .. second];
				if (block.Lines.Count <= 2)
				{
					return;
				}
			}

			if (block.Lines.Count > MostLines)
			{
				_marks.Add(id.Length > 0 && message.Length > 0 ? new FrameNote(message, id) : new FrameNote(id + message));
				block.Lines = [];
				block.Mark = _marks.Count;
			}
		}

		/// <summary>Places the label and the tags: under each other, or in one line beside an upright lane where they fit.</summary>
		private void Arrange(Block block, List<(List<string> Lines, double Width, double Height)> chips, double upright)
		{
			var label = (Width: 0.0, Height: 0.0);
			if (block.Mark is { } number)
			{
				label = (NumberedMark.Width(number, _family, _measurer), NumberedMark.Height);
			}
			else if (block.Lines.Count > 0)
			{
				label = (Math.Ceiling(WrappedText.Widest(block.Lines, LabelFont(_family), _measurer)), block.Lines.Count * LabelLine);
			}

			var most = _upright ? upright : Math.Max(label.Width, 120);
			var all = label.Width;
			foreach (var chip in chips)
			{
				all += (all > 0 ? ChipGap : 0) + chip.Width;
			}

			// The rows of tags, where the label takes the start of the only one.
			var isOneLine = _upright && all <= most && label.Height <= NumberedMark.Height;
			var rows = new List<(int Start, int End, double Width, double Height)>();
			for (var i = 0; i < chips.Count; i++)
			{
				var chip = chips[i];
				if (rows.Count > 0 && (isOneLine || rows[^1].Width + ChipGap + chip.Width <= most))
				{
					var row = rows[^1];
					rows[^1] = (row.Start, i + 1, row.Width + ChipGap + chip.Width, Math.Max(row.Height, chip.Height));
				}
				else
				{
					rows.Add((i, i + 1, chip.Width, chip.Height));
				}
			}

			block.Width = label.Width;
			foreach (var row in rows)
			{
				block.Width = Math.Max(block.Width, row.Width);
			}

			if (isOneLine)
			{
				block.Width = all;
			}

			var line = isOneLine && rows.Count > 0 ? Math.Max(label.Height, rows[0].Height) : label.Height;
			block.Label = (_upright ? 0 : block.Width / 2, line / 2);
			block.MarkAt = (_upright ? label.Width / 2 : block.Width / 2, line / 2);
			var top = isOneLine || label.Height == 0 ? 0 : label.Height + ChipGap;
			block.Height = line;
			foreach (var row in rows)
			{
				var x = isOneLine ? (label.Width > 0 ? label.Width + ChipGap : 0) : _upright ? 0 : (block.Width - row.Width) / 2;
				for (var i = row.Start; i < row.End; i++)
				{
					var y = isOneLine ? (line - chips[i].Height) / 2 : top;
					block.Chips.Add((chips[i].Lines, new ShapeBounds(x, y, x + chips[i].Width, y + chips[i].Height)));
					x += chips[i].Width + ChipGap;
				}

				block.Height = Math.Max(block.Height, top + row.Height);
				top += row.Height + ChipGap;
			}
		}

		/// <summary>The length of a row, or <c>null</c> for an upright graph, which has one.</summary>
		private double? PageWidthOf() => _upright ? null : Math.Clamp(_conf.UseWidth ?? PageWidth, 1, 1e6) - (2 * FrameLayout.Margin);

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
				var before = (Over: (double[])_over.Clone(), Under: (double[])_under.Clone(), Floor: _floor, Crossed: _crossed, Last: _last, _rows[^1].Length);
				PlaceRank(rank);
				if (_rows[^1].Length + OnwardRoom <= most || _rows[^1].Start == rank)
				{
					continue;
				}

				(_over, _under, _floor, _crossed, _last, _rows[^1].Length) = before;
				_rows[^1].Length += OnwardRoom;
				_rows[^1].End = rank - 1;
				StartRow(rank);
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

			(_floor, _crossed, _last) = (Bend, 0, double.NegativeInfinity);
			foreach (var branch in _history.Branches)
			{
				if (rank > 0 && branch.Lane >= 0 && GoesOn(branch, rank) && _names[branch.Index].Width > 0)
				{
					_over[branch.Lane] = _names[branch.Index].Width;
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

			foreach (var link in _into[rank])
			{
				var (from, to) = (link.HasTrack ? link.Gap : link.Via.Lane, link.To.Branch.Lane);
				var isDown = link.HasTrack ? from <= to : from < to;
				var v = CrossingAt(from, to, link.HasTrack, false, isDown);
				if (!link.HasTrack && link.Via.Commits.Count == 0)
				{
					v = Math.Max(v, _startAt[link.Via.Index] + (2 * Bend));
				}

				_enters[link] = v;
				Cross(from, to, link.HasTrack, false, isDown, v);
				at = Math.Max(at, v + Bend + Reach);
			}

			at = Math.Max(at, _last + LeastStep);
			foreach (var commit in _ranks[rank])
			{
				if (_blocks[commit.Index] is { Width: > 0 } block)
				{
					at = Math.Max(at, _under[commit.Branch.Lane] + Gap + (AlongOf(block) / 2));
				}
			}

			_at[rank] = at;
			_last = at;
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

		/// <summary>Places the start of a branch and its name, after <paramref name="line"/>, the line that leads to it.</summary>
		private void PlaceName(GitHistoryBranch branch, double start, double line)
		{
			var (_, width, height) = _names[branch.Index];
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
				var (_, width, height) = _names[branch.Index];
				if (width > 0 && _upright)
				{
					under[lane] = Math.Max(under[lane], Reach + SignGap + width);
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
					under[commit.Branch.Lane] = Math.Max(under[commit.Branch.Lane], Reach + SignGap + (_upright ? _blocks[i].Width : _blocks[i].Height));
				}
			}

			foreach (var link in _history.Links)
			{
				if (link.HasTrack && link.From.Rank <= row.End && link.To.Rank >= row.Start)
				{
					tracks[link.Gap] = Math.Max(tracks[link.Gap], link.Track + 1);
				}
			}

			var y = 0.0;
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

			void Line(GitLinkKind kind, string? id, string color, List<Stop> stops)
			{
				var points = new List<(double X, double Y)>();
				for (var i = 0; i < stops.Count; i++)
				{
					var stop = stops[i];
					if (i > 0 && stop.Row > stops[i - 1].Row)
					{
						for (var row = stops[i - 1].Row; row < stop.Row; row++)
						{
							var end = Point(row, _rows[row].Length - OnwardWidth, Across(row, stop.Lane, stop.Track));
							points.Add(end);
							drawing.Paths.Add(new GitPath(kind, id, points, color));
							if (onward.Add((row, stop.Lane, stop.Track)))
							{
								drawing.Onward.Add((end.X, end.Y, color));
							}

							points = [Point(row + 1, 0, Across(row + 1, stop.Lane, stop.Track))];
						}
					}

					points.Add(Point(stop.Row, stop.Along, Across(stop.Row, stop.Lane, stop.Track)));
				}

				drawing.Paths.Add(new GitPath(kind, id, points, color));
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
					Line(kind, GitAnimation.ArrowId(link.From.Data.DrawnId, link.To.Data.DrawnId), _colors.Of(link.Via).Line, stops);
				}
			}

			foreach (var branch in _history.Branches)
			{
				if (branch.Lane < 0)
				{
					continue;
				}

				DrawStart(branch, Line);
				DrawNames(drawing, branch, (row, along, across) => Point(row, along, across));
			}

			for (var i = 0; i < _history.Commits.Count; i++)
			{
				var commit = _history.Commits[i];
				var row = _rowOf[commit.Rank];
				var (x, y) = Point(row, _at[commit.Rank], _rows[row].Lines[commit.Branch.Lane]);
				drawing.Dots.Add(new GitDot(commit.Data.DrawnId, SignOf(commit.Data), x, y, _colors.Of(commit.Branch).Line));
				DrawBlock(drawing, _blocks[i], x, y);
			}
		}

		/// <summary>The line of a branch from its name to its first commit, or under the name of a branch without one.</summary>
		private void DrawStart(GitHistoryBranch branch, Action<GitLinkKind, string?, string, List<Stop>> draw)
		{
			var (_, width, height) = _names[branch.Index];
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
				stops.Add(new(row, Math.Max(start + Bend + Gap, _nameAt[branch.Index] + (_upright ? height : width)), branch.Lane));
			}

			draw(branch.Commits.Count == 0 || branch.From is not null ? GitLinkKind.Fork : GitLinkKind.Lane, null, _colors.Of(branch).Line, stops);
		}

		private void DrawNames(GitLaneDrawing drawing, GitHistoryBranch branch, Func<int, double, double, (double X, double Y)> point)
		{
			var (lines, width, height) = _names[branch.Index];
			if (width == 0)
			{
				return;
			}

			var first = _rowOf[branch.From is null ? (branch.Commits.Count > 0 ? branch.Commits[0].Rank : 0) : branch.FromRank];
			for (var row = first; row < _rows.Count; row++)
			{
				if (row > first && !GoesOn(branch, _rows[row].Start))
				{
					break;
				}

				var along = row > first ? 0 : _nameAt[branch.Index];
				var line = _rows[row].Lines[branch.Lane];
				var (x, y) = _upright
					? point(row, along + (height / 2), line + Reach + SignGap + (width / 2))
					: point(row, along + (width / 2), line - NameLift - (height / 2));
				drawing.Names.Add(new GitName(
					GitAnimation.BranchId(branch.Name),
					lines,
					new ShapeBounds(x - (width / 2), y - (height / 2), x + (width / 2), y + (height / 2)),
					_colors.Of(branch)));
			}
		}

		private void DrawBlock(GitLaneDrawing drawing, Block block, double x, double y)
		{
			var (left, top) = _upright ? (x + Reach + SignGap, y - (block.Height / 2)) : (x - (block.Width / 2), y + Reach + SignGap);
			if (block.Mark is { } number)
			{
				drawing.Marks.Add((number, left + block.MarkAt.X, top + block.MarkAt.Y));
			}
			else if (block.Lines.Count > 0)
			{
				drawing.Labels.Add(new GitLabelText(block.Lines, block.QuietFrom, left + block.Label.X, top + block.Label.Y, !_upright));
			}

			foreach (var (lines, box) in block.Chips)
			{
				drawing.Chips.Add(new GitChip(lines, new ShapeBounds(left + box.MinX, top + box.MinY, left + box.MaxX, top + box.MaxY)));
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
