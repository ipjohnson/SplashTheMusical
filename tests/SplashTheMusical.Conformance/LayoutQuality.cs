using System.Globalization;
using System.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Where a crossing lies, from the innermost cluster whose box holds the crossing point, the run of that point. An edge
/// is local to the run when both its ends are leaves that are children of the run's node, and crosses the run's border
/// when an end lies outside it.
/// </summary>
internal enum CrossingKind
{
	/// <summary>In the root's run, both edges local: as on a flat graph.</summary>
	RootLeaves,

	/// <summary>In a cluster's run, both edges local: between the children of one container.</summary>
	ContainerChildren,

	/// <summary>In a cluster's run, one edge or both cross that cluster's border.</summary>
	Border,

	/// <summary>
	/// In any run, both edges inside it, ending on or inside one container of the run at the same side of the crossing,
	/// so that the order of that container's ports decides it.
	/// </summary>
	OneContainer,

	/// <summary>In any run, both edges inside it, one of them ending on a container of the run or inside one, other than <see cref="OneContainer"/>.</summary>
	ContainersInRun,
}

/// <summary>The four quantities of a layout, summed over the ELK calls of a case.</summary>
/// <param name="Kinds">The crossings by <see cref="CrossingKind"/>, indexed by its value.</param>
internal sealed record LayoutMeasures(int Crossings, double Length, int Bends, double Area, int[] Kinds)
{
	public static LayoutMeasures Zero => new(0, 0, 0, 0, new int[KindCount]);

	public static int KindCount => Enum.GetValues<CrossingKind>().Length;

	public LayoutMeasures Add(LayoutMeasures other) =>
		new(Crossings + other.Crossings, Length + other.Length, Bends + other.Bends, Area + other.Area, [.. Kinds.Zip(other.Kinds, (a, b) => a + b)]);
}

/// <summary>A case scored by <see cref="LayoutQuality"/>.</summary>
/// <param name="Nested">Whether a call has a node whose parent is not the root.</param>
/// <param name="ThirdParty">Whether the case is a <c>gh-</c> or <c>ms-</c> case of <see cref="ElkRecords.IsThirdParty"/>.</param>
/// <param name="Score">The case's score on <see cref="ElkLayoutComparer"/>'s measures over all its calls.</param>
/// <param name="Error">The first exception the engine threw, or null. The engine's measures are then those of the calls it laid out.</param>
internal sealed record QualityCase(
	string Case,
	bool Nested,
	bool ThirdParty,
	LayoutMeasures Elk,
	LayoutMeasures Engine,
	ElkLayoutScore Score,
	string? Error)
{
	public int Extra => Engine.Crossings - Elk.Crossings;

	/// <summary>The first of the comparer's measures the case fails, or null when it passes all four.</summary>
	public string? FirstDifference => Score switch
	{
		{ All: true } => null,
		{ LayerFailure: not null } => "layers",
		{ OrderFailure: not null } => "order",
		{ BoxFailure: not null } => "boxes",
		_ => "bends",
	};
}

/// <summary>
/// The quality of the layered engine's layouts beside ELK's, by edge crossings, edge length, bends and canvas area, on
/// every recording of the corpus, third-party cases included. <c>mise run layout-quality</c> writes the report.
/// </summary>
internal static class LayoutQuality
{
	/// <summary>The environment variable that writes <see cref="FilePath"/> when it is set to any value.</summary>
	public const string WriteVariable = "STM_WRITE_QUALITY";

	/// <summary>How far a segment's end must lie from the other segment's line for the two to cross, in pixels.</summary>
	public const double SideTolerance = 0.5;

	public static string FilePath => Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "layered-layout", "quality.md");

	/// <summary>
	/// Every case of the corpus with a layered call, in ordinal order, laid out by <paramref name="engine"/> and by ELK.
	/// <paramref name="only"/> keeps the cases it holds for, by name.
	/// </summary>
	public static List<QualityCase> Run(string corpus, Func<ElkInputGraph, CandidateLayout> engine, Func<string, bool>? only = null)
	{
		var files = ElkRecords.Files(corpus, thirdParty: true).Where(f => only is null || only(f[..^".elk.txt".Length])).ToList();
		return [.. files
			.AsParallel()
			.AsOrdered()
			.Select(file => Score(file[..^".elk.txt".Length], ElkRecords.ReadLayered(Path.Combine(corpus, file)), engine))
			.Where(c => c is not null)
			.Select(c => c!)];
	}

	/// <summary>Whether the call has a node whose parent is not the root.</summary>
	public static bool IsNested(ElkInputGraph graph) => graph.Nodes.Any(n => n.Parent != graph.Root);

	private static QualityCase? Score(string name, List<ElkRecord> records, Func<ElkInputGraph, CandidateLayout> engine)
	{
		if (records.Count == 0)
		{
			return null;
		}

		var (elk, mine, nested) = (LayoutMeasures.Zero, LayoutMeasures.Zero, false);
		var scores = new List<ElkLayoutScore>();
		string? error = null;
		foreach (var record in records)
		{
			var graph = new ElkInputGraph(record.Input);
			nested |= IsNested(graph);
			var expected = ElkLayoutComparer.ElkLayout(record, graph);
			elk = elk.Add(Measure(graph, expected));
			try
			{
				var actual = engine(graph);
				scores.Add(ElkLayoutComparer.Score(graph, expected, actual));
				mine = mine.Add(Measure(graph, actual));
			}
			catch (Exception exception)
			{
				error ??= $"{exception.GetType().Name}: {exception.Message}";
				scores.Add(ElkLayoutScore.Failed(error));
			}
		}

		var score = new ElkLayoutScore(
			scores.Select(s => s.LayerFailure).FirstOrDefault(f => f is not null),
			scores.Select(s => s.OrderFailure).FirstOrDefault(f => f is not null),
			scores.Select(s => s.BoxFailure).FirstOrDefault(f => f is not null),
			scores.Select(s => s.BendFailure).FirstOrDefault(f => f is not null));
		return new QualityCase(name, nested, ElkRecords.IsThirdParty(name), elk, mine, score, error);
	}

	/// <summary>The crossings, total edge length, bends and canvas area of a layout of <paramref name="graph"/>.</summary>
	public static LayoutMeasures Measure(ElkInputGraph graph, CandidateLayout layout)
	{
		var kinds = new int[LayoutMeasures.KindCount];
		var crossings = Crossings(layout);
		var edges = graph.Edges.ToDictionary(e => e.Id, StringComparer.Ordinal);
		foreach (var (a, b, point) in crossings)
		{
			kinds[(int)Kind(graph, layout, edges[a], edges[b], point)]++;
		}

		var length = 0.0;
		var bends = 0;
		foreach (var route in layout.Edges.Values)
		{
			for (var i = 1; i < route.Count; i++)
			{
				length += Math.Sqrt(((route[i].X - route[i - 1].X) * (route[i].X - route[i - 1].X)) + ((route[i].Y - route[i - 1].Y) * (route[i].Y - route[i - 1].Y)));
			}

			bends += ElkLayoutComparer.Bends(route);
		}

		return new LayoutMeasures(crossings.Count, length, bends, layout.Width * layout.Height, kinds);
	}

	/// <summary>
	/// Each pair of different edges whose routes have two segments that cross at a point inside both, with the first such
	/// point: each segment's ends lie on opposite sides of the other's line, each more than <see cref="SideTolerance"/>
	/// from it. Collinear runs, such as a trunk two edges share, and an end that touches the other segment do not count.
	/// Two edges count once however often they cross.
	/// </summary>
	public static List<(string A, string B, (double X, double Y) Point)> Crossings(CandidateLayout layout)
	{
		var edges = layout.Edges.OrderBy(p => p.Key, StringComparer.Ordinal).ToList();
		var found = new List<(string, string, (double, double))>();
		for (var i = 0; i < edges.Count; i++)
		{
			for (var j = i + 1; j < edges.Count; j++)
			{
				if (FirstCross(edges[i].Value, edges[j].Value) is { } point)
				{
					found.Add((edges[i].Key, edges[j].Key, point));
				}
			}
		}

		return found;
	}

	private static (double X, double Y)? FirstCross(IReadOnlyList<(double X, double Y)> a, IReadOnlyList<(double X, double Y)> b)
	{
		for (var s = 1; s < a.Count; s++)
		{
			for (var t = 1; t < b.Count; t++)
			{
				if (Cross(a[s - 1], a[s], b[t - 1], b[t]) is { } point)
				{
					return point;
				}
			}
		}

		return null;
	}

	/// <summary>The point where segments <paramref name="p1"/>–<paramref name="p2"/> and <paramref name="q1"/>–<paramref name="q2"/> cross, or null.</summary>
	public static (double X, double Y)? Cross((double X, double Y) p1, (double X, double Y) p2, (double X, double Y) q1, (double X, double Y) q2)
	{
		if (Math.Max(p1.X, p2.X) < Math.Min(q1.X, q2.X) || Math.Max(q1.X, q2.X) < Math.Min(p1.X, p2.X)
			|| Math.Max(p1.Y, p2.Y) < Math.Min(q1.Y, q2.Y) || Math.Max(q1.Y, q2.Y) < Math.Min(p1.Y, p2.Y))
		{
			return null;
		}

		var (lengthP, lengthQ) = (Length(p1, p2), Length(q1, q2));
		if (lengthP <= SideTolerance || lengthQ <= SideTolerance)
		{
			return null;
		}

		var (d1, d2) = (Side(q1, q2, p1) / lengthQ, Side(q1, q2, p2) / lengthQ);
		var (d3, d4) = (Side(p1, p2, q1) / lengthP, Side(p1, p2, q2) / lengthP);
		if (!Opposite(d1, d2) || !Opposite(d3, d4))
		{
			return null;
		}

		var share = d1 / (d1 - d2);
		return (p1.X + (share * (p2.X - p1.X)), p1.Y + (share * (p2.Y - p1.Y)));

		static bool Opposite(double a, double b) => Math.Abs(a) > SideTolerance && Math.Abs(b) > SideTolerance && Math.Sign(a) != Math.Sign(b);
	}

	/// <summary>The <see cref="CrossingKind"/> of a crossing of edges <paramref name="a"/> and <paramref name="b"/> at <paramref name="point"/>.</summary>
	public static CrossingKind Kind(ElkInputGraph graph, CandidateLayout layout, ElkInputEdge a, ElkInputEdge b, (double X, double Y) point)
	{
		var run = graph.Root;
		var depth = 0;
		foreach (var cluster in graph.Clusters)
		{
			if (layout.Boxes.TryGetValue(cluster, out var box)
				&& point.X > box.X && point.X < box.X + box.Width && point.Y > box.Y && point.Y < box.Y + box.Height
				&& Depth(graph, cluster) is var d && d > depth)
			{
				(run, depth) = (cluster, d);
			}
		}

		var (first, second) = (Relation(graph, a, run), Relation(graph, b, run));
		if (run != graph.Root && (first == EdgeRelation.Across || second == EdgeRelation.Across))
		{
			return CrossingKind.Border;
		}

		if (first == EdgeRelation.Local && second == EdgeRelation.Local)
		{
			return run == graph.Root ? CrossingKind.RootLeaves : CrossingKind.ContainerChildren;
		}

		var (aSource, aTarget) = (ChildOf(graph, run, a.SourceCluster ?? a.Source), ChildOf(graph, run, a.TargetCluster ?? a.Target));
		var (bSource, bTarget) = (ChildOf(graph, run, b.SourceCluster ?? b.Source), ChildOf(graph, run, b.TargetCluster ?? b.Target));
		return (aSource == bSource && graph.Children[aSource].Count > 0) || (aTarget == bTarget && graph.Children[aTarget].Count > 0)
			? CrossingKind.OneContainer
			: CrossingKind.ContainersInRun;
	}

	private enum EdgeRelation
	{
		Local,
		Inside,
		Across,
	}

	private static EdgeRelation Relation(ElkInputGraph graph, ElkInputEdge edge, string run)
	{
		var (source, target) = (edge.SourceCluster ?? edge.Source, edge.TargetCluster ?? edge.Target);
		if (!Below(graph, source, run) || !Below(graph, target, run))
		{
			return EdgeRelation.Across;
		}

		return graph.Parents[source] == run && graph.Parents[target] == run && graph.Children[source].Count == 0 && graph.Children[target].Count == 0
			? EdgeRelation.Local
			: EdgeRelation.Inside;
	}

	/// <summary>The child of <paramref name="run"/> that is or holds <paramref name="node"/>, which lies inside it.</summary>
	private static string ChildOf(ElkInputGraph graph, string run, string node)
	{
		while (graph.Parents[node] != run)
		{
			node = graph.Parents[node];
		}

		return node;
	}

	/// <summary>Whether <paramref name="node"/> lies inside <paramref name="ancestor"/>, not the same node.</summary>
	private static bool Below(ElkInputGraph graph, string node, string ancestor)
	{
		for (var parent = graph.Parents.GetValueOrDefault(node); parent is not null; parent = graph.Parents.GetValueOrDefault(parent))
		{
			if (parent == ancestor)
			{
				return true;
			}
		}

		return false;
	}

	private static int Depth(ElkInputGraph graph, string node)
	{
		var depth = 0;
		for (var parent = graph.Parents.GetValueOrDefault(node); parent is not null; parent = graph.Parents.GetValueOrDefault(parent))
		{
			depth++;
		}

		return depth;
	}

	private static double Side((double X, double Y) a, (double X, double Y) b, (double X, double Y) c) =>
		((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));

	private static double Length((double X, double Y) a, (double X, double Y) b) =>
		Math.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)));

	/// <summary>The report <c>mise run layout-quality</c> writes to <see cref="FilePath"/>.</summary>
	public static string Render(IReadOnlyList<QualityCase> cases, string mermaid)
	{
		var text = new StringBuilder();
		text.Append("# Layout quality of the layered engine beside ELK\n\n");
		text.Append(CultureInfo.InvariantCulture, $"STM's layered engine and the ELK layouts mermaid.js {mermaid} recorded, on the {Count(cases.Count)} corpus cases with a layered\n");
		text.Append("ELK call, third-party cases included. `mise run layout-quality` writes this file from `LayoutQuality` in\n");
		text.Append("`tests/SplashTheMusical.Conformance`.\n\n");
		text.Append("- **Crossings**: the pairs of different edges whose routes have two segments that cross at a point inside both,\n");
		text.Append(CultureInfo.InvariantCulture, $"  each segment's ends more than {SideTolerance} from the other's line on opposite sides. Shared trunks and touching ends\n");
		text.Append("  do not count, and two edges count once however often they cross.\n");
		text.Append("- **Length**: the length of every edge's route. **Bends**: the bends `ElkLayoutComparer.Bends` counts.\n");
		text.Append("  **Area**: the canvas's width times its height.\n");
		text.Append("- **Match**: the case passes all four measures of `ElkLayoutComparer`, as in `mise run baseline`.\n");
		text.Append("- A case is nested when one of its calls has a node whose parent is not the root. A case's quantities are the sums\n");
		text.Append("  over its calls.\n\n");

		var errors = cases.Count(c => c.Error is not null);
		if (errors > 0)
		{
			text.Append(CultureInfo.InvariantCulture, $"The engine threw on {Count(errors)} cases. Their engine quantities count only the calls it laid out.\n\n");
		}

		text.Append("## By group\n\n");
		text.Append("| Group | Cases | Match | More crossings | Equal | Fewer | Crossings ELK | STM | Length ELK | STM | Bends ELK | STM | Area ELK | STM |\n");
		text.Append("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|\n");
		foreach (var (group, keep) in Groups)
		{
			Row(text, group, [.. cases.Where(keep)]);
		}

		text.Append('\n');
		text.Append("Lengths are in thousands of pixels and areas in millions of square pixels.\n\n");

		text.Append("## Nested cases by their first difference\n\n");
		text.Append("| First difference | Cases | More crossings | Equal | Fewer | Crossings ELK | STM |\n|---|---:|---:|---:|---:|---:|---:|\n");
		var nested = cases.Where(c => c.Nested).ToList();
		foreach (var first in new string?[] { null, "layers", "order", "boxes", "bends" })
		{
			var group = nested.Where(c => c.FirstDifference == first).ToList();
			text.Append(CultureInfo.InvariantCulture, $"| {first ?? "none"} | {Count(group.Count)} | {Count(group.Count(c => c.Extra > 0))} | {Count(group.Count(c => c.Extra == 0))} | {Count(group.Count(c => c.Extra < 0))} | {Count(group.Sum(c => c.Elk.Crossings))} | {Count(group.Sum(c => c.Engine.Crossings))} |\n");
		}

		text.Append("\n## Crossings of nested cases by kind\n\n");
		text.Append("Each crossing is put, by its first point, in the run of the innermost cluster whose box holds that point, the root's\n");
		text.Append("when none does. An edge is local to the run when both its ends are leaves that are children of the run's node.\n\n");
		text.Append("- **Root leaves**: in the root's run, both edges local, as on a flat graph.\n");
		text.Append("- **Container children**: in a container's run, both edges local.\n");
		text.Append("- **Border**: in a container's run, an edge with an end outside the container.\n");
		text.Append("- **One container's ports**: both edges inside the run and ending on or inside one container of the run at the same\n");
		text.Append("  end, so that the order of its ports decides the crossing.\n");
		text.Append("- **Containers in a run**: both edges inside the run, one of them ending on a container of the run or inside one,\n");
		text.Append("  but not at a container they share.\n\n");
		text.Append("| Kind | Layers match: ELK | STM | Extra | Layers differ: ELK | STM | Extra |\n|---|---:|---:|---:|---:|---:|---:|\n");
		var sameLayers = nested.Where(c => c.Score.SameLayers).ToList();
		var otherLayers = nested.Where(c => !c.Score.SameLayers).ToList();
		foreach (var kind in Enum.GetValues<CrossingKind>())
		{
			var (e1, s1) = (sameLayers.Sum(c => c.Elk.Kinds[(int)kind]), sameLayers.Sum(c => c.Engine.Kinds[(int)kind]));
			var (e2, s2) = (otherLayers.Sum(c => c.Elk.Kinds[(int)kind]), otherLayers.Sum(c => c.Engine.Kinds[(int)kind]));
			text.Append(CultureInfo.InvariantCulture, $"| {KindName(kind)} | {Count(e1)} | {Count(s1)} | {Signed(s1 - e1)} | {Count(e2)} | {Count(s2)} | {Signed(s2 - e2)} |\n");
		}

		text.Append("\n## The 20 cases with the most extra crossings\n\n");
		text.Append("| Case | Nested | Crossings ELK | STM | First difference |\n|---|---|---:|---:|---|\n");
		foreach (var c in cases.Where(c => c.Extra > 0).OrderByDescending(c => c.Extra).ThenBy(c => c.Case, StringComparer.Ordinal).Take(20))
		{
			text.Append(CultureInfo.InvariantCulture, $"| `{c.Case}` | {(c.Nested ? "yes" : "no")} | {c.Elk.Crossings} | {c.Engine.Crossings} | {c.FirstDifference ?? "none"} |\n");
		}

		return text.ToString();
	}

	public static readonly (string Name, Func<QualityCase, bool> Keep)[] Groups =
	[
		("Flat, upstream and own", c => !c.Nested && !c.ThirdParty),
		("Flat, third-party", c => !c.Nested && c.ThirdParty),
		("Nested, upstream and own", c => c.Nested && !c.ThirdParty),
		("Nested, third-party", c => c.Nested && c.ThirdParty),
		("**Flat**", c => !c.Nested),
		("**Nested**", c => c.Nested),
		("**All**", _ => true),
	];

	public static string KindName(CrossingKind kind) => kind switch
	{
		CrossingKind.RootLeaves => "Root leaves",
		CrossingKind.ContainerChildren => "Container children",
		CrossingKind.Border => "Border",
		CrossingKind.OneContainer => "One container's ports",
		_ => "Containers in a run",
	};

	private static void Row(StringBuilder text, string group, List<QualityCase> cases)
	{
		var matches = cases.Count(c => c.Score.All);
		text.Append(CultureInfo.InvariantCulture, $"| {group} | {Count(cases.Count)} | {Rate(matches, cases.Count)} | {Count(cases.Count(c => c.Extra > 0))} | {Count(cases.Count(c => c.Extra == 0))} | {Count(cases.Count(c => c.Extra < 0))} ");
		text.Append(CultureInfo.InvariantCulture, $"| {Count(cases.Sum(c => c.Elk.Crossings))} | {Count(cases.Sum(c => c.Engine.Crossings))} ");
		text.Append(CultureInfo.InvariantCulture, $"| {cases.Sum(c => c.Elk.Length) / 1e3:#,0.0} | {cases.Sum(c => c.Engine.Length) / 1e3:#,0.0} ");
		text.Append(CultureInfo.InvariantCulture, $"| {Count(cases.Sum(c => c.Elk.Bends))} | {Count(cases.Sum(c => c.Engine.Bends))} ");
		text.Append(CultureInfo.InvariantCulture, $"| {cases.Sum(c => c.Elk.Area) / 1e6:#,0.0} | {cases.Sum(c => c.Engine.Area) / 1e6:#,0.0} |\n");
	}

	public static string Rate(int part, int whole) =>
		whole == 0 ? "n/a" : string.Create(CultureInfo.InvariantCulture, $"{Count(part)} ({100.0 * part / whole:0.0}%)");

	public static string Count(int count) => count.ToString("#,0", CultureInfo.InvariantCulture);

	public static string Signed(int count) => count.ToString("+#,0;-#,0;0", CultureInfo.InvariantCulture);
}
