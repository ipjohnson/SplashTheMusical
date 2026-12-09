namespace SplashTheMusical.Conformance;

/// <summary>
/// The <c>handDrawn</c> look with <c>handDrawnSeed</c> 0, drawn with <c>Math.random</c> as tools/oracle/oracle.mjs
/// seeds it for each case: a node's roughjs paths are mermaid.js's within a relative 1e-9 of each number, which holds the
/// render's draws of <c>Math.random</c> in mermaid.js's order. The expected paths come from the oracle's SVG of each
/// case. A class, ER or requirement case's are of a node that measures more texts than another, so it draws later, and a
/// venn intersection's path is parsed from venn.js's arcs, whose last digits STM writes differently.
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
	[Arguments(
		"class/e2e-class-diagram-nightly-check-handdrawn-hd-10-should-render-a-simple-class-diagram-with-clickable-callback",
		"M-69.95829594272129 -78.03898777676493 C-69.95829594272129 -78.03898777676493,",
		"M-71.1844224954024 -77.20539184696972 C-21.075864542310587 -77.52202492430176,")]
	[Arguments(
		"er/e2e-er-diagram-visual-check-entities-and-attributes-with-big-and-small-entity-names-handdrawn-look",
		"M-142.01018762713332 -59.84694905831805 C-142.01018762713332 -59.84694905831805,",
		"M-142.93930810229048 -59.64180076926587 C-53.21319622535876 -60.13956184580695,")]
	[Arguments(
		"requirement/e2e-requirement-nightly-check-a-simple-requirement-diagram-handdrawn-look",
		"M-66.46845985454709 -82.95539750825546 C-66.46845985454709 -82.95539750825546,",
		"M-66.95112667540089 -21.881008096039295 C-33.40897943087184 -20.802317329190387,")]
	[Arguments(
		"venn/e2e-venn-nightly-check-handdrawn-18-should-render-a-handdrawn-venn-with-custom-styles-and-text-nodes",
		"M101.2454863397575 90.66138452560276 C101.2454863397575 90.66138452560276,",
		"M399.95719917515703 387.25381017568304 C399.95719917515703 387.25381017568304,")]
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

	/// <summary>
	/// The command letters and the numbers of a path's <c>d</c>, or of its start. A <c>d</c> written otherwise than
	/// roughjs writes one, such as a marker's <c>M0 0H5V5Z</c>, gives no letters.
	/// </summary>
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

			if (number.Length == 0)
			{
				continue;
			}

			if (!double.TryParse(number, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var value))
			{
				return ("", []);
			}

			numbers.Add(value);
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
