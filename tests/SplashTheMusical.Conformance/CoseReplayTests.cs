using System.Globalization;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Cose;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Replays every cose-bilkent layout the oracle recorded in the <c>.cose.txt</c> files through
/// <see cref="CoseBilkentLayout"/>, from the recorded <c>RandomSeed.seed</c> and <c>Math.random</c> numbers. Every
/// node's position and every edge's start, middle and end points are compared with the <c>place</c> and <c>route</c>
/// lines within 0.01, and the seed the layout ends on and the count of <c>Math.random</c> calls with the
/// <c>result</c> and <c>random</c> lines. <c>tools/oracle/README.md</c> describes the format.
/// </summary>
public class CoseReplayTests
{
	private const double Tolerance = 0.01;

	private const string DifferencesFile = "Fixtures/cose-differences.txt";

	/// <summary>
	/// The layouts STM does not lay out as cose-bilkent does yet, as <c>file:layout</c>: the lines of
	/// <see cref="DifferencesFile"/> without a leading <c>#</c> and without a space. A line with a space names the issue
	/// of the layouts below it.
	/// </summary>
	private static readonly Lazy<HashSet<string>> Differences = new(() =>
		[.. File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", DifferencesFile))
			.Where(l => l.Length > 0 && l[0] != '#' && !l.Contains(' ', StringComparison.Ordinal))]);

	[VerifyTest]
	public void PositionsMatchEveryRecordedLayout()
	{
		var layouts = 0;
		var problems = new List<string>();
		var listed = Differences.Value;
		var fixedLayouts = new List<string>();
		foreach (var file in Directory.EnumerateFiles(CorpusCheck.CorpusRoot, "*.cose.txt", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
		{
			var name = Path.GetRelativePath(CorpusCheck.CorpusRoot, file).Replace('\\', '/');
			foreach (var record in Read(file))
			{
				layouts++;
				var key = $"{name}:{record.Number}";
				var found = Compare(record).Select(problem => $"{name} layout {record.Number}: {problem}").ToList();
				if (!listed.Contains(key))
				{
					problems.AddRange(found);
				}
				else if (found.Count == 0)
				{
					fixedLayouts.Add(key);
				}
			}
		}

		layouts.Should().BeGreaterThanOrEqualTo(75);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(40))}");
		fixedLayouts.Should().BeEmpty($"in {DifferencesFile} but laid out as cose-bilkent does:\n{string.Join('\n', fixedLayouts)}");
	}

	/// <summary>
	/// The input <see cref="MindmapLayoutStep"/> gives cose-bilkent for each recorded mindmap: the same nodes in the same
	/// order, each the size of the recording to the bit of its float, and the same edges. The cases of
	/// <see cref="InputDifferencesFile"/> are skipped, and fail once their input matches.
	/// </summary>
	[VerifyTest]
	public void MindmapsGiveTheLayoutTheRecordedInput()
	{
		var stm = new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = StmFactsProvider.OracleSite });
		var problems = new List<string>();
		var listed = InputDifferences.Value;
		var fixedCases = new List<string>();
		var compared = 0;
		foreach (var file in Directory.EnumerateFiles(Path.Combine(CorpusCheck.CorpusRoot, "mindmap"), "*.cose.txt").Order(StringComparer.Ordinal))
		{
			var name = Path.GetFileName(file)[..^".cose.txt".Length];
			var found = InputProblems(stm, file, name);
			compared++;
			if (!listed.Contains(name))
			{
				problems.AddRange(found);
			}
			else if (found.Count == 0)
			{
				fixedCases.Add(name);
			}
		}

		compared.Should().BeGreaterThanOrEqualTo(75);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		fixedCases.Should().BeEmpty($"in {InputDifferencesFile} but given the recorded input:\n{string.Join('\n', fixedCases)}");
	}

	private const string InputDifferencesFile = "Fixtures/mindmap-cose-inputs.txt";

	/// <summary>The cases of <see cref="InputDifferencesFile"/>: its lines without a leading <c>#</c> and without a space.</summary>
	private static readonly Lazy<HashSet<string>> InputDifferences = new(() =>
		[.. File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", InputDifferencesFile))
			.Where(l => l.Length > 0 && l[0] != '#' && !l.Contains(' ', StringComparison.Ordinal))]);

	private static List<string> InputProblems(Mermaid stm, string file, string name)
	{
		var problems = new List<string>();
		var record = Read(file).Single();
		stm.TryParse(File.ReadAllText(Path.Combine(CorpusCheck.CorpusRoot, "mindmap", name + ".mmd")), out var document, out _).Should().BeTrue();
		var mindmap = (Diagrams.Mindmap.MindmapDocument)document!;
		var context = new DiagramRenderContext(stm.ResolveStyles(mindmap), "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
		var (nodes, edges) = Diagrams.Mindmap.MindmapLayoutStep.CoseInput(mindmap, context);
		if (nodes.Length != record.Nodes.Count || edges.Length != record.Edges.Count)
		{
			problems.Add($"{name}: {record.Nodes.Count} nodes and {record.Edges.Count} edges, STM {nodes.Length} and {edges.Length}");
			return problems;
		}

		for (var i = 0; i < nodes.Length; i++)
		{
			var (expected, actual) = (record.Nodes[i], nodes[i]);
			if (expected.Id != actual.Id || expected.Width != actual.Width || expected.Height != actual.Height)
			{
				problems.Add($"{name}: node {expected.Id} {expected.Width} by {expected.Height}, STM {actual.Id} {actual.Width} by {actual.Height}");
			}
		}

		for (var i = 0; i < edges.Length; i++)
		{
			var (expected, actual) = (record.Edges[i], edges[i]);
			if (expected.Id != actual.Id || expected.Start != actual.Start || expected.End != actual.End)
			{
				problems.Add($"{name}: edge {expected.Id} from {expected.Start} to {expected.End}, STM {actual.Id} from {actual.Start} to {actual.End}");
			}
		}

		return problems;
	}

	[VerifyTest]
	public void EveryMindmapTheOracleDrawsWithCoseBilkentHasARecording()
	{
		var mindmaps = Path.Combine(CorpusCheck.CorpusRoot, "mindmap");
		var recorded = Directory.EnumerateFiles(mindmaps, "*.cose.txt").Count();
		var drawn = Directory.EnumerateFiles(mindmaps, "*.boxes.txt").Count();
		recorded.Should().BeGreaterThan(0);
		recorded.Should().BeLessThanOrEqualTo(drawn);
	}

	private static IEnumerable<string> Compare(CoseRecord record)
	{
		// mermaid's bundle can hold more than one copy of layout-base. The copy the layout used is the one whose seed
		// moved, and any copy reproduces a layout that moved none.
		var copy = 0;
		for (var i = 0; i < record.Seeds.Length; i++)
		{
			if (record.Seeds[i] != record.NextSeeds[i])
			{
				copy = i;
			}
		}

		var draws = 0;
		var random = new CoseRandom(record.Seeds[copy], () => draws < record.Draws.Count ? record.Draws[draws++] : throw new InvalidOperationException("The layout draws more Math.random numbers than mermaid's did."));
		var (nodes, edges) = CoseBilkentLayout.Execute(record.Nodes, record.Edges, random);
		if (random.Seed != record.NextSeeds[copy] || random.MathRandomCalls != record.Draws.Count)
		{
			yield return $"RandomSeed.seed {record.NextSeeds[copy]} and {record.Draws.Count} Math.random calls, STM {random.Seed} and {random.MathRandomCalls}";
		}

		foreach (var node in nodes)
		{
			if (!record.Places.TryGetValue(node.Id, out var place))
			{
				yield return $"node {node.Id} has no place line";
			}
			else if (!Near(node.X, place.X) || !Near(node.Y, place.Y))
			{
				yield return $"node {node.Id}: cose-bilkent {place.X},{place.Y}, STM {node.X},{node.Y}";
			}
		}

		foreach (var edge in edges)
		{
			if (!record.Routes.TryGetValue(edge.Id, out var route))
			{
				yield return $"edge {edge.Id} has no route line";
				continue;
			}

			double[] stm = [edge.StartX, edge.StartY, edge.MidX, edge.MidY, edge.EndX, edge.EndY];
			if (!stm.Zip(route).All(p => Near(p.First, p.Second)))
			{
				yield return $"edge {edge.Id}: cytoscape {string.Join(' ', route)}, STM {string.Join(' ', stm)}";
			}
		}
	}

	private static bool Near(double stm, double recorded) =>
		double.IsNaN(stm) ? double.IsNaN(recorded) : Math.Abs(stm - recorded) <= Tolerance;

	private sealed record CoseRecord(int Number)
	{
		public long[] Seeds { get; set; } = [];

		public long[] NextSeeds { get; set; } = [];

		public List<double> Draws { get; } = [];

		public List<CoseLayoutNode> Nodes { get; } = [];

		public List<CoseLayoutEdge> Edges { get; } = [];

		public Dictionary<string, (double X, double Y)> Places { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, double[]> Routes { get; } = new(StringComparer.Ordinal);
	}

	private static List<CoseRecord> Read(string path)
	{
		var records = new List<CoseRecord>();
		foreach (var line in File.ReadLines(path))
		{
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var parts = line.Split('\t').Select(Unescape).ToArray();
			var current = parts[0] == "layout" ? null : records[^1];
			switch (parts[0])
			{
				case "layout":
					records.Add(new CoseRecord(int.Parse(parts[1], CultureInfo.InvariantCulture)));
					break;
				case "seed":
					current!.Seeds = Seeds(parts[1]);
					break;
				case "node":
					if (parts.Length > 6 && parts[6] == "parent")
					{
						throw new InvalidDataException($"{path}: node {parts[1]} is a compound node, which mermaid's layout data never makes.");
					}

					current!.Nodes.Add(new CoseLayoutNode(parts[1], Number(parts[2]), Number(parts[3]), Number(parts[4]), Number(parts[5])));
					break;
				case "edge":
					current!.Edges.Add(new CoseLayoutEdge(parts[1], parts[2], parts[3]));
					break;
				case "result":
					current!.NextSeeds = Seeds(parts[1]);
					break;
				case "random":
					current!.Draws.AddRange(parts.Length > 1 && parts[1].Length > 0 ? parts[1].Split(' ').Select(Number) : []);
					break;
				case "place":
					current!.Places[parts[1]] = (Number(parts[2]), Number(parts[3]));
					break;
				case "route":
					current!.Routes[parts[1]] = [.. parts.Skip(2).Take(6).Select(Number)];
					break;
				default:
					throw new InvalidDataException($"{path}: unknown line {line}");
			}
		}

		return records;
	}

	private static long[] Seeds(string field) => [.. field.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => long.Parse(s, CultureInfo.InvariantCulture))];

	private static double Number(string text) => text.Length == 0 ? double.NaN : double.Parse(text, CultureInfo.InvariantCulture);

	private static string Unescape(string field) =>
		field.Contains('\\') ? field.Replace("\\t", "\t").Replace("\\n", "\n").Replace("\\r", "\r").Replace("\\\\", "\\") : field;
}
