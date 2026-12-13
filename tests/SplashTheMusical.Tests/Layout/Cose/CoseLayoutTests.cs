using System.Diagnostics;
using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Cose;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Cose;

/// <summary>
/// The port of cytoscape-cose-bilkent on graphs without compound nodes. Fixtures/Cose/layouts.txt holds
/// cytoscape-cose-bilkent's own layouts, as mermaid calls it, which <c>mise run cose-fixture</c> rewrites.
/// </summary>
public class CoseLayoutTests
{
	private const double Tolerance = 0.01;

	private static readonly string LayoutsFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cose", "layouts.txt");

	[VerifyTest]
	public void TheRecordedLayoutsAreCoseBilkents()
	{
		var problems = new List<string>();
		var worst = 0.0;
		foreach (var recording in Recordings())
		{
			var random = new CoseRandom(recording.Seed, CoseRandom.Mulberry32(recording.RandomSeed));
			if (recording.Error is not null)
			{
				try
				{
					CoseLayout.Run(recording.Nodes, recording.Edges, recording.Options, random);
					problems.Add($"{recording.Name}: cose-bilkent throws {recording.Error}, STM lays it out");
				}
				catch (InvalidOperationException)
				{
				}

				continue;
			}

			var centers = CoseLayout.Run(recording.Nodes, recording.Edges, recording.Options, random);
			if (random.Seed != recording.NextSeed || random.MathRandomCalls != recording.MathRandomCalls)
			{
				problems.Add($"{recording.Name}: RandomSeed.seed {recording.NextSeed} and {recording.MathRandomCalls} Math.random calls, STM {random.Seed} and {random.MathRandomCalls}");
			}

			for (var i = 0; i < centers.Length; i++)
			{
				if (recording.Parents.Contains(i))
				{
					continue;
				}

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

		problems.Should().BeEmpty($"worst difference {worst}\n{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheRecordingsReachEveryStart()
	{
		var recordings = Recordings();
		recordings.Any(r => r.MathRandomCalls > 0).Should().BeTrue();
		recordings.Any(r => r.NextSeed > r.Seed).Should().BeTrue();
		recordings.Any(r => r.NextSeed == r.Seed && r.Options.Randomize).Should().BeTrue();
		recordings.Any(r => !r.Options.Randomize).Should().BeTrue();
		recordings.Any(r => r.Nodes.Count > 1000 && r.Options.Randomize && r.NextSeed > r.Seed).Should().BeTrue();
		recordings.Select(r => r.Options.Quality).Distinct().Count().Should().Be(3);
		recordings.Count(r => r.Parents.Count > 0 && r.Error is null).Should().BeGreaterThanOrEqualTo(30);
		recordings.Any(r => r.Nodes.Any(n => n.Parent >= 0 && r.Nodes[n.Parent].Parent >= 0)).Should().BeTrue();
		recordings.Count(r => Enumerable.Range(0, r.Nodes.Count).Count(i => r.Nodes[i].Parent == -1 && !r.Parents.Contains(i) && !r.Edges.Any(e => e.Source == i || e.Target == i)) > 1).Should().BeGreaterThanOrEqualTo(10);
		recordings.Any(r => r.Error is not null).Should().BeTrue();
	}

	[VerifyTest]
	public void TheChildrenOfACompoundNodeMoveWithIt()
	{
		// Two compound nodes joined by an edge, each with two members joined by an edge, and a member without edges.
		CoseInputNode[] nodes =
		[
			new(0, 0) { Padding = 10 },
			new(40, 20) { Parent = 0 },
			new(40, 20) { Parent = 0 },
			new(0, 0) { Padding = 10 },
			new(40, 20) { Parent = 3 },
			new(40, 20) { Parent = 3 },
			new(30, 30) { Parent = 3 },
		];
		var centers = CoseLayout.Run(nodes, [(1, 2), (4, 5), (0, 3)], CoseOptions.Mermaid, new CoseRandom());
		centers.All(c => double.IsFinite(c.X) && double.IsFinite(c.Y)).Should().BeTrue();
		(Math.Abs(centers[1].X - centers[2].X) + Math.Abs(centers[1].Y - centers[2].Y)).Should().BeLessThan(Math.Abs(centers[1].X - centers[4].X) + Math.Abs(centers[1].Y - centers[4].Y));
	}

	/// <summary>A tree of 1,000 nodes the sizes of mindmap nodes, as mermaid lays out a mindmap, inside the render deadline.</summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void LaysOutAThousandNodeTreeInsideTheDefaultDeadline()
	{
		var draw = CoseRandom.Mulberry32(1000);
		var nodes = Enumerable.Range(0, 1000).Select(_ => new CoseInputNode(40 + Math.Floor(draw() * 220), draw() < 0.8 ? 34 : 58)).ToArray();
		var edges = Enumerable.Range(1, 999).Select(i => ((int)Math.Floor(draw() * i), i)).ToArray();
		// The fastest of three layouts is held to the deadline, and twice it on CI, as DagreLimitTests holds the dagre port,
		// so the JIT of the first layout and load from outside the test run do not fail it.
		var fastest = TimeSpan.MaxValue;
		(double X, double Y)[] centers = [];
		for (var run = 0; run < 3; run++)
		{
			var stopwatch = Stopwatch.StartNew();
			centers = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom());
			stopwatch.Stop();
			fastest = stopwatch.Elapsed < fastest ? stopwatch.Elapsed : fastest;
		}

		var deadline = ResourceLimits.Default.RenderDeadline!.Value;
		if (Environment.GetEnvironmentVariable("CI") == "true")
		{
			deadline *= 2;
		}

		centers.All(c => double.IsFinite(c.X) && double.IsFinite(c.Y)).Should().BeTrue();
		(fastest < deadline).Should().BeTrue($"{fastest}");
	}

	[VerifyTest]
	public void ParentsOutsideTheNodesAreRefused()
	{
		Throws<ArgumentException>(() => CoseLayout.Run([new CoseInputNode(10, 10) { Parent = 1 }], [], CoseOptions.Mermaid, new CoseRandom()));
		Throws<ArgumentException>(() => CoseLayout.Run([new CoseInputNode(10, 10) { Parent = 1 }, new CoseInputNode(10, 10) { Parent = 0 }], [], CoseOptions.Mermaid, new CoseRandom()));
	}

	[VerifyTest]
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
		afterFirst.Should().Be(1 + 2 * nodes.Length);
		second.Should().Equal(fresh);
		second.SequenceEqual(fromOne).Should().BeFalse();
	}

	[VerifyTest]
	public void ATreeDrawsNoRandomNumber()
	{
		var nodes = Enumerable.Range(0, 5).Select(_ => new CoseInputNode(60, 30)).ToArray();
		var random = new CoseRandom(7);
		CoseLayout.Run(nodes, [(0, 1), (0, 2), (2, 3), (2, 4)], CoseOptions.Mermaid, random);
		random.Seed.Should().Be(7);
		random.MathRandomCalls.Should().Be(0);
	}

	[VerifyTest]
	public void AStarOfLeavesOfDifferentSizesTakesChromiumsCosine()
	{
		// The sizes of corpus/mindmap/stm-mindmap-text.mmd. The radial layout puts a leaf at 333 6/7 degrees, whose
		// cosine Node's fdlibm rounds up and Chromium rounds down, and the spring embedder grows that last bit.
		(double Width, double Height)[] sizes =
		[
			(67.578125, 34), (127.515625, 34), (104, 44), (80.03125, 58), (72.90625, 68), (240, 58), (134.28125, 34), (136.0625, 34), (125.375, 34),
		];
		var nodes = sizes.Select(s => new CoseInputNode(s.Width, s.Height)).ToArray();
		var edges = Enumerable.Range(1, sizes.Length - 1).Select(i => (0, i)).ToArray();
		var chromium = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom());
		var node = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid with { NodeMath = true }, new CoseRandom());

		var angle = 333.8571428571429 * (2 * Math.PI) / 360;
		JsMath.ChromiumCos(angle).Should().Be(0.8976982508379435);
		JsMath.Cos(angle).Should().Be(0.8976982508379436);
		// mermaid.js in Chromium, in corpus/mindmap/stm-mindmap-text.cose.txt, and cytoscape-cose-bilkent in Node.
		Math.Abs(chromium[0].X - 237.94160840040604).Should().BeLessThanOrEqualTo(Tolerance);
		Math.Abs(chromium[0].Y - 150.5232190391796).Should().BeLessThanOrEqualTo(Tolerance);
		Math.Abs(node[0].X - 357.67547829257785).Should().BeLessThanOrEqualTo(Tolerance);
		Math.Abs(node[0].Y - 149.33561531866644).Should().BeLessThanOrEqualTo(Tolerance);
	}

	[VerifyTest]
	public void LoopsAndRepeatedEdgesAreLeftOut()
	{
		var nodes = Enumerable.Range(0, 3).Select(_ => new CoseInputNode(50, 20)).ToArray();
		var plain = CoseLayout.Run(nodes, [(0, 1), (1, 2)], CoseOptions.Mermaid, new CoseRandom());
		var noisy = CoseLayout.Run(nodes, [(0, 1), (1, 1), (1, 0), (0, 1), (1, 2), (2, 1)], CoseOptions.Mermaid, new CoseRandom());
		plain.Should().Equal(noisy);
	}

	[VerifyTest]
	public void NodesWithoutEdgesAreTiledInRowsWhileTilingIsOn()
	{
		var nodes = Enumerable.Range(0, 4).Select(_ => new CoseInputNode(50, 20)).ToArray();
		(int, int)[] edges = [(0, 1)];
		var tiled = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid, new CoseRandom());
		tiled[2].X.Should().Be(tiled[3].X);
		Math.Abs(tiled[3].Y - tiled[2].Y).Should().Be(20 + 10);

		var untiled = CoseLayout.Run(nodes, edges, CoseOptions.Mermaid with { Tile = false }, new CoseRandom());
		untiled.All(c => double.IsFinite(c.X) && double.IsFinite(c.Y)).Should().BeTrue();
		untiled.SequenceEqual(tiled).Should().BeFalse();
	}

	[VerifyTest]
	public void AnEmptyGraphHasNoPositions()
	{
		var random = new CoseRandom();
		CoseLayout.Run([], [], CoseOptions.Mermaid, random).Should().BeEmpty();
		random.Seed.Should().Be(1);
	}

	[VerifyTest]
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
		plain.Should().Equal(checkedRun);
	}

	[VerifyTest]
	public void Mulberry32IsTheJavaScriptGenerator()
	{
		// mulberry32(1) in node: the first three draws.
		var draw = CoseRandom.Mulberry32(1);
		draw().Should().Be(0.6270739405881613);
		draw().Should().Be(0.002735721180215478);
		draw().Should().Be(0.5274470399599522);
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
		List<(double X, double Y)> Centers,
		HashSet<int> Parents,
		string? Error);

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
						NodeMath = true,
					};
					current = new Recording(parts[1], long.Parse(parts[2], CultureInfo.InvariantCulture), int.Parse(parts[3], CultureInfo.InvariantCulture), options, [], [], 0, 0, [], [], null);
					recordings.Add(current);
					break;
				case "node":
					var parent = int.Parse(parts[5], CultureInfo.InvariantCulture);
					current!.Nodes.Add(new CoseInputNode(Number(parts[1]), Number(parts[2]), Number(parts[3]), Number(parts[4]))
					{
						Parent = parent,
						Padding = Number(parts[6]),
						Id = parts[7],
					});
					if (parent >= 0)
					{
						current.Parents.Add(parent);
					}

					break;
				case "error":
					current = current! with { Error = parts[1] };
					recordings[^1] = current;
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
