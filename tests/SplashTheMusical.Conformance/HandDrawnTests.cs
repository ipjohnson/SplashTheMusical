namespace SplashTheMusical.Conformance;

/// <summary>
/// The <c>handDrawn</c> look with <c>handDrawnSeed</c> 0, drawn with <c>Math.random</c> as tools/oracle/oracle.mjs
/// seeds it for each case: a node's roughjs paths are mermaid.js's within a relative 1e-9 of each number, which holds the
/// render's draws of <c>Math.random</c> in mermaid.js's order. On macOS they are mermaid.js's to the last digit. The
/// expected paths are the first of the oracle's SVG of each case.
/// </summary>
public class HandDrawnTests
{
	[Test]
	[Arguments("flowchart/e2e-flowchart-nightly-check-handdrawn-should-render-a-simple-flowchart-no-htmllabels", 1092359785u)]
	[Arguments("basic", 3216357371u)]
	public void TheSeedIsTheOraclesSeedOfTheCaseName(string name, uint seed) =>
		StmFactsProvider.OracleSeed(name).Should().Be(seed);

	[Test]
	[Arguments(
		"flowchart/e2e-flowchart-nightly-check-handdrawn-should-render-a-simple-flowchart-no-htmllabels",
		"M-90.13106857927826 -25.34922284721895 C-90.13106857927826 -25.34922284721895,",
		"M-90.2828823982738 -24.448827587720007 C-38.920022547524425 -26.28087574541569, 12.093737788125873 -26.1340214593336,")]
	[Arguments(
		"flowchart/e2e-flowchart-nightly-check-handdrawn-should-render-a-simple-flowchart-no-htmllabels",
		"M-71.28448676136593 -22.216269153227444 C-71.28448676136593 -22.216269153227444,",
		"M-61.616435698140414 -24.44492461225018 C-15.93001686632633 -26.65505464521609, 29.53481521988288 -25.03885432963632,")]
	[Arguments(
		"state/e2e-state-diagram-v2-nightly-check-concurrency-composite-containers-handdrawn-look-redux-color-theme",
		"M0.6435106653128795 7.114593167534357 C0.6435106653128795 7.114593167534357,",
		"")]
	[Arguments(
		"state/e2e-state-diagram-v2-nightly-check-nested-composite-containers-handdrawn-look-redux-color-theme",
		"M4.697971707635281 6.1371256901454245 C4.697971707635281 6.1371256901454245,",
		"")]
	public void ANodeTakesMermaidJssStrokes(string name, string fill, string outline)
	{
		var svg = new StmFactsProvider().Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), name).Svg;

		NotNull(svg);
		Nearest(svg, fill).Should().BeLessThan(1e-9, $"no path of {name} starts with {fill}");
		if (outline.Length > 0)
		{
			Nearest(svg, outline).Should().BeLessThan(1e-9, $"no path of {name} starts with {outline}");
		}
	}

	/// <summary>
	/// The largest relative difference of a number of <paramref name="prefix"/> from the path of <paramref name="svg"/>
	/// whose commands start as it does and whose numbers are nearest. An ellipse's points take the platform's
	/// <c>Math.Sin</c> and <c>Math.Cos</c>, which round some last bits apart from Chromium's, while a draw of
	/// <c>Math.random</c> out of mermaid.js's order moves every number.
	/// </summary>
	private static double Nearest(string svg, string prefix)
	{
		var (letters, numbers) = Parse(prefix);
		var nearest = double.PositiveInfinity;
		foreach (var part in svg.Split(" d=\"").Skip(1))
		{
			var (pathLetters, pathNumbers) = Parse(part[..part.IndexOf('"', StringComparison.Ordinal)]);
			if (pathNumbers.Count < numbers.Count || !pathLetters.StartsWith(letters, StringComparison.Ordinal))
			{
				continue;
			}

			var difference = numbers.Select((n, i) => Math.Abs(pathNumbers[i] - n) / Math.Max(1, Math.Abs(n))).DefaultIfEmpty(0).Max();
			nearest = Math.Min(nearest, difference);
		}

		return nearest;
	}

	/// <summary>The command letters and the numbers of a path's <c>d</c>, or of its start.</summary>
	private static (string Letters, List<double> Numbers) Parse(string d)
	{
		var letters = new System.Text.StringBuilder();
		var numbers = new List<double>();
		foreach (var token in d.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries))
		{
			var number = token;
			if (char.IsAsciiLetter(token[0]))
			{
				letters.Append(token[0]);
				number = token[1..];
			}

			if (number.Length > 0)
			{
				numbers.Add(double.Parse(number, System.Globalization.CultureInfo.InvariantCulture));
			}
		}

		return (letters.ToString(), numbers);
	}

	[Test]
	public void AHostsSeedDrawsOtherStrokes()
	{
		const string name = "flowchart/e2e-flowchart-nightly-check-handdrawn-should-render-a-simple-flowchart-no-htmllabels";
		var svg = new StmFactsProvider().Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name)).Svg;

		NotNull(svg);
		svg.Should().NotContain("M-90.2828823982738 -24.448827587720007 C-38.920022547524425");
	}
}
