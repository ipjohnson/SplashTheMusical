using System.Globalization;
using System.Text;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Lays out every dagre layout the oracle recorded with new buffers and then twice through one
/// <see cref="DagreScratch"/> that every recording shares, and requires the same ranks, orders, boxes, points and label
/// positions to the bit each time.
/// </summary>
public class DagreScratchReplayTests
{
	[VerifyTest]
	public void AReusedScratchGivesTheSameLayoutAsNewBuffers()
	{
		var scratch = new DagreScratch();
		var layouts = 0;
		var failures = new List<string>();
		foreach (var file in DagreRecords.Files(CorpusCheck.CorpusRoot))
		{
			foreach (var record in DagreRecords.Read(Path.Combine(CorpusCheck.CorpusRoot, file)))
			{
				layouts++;
				var expected = Dump(record.Input, null);
				for (var pass = 1; pass <= 2; pass++)
				{
					var actual = Dump(record.Input, scratch);
					if (actual != expected)
					{
						failures.Add($"{file} layout {record.Number} pass {pass}:\n{FirstDifference(expected, actual)}");
						break;
					}
				}
			}
		}

		layouts.Should().BeGreaterThan(1000);
		failures.Should().BeEmpty($"{string.Join('\n', failures.Take(20))}");
	}

	private static string Dump(DagreInput input, DagreScratch? scratch)
	{
		LayoutGraph g;
		try
		{
			g = DagreLayout.Run(input, scratch: scratch);
		}
		catch (InvalidOperationException exception)
		{
			return exception.Message;
		}

		var text = new StringBuilder();
		text.Append(CultureInfo.InvariantCulture, $"size {g.Label.Width:R} {g.Label.Height:R}\n");
		foreach (var v in g.Nodes())
		{
			var node = g.Node(v);
			text.Append(CultureInfo.InvariantCulture, $"node {g.Name(v)} {node.Rank:R} {node.Order} {node.X:R} {node.Y:R} {node.Width:R} {node.Height:R}\n");
		}

		foreach (var e in g.Edges())
		{
			var edge = g.Edge(e);
			text.Append(CultureInfo.InvariantCulture, $"edge {g.Name(g.EdgeV(e))} {g.Name(g.EdgeW(e))} {g.EdgeName(e)} {edge.HasPosition} {edge.X:R} {edge.Y:R} {edge.Width:R} {edge.Height:R}");
			foreach (var point in edge.Points ?? [])
			{
				text.Append(CultureInfo.InvariantCulture, $" {point.X:R},{point.Y:R}");
			}

			text.Append('\n');
		}

		return text.ToString();
	}

	private static string FirstDifference(string expected, string actual)
	{
		var expectedLines = expected.Split('\n');
		var actualLines = actual.Split('\n');
		for (var i = 0; i < Math.Max(expectedLines.Length, actualLines.Length); i++)
		{
			var e = i < expectedLines.Length ? expectedLines[i] : "(none)";
			var a = i < actualLines.Length ? actualLines[i] : "(none)";
			if (e != a)
			{
				return $"  expected {e}\n  actual   {a}";
			}
		}

		return "";
	}
}
