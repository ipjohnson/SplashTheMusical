using System.Globalization;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadLayout"/> against Fixtures/DeathRattleDazzle/coordinates.txt: a hash of every coordinate it gives for
/// each graph of Fixtures/DeathRattleDazzle/graphs.txt at compaction 0, 0.5 and 1, with the default options.
/// <c>STM_WRITE_DREAD=1</c>, which <c>mise run death-rattle-dazzle-fixture</c> sets, rewrites the file.
/// </summary>
/// <remarks>
/// The graphs are the flowcharts of corpus/flowchart with STM's measured sizes, which the research code of
/// ipjohnson/SplashTheMusical#824 takes. When the file was first written, DreadLayout.Run gave each of them the research
/// code's coordinates bit for bit, by the comparison its pull request describes, so a hash that moves is a drawing that
/// is no longer the research code's.
/// </remarks>
public class DreadFixtureTests
{
	private const string WriteVariable = "STM_WRITE_DREAD";

	private static readonly double[] Compactions = [0, 0.5, 1];

	[VerifyTest]
	public void EveryCoordinateIsTheCommittedOne()
	{
		var path = FixturePath("coordinates.txt");
		var lines = Lines(File.ReadAllText(FixturePath("graphs.txt")));
		if (Environment.GetEnvironmentVariable(WriteVariable) is { Length: > 0 })
		{
			File.WriteAllText(path, string.Join('\n', lines) + "\n");
		}

		var committed = File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n') : [];
		LineAssert.Equal(lines, committed, $"a coordinate of DreadLayout.Run moved. Run with {WriteVariable}=1 to rewrite {path} and commit it");
	}

	[VerifyTest]
	public void AMovedCoordinateChangesTheHash()
	{
		var (input, _) = DreadOrderTests.Parse(Graphs(File.ReadAllText(FixturePath("graphs.txt")))[^1]);
		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());
		var before = Hash(result);

		result.NodeX[0] = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(result.NodeX[0]) + 1);

		Hash(result).Should().NotBe(before);
	}

	[VerifyTest]
	public void TheFixtureHoldsBothPaths()
	{
		var scratch = new DreadScratch();
		var trees = 0;
		var others = 0;
		foreach (var spec in Graphs(File.ReadAllText(FixturePath("graphs.txt"))))
		{
			var (input, _) = DreadOrderTests.Parse(spec);
			if (scratch.Forest.Classify(input) == DreadForestKind.Rooted)
			{
				trees++;
			}
			else
			{
				others++;
			}
		}

		trees.Should().BeGreaterThan(0);
		others.Should().BeGreaterThan(0);
	}

	/// <summary>One line per graph: its name and the hash of its drawing at each compaction.</summary>
	internal static List<string> Lines(string graphs)
	{
		var scratch = new DreadScratch();
		var lines = new List<string>();
		foreach (var spec in Graphs(graphs))
		{
			var (input, _) = DreadOrderTests.Parse(spec);
			var line = spec[6..spec.IndexOf(" |", StringComparison.Ordinal)];
			foreach (var compaction in Compactions)
			{
				input.Compaction = compaction;
				line += " " + Hash(DreadLayout.Run(input, scratch, new DreadOptions())).ToString("x16", CultureInfo.InvariantCulture);
			}

			lines.Add(line);
		}

		return lines;
	}

	/// <summary>The specs of the graphs, each from its <c>graph</c> line, without the comment lines.</summary>
	internal static List<string> Graphs(string text)
	{
		var specs = new List<string>();
		foreach (var line in text.ReplaceLineEndings("\n").Split('\n'))
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			if (line.StartsWith("graph ", StringComparison.Ordinal))
			{
				specs.Add(line + "\n");
			}
			else
			{
				specs[^1] += line + "\n";
			}
		}

		return specs;
	}

	/// <summary>
	/// The FNV-1a hash of the bits of every coordinate and size of <paramref name="result"/>: the drawing's size, each
	/// node's centre and size, each route's points, each label's centre and each frame.
	/// </summary>
	internal static ulong Hash(DreadResult result)
	{
		var hash = 14695981039346656037UL;
		void Mix(double value) => hash = (hash ^ (ulong)BitConverter.DoubleToInt64Bits(value)) * 1099511628211UL;
		Mix(result.Width);
		Mix(result.Height);
		for (var v = 0; v < result.NodeCount; v++)
		{
			Mix(result.NodeX[v]);
			Mix(result.NodeY[v]);
			Mix(result.NodeWidth[v]);
			Mix(result.NodeHeight[v]);
		}

		for (var e = 0; e < result.EdgeCount; e++)
		{
			Mix(result.RouteLength[e]);
			Mix(result.RouteOwner[e]);
			for (var i = 0; i < result.RouteLength[e]; i++)
			{
				Mix(result.PointX(e, i));
				Mix(result.PointY(e, i));
			}

			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				if (result.LabelPlaced[label])
				{
					Mix(slot);
					Mix(result.LabelX[label]);
					Mix(result.LabelY[label]);
				}
			}
		}

		for (var g = 0; g < result.GroupCount; g++)
		{
			if (result.GroupFramed[g])
			{
				Mix(g);
				Mix(result.GroupLeft[g]);
				Mix(result.GroupTop[g]);
				Mix(result.GroupWidth[g]);
				Mix(result.GroupHeight[g]);
			}
		}

		return hash;
	}

	private static string FixturePath(string name) =>
		Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", name);
}
