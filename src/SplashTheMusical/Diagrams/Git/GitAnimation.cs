using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// What the animation names on a git graph: its commits as nodes in the order they land, each by its id, which is the
/// drawn one for a commit without <c>id:</c>, by its message, and as <c>commit:&lt;n&gt;</c> from 1; its arrows as edges
/// from each parent to its child, named by their ends; and its branches as groups of their commits, named by their
/// names.
/// </summary>
/// <remarks>
/// In the enhanced layout a branch has a follower for its name in the later rows, and for its line when it has no commit. A
/// commit has one for the break before it, and the first one for the line from the name of its branch. No scale and no
/// paint of the element reaches them.
/// </remarks>
internal static class GitAnimation
{
	private static ScopeWords Words => new("commit", "arrow", "commit, branch or arrow");

	public static AnimationScope Scope(GitDocument document)
	{
		var data = GitData.Build(document);
		var elements = new List<ScopeElement>();
		var members = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var commit in data.Commits)
		{
			var label = commit.Message is { } message && message.Trim().Length > 0 ? message : commit.DrawnId;
			elements.Add(new ScopeElement(new AnimationElement(commit.DrawnId, AnimationElementKind.Node), commit.DrawnId, label, null, null, []));
			if (!members.TryGetValue(commit.Branch, out var list))
			{
				members[commit.Branch] = list = [];
			}

			list.Add(commit.DrawnId);
		}

		foreach (var branch in data.Branches)
		{
			elements.Add(new ScopeElement(new AnimationElement(BranchId(branch.Name), AnimationElementKind.Group), branch.Name, branch.Name, null, null, []));
		}

		foreach (var commit in data.MapOrder)
		{
			foreach (var parent in commit.Parents)
			{
				elements.Add(new ScopeElement(new AnimationElement(ArrowId(parent, commit.DrawnId), AnimationElementKind.Edge), null, "", parent, commit.DrawnId, []));
			}
		}

		var children = new Dictionary<string, IReadOnlyList<string>>(members.Count, StringComparer.Ordinal);
		foreach (var (branch, ids) in members)
		{
			children.Add(branch, ids);
		}

		// Only a graph with dates has breaks, and only a commit without a parent comes after the name of its branch.
		var hasDates = HasDates(document);
		var roots = new HashSet<string>(StringComparer.Ordinal);
		foreach (var commit in data.Commits)
		{
			if (commit.Parents.Count == 0)
			{
				roots.Add(commit.DrawnId);
			}
		}

		var followers = new List<ScopeFollower>();
		foreach (var element in elements)
		{
			if (element.Element.Kind == AnimationElementKind.Group || (element.Element.Kind == AnimationElementKind.Node && (hasDates || roots.Contains(element.Element.Id))))
			{
				followers.Add(new ScopeFollower(new AnimationElement(AnimationFollowers.TextsId(element.Element.Id), AnimationElementKind.Node), element));
			}
		}

		return AnimationScope.Landing("git graph", elements, children, Words, notesBelow: (document.Direction ?? GitDirection.LR) == GitDirection.LR, followers);
	}

	private static bool HasDates(GitDocument document)
	{
		foreach (var statement in document.Statements)
		{
			foreach (var annotation in statement.Annotations)
			{
				if (annotation is { Word: "date", Ignored: false })
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>The id of the arrow from the commit <paramref name="parent"/> to <paramref name="child"/>, by their drawn ids.</summary>
	public static string ArrowId(string parent, string child) => parent + "->" + child;

	/// <summary>The id of a branch's line and label, apart from the commit ids.</summary>
	public static string BranchId(string name) => "branch:" + name;

	/// <summary>
	/// The paint and path of an element: a commit's bullet and a branch label's background as the theme's classes paint
	/// them, and an arrow's path with its class's stroke and width.
	/// </summary>
	public static AnimationTarget Target(GitLayout layout, MermaidConfig config, AnimationElement element)
	{
		var rules = GitStyles.Rules(config);
		switch (element.Kind)
		{
			case AnimationElementKind.Edge when Arrow(layout, element.Id) is { } arrow:
				var color = arrow.Color.ToString(System.Globalization.CultureInfo.InvariantCulture);
				return new(null, Paint(rules, ".arrow" + color, "stroke"), PathData(arrow), ArrowWidth(rules));
			case AnimationElementKind.Node when Commit(layout, element.Id) is { } commit:
				var cls = ".commit" + commit.Color;
				return new(Paint(rules, cls, "fill") ?? Paint(rules, ".commit-bullets", "fill"), Paint(rules, cls, "stroke"), null);
			case AnimationElementKind.Group when Branch(layout, element.Id) is { } branch:
				var label = ".label" + JsNumber.ToString(branch.Color);
				return new(Paint(rules, label, "fill"), Paint(rules, label, "stroke"), null);
			default:
				return default;
		}
	}

	/// <summary>
	/// Where an element is drawn: a commit's bullet, label and tags, anchored at its bullet; an arrow's path, anchored at
	/// the middle of its length; and a branch's line and label, anchored at its label.
	/// </summary>
	public static AttentionPlace? Place(GitLayout layout, AnimationElement element)
	{
		switch (element.Kind)
		{
			case AnimationElementKind.Edge when Arrow(layout, element.Id) is { } arrow:
				var (x, y) = Middle(arrow.Points);
				return new AttentionPlace(Bounds(arrow.Box), new ShapeBounds(x, y, x, y));
			case AnimationElementKind.Node when Commit(layout, element.Id) is { } commit:
				var bullet = Bullet(commit);
				var box = bullet;
				if (commit.Label is { } label)
				{
					box = box.Union(Bounds(label.Box));
				}

				foreach (var tag in commit.Tags)
				{
					box = box.Union(Bounds(tag.Box)).Union(Bounds(tag.HoleBox));
				}

				return new AttentionPlace(box, bullet);
			case AnimationElementKind.Group when Branch(layout, element.Id) is { } branch:
				var name = Bounds(branch.LabelBox);
				return new AttentionPlace(Bounds(branch.LineBox).Union(name), name);
			default:
				return null;
		}
	}

	/// <summary>
	/// The paint and path of an element in the enhanced layout: the outer shape of a commit's sign, an arrow's line and the
	/// box of a branch's name.
	/// </summary>
	public static AnimationTarget Target(GitLaneDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		switch (element.Kind)
		{
			case AnimationElementKind.Edge when Line(drawing, element.Id) is { } line:
				return new(null, line.Color, PathData(line), GitEnhancedRenderer.WidthOf(line));
			case AnimationElementKind.Node when Dot(drawing, element.Id) is { } dot:
				return dot.Sign switch
				{
					GitSign.Commit => new(dot.Color, drawing.Colors.Background, null),
					GitSign.CherryPick => new(dot.Color, null, null),
					_ => new(drawing.Colors.Background, dot.Color, null),
				};
			case AnimationElementKind.Group when Lane(drawing, element.Id) is { Parts: { Name: { } name } }:
				return new(name.Paint.Fill, name.Paint.Line, null);
			default:
				return default;
		}
	}

	/// <summary>
	/// Where an element stands in the enhanced layout: a commit's sign with its texts, its tags and its notes, anchored at
	/// the sign; an arrow's line, anchored at the middle of its length; and a branch's lane with its name, its sentence, its
	/// notes and its commits, anchored at the name.
	/// </summary>
	public static AttentionPlace? Place(GitLaneDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		switch (element.Kind)
		{
			case AnimationElementKind.Edge when Line(drawing, element.Id) is { } line:
				var box = ShapeBounds.None;
				foreach (var run in line.Runs)
				{
					foreach (var (x, y) in run)
					{
						box = box.Add(x, y);
					}
				}

				return PathSampler.Read(PathData(line)) is { } sampler && sampler.PointAtLength(sampler.TotalLength / 2) is { } middle
					? new AttentionPlace(box, new ShapeBounds(middle.X, middle.Y, middle.X, middle.Y))
					: new AttentionPlace(box, box);
			case AnimationElementKind.Node when Dot(drawing, element.Id) is { } dot:
				var (sign, texts) = (SignBox(dot), dot.Parts.Bounds());
				return new AttentionPlace(sign.Union(texts), sign, beside: texts.IsEmpty ? null : texts);
			case AnimationElementKind.Group when Lane(drawing, element.Id) is { } lane:
				var start = lane.Parts.Bounds();
				var all = lane.Line.Union(start);
				foreach (var name in lane.Later)
				{
					all = all.Union(name.Box);
				}

				foreach (var own in lane.Dots)
				{
					all = all.Union(SignBox(own)).Union(own.Parts.Bounds());
				}

				return new AttentionPlace(all, lane.Parts.Name?.Box ?? (start.IsEmpty ? lane.Line : start));
			default:
				return null;
		}
	}

	/// <summary>The arrows of the enhanced layout by their ids. Of two with one id it is the first that is drawn.</summary>
	public static Dictionary<string, GitPath> Arrows(GitLaneDrawing drawing)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var arrows = new Dictionary<string, GitPath>(StringComparer.Ordinal);
		foreach (var path in drawing.Paths)
		{
			if (!path.IsStart)
			{
				arrows.TryAdd(path.Owner, path);
			}
		}

		return arrows;
	}

	/// <summary>The path of a line as <see cref="GitEnhancedRenderer"/> draws it, which a travel follows.</summary>
	public static string PathData(GitPath path)
	{
		ArgumentNullException.ThrowIfNull(path);
		return SvgText.Format(new GitPathData(path.Runs));
	}

	/// <summary>The box of the badges and the counts of every commit, as <see cref="StateDrawing.WriteOn"/> places them.</summary>
	public static ShapeBounds StatesBox(GitLaneDrawing drawing, AnimationStates states, Func<string, double> pillWidth)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(states);
		var box = ShapeBounds.None;
		List<ShapeBounds>? taken = null;
		foreach (var dot in drawing.Dots)
		{
			var overlays = states.Of(dot.Id);
			if (overlays.Count > 0)
			{
				taken ??= Taken(drawing);
				var size = 2 * ReachOf(dot.Sign);
				box = box.Union(new StatePills(overlays, dot.X, dot.Y, size, size, taken, StackOf(drawing), pillWidth).Bounds);
			}
		}

		return box;
	}

	/// <summary>The side of a commit that its badge and its count stand on.</summary>
	public static StateStack StackOf(GitLaneDrawing drawing)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		return drawing.IsUpright ? StateStack.Beside : StateStack.Clear;
	}

	/// <summary>What a badge or a count keeps off: the texts, and beside the commits of an upright graph their signs.</summary>
	public static List<ShapeBounds> Taken(GitLaneDrawing drawing)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var boxes = drawing.TextBoxes();
		if (drawing.IsUpright)
		{
			foreach (var dot in drawing.Dots)
			{
				boxes.Add(SignBox(dot));
			}
		}

		return boxes;
	}

	/// <summary>How far a sign reaches from its middle, with its outline.</summary>
	public static double ReachOf(GitSign sign) => sign switch
	{
		GitSign.Commit => 6.75,
		GitSign.Merge => 7.5,
		GitSign.CherryPick or GitSign.Reverse => 8.5,
		_ => 9,
	};

	/// <summary>A box about the middle of a commit's sign that holds its texts, so a scale leaves the sign on its lane.</summary>
	public static ShapeBounds ScaleBox(GitDot dot)
	{
		ArgumentNullException.ThrowIfNull(dot);
		var box = SignBox(dot).Union(dot.Parts.Bounds());
		var (x, y) = (Math.Max(dot.X - box.MinX, box.MaxX - dot.X), Math.Max(dot.Y - box.MinY, box.MaxY - dot.Y));
		return new ShapeBounds(dot.X - x, dot.Y - y, dot.X + x, dot.Y + y);
	}

	private static ShapeBounds SignBox(GitDot dot)
	{
		var reach = ReachOf(dot.Sign);
		return new ShapeBounds(dot.X - reach, dot.Y - reach, dot.X + reach, dot.Y + reach);
	}

	private static GitPath? Line(GitLaneDrawing drawing, string id)
	{
		foreach (var path in drawing.Paths)
		{
			if (!path.IsStart && path.Owner == id)
			{
				return path;
			}
		}

		return null;
	}

	private static GitDot? Dot(GitLaneDrawing drawing, string id)
	{
		foreach (var dot in drawing.Dots)
		{
			if (dot.Id == id)
			{
				return dot;
			}
		}

		return null;
	}

	private static GitLane? Lane(GitLaneDrawing drawing, string id)
	{
		foreach (var lane in drawing.Lanes)
		{
			if (lane.Id == id)
			{
				return lane;
			}
		}

		return null;
	}

	/// <summary>The box of a commit's bullet, which its rings and badges are drawn around.</summary>
	public static ShapeBounds Bullet(GitCommitPart commit)
	{
		var box = ShapeBounds.None;
		foreach (var shape in commit.Bullet)
		{
			box = box.Union(Bounds(shape.Box));
		}

		return box;
	}

	/// <summary>The path of an arrow as <see cref="GitRenderer"/> draws it.</summary>
	public static string PathData(GitArrow arrow)
	{
		var p = arrow.Points;
		var r = N(arrow.Radius);
		var (s1, s2) = (N(arrow.Sweep1), N(arrow.Sweep2));
		return p.Count switch
		{
			2 => $"M {N(p[0].X)} {N(p[0].Y)} L {N(p[1].X)} {N(p[1].Y)}",
			4 => $"M {N(p[0].X)} {N(p[0].Y)} L {N(p[1].X)} {N(p[1].Y)} A {r} {r}, 0, 0, {s1}, {N(p[2].X)} {N(p[2].Y)} L {N(p[3].X)} {N(p[3].Y)}",
			_ => $"M {N(p[0].X)} {N(p[0].Y)} L {N(p[1].X)} {N(p[1].Y)} A {r} {r}, 0, 0, {s1}, {N(p[2].X)} {N(p[2].Y)} L {N(p[3].X)} {N(p[3].Y)} A {r} {r}, 0, 0, {s2}, {N(p[4].X)} {N(p[4].Y)} L {N(p[5].X)} {N(p[5].Y)}",
		};
	}

	/// <summary>The stroke width of the class <c>arrow</c>, 8 unless a redux theme gives its own.</summary>
	public static double ArrowWidth(MermaidConfig config) => ArrowWidth(GitStyles.Rules(config));

	private static double ArrowWidth(List<CssRule> rules) =>
		Paint(rules, ".arrow", "stroke-width") is { } text
		&& double.TryParse(text.AsSpan().Trim().TrimEnd("px"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var width)
			? width
			: 8;

	private static GitArrow? Arrow(GitLayout layout, string id)
	{
		foreach (var arrow in layout.Arrows)
		{
			if (ArrowId(arrow.From, arrow.To) == id)
			{
				return arrow;
			}
		}

		return null;
	}

	private static GitCommitPart? Commit(GitLayout layout, string id)
	{
		foreach (var commit in layout.Commits)
		{
			if (commit.Id == id)
			{
				return commit;
			}
		}

		return null;
	}

	private static GitBranchPart? Branch(GitLayout layout, string id)
	{
		foreach (var branch in layout.Branches)
		{
			if (BranchId(branch.Name) == id)
			{
				return branch;
			}
		}

		return null;
	}

	/// <summary>The value the last rule of the class <paramref name="selector"/> gives <paramref name="property"/>, or <c>null</c>.</summary>
	private static string? Paint(List<CssRule> rules, string selector, string property)
	{
		var wanted = CssSelector.Parse(selector);
		string? value = null;
		foreach (var rule in rules)
		{
			if (rule is CssStyleRule style && HasSelector(style, wanted))
			{
				foreach (var declaration in style.Declarations)
				{
					if (declaration.Property == property)
					{
						value = declaration.Value;
					}
				}
			}
		}

		return value;
	}

	private static bool HasSelector(CssStyleRule style, CssSelector wanted)
	{
		foreach (var selector in style.Selectors)
		{
			if (selector.Text == wanted.Text)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The point halfway along the polyline of <paramref name="points"/>.</summary>
	private static (double X, double Y) Middle(IReadOnlyList<(double X, double Y)> points)
	{
		var total = 0.0;
		for (var i = 1; i < points.Count; i++)
		{
			total += Length(points[i - 1], points[i]);
		}

		var left = total / 2;
		for (var i = 1; i < points.Count; i++)
		{
			var length = Length(points[i - 1], points[i]);
			if (length >= left && length > 0)
			{
				var t = left / length;
				return (points[i - 1].X + ((points[i].X - points[i - 1].X) * t), points[i - 1].Y + ((points[i].Y - points[i - 1].Y) * t));
			}

			left -= length;
		}

		return points[0];

		static double Length((double X, double Y) a, (double X, double Y) b) => Math.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)));
	}

	private static ShapeBounds Bounds(GitBox box) => new(box.X, box.Y, box.Right, box.Bottom);

	private static string N(double value) => JsNumber.ToString(value);
}
