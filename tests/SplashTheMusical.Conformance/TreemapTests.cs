using System.Globalization;
using SplashTheMusical.Layout.Treemaps;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The treemap port against corpus/treemaps.txt, which tools/oracle/treemaps.mjs writes from d3-hierarchy's
/// <c>treemap</c> as mermaid's treemap renderer configures it.
/// </summary>
public class TreemapTests
{
	private const double Tolerance = 0.01;

	// Mermaid's renderer pads a section by SECTION_HEADER_HEIGHT + SECTION_INNER_PADDING at the top and by
	// SECTION_INNER_PADDING on the other sides.
	private const double SectionHeader = 25;
	private const double SectionPadding = 10;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "treemaps.txt"));

	[VerifyTest]
	public void TheFileIsFromThePinnedMermaid() =>
		Lines[1].Should().Be("# mermaid " + CorpusCheck.PinnedMermaid());

	[VerifyTest]
	public void EveryRectangleIsD3sWithinTolerance()
	{
		var problems = new List<string>();
		var treemaps = Treemaps();
		var nodes = 0;
		foreach (var treemap in treemaps)
		{
			var root = Build(treemap);
			Treemap.Sum(root);
			Treemap.SortByValue(root);
			var padding = new TreemapPadding(treemap.Inner, SectionHeader + SectionPadding, SectionPadding, SectionPadding, SectionPadding);

			Treemap.Layout(root, treemap.Width, treemap.Height, padding, round: false);
			Compare(treemap, record => record.Exact, "exact", problems);
			Treemap.Layout(root, treemap.Width, treemap.Height, padding, round: true);
			Compare(treemap, record => record.Rounded, "rounded", problems);
			nodes += treemap.Nodes.Count;
		}

		problems.Take(20).Should().BeEmpty($"{problems.Count} differences:\n{string.Join('\n', problems.Take(20))}");
		treemaps.Count.Should().BeGreaterThanOrEqualTo(100);
		nodes.Should().BeGreaterThanOrEqualTo(1000);
	}

	[VerifyTest]
	public void TheOrdersAreD3s()
	{
		var problems = new List<string>();
		foreach (var treemap in Treemaps())
		{
			var root = Build(treemap);
			Treemap.Sum(root);
			Treemap.SortByValue(root);
			var descendants = Treemap.Descendants(root);
			var leaves = Treemap.Leaves(root);
			foreach (var record in treemap.Nodes)
			{
				var descendant = descendants.IndexOf(record.Node!);
				var leaf = leaves.IndexOf(record.Node!);
				if (descendant != record.Descendant || leaf != record.Leaf)
				{
					problems.Add($"{treemap.Name} {record.Name}: expected descendant {record.Descendant} leaf {record.Leaf}, got {descendant} and {leaf}");
				}
			}
		}

		problems.Take(20).Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	private static void Compare(TreemapRecord treemap, Func<NodeRecord, double[]> expected, string kind, List<string> problems)
	{
		foreach (var record in treemap.Nodes)
		{
			var node = record.Node!;
			double[] actual = [node.X0, node.Y0, node.X1, node.Y1];
			var want = expected(record);
			if (!actual.Zip(want).All(pair => Math.Abs(pair.First - pair.Second) <= Tolerance))
			{
				problems.Add($"{treemap.Name} {record.Name} {kind}: expected {Box(want)}, got {Box(actual)}");
			}
		}
	}

	private static string Box(double[] box) => string.Join(',', box.Select(n => n.ToString("R", CultureInfo.InvariantCulture)));

	// The nodes are listed depth first in the db's order, so each node's parent is the last node one level up.
	private static TreemapNode Build(TreemapRecord treemap)
	{
		var path = new List<TreemapNode>();
		foreach (var record in treemap.Nodes)
		{
			var node = new TreemapNode(record.Value ?? 0);
			record.Node = node;
			path.RemoveRange(record.Depth, path.Count - record.Depth);
			if (record.Depth > 0)
			{
				path[record.Depth - 1].Add(node);
			}

			path.Add(node);
		}

		return path[0];
	}

	private static List<TreemapRecord> Treemaps()
	{
		var treemaps = new List<TreemapRecord>();
		foreach (var line in Lines.Where(line => !line.StartsWith('#')))
		{
			var fields = line.Split('\t');
			if (fields[0] == "treemap")
			{
				treemaps.Add(new TreemapRecord(fields[1], Number(fields[2]), Number(fields[3]), Number(fields[4]), []));
			}
			else if (fields[0] == "node")
			{
				treemaps[^1].Nodes.Add(new NodeRecord(
					int.Parse(fields[1], CultureInfo.InvariantCulture),
					fields[2].Length == 0 ? null : Number(fields[2]),
					int.Parse(fields[3], CultureInfo.InvariantCulture),
					fields[4].Length == 0 ? -1 : int.Parse(fields[4], CultureInfo.InvariantCulture),
					Numbers(fields[5]),
					Numbers(fields[6]),
					fields[7]));
			}
			else
			{
				throw new InvalidOperationException($"treemaps.txt has a line TreemapTests does not know: {fields[0]}");
			}
		}

		return treemaps;
	}

	private static double[] Numbers(string text) => [.. text.Split(',').Select(Number)];

	private static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

	private sealed record TreemapRecord(string Name, double Width, double Height, double Inner, List<NodeRecord> Nodes);

	private sealed record NodeRecord(int Depth, double? Value, int Descendant, int Leaf, double[] Exact, double[] Rounded, string Name)
	{
		public TreemapNode? Node { get; set; }
	}
}
