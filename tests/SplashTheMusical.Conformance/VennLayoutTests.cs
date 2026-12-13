using System.Globalization;
using System.Text.Json;
using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The venn.js port against corpus/venn-layouts.txt, which tools/oracle/venn.mjs writes from @upsetjs/venn.js's chart
/// and <c>layout()</c> on the sets mermaid's venn renderer gives them.
/// </summary>
public class VennLayoutTests
{
	private const double Tolerance = 0.01;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "venn-layouts.txt"));

	private static readonly IReadOnlyList<RecordedCase> Cases = Parse(Lines);

	[VerifyTest]
	public void TheFileIsFromThePinnedMermaid() =>
		Lines[1].Should().Be("# mermaid " + CorpusCheck.PinnedMermaid());

	[VerifyTest]
	public void EveryAcceptedVennCaseHasALayout()
	{
		var folder = Path.Combine(CorpusCheck.CorpusRoot, "venn");
		var accepted = Directory.EnumerateFiles(folder, "*.facts.txt")
			.Where(file => File.ReadLines(file).Contains("accept\tyes"))
			.Select(file => Path.GetFileName(file)[..^".facts.txt".Length])
			.Order(StringComparer.Ordinal)
			.ToArray();
		var recorded = Cases.Select(c => c.Name).Where(name => !name.StartsWith("extra-", StringComparison.Ordinal)).ToArray();
		LineAssert.Equal(accepted, recorded);
		accepted.Length.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void TheChartGivesVennJsCirclesAndTextCentres()
	{
		var problems = new List<string>();
		foreach (var recorded in Cases)
		{
			var random = new Mulberry32(1);
			var call = recorded.Chart;
			var solution = VennLayout.Chart(recorded.Areas, call.Width, call.Height, call.Padding, random.Next);
			CompareCircles(problems, recorded.Name + " chart", solution, call.Circles, inOrder: true);

			var keys = solution.TextCentres.Keys.ToArray();
			if (!keys.SequenceEqual(call.Texts.Select(t => t.Key)))
			{
				problems.Add($"{recorded.Name} chart: text keys {string.Join(' ', keys)}, venn.js {string.Join(' ', call.Texts.Select(t => t.Key))}");
				continue;
			}

			foreach (var text in call.Texts)
			{
				CompareText(problems, recorded.Name + " chart", text, solution.TextCentres[text.Key]);
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void TheLayoutGivesVennJsCirclesAndTextCentres()
	{
		var problems = new List<string>();
		foreach (var recorded in Cases)
		{
			var random = new Mulberry32(1);
			var call = recorded.Layout;
			var solution = VennLayout.Layout(recorded.Areas, call.Width, call.Height, call.Padding, random.Next);
			CompareCircles(problems, recorded.Name + " layout", solution, call.Circles, inOrder: false);

			if (call.Texts.Count != recorded.Areas.Count)
			{
				problems.Add($"{recorded.Name} layout: {call.Texts.Count} texts for {recorded.Areas.Count} areas");
				continue;
			}

			for (var i = 0; i < recorded.Areas.Count; i++)
			{
				var key = string.Join(',', recorded.Areas[i].Sets);
				if (!solution.TextCentres.TryGetValue(key, out var centre))
				{
					problems.Add($"{recorded.Name} layout: no text centre for {key}");
					continue;
				}

				CompareText(problems, recorded.Name + " layout", call.Texts[i], centre);
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void TheFileCoversFourSetsAndMore()
	{
		var most = Cases.Max(c => c.Areas.Count(a => a.Sets.Count == 1));
		most.Should().BeGreaterThanOrEqualTo(6);
	}

	private static void CompareCircles(
		List<string> problems, string where, VennSolution solution, IReadOnlyList<RecordedCircle> expected, bool inOrder)
	{
		var keys = solution.Circles.Keys.ToArray();
		var expectedKeys = expected.Select(c => c.Set).ToArray();
		if (inOrder ? !keys.SequenceEqual(expectedKeys) : !keys.Order(StringComparer.Ordinal).SequenceEqual(expectedKeys.Order(StringComparer.Ordinal)))
		{
			problems.Add($"{where}: circles {string.Join(' ', keys)}, venn.js {string.Join(' ', expectedKeys)}");
			return;
		}

		foreach (var circle in expected)
		{
			var actual = solution.Circles[circle.Set];
			if (!Near(actual.X, circle.X) || !Near(actual.Y, circle.Y) || !Near(actual.Radius, circle.Radius))
			{
				problems.Add($"{where}: circle {circle.Set} at {actual.X} {actual.Y} r {actual.Radius}, venn.js {circle.X} {circle.Y} r {circle.Radius}");
			}
		}
	}

	private static void CompareText(List<string> problems, string where, RecordedText expected, VennTextCentre actual)
	{
		if (!Near(actual.X, expected.X) || !Near(actual.Y, expected.Y) || actual.Disjoint != expected.Disjoint)
		{
			problems.Add($"{where}: text {expected.Key} at {actual.X} {actual.Y}{(actual.Disjoint ? " disjoint" : "")}, venn.js {expected.X} {expected.Y}{(expected.Disjoint ? " disjoint" : "")}");
		}
	}

	private static bool Near(double actual, double expected) =>
		Math.Abs(actual - expected) <= Tolerance || (double.IsNaN(actual) && double.IsNaN(expected));

	private sealed record RecordedCircle(string Set, double X, double Y, double Radius);

	private sealed record RecordedText(string Key, double X, double Y, bool Disjoint);

	private sealed class RecordedCall(double width, double height, double padding)
	{
		public double Width { get; } = width;
		public double Height { get; } = height;
		public double Padding { get; } = padding;
		public List<RecordedCircle> Circles { get; } = [];
		public List<RecordedText> Texts { get; } = [];
	}

	private sealed class RecordedCase(string name)
	{
		public string Name { get; } = name;
		public List<VennArea> Areas { get; } = [];
		public RecordedCall Chart { get; set; } = null!;
		public RecordedCall Layout { get; set; } = null!;
	}

	private static List<RecordedCase> Parse(string[] lines)
	{
		var cases = new List<RecordedCase>();
		RecordedCall? call = null;
		foreach (var line in lines)
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			var fields = line.Split('\t');
			switch (fields[0])
			{
				case "case":
					cases.Add(new RecordedCase(fields[1]));
					call = null;
					break;
				case "area":
					cases[^1].Areas.Add(new VennArea(Sets(fields[1]), Number(fields[2])));
					break;
				case "chart":
					call = cases[^1].Chart = new RecordedCall(Number(fields[1]), Number(fields[2]), Number(fields[3]));
					break;
				case "layout":
					call = cases[^1].Layout = new RecordedCall(Number(fields[1]), Number(fields[2]), Number(fields[3]));
					break;
				case "circle":
					call!.Circles.Add(new RecordedCircle(Sets(fields[1])[0], Number(fields[2]), Number(fields[3]), Number(fields[4])));
					break;
				case "text":
					call!.Texts.Add(new RecordedText(Text(fields[1]), Number(fields[2]), Number(fields[3]), fields[4] == "disjoint"));
					break;
				default:
					throw new InvalidDataException($"venn-layouts.txt: unknown line {line}");
			}
		}

		return cases;
	}

	private static string[] Sets(string json)
	{
		using var document = JsonDocument.Parse(json);
		return [.. document.RootElement.EnumerateArray().Select(e => e.GetString()!)];
	}

	private static string Text(string json)
	{
		using var document = JsonDocument.Parse(json);
		return document.RootElement.GetString()!;
	}

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
