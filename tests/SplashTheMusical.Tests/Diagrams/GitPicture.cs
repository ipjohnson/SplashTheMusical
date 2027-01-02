using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A git graph in the enhanced layout as its SVG gives it: its commits, lines, names, tags, labels and frame.</summary>
public sealed class GitPicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	private readonly SchemeColor? _background;

	/// <param name="background">The page under the graph, or <c>null</c> when it is not known and no contrast is checked.</param>
	public GitPicture(string svg, string? background = "#ffffff")
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the git graph: {string.Join(", ", result.Violations)}");
		}

		var root = XDocument.Parse(svg).Root!;
		_background = background is null ? null : SchemeColor.FromKhroma(background);
		var view = ((string)root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		foreach (var element in root.Descendants())
		{
			switch (Class(element))
			{
				case "stm-git-commit":
					Commits.Add(new Commit(element));
					break;
				case "stm-git-branch":
					Names.Add(new Chip(element));
					break;
				case "stm-git-tag":
					Tags.Add(new Chip(element));
					break;
				case "stm-git-label":
					Labels.Add(new Text(element));
					break;
				case "stm-git-lane" or "stm-git-fork" or "stm-git-merge" or "stm-git-pick":
					Lines.Add(new Line(element));
					break;
				case "stm-mark" when element.Parent is { } parent && Class(parent) != "stm-frame":
					Marks.Add(new Chip(element));
					break;
				case "stm-git-onward":
					Onward++;
					break;
				default:
					if (element.Name.LocalName == "text" && element.Value.Length > 0 && element.Ancestors().Any(a => Class(a) == "stm-frame") && element.Ancestors().All(a => Class(a) != "stm-mark"))
					{
						FrameTexts.Add(new Text(element));
					}

					break;
			}
		}
	}

	public double Width { get; }

	public double Height { get; }

	/// <summary>The commits in the order of the source.</summary>
	public List<Commit> Commits { get; } = [];

	/// <summary>The names of the branches, each again in every row its lane goes on in.</summary>
	public List<Chip> Names { get; } = [];

	public List<Chip> Tags { get; } = [];

	public List<Text> Labels { get; } = [];

	public List<Line> Lines { get; } = [];

	/// <summary>The numbers that stand for a label.</summary>
	public List<Chip> Marks { get; } = [];

	public List<Text> FrameTexts { get; } = [];

	/// <summary>The arrows of the lanes that go on in the next row.</summary>
	public int Onward { get; }

	public Commit this[string id] => Commits.Single(c => c.Id == id);

	public Chip NameOf(string branch) => Names.First(n => n.Words == branch);

	public List<string> Words(string type) => [.. FrameTexts.Where(t => t.Name == type).Select(t => t.Words)];

	/// <summary>The line between two commits that stand in one row.</summary>
	public Line LineOf(string from, string to) => Lines.Single(l => l.Id == GitAnimation.ArrowId(from, to));

	/// <summary>
	/// One line for each label, name, tag or mark that is cut, touches another one, a commit or a line, or does not hold its
	/// text, for each commit that touches another or stands on a line that does not end at it, and for each text with too
	/// little contrast.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		var boxes = Labels.Select(l => l.Box).Concat(Names.Concat(Tags).Concat(Marks).Select(c => c.Box)).ToList();
		var all = boxes.Concat(FrameTexts.Select(t => t.Box)).ToList();
		for (var i = 0; i < all.Count; i++)
		{
			CheckCut(all[i], problems);
			problems.AddRange(all.Skip(i + 1).Where(all[i].Meets).Select(other => $"{all[i]} touches {other}"));
			problems.AddRange(Commits.Where(c => c.Box.Meets(all[i])).Select(c => $"{all[i]} touches the commit {c}"));
			problems.AddRange(Lines.Where(l => l.Parts.Exists(p => p.Meets(all[i]))).Select(l => $"{all[i]} touches the line {l}"));
		}

		foreach (var chip in Names.Concat(Tags).Concat(Marks))
		{
			if (!chip.Box.Holds(chip.Text.Box))
			{
				problems.Add($"{chip.Text} is past {chip.Box}");
			}
		}

		for (var i = 0; i < Commits.Count; i++)
		{
			var commit = Commits[i];
			CheckCut(commit.Box, problems);
			problems.AddRange(Commits.Skip(i + 1).Where(c => c.Box.Meets(commit.Box)).Select(c => $"{commit} touches {c}"));
			foreach (var line in Lines)
			{
				if (!line.EndsAt(commit) && line.Parts.Exists(p => p.Meets(commit.Box)))
				{
					problems.Add($"The line {line} goes over the commit {commit}");
				}
			}
		}

		foreach (var line in Lines)
		{
			line.Parts.ForEach(p => CheckCut(p, problems));
		}

		CheckContrast(problems);
		return problems;
	}

	/// <summary>
	/// One line for each commit, branch, id, message or tag of the source that the picture lacks, and for each parent that no
	/// line joins with its child.
	/// </summary>
	internal List<string> SourceProblems(GitDocument document, bool hasNames = true, bool hasLabels = true)
	{
		var problems = new List<string>();
		var data = GitData.Build(document);
		if (!Commits.Select(c => c.Id).Order(StringComparer.Ordinal).SequenceEqual(data.Commits.Select(c => c.DrawnId).Order(StringComparer.Ordinal)))
		{
			problems.Add($"The commits are {string.Join(", ", Commits)}");
			return problems;
		}

		var names = data.Branches.Select(b => GitAnimation.BranchId(b.Name)).ToHashSet();
		if (!Names.Select(n => n.Id!).ToHashSet().SetEquals(hasNames ? names : []))
		{
			problems.Add($"The names are {string.Join(", ", Names)}");
		}

		// The frame has a text for each line of a long label.
		var words = Labels.Select(l => l.Words).Append(string.Concat(FrameTexts.Select(t => t.Words))).Select(Solid).ToList();
		foreach (var commit in data.Commits)
		{
			foreach (var text in new[] { commit.Id, commit.Message })
			{
				if (hasLabels && text is not null && Solid(XyChartText.ShownOf(text)) is { Length: > 0 } shown && !words.Exists(w => w.Contains(shown, StringComparison.Ordinal)))
				{
					problems.Add($"The label {text} is missing");
				}
			}
		}

		var tags = data.Commits.Where(c => c.Kind != GitCommitKind.CherryPick).SelectMany(c => c.Tags)
			.Concat(document.Statements.OfType<GitCherryPick>().SelectMany(p => p.Tags)).Select(t => Solid(XyChartText.ShownOf(t))).Where(t => t.Length > 0);
		if (!Tags.Select(t => Solid(t.Words)).Order(StringComparer.Ordinal).SequenceEqual(tags.Order(StringComparer.Ordinal)))
		{
			problems.Add($"The tags are {string.Join(", ", Tags)}");
		}

		// A commit that took the place of an earlier one is not where the lines of that one end.
		var ids = document.Statements.Select(s => s is GitCommit c ? c.Id : null).Where(i => !string.IsNullOrEmpty(i)).ToList();
		if (ids.Distinct().Count() < ids.Count)
		{
			return problems;
		}

		foreach (var commit in data.Commits)
		{
			foreach (var parent in commit.Parents)
			{
				var parts = Lines.Where(l => l.Id == GitAnimation.ArrowId(parent, commit.DrawnId)).ToList();
				if (!parts.Exists(l => l.StartsAt(this[parent])) || !parts.Exists(l => l.StopsAt(this[commit.DrawnId])))
				{
					problems.Add($"No line joins {parent} and {commit.DrawnId}");
				}
			}
		}

		return problems;
	}

	/// <summary>The text without its spaces, because a line may end in a long word.</summary>
	private static string Solid(string text) => string.Concat(text.Replace("<br>", "", StringComparison.Ordinal).Replace("<br/>", "", StringComparison.Ordinal).Where(c => !char.IsWhiteSpace(c)));

	private void CheckCut(Box box, List<string> problems)
	{
		if (box.Left < -Slack || box.Top < -Slack || box.Right > Width + Slack || box.Bottom > Height + Slack)
		{
			problems.Add($"{box} is cut at {Width} by {Height}");
		}
	}

	private void CheckContrast(List<string> problems)
	{
		if (_background is not { } page)
		{
			return;
		}

		void Check(string color, SchemeColor ground, double least, object what)
		{
			if (SchemeColor.Contrast(SchemeColor.FromKhroma(color), ground) < least - 0.01)
			{
				problems.Add($"{what} has too little contrast");
			}
		}

		foreach (var text in Labels.Concat(FrameTexts))
		{
			text.Colors.ForEach(c => Check(c, page, DiagramTones.TextContrast, text));
		}

		foreach (var chip in Names.Concat(Tags).Concat(Marks))
		{
			Check(chip.Text.Colors[0], SchemeColor.FromKhroma(chip.Fill), DiagramTones.TextContrast, chip);
		}

		foreach (var line in Lines)
		{
			Check(line.Color, page, DiagramTones.LineContrast, line);
		}
	}

	private static string Class(XElement element) => (string?)element.Attribute("class") ?? "";

	private static double Parse(string number) => double.Parse(number, CultureInfo.InvariantCulture);

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static Box BoxOf(string name, XElement rect)
	{
		var outline = rect.Attribute("stroke-width") is null ? 0 : Number(rect, "stroke-width") / 2;
		var (left, top) = (Number(rect, "x") - outline, Number(rect, "y") - outline);
		return new Box(name, left, top, left + Number(rect, "width") + (2 * outline), top + Number(rect, "height") + (2 * outline));
	}

	public sealed record Box(string Name, double Left, double Top, double Right, double Bottom)
	{
		public bool Meets(Box other) =>
			Left < other.Right - Slack && other.Left < Right - Slack && Top < other.Bottom - Slack && other.Top < Bottom - Slack;

		public bool Holds(Box other) => Left <= other.Left + Slack && Right >= other.Right - Slack && Top <= other.Top + Slack && Bottom >= other.Bottom - Slack;

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name} at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}

	public sealed class Commit
	{
		internal Commit(XElement element)
		{
			Id = (string)element.Attribute("data-id")!;
			var shapes = element.Elements().Where(e => e.Name.LocalName is "circle" or "rect").ToList();
			if (shapes[0].Name.LocalName == "rect")
			{
				Box = BoxOf(Id, shapes[0]);
			}
			else
			{
				var radius = Number(shapes[0], "r") + (shapes[0].Attribute("stroke-width") is null ? 0 : Number(shapes[0], "stroke-width") / 2);
				var (x, y) = (Number(shapes[0], "cx"), Number(shapes[0], "cy"));
				Box = new Box(Id, x - radius, y - radius, x + radius, y + radius);
			}

			var paths = element.Elements().Count(e => e.Name.LocalName == "path");
			Sign = (shapes[0].Name.LocalName, shapes.Count, paths) switch
			{
				("rect", _, _) => shapes[1].Name.LocalName == "rect" ? "highlight" : "highlighted merge",
				(_, 3, 1) => "cherry-pick",
				(_, 2, 0) => "merge",
				(_, 1, 1) => "reverse",
				_ => "commit",
			};
		}

		public string Id { get; }

		public string Sign { get; }

		public Box Box { get; }

		public double X => (Box.Left + Box.Right) / 2;

		public double Y => (Box.Top + Box.Bottom) / 2;

		public override string ToString() => Box.ToString();
	}

	/// <summary>A text in a box: a name, a tag or a numbered mark.</summary>
	public sealed class Chip
	{
		internal Chip(XElement element)
		{
			Id = (string?)element.Attribute("data-id");
			Text = new Text(element.Elements().Single(e => e.Name.LocalName == "text" && e.Value.Length > 0));
			var rect = element.Elements().First(e => e.Name.LocalName == "rect");
			Box = BoxOf($"{Class(element)} {Text.Words}", rect);
			Fill = (string)rect.Attribute("fill")!;
		}

		public string? Id { get; }

		public Text Text { get; }

		public string Words => Text.Words;

		public string Fill { get; }

		public Box Box { get; }

		public override string ToString() => Box.ToString();
	}

	public sealed class Line
	{
		private readonly List<(double X, double Y)> _points = [];

		internal Line(XElement element)
		{
			Kind = Class(element)["stm-git-".Length..];
			Id = (string?)element.Attribute("data-id");
			Color = (string)element.Attribute("stroke")!;
			var half = Number(element, "stroke-width") / 2;
			var numbers = ((string)element.Attribute("d")!).Split(['M', 'L', 'Q', ',', ' '], StringSplitOptions.RemoveEmptyEntries).Select(Parse).ToList();
			for (var i = 0; i < numbers.Count; i += 2)
			{
				_points.Add((numbers[i], numbers[i + 1]));
			}

			for (var i = 1; i < _points.Count; i++)
			{
				var (a, b) = (_points[i - 1], _points[i]);
				Parts.Add(new Box($"{Kind} {Id}", Math.Min(a.X, b.X) - half, Math.Min(a.Y, b.Y) - half, Math.Max(a.X, b.X) + half, Math.Max(a.Y, b.Y) + half));
			}
		}

		public string Kind { get; }

		public string? Id { get; }

		public string Color { get; }

		/// <summary>The level and the upright parts, with the corners they would have without their bends.</summary>
		public List<Box> Parts { get; } = [];

		public bool StartsAt(Commit commit) => Near(_points[0], commit);

		public bool StopsAt(Commit commit) => Near(_points[^1], commit);

		public bool EndsAt(Commit commit) => StartsAt(commit) || StopsAt(commit);

		private static bool Near((double X, double Y) point, Commit commit) => Math.Abs(point.X - commit.X) < Slack && Math.Abs(point.Y - commit.Y) < Slack;

		public override string ToString() => $"{Kind} {Id} {string.Join(' ', _points)}";
	}

	public sealed class Text
	{
		internal Text(XElement element)
		{
			Name = Class(element);
			var spans = element.Elements().Where(e => e.Name.LocalName == "tspan" && e.Attribute("y") is not null).ToList();
			var parts = spans.Count > 0 ? spans : [element];
			Colors = [.. parts.Select(p => (string?)p.Attribute("fill") ?? (string)element.Attribute("fill")!)];
			var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
			var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
			var (left, top, right, bottom) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
			foreach (var part in parts)
			{
				var metrics = TextMeasurer.Default.Measure(part.Value, font);
				var x = Number(part, "x") - ((string?)element.Attribute("text-anchor") switch { "middle" => metrics.Width / 2, "end" => metrics.Width, _ => 0 });
				var y = Number(part, "y");
				(left, top) = (Math.Min(left, x), Math.Min(top, y - metrics.Ascent));
				(right, bottom) = (Math.Max(right, x + metrics.Width), Math.Max(bottom, y + metrics.Descent));
			}

			Words = string.Join(' ', parts.Select(p => p.Value));
			Box = new Box($"\"{Words}\"", left, top, right, bottom);
		}

		public string Name { get; }

		/// <summary>The colour of each line.</summary>
		public List<string> Colors { get; }

		public string Words { get; }

		public Box Box { get; }

		public override string ToString() => Box.ToString();
	}
}

/// <summary>A look that draws git graphs in the enhanced layout, in the colours of another look.</summary>
public sealed class EnhancedGitLook(string name = "enhanced-git", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedGitLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public Themes.IThemeProvider? Themes => colors?.Themes;

	public IReadOnlyList<LookClass> Classes => colors?.Classes ?? [];

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["gitGraph"] };
}
