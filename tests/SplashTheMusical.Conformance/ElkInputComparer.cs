using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>One input line of an <c>.elk.txt</c> file: its text fields, and its numbers, which compare within a tolerance.</summary>
internal sealed record ElkInputLine(string Text, IReadOnlyList<double?> Numbers);

/// <summary>A case's ELK input against the recorded one: the differences, none when they are equal.</summary>
internal sealed record ElkInputOutcome(string Case, string Type, bool Nested, IReadOnlyList<string> Differences)
{
	public bool Same => Differences.Count == 0;
}

/// <summary>
/// The graph <see cref="FlowchartElk"/> builds for a corpus case against the input lines of the case's
/// <c>.elk.txt</c> recording: every node with its parent and size, every option of a node and an edge label in key
/// order, every label with its text and size, and every edge with its ends, in the order mermaid.js gave them to ELK.
/// </summary>
internal static class ElkInputComparer
{
	/// <summary>How far a size may be off, in user units.</summary>
	public const double Tolerance = 0.01;

	/// <summary>The types whose modules build the ELK input.</summary>
	public static readonly string[] Types = ["flowchart", "state", "class", "er", "requirement", "agentflow", "usecase"];

	private static readonly Mermaid Stm = new(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Unlimited });

	/// <summary>The outcome of every recording of the <see cref="Types"/> but the hand-drawn ones, in ordinal order of the files.</summary>
	public static List<ElkInputOutcome> Run(string corpus)
	{
		var outcomes = new List<ElkInputOutcome>();
		foreach (var file in ElkRecords.Files(corpus))
		{
			var type = file[..file.IndexOf('/', StringComparison.Ordinal)];
			if (!Types.Contains(type))
			{
				continue;
			}

			var name = file[..^".elk.txt".Length];
			if (IsHandDrawn(corpus, name))
			{
				continue;
			}

			var records = ElkRecords.Read(Path.Combine(corpus, file));
			var nested = records.Any(r => r.Input.Nodes.Any(n => n.Parent is not null && n.Parent != "root"));
			outcomes.Add(new ElkInputOutcome(name, type, nested, Differences(CorpusComparison.Source(corpus, name), records)));
		}

		return outcomes;
	}

	/// <summary>How many recordings of <paramref name="type"/> <see cref="Run"/> leaves out for the hand-drawn look.</summary>
	public static int HandDrawnCount(string corpus, string type) =>
		ElkRecords.Files(corpus)
			.Where(file => Types.Contains(type) && file.StartsWith(type + "/", StringComparison.Ordinal))
			.Count(file => IsHandDrawn(corpus, file[..^".elk.txt".Length]));

	/// <summary>
	/// Whether the case asks for the hand-drawn look, which <see cref="Run"/> leaves out, as the dagre input tests do:
	/// mermaid.js sizes its nodes from roughjs's random strokes, and the plan holds that look to L2.
	/// </summary>
	public static bool IsHandDrawn(string corpus, string name) =>
		OracleFiles.Read(corpus, name).Facts.Contains("config\tlook\t\"handDrawn\"");

	/// <summary>How the graphs STM builds for the source differ from the recorded calls.</summary>
	public static List<string> Differences(string source, IReadOnlyList<ElkRecord> records)
	{
		var graph = Build(source);
		if (graph is null)
		{
			return ["refused"];
		}

		if (records.Count != 1)
		{
			return [$"calls 1, mermaid {records.Count}"];
		}

		return Compare(Generated(Lines(records[0].Input)), Generated(Lines(graph)));
	}

	/// <summary>
	/// The lines with each region's <c>generateId</c> id, <c>id-&lt;random&gt;-N</c>, named <c>id-generated-K</c> by the
	/// order the regions first appear, as <see cref="StateDagreInputTests"/> names them, because mermaid.js's N counts
	/// across the page and STM's does not.
	/// </summary>
	public static List<ElkInputLine> Generated(IReadOnlyList<ElkInputLine> lines)
	{
		var names = new Dictionary<string, string>(StringComparer.Ordinal);
		string Name(string token)
		{
			var end = StateDagreInputTests.GeneratedEnd(token);
			if (end < 0)
			{
				return token;
			}

			var stem = token[..end];
			if (!names.TryGetValue(stem, out var name))
			{
				names[stem] = name = "id-generated-" + (names.Count + 1).ToString(CultureInfo.InvariantCulture);
			}

			return name + token[end..];
		}

		return [.. lines.Select(line => line with { Text = string.Join(' ', line.Text.Split(' ').Select(Name)) })];
	}

	/// <summary>The ELK input STM builds for the source, or null when STM refuses it or it is not of the <see cref="Types"/>.</summary>
	public static ElkGraph? Build(string source)
	{
		if (!Stm.TryParse(source, out var document, out _) || document is null)
		{
			return null;
		}

		var config = MermaidConfig.Resolve(StmFactsProvider.OracleSite, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return document switch
		{
			FlowchartDocument flowchart => new FlowchartModule(flowchart.DiagramType).ElkInput(flowchart, context),
			StateDocument state => StateLayoutStep.ElkInput(state, context),
			ClassDocument diagram => ClassLayoutStep.ElkInput(diagram, context),
			ErDocument er => ErLayoutStep.ElkInput(er, context),
			RequirementDocument requirement => RequirementLayoutStep.ElkInput(requirement, context),
			AgentflowDocument agentflow => AgentflowLayoutStep.ElkInput(agentflow, context),
			UsecaseDocument usecase => UsecaseLayoutStep.ElkInput(usecase, context),
			_ => null,
		};
	}

	/// <summary>The recorded input as lines: the nodes, the options, the labels and the edges, each in the recorded order.</summary>
	public static List<ElkInputLine> Lines(ElkInput input)
	{
		var lines = new List<ElkInputLine>();
		lines.AddRange(input.Nodes.Select(n => new ElkInputLine($"node {n.Id} in {n.Parent}", [n.Width, n.Height, n.X, n.Y])));
		lines.AddRange(input.Ports.Select(p => new ElkInputLine($"port {p.Id} of {p.Node}", [p.Width, p.Height, p.X, p.Y])));
		lines.AddRange(input.Options.Select(o => Option(o.IsProperty ? "property" : "option", o.OwnerKind, o.Owner, o.LabelIndex, o.Key, o.Value)));
		lines.AddRange(input.Labels.Select(l => new ElkInputLine($"label {l.OwnerKind} {l.Owner} #{l.Index} \"{l.Text}\"", [l.Width, l.Height, l.X, l.Y])));
		lines.AddRange(input.Edges.Select(e => new ElkInputLine($"edge {e.Id} in {e.Container} {string.Join(' ', e.Sources)} -> {string.Join(' ', e.Targets)}", [])));
		return lines;
	}

	/// <summary>STM's graph as lines in the same order, walked as the oracle walks ELK's graph.</summary>
	public static List<ElkInputLine> Lines(ElkGraph graph)
	{
		var nodes = new List<ElkInputLine>();
		var options = new List<ElkInputLine>();
		var labels = new List<ElkInputLine>();
		Walk(graph.Root, nodes, options, labels);
		var edges = new List<ElkInputLine>();
		foreach (var edge in graph.Edges)
		{
			edges.Add(new ElkInputLine($"edge {edge.Id} in root {edge.Source} -> {edge.Target}", []));
			for (var index = 0; index < edge.Labels.Count; index++)
			{
				var label = edge.Labels[index];
				labels.Add(new ElkInputLine($"label edge {edge.Id} #{index} \"{label.Text}\"", [label.Width, label.Height, null, null]));
				options.AddRange(label.LayoutOptions.Select(o => Option("option", "edge-label", edge.Id, index, o.Key, o.Value)));
			}
		}

		return [.. nodes, .. options, .. labels, .. edges];
	}

	private static void Walk(ElkGraphNode node, List<ElkInputLine> nodes, List<ElkInputLine> options, List<ElkInputLine> labels)
	{
		nodes.Add(new ElkInputLine($"node {node.Id} in {node.Parent}", [node.Width, node.Height, null, null]));
		foreach (var (key, value) in node.LayoutOptions ?? [])
		{
			if (value is not null)
			{
				options.Add(Option("option", "node", node.Id, null, key, value));
			}
		}

		for (var index = 0; index < node.Labels.Count; index++)
		{
			var label = node.Labels[index];
			labels.Add(new ElkInputLine($"label node {node.Id} #{index} \"{label.Text}\"", [label.Width, label.Height, null, null]));
		}

		foreach (var child in node.Children ?? [])
		{
			Walk(child, nodes, options, labels);
		}
	}

	/// <summary>An option line. A value such as <c>(57.046875, 0)</c> keeps its numbers apart, so they compare within the tolerance.</summary>
	private static ElkInputLine Option(string kind, string ownerKind, string owner, int? labelIndex, string key, string value)
	{
		var prefix = $"{kind} {ownerKind} {owner}{(labelIndex is { } i ? " #" + i.ToString(CultureInfo.InvariantCulture) : "")} {key}";
		if (value.Length > 2 && value[0] == '(' && value[^1] == ')' && value[1..^1].Split(", ") is { Length: 2 } parts
			&& double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var a)
			&& double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var b))
		{
			return new ElkInputLine(prefix + " (#, #)", [a, b]);
		}

		return new ElkInputLine(prefix + " " + value, []);
	}

	/// <summary>The differences of two graphs' lines, the first of each kind of line that differs.</summary>
	public static List<string> Compare(IReadOnlyList<ElkInputLine> expected, IReadOnlyList<ElkInputLine> actual)
	{
		var differences = new List<string>();
		foreach (var kind in (string[])["node", "port", "option", "label", "edge"])
		{
			var e = expected.Where(l => l.Text.StartsWith(kind + " ", StringComparison.Ordinal)).ToList();
			var a = actual.Where(l => l.Text.StartsWith(kind + " ", StringComparison.Ordinal)).ToList();
			for (var i = 0; i < Math.Max(e.Count, a.Count); i++)
			{
				if (i >= a.Count)
				{
					differences.Add($"{kind} #{i} missing, mermaid {Show(e[i])}");
					break;
				}

				if (i >= e.Count)
				{
					differences.Add($"{kind} #{i} {Show(a[i])}, mermaid has none");
					break;
				}

				if (!Same(e[i], a[i]))
				{
					differences.Add($"{kind} #{i} {Show(a[i])}, mermaid {Show(e[i])}");
					break;
				}
			}
		}

		return differences;
	}

	private static bool Same(ElkInputLine expected, ElkInputLine actual) =>
		expected.Text == actual.Text
		&& expected.Numbers.Count == actual.Numbers.Count
		&& expected.Numbers.Zip(actual.Numbers).All(p => p.First is null ? p.Second is null : p.Second is { } s && Math.Abs(s - p.First.Value) <= Tolerance);

	private static string Show(ElkInputLine line)
	{
		var text = line.Text.Replace("\n", "\\n", StringComparison.Ordinal).Replace("\t", "\\t", StringComparison.Ordinal);
		return line.Numbers.All(n => n is null)
			? text
			: text + " " + string.Join(' ', line.Numbers.Select(n => n is { } v ? v.ToString("0.###", CultureInfo.InvariantCulture) : "_"));
	}
}
