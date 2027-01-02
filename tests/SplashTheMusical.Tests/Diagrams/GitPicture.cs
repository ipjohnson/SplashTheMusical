using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A git graph in the enhanced layout as its SVG gives it: its commits, lines, names, tags, labels, dates, sentences, notes, breaks and frame.</summary>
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
				case "stm-git-date":
					Dates.Add(new Text(element));
					break;
				case "stm-git-about":
					Abouts.Add(new Text(element));
					break;
				case "stm-git-note":
					Notes.Add(new Note(element));
					break;
				case "stm-git-break":
					Breaks.Add(new Break(element));
					break;
				case "stm-git-break-text":
					BreakTexts.Add(new Text(element));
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

	public List<Text> Dates { get; } = [];

	/// <summary>The sentences of the branches.</summary>
	public List<Text> Abouts { get; } = [];

	/// <summary>The notes that stand in the graph.</summary>
	public List<Note> Notes { get; } = [];

	/// <summary>The breaks through the lanes.</summary>
	public List<Break> Breaks { get; } = [];

	/// <summary>The time that each break leaves out.</summary>
	public List<Text> BreakTexts { get; } = [];

	public List<Line> Lines { get; } = [];

	/// <summary>The numbers that stand for a label or a note.</summary>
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
	/// One line for each label, date, sentence, note, name, tag or mark that is cut, touches another one, a commit, a line or a
	/// break, or does not hold its text, for each commit that touches another or stands on a line that does not end at it, and for each text with too
	/// little contrast.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		var boxes = Labels.Concat(Dates).Concat(Abouts).Concat(BreakTexts).Select(l => l.Box)
			.Concat(Names.Concat(Tags).Concat(Marks).Select(c => c.Box)).Concat(Notes.Select(n => n.Box)).Concat(Breaks.Select(b => b.Box)).ToList();
		var all = boxes.Concat(FrameTexts.Select(t => t.Box)).ToList();
		for (var i = 0; i < all.Count; i++)
		{
			CheckCut(all[i], problems);
			problems.AddRange(all.Skip(i + 1).Where(all[i].Meets).Select(other => $"{all[i]} touches {other}"));
			problems.AddRange(Commits.Where(c => c.Box.Meets(all[i])).Select(c => $"{all[i]} touches the commit {c}"));
			if (all[i].Name != "stm-git-break")
			{
				problems.AddRange(Lines.Where(l => l.Parts.Exists(p => p.Meets(all[i]))).Select(l => $"{all[i]} touches the line {l}"));
			}
		}

		foreach (var chip in Names.Concat(Tags).Concat(Marks))
		{
			if (!chip.Box.Holds(chip.Text.Box))
			{
				problems.Add($"{chip.Text} is past {chip.Box}");
			}
		}

		foreach (var note in Notes)
		{
			problems.AddRange(note.Texts.Where(t => !note.Box.Holds(t.Box)).Select(t => $"{t} is past {note}"));
			if (note.Texts.Count > 1 && note.Texts[0].Box.Meets(note.Texts[1].Box))
			{
				problems.Add($"{note.Texts[0]} touches {note.Texts[1]}");
			}
		}

		if (Breaks.Count != BreakTexts.Count)
		{
			problems.Add($"{Breaks.Count} breaks have {BreakTexts.Count} texts");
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

		problems.AddRange(AnnotationProblems(document));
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

	/// <summary>
	/// One line for each date, sentence or note of the source that is missing or is not at its own commit or branch, for each
	/// commit of a graph on a scale that stands before an earlier one, and for each break that does not say its time.
	/// </summary>
	private List<string> AnnotationProblems(GitDocument document)
	{
		var problems = new List<string>();
		var history = GitHistory.Of(document, MermaidConfig.Resolve(null, document, document.DiagramType).GitGraph, default);
		var isUpright = document.Direction is GitDirection.TB or GitDirection.BT;
		var frame = Solid(string.Concat(FrameTexts.Select(t => t.Words)));

		// A text of a commit stands under its sign, or in an upright graph at the right of it.
		bool IsAt(Box box, Commit commit) => isUpright
			? Math.Abs(box.Left - commit.X - 14) < Slack && Math.Abs(box.Top - commit.Y) < 200
			: box.Top > commit.Box.Bottom && box.Left < commit.X && box.Right > commit.X;

		void CheckNotes(List<FrameNote> notes, string what, Func<Box, bool> isAt)
		{
			foreach (var note in notes)
			{
				var words = Solid(note.Heading + note.Text);
				var isMark = Marks.Count > 0 && frame.Contains(words, StringComparison.Ordinal);
				if (!isMark && !Notes.Exists(n => Solid(string.Concat(n.Texts.Select(t => t.Words))) == words && isAt(n.Box)))
				{
					problems.Add($"The note {note.Text} of {what} is missing");
				}
			}
		}

		foreach (var commit in history.Commits)
		{
			var sign = this[commit.Data.DrawnId];
			if (commit.Details.Date is { } date && !Dates.Exists(d => (d.Words == date.Words(false) || d.Words == date.Words(true)) && IsAt(d.Box, sign)))
			{
				problems.Add($"{sign} lacks its date {date.Words(true)}");
			}

			CheckNotes(commit.Details.Notes, sign.Id, b => IsAt(b, sign));
		}

		if (Dates.Count != history.Commits.Count(c => c.Details.Date is not null))
		{
			problems.Add($"The dates are {string.Join(", ", Dates)}");
		}

		foreach (var branch in history.Branches)
		{
			var name = Names.Find(n => n.Id == GitAnimation.BranchId(branch.Name));

			// What stands at a branch starts at the left of its name.
			bool IsUnder(Box box) => name is null || (box.Top >= name.Box.Bottom - Slack && Math.Abs(box.Left - name.Box.Left) < Slack);
			if (branch.Details.About is { } about && Solid(about) is { Length: > 0 } words && !Abouts.Exists(a => Solid(a.Words) == words && IsUnder(a.Box)))
			{
				problems.Add($"The sentence of {branch.Name} is missing");
			}

			CheckNotes(branch.Details.Notes, branch.Name, IsUnder);
		}

		CheckScale(history, document.Direction ?? GitDirection.LR, problems);
		return problems;
	}

	private void CheckScale(GitHistory history, GitDirection direction, List<string> problems)
	{
		if (history.Times is not { } times)
		{
			if (Breaks.Count > 0)
			{
				problems.Add("A graph without a scale has a break");
			}

			return;
		}

		// How far something is along the lanes.
		double Along(double x, double y) => direction switch { GitDirection.LR => x, GitDirection.TB => y, _ => -y };
		var ranks = history.Commits.OrderBy(c => c.Rank).DistinctBy(c => c.Rank).Select(c => this[c.Data.DrawnId]).ToList();
		var words = Enumerable.Range(1, Math.Max(0, ranks.Count - 1)).Select(i => GitMoment.Between(times[i - 1], times[i])).ToList();
		for (var i = 1; i < ranks.Count; i++)
		{
			var (from, to) = (ranks[i - 1], ranks[i]);
			var (start, end) = (Along(from.X, from.Y), Along(to.X, to.Y));
			if (end < start)
			{
				// Only a new row starts at the left again, and it is under the one before.
				if (direction != GitDirection.LR || to.Y <= from.Y)
				{
					problems.Add($"{to} stands before {from}");
				}

				continue;
			}

			for (var b = 0; b < Breaks.Count; b++)
			{
				var gap = Breaks[b].Box;
				var middle = Along((gap.Left + gap.Right) / 2, (gap.Top + gap.Bottom) / 2);
				var isInRow = direction != GitDirection.LR || (gap.Top < from.Y && gap.Bottom > from.Y && gap.Top < to.Y && gap.Bottom > to.Y);
				if (isInRow && middle > start && middle < end && BreakTexts[b].Words != words[i - 1])
				{
					problems.Add($"{BreakTexts[b]} is between {from} and {to}, which are {words[i - 1]} apart");
				}
			}
		}

		problems.AddRange(BreakTexts.Where(t => !words.Contains(t.Words)).Select(t => $"No gap is as long as {t}"));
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

		foreach (var text in Labels.Concat(Dates).Concat(Abouts).Concat(BreakTexts).Concat(FrameTexts))
		{
			text.Colors.ForEach(c => Check(c, page, DiagramTones.TextContrast, text));
		}

		foreach (var chip in Names.Concat(Tags).Concat(Marks))
		{
			Check(chip.Text.Colors[0], SchemeColor.FromKhroma(chip.Fill), DiagramTones.TextContrast, chip);
		}

		foreach (var note in Notes)
		{
			note.Texts.ForEach(t => Check(t.Colors[0], SchemeColor.FromKhroma(note.Fill), DiagramTones.TextContrast, t));
		}

		Breaks.ForEach(b => Check(b.Color, page, DiagramTones.LineContrast, b.Box));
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

	/// <summary>A note in the graph, with its heading first where it has one.</summary>
	public sealed class Note
	{
		internal Note(XElement element)
		{
			Texts = [.. element.Elements().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0).Select(e => new Text(e))];
			var rect = element.Elements().First(e => e.Name.LocalName == "rect");
			Box = BoxOf($"The note {Words}", rect);
			Fill = (string)rect.Attribute("fill")!;
		}

		public List<Text> Texts { get; }

		public string Words => string.Join(": ", Texts.Select(t => t.Words));

		public string Fill { get; }

		public Box Box { get; }

		public override string ToString() => Box.ToString();
	}

	public sealed class Break
	{
		internal Break(XElement element)
		{
			var edges = element.Elements().Last();
			Color = (string)edges.Attribute("stroke")!;
			var numbers = ((string)edges.Attribute("d")!).Split(['M', 'L', ','], StringSplitOptions.RemoveEmptyEntries).Select(Parse).ToList();
			var (x, y) = (numbers.Where((_, i) => i % 2 == 0).ToList(), numbers.Where((_, i) => i % 2 == 1).ToList());
			Box = new Box("stm-git-break", x.Min(), y.Min(), x.Max(), y.Max());
		}

		public string Color { get; }

		public Box Box { get; }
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
