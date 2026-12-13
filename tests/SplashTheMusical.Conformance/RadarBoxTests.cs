using System.Globalization;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The radar boxes of <see cref="RadarFacts"/> against the oracle's on every accepted radar case: the same boxes, each
/// edge within half a pixel, and the same canvas. Every edge is within 0.01 of the oracle's but the bottom of a title
/// on a 700 by 700 chart, which Chromium draws 0.32 lower than its 17 pixel line box gives.
/// </summary>
public class RadarBoxTests
{
	private const double Tolerance = 0.5;

	[VerifyTest]
	public void EveryBoxIsTheOraclesWithinHalfAPixel()
	{
		var provider = new StmFactsProvider();
		var problems = new List<string>();
		var cases = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "radar"))
		{
			var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			if (!oracle.Accepted)
			{
				continue;
			}

			cases++;
			var stm = provider.Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
			if (stm.Canvas != oracle.Canvas)
			{
				problems.Add($"{name}: canvas {stm.Canvas} is not {oracle.Canvas}");
			}

			var expected = oracle.Boxes.Select(Parse).ToDictionary(b => b.Key, b => b.Edges, StringComparer.Ordinal);
			var actual = stm.Boxes.Select(Parse).ToDictionary(b => b.Key, b => b.Edges, StringComparer.Ordinal);
			foreach (var key in expected.Keys.Union(actual.Keys).Order(StringComparer.Ordinal))
			{
				if (!expected.TryGetValue(key, out var want) || !actual.TryGetValue(key, out var got))
				{
					problems.Add($"{name}: {key} is {(expected.ContainsKey(key) ? "missing" : "not in the oracle's boxes")}");
					continue;
				}

				if (want.Zip(got).Any(p => Math.Abs(p.First - p.Second) > Tolerance))
				{
					problems.Add($"{name}: {key} is {string.Join(' ', got)}, not {string.Join(' ', want)}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThanOrEqualTo(20);
	}

	/// <summary>A box line's kind and name, and its left, top, right and bottom.</summary>
	private static (string Key, double[] Edges) Parse(string line)
	{
		var parts = line.Split('\t');
		var numbers = parts[3..7].Select(p => double.Parse(p, CultureInfo.InvariantCulture)).ToArray();
		return (parts[1] + " " + parts[2], [numbers[0], numbers[1], numbers[0] + numbers[2], numbers[1] + numbers[3]]);
	}
}
