// Upstream: packages/mermaid/src/diagrams/git/gitGraphRenderer.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>gitGraphRenderer.ts</c>: <c>setBranchPosition</c>, the two passes of
/// <c>drawCommits</c> with <c>setParallelBTPos</c> and <c>calculatePosition</c>, <c>drawBranches</c>,
/// <c>drawArrows</c> with <c>findLane</c>, <c>drawCommitBullet</c>, <c>drawCommitLabel</c>, <c>drawCommitTags</c>,
/// <c>insertTitle</c> and the viewBox of <c>setupGraphViewbox</c>.
/// </summary>
/// <remarks>
/// <para>
/// The renderer keeps the positions of the commits between its two passes of <c>drawCommits</c>, and the lanes of
/// rerouted arrows across them all, so the step runs both passes. Its lookups of a commit's parents go through the
/// db's map, which holds the last commit of each id.
/// </para>
/// <para>
/// Each text is measured as Chromium's <c>getBBox</c> boxes it: the advance in 64ths of a pixel, the ascent and descent
/// rounded to whole pixels, and the ink of the glyphs. A branch is placed by its label measured without a weight, as
/// <c>draw</c> measures it in a <c>g.branch-label</c> that no rule styles, and its label is drawn at the size it has in
/// <c>g.branch-labelN</c>, which a redux theme makes bold.
/// </para>
/// <para>
/// Where the renderer throws, on a commit whose closest parent has no position yet in the bottom to top layout of
/// parallel commits, the step places the commit as if the parent were at 0.
/// </para>
/// </remarks>
internal static class GitLayoutStep
{
	private const double LayoutOffset = 10;
	private const double CommitStep = 40;
	private const double Px = 4;
	private const double Py = 2;
	private const int ThemeColorLimit = 8;
	private const double ReduxBranchLabelPaddingY = 12;
	private const double DefaultPos = 30;
	private const string DefaultFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	public static GitLayout Run(GitDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	/// <summary>Whether <paramref name="theme"/> is one of <c>REDUX_GEOMETRY_THEMES</c>.</summary>
	internal static bool IsRedux(string? theme) => theme is "redux" or "redux-dark" or "redux-color" or "redux-dark-color";

	/// <summary>Whether <paramref name="theme"/> is one of <c>COLOR_THEMES</c>.</summary>
	internal static bool IsColorTheme(string? theme) => theme is "redux-color" or "redux-dark-color";

	/// <summary>Whether <paramref name="theme"/> is one of <c>DARK_THEMES</c>.</summary>
	internal static bool IsDark(string? theme) => theme is "dark" or "redux-dark" or "redux-dark-color" or "neo-dark";

	/// <summary>
	/// <c>calcColorIndex</c> in JavaScript's numbers, where a remainder by 0 or by NaN is NaN, which the class names
	/// then carry as <c>NaN</c>.
	/// </summary>
	internal static double ColorIndex(double raw, double limit, bool avoidDefault) =>
		avoidDefault && raw > 0 ? ((raw - 1) % (limit - 1)) + 1 : raw % limit;

	/// <summary>A theme variable as JavaScript's <c>%</c> reads it: a number, a numeric string, or NaN.</summary>
	internal static double ThemeNumber(MermaidValue? value) => value switch
	{
		{ Kind: MermaidValueKind.Number } number => number.Number,
		{ Kind: MermaidValueKind.String } text when text.String.Trim().Length == 0 => 0,
		{ Kind: MermaidValueKind.String } text when double.TryParse(text.String.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) => parsed,
		{ Kind: MermaidValueKind.Boolean } flag => flag.Boolean ? 1 : 0,
		{ Kind: MermaidValueKind.Null } => 0,
		_ => double.NaN,
	};

	internal static MermaidValue? ThemeValue(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables.Entries.TryGetValue(name, out var value) ? value : null;

	internal static string? ThemeString(MermaidConfig config, string name)
	{
		var themed = ThemeValue(config, name);
		return themed switch
		{
			{ Kind: MermaidValueKind.String } value => value.String,
			{ Kind: MermaidValueKind.Number } value => JsNumber.ToString(value.Number),
			_ => null,
		};
	}

	/// <summary>A commit of the db's map while the renderer runs.</summary>
	private sealed class Commit(GitDataCommit data, int index)
	{
		public GitDataCommit Data { get; } = data;

		public int Index { get; } = index;
	}

	private sealed class Step
	{
		private readonly GitDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly MermaidConfig _config;
		private readonly GitGraphDiagramConfig _git;
		private readonly ITextMeasurer _measurer;
		private readonly GitData _data;
		private readonly GitDirection _dir;
		private readonly bool _vertical;
		private readonly bool _redux;
		private readonly bool _colorTheme;
		private readonly bool _dark;
		private readonly bool _parallel;
		private readonly FontSpec _font;
		private readonly Dictionary<string, (double Pos, int Index)> _branchPos = new(StringComparer.Ordinal);
		private readonly Dictionary<string, (double X, double Y)> _commitPos = new(StringComparer.Ordinal);
		private readonly Dictionary<string, Commit> _commits = new(StringComparer.Ordinal);
		private readonly List<Commit> _sorted = [];
		private readonly List<double> _lanes = [];
		private readonly List<GitCommitPart> _drawn = [];
		private double _maxPos;

		public Step(GitDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_config = context.Config;
			_git = _config.GitGraph;
			_measurer = context.TextMeasurer;
			_data = GitData.Build(document);
			_dir = document.Direction ?? GitDirection.LR;
			_vertical = _dir is GitDirection.TB or GitDirection.BT;
			var theme = _config.Theme;
			_redux = IsRedux(theme);
			_colorTheme = IsColorTheme(theme);
			_dark = IsDark(theme);
			_parallel = _git.ParallelCommits ?? false;
			var family = (ThemeString(_config, "fontFamily") ?? _config.FontFamily ?? DefaultFamily).TrimEnd(';');
			var size = CssPixels(ThemeString(_config, "fontSize")) ?? _config.FontSize ?? 16;
			_font = new FontSpec(family, size);
			for (var i = 0; i < _data.Commits.Count; i++)
			{
				var commit = new Commit(_data.Commits[i], i);
				_commits[commit.Data.DrawnId] = commit;
				_sorted.Add(commit);
			}
		}

		private bool Rotate => _git.RotateCommitLabel ?? false;

		public GitLayout Run()
		{
			var branches = Branches();
			var pos = 0.0;
			for (var index = 0; index < branches.Count; index++)
			{
				var name = branches[index];
				_context.Checkpoint.Check();
				var rows = Rows(name);
				var branchFont = _font with { Family = _config.FontFamily ?? _font.Family };
				var label = RowsBox(rows, branchFont);
				_branchPos[name] = (pos, index);
				pos += 50 + (Rotate ? 40 : 0) + (_vertical ? (label?.Width ?? 0) / 2 : 0);
			}

			Commits(false);
			var drawnBranches = (_git.ShowBranches ?? false) ? DrawBranches(branches) : [];
			var arrows = Arrows();
			Commits(true);

			var bounds = default(GitBounds);
			foreach (var branch in drawnBranches)
			{
				bounds.Add(branch.LineBox);
				bounds.Add(branch.LabelBox);
			}

			foreach (var arrow in arrows)
			{
				bounds.Add(arrow.Box);
			}

			foreach (var commit in _drawn)
			{
				foreach (var shape in commit.Bullet)
				{
					bounds.Add(shape.Box);
				}

				bounds.Add(commit.Label is null ? null : commit.Label.Box);
				foreach (var tag in commit.Tags)
				{
					bounds.Add(tag.Box);
					bounds.Add(tag.HoleBox);
				}
			}

			var title = Title(bounds.Box);
			bounds.Add(title is null ? null : title.Box);
			var box = bounds.Box ?? default;
			var padding = _git.DiagramPadding ?? 8;
			var width = box.Width + (padding * 2);
			var height = box.Height + (padding * 2);
			var useGradient = ThemeValue(_config, "useGradient") is { } gradient && PreambleParser.IsTruthy(gradient);
			return new GitLayout(width, (_git.UseMaxWidth ?? false) ? null : height, new SvgViewBox(box.X - padding, box.Y - padding, width, height))
			{
				Gradient = useGradient ? (ThemeString(_config, "gradientStart") ?? "undefined", ThemeString(_config, "gradientStop") ?? "undefined") : null,
				DropShadow = _config.Look == "neo" && _redux ? ThemeString(_config, "filterColor") ?? "undefined" : null,
				Branches = drawnBranches,
				Arrows = arrows,
				Commits = _drawn,
				Title = title,
			};
		}

		/// <summary><c>getBranchesAsObjArray</c>: the branches by their order, the main branch's from <c>mainBranchOrder</c>, in the order they were made where it ties.</summary>
		private List<string> Branches()
		{
			var mainOrder = _git.MainBranchOrder;
			var ordered = new List<(string Name, double Order, int Index)>(_data.Branches.Count);
			for (var i = 0; i < _data.Branches.Count; i++)
			{
				var b = _data.Branches[i];
				ordered.Add((b.Name, b.Order ?? mainOrder ?? double.Parse("0." + i.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture), i));
			}

			ordered.Sort((a, b) =>
			{
				var c = a.Order.CompareTo(b.Order);
				return c != 0 ? c : a.Index - b.Index;
			});
			var names = new List<string>(ordered.Count);
			foreach (var b in ordered)
			{
				names.Add(b.Name);
			}

			return names;
		}

		/// <summary>
		/// <c>drawCommits</c>: each commit in the order of its sequence number, or the reverse for <c>BT</c>, placed and,
		/// when <paramref name="draw"/>, drawn.
		/// </summary>
		private void Commits(bool draw)
		{
			var pos = _vertical ? DefaultPos : 0;
			var reverse = _dir == GitDirection.BT;
			if (reverse && _parallel)
			{
				ParallelBottomToTop(pos);
			}

			for (var i = 0; i < _sorted.Count; i++)
			{
				var commit = _sorted[reverse ? _sorted.Count - 1 - i : i];
				_context.Checkpoint.Check();
				if (_parallel)
				{
					pos = CalculatePosition(commit.Data);
				}

				var (x, y, posWithOffset) = CommitPosition(commit.Data, pos);
				if (draw)
				{
					DrawCommit(commit, x, y, posWithOffset, pos);
				}

				_commitPos[commit.Data.DrawnId] = _vertical ? (x, posWithOffset) : (posWithOffset, y);
				pos = _dir == GitDirection.BT && _parallel ? pos + CommitStep : pos + CommitStep + LayoutOffset;
				if (pos > _maxPos)
				{
					_maxPos = pos;
				}
			}
		}

		/// <summary><c>getCommitPosition</c>.</summary>
		private (double X, double Y, double PosWithOffset) CommitPosition(GitDataCommit commit, double pos)
		{
			var posWithOffset = _dir == GitDirection.BT && _parallel ? pos : pos + LayoutOffset;
			var branchY = _branchPos[commit.Branch].Pos;
			var x = _vertical ? branchY : posWithOffset;
			var y = _vertical ? posWithOffset : branchY + (_redux ? (ReduxBranchLabelPaddingY / 2) + 1 : -2);
			return (x, y, posWithOffset);
		}

		/// <summary><c>calculatePosition</c>.</summary>
		private double CalculatePosition(GitDataCommit commit)
		{
			if (commit.Parents.Count > 0)
			{
				if (ClosestParent(commit.Parents) is { } closest)
				{
					var parent = _commitPos.GetValueOrDefault(closest);
					return _dir switch
					{
						GitDirection.TB => parent.Y + CommitStep,
						GitDirection.BT => _commitPos.GetValueOrDefault(commit.DrawnId).Y - CommitStep,
						_ => parent.X + CommitStep,
					};
				}

				return 0;
			}

			return _dir switch
			{
				GitDirection.TB => DefaultPos,
				GitDirection.BT => _commitPos.GetValueOrDefault(commit.DrawnId).Y - CommitStep,
				_ => 0,
			};
		}

		/// <summary><c>findClosestParent</c>: the parent furthest along, or for <c>BT</c> the highest, with a position.</summary>
		private string? ClosestParent(IReadOnlyList<string> parents)
		{
			string? closest = null;
			var bottomToTop = _dir == GitDirection.BT;
			var target = bottomToTop ? double.PositiveInfinity : 0;
			foreach (var parent in parents)
			{
				if (!_commitPos.TryGetValue(parent, out var position))
				{
					continue;
				}

				var at = _vertical ? position.Y : position.X;
				if (bottomToTop ? at <= target : at >= target)
				{
					closest = parent;
					target = at;
				}
			}

			return closest;
		}

		/// <summary><c>setParallelBTPos</c>.</summary>
		private void ParallelBottomToTop(double defaultPos)
		{
			var curPos = defaultPos;
			var maxPosition = defaultPos;
			var roots = new List<GitDataCommit>();
			foreach (var entry in _sorted)
			{
				var commit = entry.Data;
				if (commit.Parents.Count > 0)
				{
					var closest = ClosestParent(commit.Parents);
					curPos = (closest is null ? 0 : _commitPos[closest].Y) + CommitStep;
					maxPosition = Math.Max(curPos, maxPosition);
				}
				else
				{
					roots.Add(commit);
				}

				_commitPos[commit.DrawnId] = (_branchPos[commit.Branch].Pos, curPos + LayoutOffset);
			}

			curPos = maxPosition;
			foreach (var root in roots)
			{
				_commitPos[root.DrawnId] = (_branchPos[root.Branch].Pos, curPos + defaultPos);
			}

			foreach (var entry in _sorted)
			{
				var commit = entry.Data;
				if (commit.Parents.Count == 0)
				{
					continue;
				}

				string? closest = null;
				var maxY = double.PositiveInfinity;
				foreach (var parent in commit.Parents)
				{
					var parentY = _commitPos.TryGetValue(parent, out var position) ? position.Y : double.NaN;
					if (parentY <= maxY)
					{
						closest = parent;
						maxY = parentY;
					}
				}

				curPos = (closest is null ? 0 : _commitPos[closest].Y) - CommitStep;
				if (curPos <= maxPosition)
				{
					maxPosition = curPos;
				}

				_commitPos[commit.DrawnId] = (_branchPos[commit.Branch].Pos, curPos - LayoutOffset);
			}
		}

		private void DrawCommit(Commit commit, double x, double y, double posWithOffset, double pos)
		{
			var data = commit.Data;
			var kind = data.CustomType switch
			{
				GitCommitType.Normal => GitCommitKind.Normal,
				GitCommitType.Reverse => GitCommitKind.Reverse,
				GitCommitType.Highlight => GitCommitKind.Highlight,
				_ => data.Kind,
			};
			var typeClass = kind switch
			{
				GitCommitKind.Reverse => "commit-reverse",
				GitCommitKind.Highlight => "commit-highlight",
				GitCommitKind.Merge => "commit-merge",
				GitCommitKind.CherryPick => "commit-cherry-pick",
				_ => "commit-normal",
			};
			var branchIndex = _branchPos[data.Branch].Index;
			_drawn.Add(new GitCommitPart
			{
				Index = commit.Index,
				Id = data.DrawnId,
				Color = JsNumber.ToString(ColorIndex(branchIndex, ThemeColorLimit, _colorTheme)),
				Bullet = Bullet(data.DrawnId, x, y, typeClass, branchIndex, kind),
				Label = Label(data, x, y, posWithOffset, pos),
				Tags = Tags(data, x, y, posWithOffset, pos),
			});
		}

		/// <summary><c>drawCommitBullet</c>.</summary>
		private List<GitShape> Bullet(string id, double x, double y, string typeClass, int branchIndex, GitCommitKind kind)
		{
			var color = JsNumber.ToString(ColorIndex(branchIndex, ThemeColorLimit, _colorTheme));
			var shapes = new List<GitShape>();
			if (kind == GitCommitKind.Highlight)
			{
				shapes.Add(new GitShape(GitShapeKind.Rect, $"commit {id} commit-highlight{color} {typeClass}-outer", x - 10 + (_redux ? 3 : 0), y - 10 + (_redux ? 3 : 0), _redux ? 14 : 20));
				shapes.Add(new GitShape(GitShapeKind.Rect, $"commit {id} commit{color} {typeClass}-inner", x - 6 + (_redux ? 2 : 0), y - 6 + (_redux ? 2 : 0), _redux ? 8 : 12));
			}
			else if (kind == GitCommitKind.CherryPick)
			{
				var cls = $"commit {id} {typeClass}";
				var paint = _dark ? "#000000" : "#fff";
				var small = _redux ? 2.5 : 2.75;
				shapes.Add(new GitShape(GitShapeKind.Circle, cls, x, y, _redux ? 7 : 10));
				shapes.Add(new GitShape(GitShapeKind.Circle, cls, x - 3, y + 2, small) { Paint = paint });
				shapes.Add(new GitShape(GitShapeKind.Circle, cls, x + 3, y + 2, small) { Paint = paint });
				shapes.Add(new GitShape(GitShapeKind.Line, cls, x + 3, y + 1, 0, x, y - 5) { Paint = paint });
				shapes.Add(new GitShape(GitShapeKind.Line, cls, x - 3, y + 1, 0, x, y - 5) { Paint = paint });
			}
			else
			{
				shapes.Add(new GitShape(GitShapeKind.Circle, $"commit {id} commit{color}", x, y, _redux ? 7 : 10));
				if (kind == GitCommitKind.Merge)
				{
					shapes.Add(new GitShape(GitShapeKind.Circle, $"commit {typeClass} {id} commit{color}", x, y, _redux ? 5 : 6));
				}

				if (kind == GitCommitKind.Reverse)
				{
					shapes.Add(new GitShape(GitShapeKind.Path, $"commit {typeClass} {id} commit{color}", x, y, _redux ? 4 : 5));
				}
			}

			return shapes;
		}

		/// <summary><c>drawCommitLabel</c>.</summary>
		private GitCommitLabel? Label(GitDataCommit commit, double x, double y, double posWithOffset, double pos)
		{
			if (commit.Kind == GitCommitKind.CherryPick || (commit.Kind == GitCommitKind.Merge && commit.Id is null) || !(_git.ShowCommitLabel ?? false))
			{
				return null;
			}

			var font = CommitLabelFont();
			var text = Collapsed(commit.DrawnId);
			if (TextBox(text, font, 0, 0, false) is not { } measured)
			{
				return null;
			}

			var (w, h) = (measured.Width, measured.Height);
			double textX;
			double textY;
			GitBox background;
			if (_vertical)
			{
				background = new GitBox(x - (w + (4 * Px) + 5), y - 12, w + (2 * Py), h + (2 * Py));
				textX = x - (w + (4 * Px));
				textY = y + h - 12;
			}
			else
			{
				background = new GitBox(posWithOffset - (w / 2) - Py, y + 13.5, w + (2 * Py), h + (2 * Py));
				textX = posWithOffset - (w / 2);
				textY = y + 25;
			}

			var wrapper = GitTransform.None;
			var children = GitTransform.None;
			if (Rotate)
			{
				if (_vertical)
				{
					children = new GitTransform(GitTurn.Rotate, -45, x, y);
				}
				else
				{
					var rx = -7.5 - ((w + 10) / 25 * 9.5);
					var ry = 10 + (w / 25 * 8.5);
					wrapper = new GitTransform(GitTurn.TranslateRotate, -45, pos, y, rx, ry);
				}
			}

			var local = default(GitBounds);
			local.Add(children.Apply(background));
			local.Add(TextBox(text, font, textX, textY, false) is { } box ? children.Apply(box) : null);
			return new GitCommitLabel
			{
				Text = Shown(text),
				TextX = textX,
				TextY = textY,
				Background = background,
				Wrapper = wrapper,
				Children = children,
				Box = wrapper.Apply(local.Box!.Value),
			};
		}

		/// <summary><c>drawCommitTags</c>: the tags from the last, each 20 above the one after it.</summary>
		private List<GitTag> Tags(GitDataCommit commit, double x, double y, double posWithOffset, double pos)
		{
			var tags = new List<GitTag>();
			if (commit.Tags.Count == 0)
			{
				return tags;
			}

			var font = TagFont();
			var measured = new List<(string Text, GitBox? Box, double YOffset)>();
			var maxWidth = 0.0;
			var maxHeight = 0.0;
			var yOffset = 0.0;
			for (var i = commit.Tags.Count - 1; i >= 0; i--)
			{
				var text = Collapsed(commit.Tags[i]);
				var box = TextBox(text, font, 0, y - 16 - yOffset, false);
				maxWidth = Math.Max(maxWidth, box?.Width ?? 0);
				maxHeight = Math.Max(maxHeight, box?.Height ?? 0);
				measured.Add((text, box, yOffset));
				yOffset += 20;
			}

			foreach (var (text, box, offset) in measured)
			{
				var h2 = maxHeight / 2;
				var ly = y - 19.2 - offset;
				ShapePoint[] points;
				double holeX;
				double holeY;
				double textX;
				double textY;
				var shape = GitTransform.None;
				var textTransform = GitTransform.None;
				if (_vertical)
				{
					var yOrigin = pos + offset;
					points =
					[
						new(x, yOrigin + 2),
						new(x, yOrigin - 2),
						new(x + LayoutOffset, yOrigin - h2 - 2),
						new(x + LayoutOffset + maxWidth + 4, yOrigin - h2 - 2),
						new(x + LayoutOffset + maxWidth + 4, yOrigin + h2 + 2),
						new(x + LayoutOffset, yOrigin + h2 + 2),
					];
					holeX = x + (Px / 2);
					holeY = yOrigin;
					textX = x + 5;
					textY = yOrigin + 3;
					shape = new GitTransform(GitTurn.TranslateRotate, 45, x, pos, 12, 12);
					textTransform = new GitTransform(GitTurn.TranslateRotate, 45, x, pos, 14, 14);
				}
				else
				{
					points =
					[
						new(pos - (maxWidth / 2) - (Px / 2), ly + Py),
						new(pos - (maxWidth / 2) - (Px / 2), ly - Py),
						new(posWithOffset - (maxWidth / 2) - Px, ly - h2 - Py),
						new(posWithOffset + (maxWidth / 2) + Px, ly - h2 - Py),
						new(posWithOffset + (maxWidth / 2) + Px, ly + h2 + Py),
						new(posWithOffset - (maxWidth / 2) - Px, ly + h2 + Py),
					];
					holeX = pos - (maxWidth / 2) + (Px / 2);
					holeY = ly;
					textX = posWithOffset - ((box?.Width ?? 0) / 2);
					textY = y - 16 - offset;
				}

				var polygon = default(GitBounds);
				foreach (var point in points)
				{
					polygon.Add(new GitBox(point.X, point.Y, 0, 0));
				}

				var union = default(GitBounds);
				union.Add(shape.Apply(polygon.Box!.Value));
				union.Add(TextBox(text, font, textX, textY, false) is { } drawn ? textTransform.Apply(drawn) : null);
				tags.Add(new GitTag
				{
					Text = Shown(text),
					Points = points,
					HoleX = holeX,
					HoleY = holeY,
					TextX = textX,
					TextY = textY,
					Shape = shape,
					TextTransform = textTransform,
					Box = union.Box!.Value,
					HoleBox = shape.Apply(new GitBox(holeX - 1.5, holeY - 1.5, 3, 3)),
				});
			}

			return tags;
		}

		/// <summary><c>drawBranches</c>.</summary>
		private List<GitBranchPart> DrawBranches(List<string> branches)
		{
			var parts = new List<GitBranchPart>();
			var limit = _redux ? ThemeNumber(ThemeValue(_config, "THEME_COLOR_LIMIT")) : ThemeColorLimit;
			var neo = _config.Look == "neo";
			var font = _font;
			if (_redux)
			{
				font = _font with { Weight = FontWeight(ThemeValue(_config, "noteFontWeight")) };
			}

			for (var index = 0; index < branches.Count; index++)
			{
				var name = branches[index];
				var color = ColorIndex(index, limit, _colorTheme);
				var pos = _branchPos[name].Pos;
				var spineY = _vertical ? pos : _redux ? pos + (ReduxBranchLabelPaddingY / 2) + 1 : pos - 2;
				var (x1, y1, x2, y2) = _dir switch
				{
					GitDirection.TB => (pos, DefaultPos, pos, _maxPos),
					GitDirection.BT => (pos, _maxPos, pos, DefaultPos),
					_ => (0.0, spineY, _maxPos, spineY),
				};
				_lanes.Add(spineY);
				var rows = Rows(name);
				var text = RowsBox(rows, font);
				var w = text?.Width ?? 0;
				var h = text?.Height ?? 0;
				var radius = _redux ? 0 : 4;
				var padX = _redux ? 16 : 0;
				var padY = _redux ? ReduxBranchLabelPaddingY : 0;
				var turn = Rotate ? 30 : 0;
				var background = new GitBox(-w - 4 - turn, (-h / 2) + 10, w + 18 + padX, h + 4 + padY);
				var labelX = -w - 14 - turn + (padX / 2);
				var labelY = spineY - (h / 2) - 2;
				(double X, double Y)? move = null;
				switch (_dir)
				{
					case GitDirection.TB:
						background = background with { X = pos - (w / 2) - 10, Y = 0 };
						(labelX, labelY) = (pos - (w / 2) - 5, 0);
						if (_redux)
						{
							move = ((-padX / 2) - 3, -padY - 10);
							labelY = (-padY * 2) + 7;
						}

						break;
					case GitDirection.BT:
						background = background with { X = pos - (w / 2) - 10, Y = _maxPos };
						(labelX, labelY) = (pos - (w / 2) - 5, _maxPos);
						if (_redux)
						{
							move = ((-padX / 2) - 3, padY + 10);
							labelY = _maxPos + (padY * 2) + 4;
						}

						break;
					default:
						move = (-19, spineY - 12 - (padY / 2));
						break;
				}

				var labelBox = default(GitBounds);
				labelBox.Add(move is { } m ? background.Offset(m.X, m.Y) : background);
				labelBox.Add(text is null ? null : text.Value.Offset(labelX, labelY));
				parts.Add(new GitBranchPart
				{
					Name = name,
					Color = color,
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					Background = background,
					Radius = radius,
					BackgroundMove = move,
					Neo = neo,
					LabelX = labelX,
					LabelY = labelY,
					Rows = Shown(rows),
					LabelBox = labelBox.Box!.Value,
				});
			}

			return parts;
		}

		/// <summary><c>drawArrows</c>: an arrow from each parent to each commit, in the order of the db's map.</summary>
		private List<GitArrow> Arrows()
		{
			var arrows = new List<GitArrow>();
			foreach (var commit in _data.MapOrder)
			{
				foreach (var parent in commit.Parents)
				{
					_context.Checkpoint.Check();
					if (_commits.TryGetValue(parent, out var from) && Arrow(from.Data, commit) is { } arrow)
					{
						arrows.Add(arrow);
					}
				}
			}

			return arrows;
		}

		/// <summary><c>drawArrow</c>.</summary>
		private GitArrow? Arrow(GitDataCommit a, GitDataCommit b)
		{
			if (!_commitPos.TryGetValue(a.DrawnId, out var p1) || !_commitPos.TryGetValue(b.DrawnId, out var p2))
			{
				return null;
			}

			var reroute = ShouldReroute(a, b, p1, p2);
			var color = _branchPos[b.Branch].Index;
			var mergeFromOther = b.Kind == GitCommitKind.Merge && a.DrawnId != b.Parents[0];
			if (mergeFromOther)
			{
				color = _branchPos[a.Branch].Index;
			}

			(double X, double Y)[] points;
			double radius;
			int sweep1;
			var sweep2 = 0;
			if (reroute)
			{
				radius = 10;
				const double Offset = 10;
				var lineY = p1.Y < p2.Y ? FindLane(p1.Y, p2.Y) : FindLane(p2.Y, p1.Y);
				var lineX = p1.X < p2.X ? FindLane(p1.X, p2.X) : FindLane(p2.X, p1.X);
				if (_dir == GitDirection.TB)
				{
					if (p1.X < p2.X)
					{
						(sweep1, sweep2) = (1, 0);
						points = [p1, (lineX - radius, p1.Y), (lineX, p1.Y + Offset), (lineX, p2.Y - radius), (lineX + Offset, p2.Y), p2];
					}
					else
					{
						color = _branchPos[a.Branch].Index;
						(sweep1, sweep2) = (0, 1);
						points = [p1, (lineX + radius, p1.Y), (lineX, p1.Y + Offset), (lineX, p2.Y - radius), (lineX - Offset, p2.Y), p2];
					}
				}
				else if (_dir == GitDirection.BT)
				{
					if (p1.X < p2.X)
					{
						(sweep1, sweep2) = (0, 1);
						points = [p1, (lineX - radius, p1.Y), (lineX, p1.Y - Offset), (lineX, p2.Y + radius), (lineX + Offset, p2.Y), p2];
					}
					else
					{
						color = _branchPos[a.Branch].Index;
						(sweep1, sweep2) = (1, 0);
						points = [p1, (lineX + radius, p1.Y), (lineX, p1.Y - Offset), (lineX, p2.Y + radius), (lineX - Offset, p2.Y), p2];
					}
				}
				else if (p1.Y < p2.Y)
				{
					(sweep1, sweep2) = (0, 1);
					points = [p1, (p1.X, lineY - radius), (p1.X + Offset, lineY), (p2.X - radius, lineY), (p2.X, lineY + Offset), p2];
				}
				else
				{
					color = _branchPos[a.Branch].Index;
					(sweep1, sweep2) = (1, 0);
					points = [p1, (p1.X, lineY + radius), (p1.X + Offset, lineY), (p2.X - radius, lineY), (p2.X, lineY - Offset), p2];
				}
			}
			else
			{
				radius = 20;
				const double Offset = 20;
				sweep1 = 0;
				points = [p1, p2];
				if (_vertical)
				{
					var down = _dir == GitDirection.TB;
					var turnY = down ? p2.Y - radius : p2.Y + radius;
					var stepY = down ? p1.Y + Offset : p1.Y - Offset;
					if (p1.X < p2.X && mergeFromOther)
					{
						sweep1 = down ? 0 : 1;
						points = [p1, (p1.X, turnY), (p1.X + Offset, p2.Y), p2];
					}
					else if (p1.X < p2.X)
					{
						sweep1 = down ? 1 : 0;
						points = [p1, (p2.X - radius, p1.Y), (p2.X, stepY), p2];
					}
					else if (p1.X > p2.X && mergeFromOther)
					{
						sweep1 = down ? 1 : 0;
						points = [p1, (p1.X, turnY), (p1.X - Offset, p2.Y), p2];
					}
					else if (p1.X > p2.X)
					{
						sweep1 = down ? 0 : 1;
						points = [p1, (p2.X + radius, p1.Y), (p2.X, stepY), p2];
					}
				}
				else if (p1.Y < p2.Y && mergeFromOther)
				{
					sweep1 = 1;
					points = [p1, (p2.X - radius, p1.Y), (p2.X, p1.Y + Offset), p2];
				}
				else if (p1.Y < p2.Y)
				{
					points = [p1, (p1.X, p2.Y - radius), (p1.X + Offset, p2.Y), p2];
				}
				else if (p1.Y > p2.Y && mergeFromOther)
				{
					points = [p1, (p2.X - radius, p1.Y), (p2.X, p1.Y - Offset), p2];
				}
				else if (p1.Y > p2.Y)
				{
					sweep1 = 1;
					points = [p1, (p1.X, p2.Y + radius), (p1.X + Offset, p2.Y), p2];
				}
			}

			return new GitArrow
			{
				Points = points,
				Radius = radius,
				Sweep1 = sweep1,
				Sweep2 = sweep2,
				Color = (int)ColorIndex(color, ThemeColorLimit, _colorTheme),
				From = a.DrawnId,
				To = b.DrawnId,
			};
		}

		/// <summary><c>shouldRerouteArrow</c>: whether a commit between the two is on the branch the arrow would turn onto.</summary>
		private bool ShouldReroute(GitDataCommit a, GitDataCommit b, (double X, double Y) p1, (double X, double Y) p2)
		{
			var bIsFurthest = _vertical ? p1.X < p2.X : p1.Y < p2.Y;
			var branch = bIsFurthest ? b.Branch : a.Branch;
			foreach (var commit in _data.MapOrder)
			{
				if (commit.Seq > a.Seq && commit.Seq < b.Seq && commit.Branch == branch)
				{
					return true;
				}
			}

			return false;
		}

		/// <summary><c>findLane</c>: the middle of the span, or a point nearer its start, that is 10 from every lane taken.</summary>
		private double FindLane(double y1, double y2, int depth = 0)
		{
			while (true)
			{
				var candidate = y1 + (Math.Abs(y1 - y2) / 2);
				if (depth > 5)
				{
					return candidate;
				}

				if (_lanes.TrueForAll(lane => Math.Abs(lane - candidate) >= 10))
				{
					_lanes.Add(candidate);
					return candidate;
				}

				var diff = Math.Abs(y1 - y2);
				y2 -= diff / 5;
				depth++;
			}
		}

		/// <summary><c>insertTitle</c>: the title centred on the box of the drawing, at <c>-titleTopMargin</c>.</summary>
		private GitTitle? Title(GitBox? bounds)
		{
			var title = _context.OwnTitle(_document.DiagramTitle ?? _document.Title);
			if (string.IsNullOrEmpty(title))
			{
				return null;
			}

			var text = Collapsed(FlowchartLabels.Sanitized(title));
			var box = bounds ?? default;
			var x = box.X + (box.Width / 2);
			var y = -(_git.TitleTopMargin ?? 0);
			var font = _font with { Size = 18 };
			var measured = TextBox(text, font, x, y, true) ?? new GitBox(x, y, 0, 0);
			return new GitTitle(Shown(text), x, y, measured);
		}

		/// <summary>The font of <c>.commit-label</c>: <c>commitLabelFontSize</c>, and a neo or redux theme's <c>noteFontWeight</c>.</summary>
		private FontSpec CommitLabelFont()
		{
			var font = _font with { Size = CssPixels(ThemeString(_config, "commitLabelFontSize")) ?? _font.Size };
			if (NeoColors(_config.Theme))
			{
				return font with { Weight = FontWeight(ThemeValue(_config, "noteFontWeight")) };
			}

			return font;
		}

		/// <summary>The font of <c>.tag-label</c>: <c>tagLabelFontSize</c>.</summary>
		private FontSpec TagFont() => _font with { Size = CssPixels(ThemeString(_config, "tagLabelFontSize")) ?? _font.Size };

		/// <summary>
		/// The box of a text whose alphabetic baseline starts at (<paramref name="x"/>, <paramref name="y"/>), or is
		/// centred there when <paramref name="middle"/>, or <c>null</c> when it draws nothing.
		/// </summary>
		private GitBox? TextBox(string text, FontSpec font, double x, double y, bool middle)
		{
			if (text.Length == 0)
			{
				return null;
			}

			var measured = XyChartEntities.Encode(text);
			var metrics = _measurer.Measure(measured, font);
			var width = Math.Ceiling(metrics.Width * 64) / 64;
			var start = middle ? x - (width / 2) : x;
			var left = start;
			var right = start + width;
			var top = Math.Floor((y - Math.Floor(metrics.Ascent + 0.5)) * 64) / 64;
			var bottom = Math.Ceiling((y + Math.Floor(metrics.Descent + 0.5)) * 64) / 64;
			if (_measurer is FontTableTextMeasurer inkMeasurer && inkMeasurer.Ink(measured, font) is { } ink)
			{
				var line = Math.Floor(y * 64) / 64;
				left = Math.Min(left, start + ink.Left);
				right = Math.Max(right, start + ink.Right);
				top = Math.Min(top, line + ink.Top);
				bottom = Math.Max(bottom, line + ink.Bottom);
			}

			return new GitBox(left, top, right - left, bottom - top);
		}

		/// <summary>The box of <c>drawText</c>'s text: a row per <c>tspan</c>, each at <c>x="0"</c> and one line below the row before it.</summary>
		private GitBox? RowsBox(IReadOnlyList<string> rows, FontSpec font)
		{
			var bounds = default(GitBounds);
			var baseline = 0.0;
			foreach (var row in rows)
			{
				if (row.Length == 0)
				{
					continue;
				}

				baseline += font.Size;
				bounds.Add(TextBox(row.Replace('\t', ' '), font, 0, baseline, false));
			}

			return bounds.Box;
		}
	}

	/// <summary><c>NEO_COLOR_GEN_THEMES</c> of <c>styles.js</c>.</summary>
	internal static bool NeoColors(string? theme) => IsRedux(theme) || theme is "neo" or "neo-dark";

	/// <summary><c>drawText</c>'s rows: the text split at <c>\n</c>, a line end and <c>&lt;br&gt;</c>, each trimmed.</summary>
	internal static List<string> Rows(string text)
	{
		var rows = new List<string>();
		var start = 0;
		var i = 0;
		while (i < text.Length)
		{
			var length = BreakAt(text, i);
			if (length == 0)
			{
				i++;
				continue;
			}

			rows.Add(text[start..i].Trim(JsSpaces));
			start = i += length;
		}

		rows.Add(text[start..].Trim(JsSpaces));
		return rows;
	}

	/// <summary>The length of the match of <c>/\\n|\n|&lt;br\s*\/?&gt;/i</c> at <paramref name="i"/>, or 0.</summary>
	private static int BreakAt(string text, int i)
	{
		if (text[i] == '\n')
		{
			return 1;
		}

		if (text[i] == '\\' && i + 1 < text.Length && text[i + 1] == 'n')
		{
			return 2;
		}

		if (text[i] != '<' || i + 3 >= text.Length || !text.AsSpan(i + 1, 2).Equals("br", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}

		var j = i + 3;
		while (j < text.Length && Array.IndexOf(JsSpaces, text[j]) >= 0)
		{
			j++;
		}

		if (j < text.Length && text[j] == '/')
		{
			j++;
		}

		return j < text.Length && text[j] == '>' ? j + 1 - i : 0;
	}

	/// <summary>A text as SVG lays it out without <c>xml:space</c>: runs of white space as one space, with none at the ends.</summary>
	internal static string Collapsed(string text)
	{
		if (text.AsSpan().IndexOfAny(" \t\n\r") < 0)
		{
			return text;
		}

		return string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
	}

	/// <summary>A db text as the SVG shows it, with mermaid.js's entity codes as the characters they name.</summary>
	internal static string Shown(string text) => text.Length == 0 ? text : EntityCodes.Decode(text);

	private static string[] Shown(List<string> rows)
	{
		var shown = new string[rows.Count];
		for (var i = 0; i < shown.Length; i++)
		{
			shown[i] = Shown(rows[i]);
		}

		return shown;
	}

	/// <summary>The number of a CSS size in pixels, such as <c>10px</c> or <c>16</c>.</summary>
	internal static double? CssPixels(string? text)
	{
		if (text is null)
		{
			return null;
		}

		var span = text.AsSpan().Trim();
		if (span.EndsWith("px", StringComparison.Ordinal))
		{
			span = span[..^2];
		}

		return double.TryParse(span, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) ? value : null;
	}

	/// <summary>A CSS <c>font-weight</c> of the theme: a number, <c>bold</c> or <c>normal</c>.</summary>
	internal static int FontWeight(MermaidValue? value) => value switch
	{
		{ Kind: MermaidValueKind.Number } number when number.Number is >= 1 and <= 1000 => (int)number.Number,
		{ Kind: MermaidValueKind.String } text when text.String.Trim() == "bold" => 700,
		{ Kind: MermaidValueKind.String } text when int.TryParse(text.String.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var weight) && weight is >= 1 and <= 1000 => weight,
		_ => 400,
	};

	/// <summary>The characters of JavaScript's <c>\s</c>, which <c>trim</c> removes.</summary>
	private static readonly char[] JsSpaces =
	[
		' ', '\t', '\n', '\v', '\f', '\r', (char)0xa0, (char)0x1680, (char)0x2000, (char)0x2001, (char)0x2002, (char)0x2003, (char)0x2004,
		(char)0x2005, (char)0x2006, (char)0x2007, (char)0x2008, (char)0x2009, (char)0x200a, (char)0x2028, (char)0x2029, (char)0x202f,
		(char)0x205f, (char)0x3000, (char)0xfeff,
	];
}
