namespace SplashTheMusical.Conformance;

/// <summary>
/// The <c>handDrawn</c> look with <c>handDrawnSeed</c> 0, drawn with <c>Math.random</c> as tools/oracle/oracle.mjs
/// seeds it for each case: a node's roughjs paths are mermaid.js's to the last digit, which holds the render's draws of
/// <c>Math.random</c> in mermaid.js's order. The expected paths are the first of the oracle's SVG of each case.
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
		svg.Should().Contain($" d=\"{fill}");
		svg.Should().Contain($" d=\"{outline}");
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
