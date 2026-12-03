using System.Globalization;
using System.Text;

namespace SplashTheMusical.Conformance;

/// <summary>A stage of <c>docs/layered-layout/design.md</c> and the measure that scores it alone.</summary>
/// <param name="Id">The stage's number in the design, such as <c>S1</c>.</param>
/// <param name="HeldStill">What the measure gives the stage from ELK's recorded result.</param>
/// <param name="Passes">When a recorded ELK call passes the measure.</param>
/// <param name="AppliesTo">The ELK calls the measure applies to.</param>
internal sealed record ElkStageMeasure(string Id, string Stage, string Measure, string HeldStill, string Passes, string AppliesTo);

/// <summary>
/// One way of doing a stage, scored by the stage's measure: a spike of the design, or a stage of the engine.
/// </summary>
/// <param name="Stage">The <see cref="ElkStageMeasure.Id"/> of the stage.</param>
/// <param name="Score">
/// Runs the approach on one ELK call and scores its output with the stage's measure in <see cref="ElkStageComparer"/>.
/// Null when the measure does not apply to the call, or when the approach cannot run with the earlier stages held still.
/// </param>
internal sealed record ElkStageEntry(string Stage, string Name, Func<ElkStageCase, bool?> Score);

/// <summary>An entry's outcome on one corpus case, over every ELK call the case records: null when it applies to none.</summary>
internal sealed record ElkStageOutcome(string Case, string Type, bool Nested, ElkStageEntry Entry, bool? Passed);

/// <summary>
/// One recorded ELK call with what a stage measure holds still: ELK's layers and order, read as
/// <see cref="ElkLayoutComparer"/> reads them, ELK's orientation of each edge, its node boxes, routes and label boxes.
/// </summary>
internal sealed class ElkStageCase
{
	public ElkStageCase(string corpus, string name, ElkRecord record)
	{
		Corpus = corpus;
		Name = name;
		Record = record;
		Graph = new ElkInputGraph(record.Input);
		Elk = ElkLayoutComparer.ElkLayout(record, Graph);
		Layers = ElkLayoutComparer.Layers(Graph, Elk);
		var layerOf = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < Layers.Count; i++)
		{
			foreach (var id in Layers[i])
			{
				layerOf[id] = i;
			}
		}

		LayerOf = layerOf;
		Model = Graph.Leaves.Select((id, i) => (id, i)).ToDictionary(p => p.id, p => p.i, StringComparer.Ordinal);
		Edges = [.. Graph.Edges.Where(e => e.Source != e.Target && layerOf.ContainsKey(e.Source) && layerOf.ContainsKey(e.Target))];
		Oriented = [.. Edges
			.Where(e => layerOf[e.Source] != layerOf[e.Target])
			.Select(e => layerOf[e.Source] < layerOf[e.Target] ? (e.Id, e.Source, e.Target) : (e.Id, e.Target, e.Source))];
		ElkReversed = ReadReversed(layerOf);
		PortEdges = [.. Edges.Select((e, i) => (Index: i, Edge: e)).Where(p =>
			p.Edge.SourceCluster is null
			&& p.Edge.TargetCluster is null
			&& layerOf[p.Edge.Source] != layerOf[p.Edge.Target]
			&& Elk.Edges.TryGetValue(p.Edge.Id, out var points)
			&& points.Count >= 2)];
		CentreLabels = ReadCentreLabels();
		BlankCentreLabels = ReadCentreLabels(blank: true);
		EndLabels = ReadEndLabels();
		Components = ReadComponents();
		ElkComponents = Components is { } components
			? [.. components
				.OrderBy(k => k.Min(id => Horizontal ? Elk.Boxes[id].Y : Elk.Boxes[id].X))
				.ThenBy(k => k.Min(id => Horizontal ? Elk.Boxes[id].X : Elk.Boxes[id].Y))]
			: null;
	}

	public string Corpus { get; }

	/// <summary>The case's path in <c>corpus/</c>, without its extension.</summary>
	public string Name { get; }

	public ElkRecord Record { get; }

	public ElkInputGraph Graph { get; }

	/// <summary>ELK's result, with every box and route in the root's coordinates.</summary>
	public CandidateLayout Elk { get; }

	public IReadOnlyList<IReadOnlyList<string>> Layers { get; }

	public IReadOnlyDictionary<string, int> LayerOf { get; }

	/// <summary>Each leaf's index in the input order.</summary>
	public IReadOnlyDictionary<string, int> Model { get; }

	/// <summary>The edges between two leaves of ELK's layers that are not self loops, in input order.</summary>
	public IReadOnlyList<ElkInputEdge> Edges { get; }

	/// <summary>Each edge of <see cref="Edges"/> whose ends ELK put in different layers, from its earlier end to its later one.</summary>
	public IReadOnlyList<(string Id, string V, string W)> Oriented { get; }

	/// <summary>
	/// Whether ELK reversed each edge whose ends are in different layers: its target is in an earlier layer of the graph
	/// laid out on its own that holds both ends.
	/// </summary>
	public IReadOnlyDictionary<string, bool> ElkReversed { get; }

	/// <summary>The edges between leaves of different layers with an ELK route, with their index in <see cref="Edges"/>.</summary>
	public IReadOnlyList<(int Index, ElkInputEdge Edge)> PortEdges { get; }

	/// <summary>ELK's box of each sized centre label of an edge that is not a self loop, in the root's coordinates.</summary>
	public IReadOnlyDictionary<string, LayoutBox> CentreLabels { get; }

	/// <summary>
	/// ELK's box, of size 0, of each centre label whose text is white space, which takes a layer as a sized one does. No
	/// measure scores them.
	/// </summary>
	public IReadOnlyDictionary<string, LayoutBox> BlankCentreLabels { get; }

	/// <summary>
	/// ELK's box of each sized head or tail label of an edge that is not a self loop, in the root's coordinates, with the
	/// node at its end: the edge's target for a head label and its source for a tail label.
	/// </summary>
	public IReadOnlyList<(string Edge, string Node, bool Head, LayoutBox Box)> EndLabels { get; }

	/// <summary>The root's connected components in model order, or null when it has fewer than two.</summary>
	public IReadOnlyList<IReadOnlyList<string>>? Components { get; }

	/// <summary><see cref="Components"/> in ELK's order across the layout direction.</summary>
	public IReadOnlyList<IReadOnlyList<string>>? ElkComponents { get; }

	public bool Horizontal => Graph.Direction is "RIGHT" or "LEFT";

	/// <summary>A point's coordinate across the layout direction.</summary>
	public double Across((double X, double Y) point) => Horizontal ? point.Y : point.X;

	/// <summary>A point's coordinate along the layout direction.</summary>
	public double Along((double X, double Y) point) => Horizontal ? point.X : point.Y;

	/// <summary>The id of the root's child that holds <paramref name="id"/>.</summary>
	public string TopOf(string id)
	{
		while (Graph.Parents.TryGetValue(id, out var parent) && parent != Graph.Root)
		{
			id = parent;
		}

		return id;
	}

	/// <summary>
	/// Whether ELK reversed each edge of <see cref="Edges"/>, read along the direction of the innermost graph laid out on
	/// its own, the root or a <c>SEPARATE_CHILDREN</c> container, that holds both its ends. In the root's direction that
	/// is the layers of <see cref="Layers"/>. In a container laid out in another direction it is whether the target's box
	/// ends before the source's starts along that direction, so an edge of a container laid out <c>LEFT</c> in a root laid out <c>RIGHT</c> is not
	/// read as reversed.
	/// </summary>
	private Dictionary<string, bool> ReadReversed(Dictionary<string, int> layerOf)
	{
		var options = Record.Input.Options.Where(o => o.OwnerKind == "node" && !o.IsProperty).ToLookup(o => o.Owner, StringComparer.Ordinal);
		string? Option(string node, string key) => options[node].FirstOrDefault(o => o.Key == key)?.Value;
		List<string> Runs(string id)
		{
			var runs = new List<string>();
			while (Graph.Parents.TryGetValue(id, out var parent))
			{
				id = parent;
				if (id == Graph.Root || Option(id, "elk.hierarchyHandling") == "SEPARATE_CHILDREN")
				{
					runs.Add(id);
				}
			}

			return runs;
		}

		var reversed = new Dictionary<string, bool>(StringComparer.Ordinal);
		foreach (var edge in Edges)
		{
			var targetRuns = Runs(edge.Target);
			var run = Runs(edge.Source).First(targetRuns.Contains);
			var direction = run == Graph.Root ? Graph.Direction : Option(run, "elk.direction") ?? Graph.Direction;
			if (direction == Graph.Direction)
			{
				if (layerOf[edge.Source] != layerOf[edge.Target])
				{
					reversed[edge.Id] = layerOf[edge.Target] < layerOf[edge.Source];
				}

				continue;
			}

			(double Start, double End) Along(string id)
			{
				var box = Elk.Boxes[id];
				return direction switch
				{
					"UP" => (-(box.Y + box.Height), -box.Y),
					"RIGHT" => (box.X, box.X + box.Width),
					"LEFT" => (-(box.X + box.Width), -box.X),
					_ => (box.Y, box.Y + box.Height),
				};
			}

			var (source, target) = (Along(edge.Source), Along(edge.Target));
			if (source.End <= target.Start + 0.01)
			{
				reversed[edge.Id] = false;
			}
			else if (target.End <= source.Start + 0.01)
			{
				reversed[edge.Id] = true;
			}
		}

		return reversed;
	}

	/// <param name="blank">
	/// Whether to read the centre labels of size 0 whose text is white space, which ELK lays out, rather than the sized ones.
	/// </param>
	private Dictionary<string, LayoutBox> ReadCentreLabels(bool blank = false)
	{
		var blankText = Record.Input.Labels
			.Where(l => l.OwnerKind == "edge" && l.Index == 0 && ElkLayeredInput.IsBlank(l.Text))
			.Select(l => l.Owner)
			.ToHashSet(StringComparer.Ordinal);
		var placements = Record.Output.Labels.Where(l => l.OwnerKind == "edge" && l.Index == 0).ToDictionary(l => l.Owner, StringComparer.Ordinal);
		var centre = Record.Input.Options
			.Where(o => o.OwnerKind == "edge-label" && o.Key == "edgeLabels.placement" && o.Value == "CENTER" && o.LabelIndex == 0)
			.Select(o => o.Owner)
			.ToHashSet(StringComparer.Ordinal);
		var places = Record.Output.Places.ToDictionary(p => p.Id, StringComparer.Ordinal);
		var labels = new Dictionary<string, LayoutBox>(StringComparer.Ordinal);
		foreach (var edge in Graph.Edges)
		{
			var laid = blank ? edge.LabelWidth <= 0 && blankText.Contains(edge.Id) : edge.LabelWidth > 0;
			if (!laid || edge.Source == edge.Target || !centre.Contains(edge.Id) || !placements.TryGetValue(edge.Id, out var placed) || !Elk.Edges.TryGetValue(edge.Id, out var points) || points.Count < 2)
			{
				continue;
			}

			var route = Record.Output.Routes.First(r => r.Id == edge.Id);
			var offset = route.ElkContainer is { } container && places.ContainsKey(container) ? Origin(places, container) : (0, 0);
			labels[edge.Id] = new LayoutBox(placed.X + offset.X, placed.Y + offset.Y, placed.Width, placed.Height);
		}

		return labels;
	}

	private List<(string Edge, string Node, bool Head, LayoutBox Box)> ReadEndLabels()
	{
		var placements = Record.Output.Labels.Where(l => l.OwnerKind == "edge").ToDictionary(l => (l.Owner, l.Index));
		var places = Record.Output.Places.ToDictionary(p => p.Id, StringComparer.Ordinal);
		var routes = Record.Output.Routes.ToDictionary(r => r.Id, StringComparer.Ordinal);
		var labels = new List<(string Edge, string Node, bool Head, LayoutBox Box)>();
		foreach (var option in Record.Input.Options.Where(o => o.OwnerKind == "edge-label" && o.Key == "edgeLabels.placement" && o.Value is "HEAD" or "TAIL"))
		{
			var edge = Graph.Edges.FirstOrDefault(e => e.Id == option.Owner);
			if (edge is null || edge.Source == edge.Target || option.LabelIndex is not { } index
				|| !placements.TryGetValue((edge.Id, index), out var placed) || (placed.Width <= 0 && placed.Height <= 0)
				|| !routes.TryGetValue(edge.Id, out var route))
			{
				continue;
			}

			var offset = route.ElkContainer is { } container && places.ContainsKey(container) ? Origin(places, container) : (0, 0);
			var head = option.Value == "HEAD";
			labels.Add((edge.Id, head ? edge.Target : edge.Source, head, new LayoutBox(placed.X + offset.X, placed.Y + offset.Y, placed.Width, placed.Height)));
		}

		return labels;
	}

	private List<IReadOnlyList<string>>? ReadComponents()
	{
		var top = Graph.Children[Graph.Root];
		if (top.Count < 2)
		{
			return null;
		}

		var parentOf = top.ToDictionary(id => id, id => id, StringComparer.Ordinal);
		string Find(string id) => parentOf[id] == id ? id : parentOf[id] = Find(parentOf[id]);
		foreach (var edge in Graph.Edges)
		{
			var (a, b) = (Find(TopOf(edge.Source)), Find(TopOf(edge.Target)));
			if (a != b)
			{
				parentOf[a] = b;
			}
		}

		var components = top.GroupBy(Find, StringComparer.Ordinal).Select(g => (IReadOnlyList<string>)[.. g]).ToList();
		return components.Count < 2 || components.Any(c => c.Any(id => !Elk.Boxes.ContainsKey(id))) ? null : components;
	}

	private static (double X, double Y) Origin(Dictionary<string, ElkPlace> places, string id)
	{
		var place = places[id];
		var parent = place.Parent is { } p && places.ContainsKey(p) ? Origin(places, p) : (0, 0);
		return (parent.X + place.X, parent.Y + place.Y);
	}
}

/// <summary>
/// The stage measures of <c>docs/layered-layout/design.md</c>, section "How a stage is measured". Each measure scores
/// one stage's output alone, with the stages before it held still at ELK's recorded result through
/// <see cref="ElkStageCase"/>, and returns null on an ELK call it does not apply to. <see cref="Run"/> scores entries on
/// every recording, and <see cref="Render"/> writes a type's file of <c>mise run stages</c>.
/// </summary>
internal static class ElkStageComparer
{
	/// <summary>The environment variable that writes the stage files to <see cref="Folder"/> when it is set to any value.</summary>
	public const string WriteVariable = "STM_WRITE_STAGES";

	/// <summary>How far a route end may be from ELK's across the layout direction.</summary>
	public const double PortTolerance = 0.5;

	/// <summary>The <see cref="ElkStageMeasure.Id"/> of the whole engine's measure, which no spike scores.</summary>
	public const string WholeEngine = "E";

	public static readonly ElkStageMeasure[] Measures =
	[
		new("S1", "Cycle breaking", "Same reversed edges", "the leaves and the edges between them in input order",
			"the stage reverses an edge whose ends ELK put in different layers if and only if ELK put its target in the earlier layer, read along the direction of the innermost graph laid out on its own that holds both ends",
			"the calls where ELK or the stage reverses an edge"),
		new("S2", "Layering", "Same layers", "ELK's orientation of every edge whose ends are in different layers, and the node sizes. In a nested graph each edge between two children of a container takes ELK's orientation of their boxes along the container's direction, and the engine's layers are read from its sketch of the boxes",
			"every leaf is in ELK's layer", "the calls with more than one layer"),
		new("S3", "Ordering", "Same order", "ELK's layers. In a nested graph each container's children take the layers ELK's boxes give them along its direction, and the engine's order is read across its sketch of the boxes",
			"the leaves of each layer are in ELK's order", "the calls where a layer holds two leaves or more"),
		new("S4", "Ports", "Same route ends", "ELK's node boxes and layers, and for an engine entry ELK's order",
			"every end on a leaf of a route between leaves of different layers is within 0.5 of ELK's across the layout direction",
			"the calls with such a route"),
		new("S5", "Node placement", "Boxes and canvas", "ELK's layers and order",
			"the comparer's boxes and canvas measure passes", "the calls with a leaf"),
		new("S6", "Edge routing", "Same bends", "ELK's node boxes and route ends, and for an engine entry ELK's layers and order and where ELK's routes cross each layer",
			"every route that is not a self loop has as many bends as ELK's", "the calls with such a route"),
		new("S7", "Self loops", "Same self-loop bends", "ELK's node boxes",
			"every self loop, an edge given the same node as its source and target, has as many bends as ELK's", "the calls with a routed self loop"),
		new("S8", "Labels", "Label boxes", "ELK's routes",
			"every sized centre label's box overlaps ELK's by 80% of the larger box", "the calls with a sized centre label on an edge that is not a self loop"),
		new("S9", "Nested graphs", "Cluster boxes", "ELK's boxes of each cluster's children",
			"every cluster's box overlaps ELK's by 80% of the larger box", "the calls with a cluster"),
		new("S0", "Components", "Same component order", "ELK's boxes",
			"the root's connected components follow each other across the layout direction in ELK's order", "the calls whose root has two components or more"),
		new(WholeEngine, "Whole engine", "All four", "nothing",
			"the comparer's same layers, same order, boxes and canvas and same bends all pass", "the calls the entry lays out"),
	];

	/// <summary>The folder of the stage files: a README and <c>&lt;type&gt;.md</c> for each type with a recording.</summary>
	public static string Folder => Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "layered-layout", "stages");

	/// <summary>S1: whether <paramref name="reversed"/> holds exactly the edges ELK reversed.</summary>
	public static bool? CycleBreaking(ElkStageCase c, IReadOnlySet<string> reversed) =>
		c.ElkReversed.Values.Any(r => r) || reversed.Count > 0 ? c.ElkReversed.All(p => p.Value == reversed.Contains(p.Key)) : null;

	/// <summary>S2: whether <paramref name="layers"/>, the leaves of each layer, put every leaf in ELK's layer.</summary>
	public static bool? Layering(ElkStageCase c, IReadOnlyList<IReadOnlyList<string>> layers) =>
		c.Layers.Count < 2 ? null : ElkLayoutComparer.Score(c.Graph, c.Elk, new CandidateLayout(0, 0, c.Elk.Boxes, c.Elk.Edges, layers)).SameLayers;

	/// <summary>S3: whether <paramref name="layers"/>, ELK's layers in the stage's order, are in ELK's order.</summary>
	public static bool? Ordering(ElkStageCase c, IReadOnlyList<IReadOnlyList<string>> layers) =>
		!c.Layers.Any(l => l.Count > 1) ? null : ElkLayoutComparer.Score(c.Graph, c.Elk, new CandidateLayout(0, 0, c.Elk.Boxes, c.Elk.Edges, layers)).SameOrder;

	/// <summary>S4: whether each route's ends, across the layout direction, are within <see cref="PortTolerance"/> of ELK's.</summary>
	public static bool? Ports(ElkStageCase c, IReadOnlyDictionary<string, (double Start, double End)> ends)
	{
		if (c.PortEdges.Count == 0)
		{
			return null;
		}

		foreach (var (_, edge) in c.PortEdges)
		{
			var points = c.Elk.Edges[edge.Id];
			if (!ends.TryGetValue(edge.Id, out var end)
				|| Math.Abs(end.Start - c.Across(points[0])) > PortTolerance
				|| Math.Abs(end.End - c.Across(points[^1])) > PortTolerance)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>S5: the comparer's boxes and canvas measure.</summary>
	public static bool? Placement(ElkStageCase c, CandidateLayout layout) =>
		c.Graph.Leaves.Count == 0 ? null : ElkLayoutComparer.Score(c.Graph, c.Elk, layout).BoxesOverlap;

	/// <summary>S6: whether every route that is not a self loop has as many bends as ELK's.</summary>
	public static bool? Routing(ElkStageCase c, IReadOnlyDictionary<string, IReadOnlyList<(double X, double Y)>> routes) =>
		SameBends(c, routes, selfLoops: false);

	/// <summary>S7: whether every self loop has as many bends as ELK's.</summary>
	public static bool? SelfLoops(ElkStageCase c, IReadOnlyDictionary<string, IReadOnlyList<(double X, double Y)>> routes) =>
		SameBends(c, routes, selfLoops: true);

	/// <summary>S8: whether the box of every centre label of <see cref="ElkStageCase.CentreLabels"/> overlaps ELK's.</summary>
	public static bool? Labels(ElkStageCase c, IReadOnlyDictionary<string, LayoutBox> labels)
	{
		if (c.CentreLabels.Count == 0)
		{
			return null;
		}

		return c.CentreLabels.All(p => labels.TryGetValue(p.Key, out var box) && ElkLayoutComparer.Overlap(p.Value, box) >= ElkLayoutComparer.MinOverlap);
	}

	/// <summary>S9: whether the box of every cluster ELK placed overlaps ELK's.</summary>
	public static bool? Clusters(ElkStageCase c, IReadOnlyDictionary<string, LayoutBox> boxes)
	{
		if (c.Graph.Clusters.Count == 0)
		{
			return null;
		}

		return c.Graph.Clusters.All(id => !c.Elk.Boxes.TryGetValue(id, out var expected)
			|| (boxes.TryGetValue(id, out var box) && ElkLayoutComparer.Overlap(expected, box) >= ElkLayoutComparer.MinOverlap));
	}

	/// <summary>The whole engine: whether <paramref name="layout"/> passes all four of the comparer's measures.</summary>
	public static bool Whole(ElkStageCase c, CandidateLayout layout) => ElkLayoutComparer.Score(c.Graph, c.Elk, layout).All;

	/// <summary>
	/// S0: whether <paramref name="order"/>, the root's components in the stage's order across the layout direction, is
	/// ELK's order. A component is compared by its set of the root's children.
	/// </summary>
	public static bool? Components(ElkStageCase c, IReadOnlyList<IReadOnlyList<string>> order)
	{
		if (c.ElkComponents is not { } elk)
		{
			return null;
		}

		static string Key(IEnumerable<string> component) => string.Join('\n', component.Order(StringComparer.Ordinal));
		return elk.Select(Key).SequenceEqual(order.Select(Key), StringComparer.Ordinal);
	}

	private static bool? SameBends(ElkStageCase c, IReadOnlyDictionary<string, IReadOnlyList<(double X, double Y)>> routes, bool selfLoops)
	{
		bool? result = null;
		foreach (var edge in c.Graph.Edges)
		{
			var skip = selfLoops ? !edge.IsSelfLoop : edge.Source == edge.Target;
			if (skip || !c.Elk.Edges.TryGetValue(edge.Id, out var points) || points.Count < 2)
			{
				continue;
			}

			result = (result ?? true) && routes.TryGetValue(edge.Id, out var route) && ElkLayoutComparer.Bends(route) == ElkLayoutComparer.Bends(points);
		}

		return result;
	}

	/// <summary>Every recorded ELK call of the corpus, by case in ordinal order of the files.</summary>
	public static IEnumerable<(string Case, string Type, IReadOnlyList<ElkStageCase> Calls)> Cases(string corpus)
	{
		foreach (var file in ElkRecords.Files(corpus))
		{
			var name = file[..^".elk.txt".Length];
			var type = file[..file.IndexOf('/', StringComparison.Ordinal)];
			if (ElkRecords.ReadLayered(Path.Combine(corpus, file)) is { Count: > 0 } records)
			{
				yield return (name, type, [.. records.Select(r => new ElkStageCase(corpus, name, r))]);
			}
		}
	}

	/// <summary>
	/// Each entry's outcome on every case. A case passes when every call the entry applies to passes, and is nested when
	/// any of its calls has a cluster.
	/// </summary>
	public static List<ElkStageOutcome> Run(IEnumerable<(string Case, string Type, IReadOnlyList<ElkStageCase> Calls)> cases, IReadOnlyList<ElkStageEntry> entries)
	{
		var outcomes = new List<ElkStageOutcome>();
		foreach (var (name, type, calls) in cases)
		{
			var nested = calls.Any(c => c.Graph.Clusters.Count > 0);
			foreach (var entry in entries)
			{
				bool? passed = null;
				foreach (var call in calls)
				{
					if (entry.Score(call) is { } p)
					{
						passed = (passed ?? true) && p;
					}
				}

				outcomes.Add(new ElkStageOutcome(name, type, nested, entry, passed));
			}
		}

		return outcomes;
	}

	/// <summary>The entry of the input match, which <see cref="ElkInputComparer"/> scores rather than a stage measure.</summary>
	public static readonly ElkStageEntry InputEntry = new("In", "FlowchartElk input", _ => null);

	/// <summary>
	/// The files of <see cref="Folder"/> by name: the README, and <c>&lt;type&gt;.md</c> for each type with a recording,
	/// with the rules read from that type's calls.
	/// </summary>
	public static SortedDictionary<string, string> Files(
		IReadOnlyList<(string Case, string Type, IReadOnlyList<ElkStageCase> Calls)> cases,
		IReadOnlyList<ElkStageOutcome> outcomes,
		IReadOnlyList<ElkStageEntry> entries,
		string mermaid,
		IReadOnlyList<ElkInputOutcome> input,
		string corpus)
	{
		var files = new SortedDictionary<string, string>(StringComparer.Ordinal) { ["README.md"] = RenderReadme() };
		foreach (var type in cases.Select(c => c.Type).Distinct(StringComparer.Ordinal))
		{
			var rules = ElkStageSpikes.Rules(cases.Where(c => c.Type == type).SelectMany(c => c.Calls));
			files[type + ".md"] = Render(
				type,
				[.. outcomes.Where(o => o.Type == type)],
				entries,
				rules,
				mermaid,
				[.. input.Where(o => o.Type == type)],
				ElkInputComparer.HandDrawnCount(corpus, type));
		}

		return files;
	}

	/// <summary>Replaces the <c>.md</c> files of <paramref name="folder"/> with <paramref name="files"/>.</summary>
	public static void Write(string folder, IReadOnlyDictionary<string, string> files)
	{
		Directory.CreateDirectory(folder);
		foreach (var path in Directory.GetFiles(folder, "*.md"))
		{
			File.Delete(path);
		}

		foreach (var (name, text) in files)
		{
			File.WriteAllText(Path.Combine(folder, name), text);
		}
	}

	/// <summary>The README of <see cref="Folder"/>: what each measure holds still, when a call passes and what it applies to.</summary>
	public static string RenderReadme()
	{
		var text = new StringBuilder();
		text.Append("# Layered layout stages\n\n");
		text.Append("Each stage of the design in `docs/layered-layout/design.md` scored alone on the corpus cases with an `.elk.txt`\n");
		text.Append("recording, one file per type. `ElkStageComparer` in `tests/SplashTheMusical.Conformance` holds the measures of the\n");
		text.Append("design's section \"How a stage is measured\". Each measure gives the stage what the stages before it would give, taken\n");
		text.Append("from ELK's recorded result, and scores the stage's output on one measure. `mise run stages` writes these files, and\n");
		text.Append("`mise run stage-totals` adds the types up.\n\n");
		text.Append("An entry is one way of doing a stage. The spikes of the design, in `ElkStageSpikes`, are the first entries. Each\n");
		text.Append("rollout step adds its engine stage as an entry. A case passes when every ELK call it records that the measure\n");
		text.Append("applies to passes. A case is nested when one of its calls has a cluster. A cell gives the share of the type's cases\n");
		text.Append("the entry applies to, and n/a when it applies to none.\n\n");
		text.Append("## In ELK input\n\n");
		text.Append("Same input. `FlowchartElk` builds the graph mermaid.js gives ELK, from the module's layout data, and `ElkInputComparer`\n");
		text.Append("compares it with the recording's input lines: each node with its parent and size, each option of a node and an edge\n");
		text.Append("label in key order, each label with its text and size, and each edge with its ends, in the recorded order. Sizes\n");
		text.Append(CultureInfo.InvariantCulture, $"compare within {ElkInputComparer.Tolerance.ToString(CultureInfo.InvariantCulture)}. A case passes when its input is the same. Hand-drawn recordings are left out,\n");
		text.Append("because mermaid.js sizes their nodes from roughjs's random strokes. `Fixtures/elk-inputs.txt` lists each case that\n");
		text.Append(CultureInfo.InvariantCulture, $"differs under its issue. The measure applies to {string.Join(", ", ElkInputComparer.Types)}.\n");
		foreach (var measure in Measures)
		{
			text.Append(CultureInfo.InvariantCulture, $"\n## {measure.Id} {measure.Stage}\n\n");
			text.Append(CultureInfo.InvariantCulture, $"{measure.Measure}. The stage is given {measure.HeldStill}. A call passes when {measure.Passes}. The measure applies to {measure.AppliesTo}.\n");
		}

		return text.ToString();
	}

	/// <summary>The file of one type: each entry's share of the type's cases, all, flat and nested, then the rules read from its recordings.</summary>
	/// <param name="outcomes">The outcomes of the type's cases.</param>
	/// <param name="input">The outcome of each of the type's recordings of <see cref="ElkInputComparer"/>.</param>
	/// <param name="handDrawn">How many of the type's recordings <see cref="ElkInputComparer"/> leaves out for the hand-drawn look.</param>
	public static string Render(string type, IReadOnlyList<ElkStageOutcome> outcomes, IReadOnlyList<ElkStageEntry> entries, string rules, string mermaid, IReadOnlyList<ElkInputOutcome> input, int handDrawn)
	{
		var inputScored = input.Select(o => new ElkStageOutcome(o.Case, o.Type, o.Nested, InputEntry, o.Same)).ToList();
		var cases = outcomes.Select(o => o.Case).Distinct(StringComparer.Ordinal).Count();
		var nestedCases = outcomes.Where(o => o.Nested).Select(o => o.Case).Distinct(StringComparer.Ordinal).Count();
		var text = new StringBuilder();
		text.Append(CultureInfo.InvariantCulture, $"# Layered layout stages: {type}\n\n");
		text.Append(CultureInfo.InvariantCulture, $"Each stage of the design in `docs/layered-layout/design.md` scored alone on the {Count(cases)} {type} cases with an `.elk.txt` recording of\n");
		text.Append(CultureInfo.InvariantCulture, $"mermaid.js {mermaid}, {Count(nestedCases)} of them nested. [README.md](README.md) gives each measure. `mise run stages`\n");
		text.Append("writes this file.");
		if (ElkInputComparer.Types.Contains(type))
		{
			text.Append(CultureInfo.InvariantCulture, $" The input match leaves out the type's {Count(handDrawn)} hand-drawn recordings.\n\n");
		}
		else
		{
			text.Append(" The type has no module, so the input match does not apply.\n\n");
		}

		text.Append("| # | Stage | Measure | Entry | All | Flat | Nested |\n|---|---|---|---|---:|---:|---:|\n");
		AppendRow(text, "In", "ELK input", "Same input", InputEntry.Name, inputScored);
		foreach (var measure in Measures)
		{
			foreach (var entry in entries.Where(e => e.Stage == measure.Id))
			{
				AppendRow(text, measure.Id, measure.Stage, measure.Measure, entry.Name, [.. outcomes.Where(o => o.Entry == entry && o.Passed is not null)]);
			}
		}

		text.Append('\n');
		text.Append(rules);
		return text.ToString();
	}

	private static void AppendRow(StringBuilder text, string id, string stage, string measure, string entry, IReadOnlyList<ElkStageOutcome> scored) =>
		text.Append(CultureInfo.InvariantCulture, $"| {id} | {stage} | {measure} | {entry} | {Cell(scored)} | {Cell([.. scored.Where(o => !o.Nested)])} | {Cell([.. scored.Where(o => o.Nested)])} |\n");

	/// <summary>A share with its counts: <c>95.7% (89 of 93)</c>.</summary>
	private static string Cell(IReadOnlyList<ElkStageOutcome> scored) =>
		scored.Count == 0 ? "n/a" : string.Create(CultureInfo.InvariantCulture, $"{Share(scored)} ({scored.Count(o => o.Passed == true)} of {scored.Count})");

	private static string Share(IReadOnlyList<ElkStageOutcome> scored) =>
		scored.Count == 0 ? "n/a" : string.Create(CultureInfo.InvariantCulture, $"{100.0 * scored.Count(o => o.Passed == true) / scored.Count:0.0}%");

	private static string Count(int value) => value.ToString("#,0", CultureInfo.InvariantCulture);
}
