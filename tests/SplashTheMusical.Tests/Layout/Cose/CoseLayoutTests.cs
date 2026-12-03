using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Cose;

namespace SplashTheMusical.Tests.Layout.Cose;

/// <summary>
/// The port of cytoscape-cose-bilkent on graphs without compound nodes. Fixtures/Cose/layouts.txt holds
/// cytoscape-cose-bilkent's own layouts, as mermaid calls it, which <c>mise run cose-fixture</c> rewrites.
/// </summary>
public class CoseLayoutTests
{
	private const double Tolerance = 0.01;

	private static readonly string LayoutsFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cose", "layouts.txt");

	[Test]
	public void TheRecordedLayoutsAreCoseBilkents()
	{
		var problems = new List<string>();
		var worst = 0.0;
		foreach (var recording in Recordings())
		{
			var random = new CoseRandom(recording.Seed, CoseRandom.Mulberry32(recording.RandomSeed));
			var centers = CoseLayout.Run(recording.Nodes, recording.Edges, recording.Options, random);
			if (random.Seed != recording.NextSeed || random.MathRandomCalls != recording.MathRandomCalls)
			{
				problems.Add($"{recording.Name}: RandomSeed.seed {recording.NextSeed} and {recording.MathRandomCalls} Math.random calls, STM {random.Seed} and {random.MathRandomCalls}");
			}

			for (var i = 0; i < centers.Length; i++)
			{
				var (x, y) = recording.Centers[i];
				var difference = Math.Max(Math.Abs(centers[i].X - x), Math.Abs(centers[i].Y - y));
				worst = Math.Max(worst, double.IsNaN(difference) ? double.PositiveInfinity : difference);
				if (!(difference <= Tolerance))
				{
					problems.Add($"{recording.Name} node {i}: cose-bilkent {x},{y}, STM {centers[i].X},{centers[i].Y}");
					break;
				}
			}
		}

		Verify(!problems.Any(), $"worst difference {worst}\n{string.Join('\n', problems)}");
	}

	[Test]
	public void TheRecordingsReachEveryStart()
	{
		var recordings = Recordings();
		Verify(() => recordings.Any(r => r.MathRandomCalls > 0));
		Verify(() => recordings.Any(r => r.NextSeed > r.Seed));
		Verify(() => recordings.Any(r => r.NextSeed == r.Seed && r.Options.Randomize));
		Verify(() => recordings.Any(r => !r.Options.Randomize));
		Verify(() => recordings.Any(r => r.Nodes.Count > 1000 && r.Options.Randomize && r.NextSeed > r.Seed));
		Verify(() => recordings.Select(r => r.Options.Quality).Distinct().Count() == 3);
	}

	[Test]
	public void ASharedRandomCarriesTheSeedFromOneLayoutToTheNext()
	{
		var nodes = Enumerable.Range(0, 4).Select(_ => new CoseInputNode(40, 30)).ToArray();
		(int, int)[] square = [(0, 1), (1, 2), (2, 3), (3, 0)];
		var shared = new CoseRandom();
		CoseLayout.Run(nodes, square, CoseOptions.Mermaid, shared);
		var afterFirst = shared.Seed;
		var second = CoseLayout.Run(nodes, square, CoseOptions.Mermaid, shared);

		var fresh = CoseLayout.Run(nodes, square, CoseOptions.Mermaid, new CoseRandom(afterFirst));
		var fromOne = CoseLayout.Run(nodes, square, CoseOptions.Mermaid, new CoseRandom(1));
		Verify(() => afterFirst == 1 + 2 * nodes.Length);
		Verify(() => second.SequenceEqual(fresh));
		Verify(() => !second.SequenceEqual(fromOne));
	}

	[Test]
	public void ATreeDrawsNoRandomNumber()
	{
		var nodes = Enumerable.Range(0, 5).Select(_ => new CoseInputNode(60, 30)).ToArray();
		var random = new CoseRandom(7);
		CoseLayout.Run(nodes, [(0, 1), (0, 2), (2, 3), (2, 4)], CoseOptions.Mermaid, random);
		Verify(() => random.Seed == 7);
		Verify(() => random.MathRandomCalls == 0);
	}

	[Test]
	public void LoopsAndRepeatedEdgesAreLeftOut()
	{
		var nodes = Enumerable.Range(0, 3).Select(_ => new CoseInputNode(50, 20)).ToArray();
		var plain = CoseLayout.Run(nodes, [(0, 1), (1, 2)], CoseOptions.Mermaid, new CoseRandom());
		var noisy = CoseLayout.Run(nodes, [(0, 1), (1, 1), (1, 0), (0, 1), (1, 2), (2, 1)], CoseOptions.Mermaid, new CoseRandom());
		Verify(() => plain.SequenceEqual(noisy));
	}

	[Test]
	public void TwoNodesWithoutEdgesAreRefusedWhileTilingIsOn()
	{
		var nodes = Enumerable.Range(0, 4).Select(_ => new CoseInputNode(50, 20)).ToArray();
		(int, int)[] edges = [(0, 1)];
		Throws<NotSupportedException>(() => CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom()));

		var untiled = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid with { Tile = false }, new CoseRandom());
		Verify(() => untiled.All(c => double.IsFinite(c.X) && double.IsFinite(c.Y)));
	}

	[Test]
	public void AnEmptyGraphHasNoPositions()
	{
		var random = new CoseRandom();
		Verify(() => CoseLayout.Run([], [], CoseOptions.Mermaid, random).Length == 0);
		Verify(() => random.Seed == 1);
	}

	[Test]
	public void TheCheckStopsTheLayout()
	{
		var nodes = Enumerable.Range(0, 30).Select(_ => new CoseInputNode(40, 40)).ToArray();
		var edges = Enumerable.Range(0, 30).Select(i => (i, (i + 1) % 30)).ToArray();
		var calls = 0;
		var check = new LayoutCheck(() =>
		{
			if (++calls == 3)
			{
				throw new OperationCanceledException();
			}
		});
		Throws<OperationCanceledException>(() => CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom(), check));

		var plain = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom());
		var checkedRun = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom(), new LayoutCheck(() => { }));
		Verify(() => plain.SequenceEqual(checkedRun));
	}

	[Test]
	public void Mulberry32IsTheJavaScriptGenerator()
	{
		// mulberry32(1) in node: the first three draws.
		var draw = CoseRandom.Mulberry32(1);
		Verify(() => draw() == 0.6270739405881613);
		Verify(() => draw() == 0.002735721180215478);
		Verify(() => draw() == 0.5274470399599522);
	}

	private sealed record Recording(
		string Name,
		long Seed,
		int RandomSeed,
		CoseOptions Options,
		List<CoseInputNode> Nodes,
		List<(int Source, int Target)> Edges,
		long NextSeed,
		int MathRandomCalls,
		List<(double X, double Y)> Centers);

	private static List<Recording> Recordings()
	{
		var recordings = new List<Recording>();
		Recording? current = null;
		foreach (var line in File.ReadLines(LayoutsFile))
		{
			if (line.StartsWith('#') || line.Length == 0)
			{
				continue;
			}

			var parts = line.Split('\t');
			switch (parts[0])
			{
				case "graph":
					var options = CoseOptions.Mermaid with
					{
						Quality = parts[4] switch { "draft" => CoseQuality.Draft, "default" => CoseQuality.Default, _ => CoseQuality.Proof },
						Randomize = parts[5] == "true",
					};
					current = new Recording(parts[1], long.Parse(parts[2], CultureInfo.InvariantCulture), int.Parse(parts[3], CultureInfo.InvariantCulture), options, [], [], 0, 0, []);
					recordings.Add(current);
					break;
				case "node":
					current!.Nodes.Add(new CoseInputNode(Number(parts[1]), Number(parts[2]), Number(parts[3]), Number(parts[4])));
					break;
				case "edge":
					current!.Edges.Add((int.Parse(parts[1], CultureInfo.InvariantCulture), int.Parse(parts[2], CultureInfo.InvariantCulture)));
					break;
				case "result":
					current = current! with { NextSeed = long.Parse(parts[1], CultureInfo.InvariantCulture), MathRandomCalls = int.Parse(parts[2], CultureInfo.InvariantCulture) };
					recordings[^1] = current;
					break;
				case "at":
					current!.Centers.Add((Number(parts[1]), Number(parts[2])));
					break;
				default:
					throw new InvalidDataException($"Unknown line: {line}");
			}
		}

		return recordings;
	}

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
