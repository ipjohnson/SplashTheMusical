using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams.Architecture;

/// <summary>
/// The architecture renderer: mermaid.js's ids and classes for the edges, services, junctions and groups, the icons,
/// the icon text, the styles, and the attribute output.
/// </summary>
public class ArchitectureRenderTests
{
	private const string Everything = """
		architecture-beta
		  group api(cloud)[API]
		  service db(database)[Database] in api
		  service web(internet)[Web] in api
		  service note "Hi there"[Note]
		  service plain ""[Plain]
		  junction j
		  db:L --> R:web
		  web:B -[calls]- T:j
		  j:R <-- L:note
		  note:B -- T:plain
		""";

	[VerifyTest]
	public void DrawsMermaidsElements()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Everything));
		svg.Should().Contain("<g class=\"architecture-edges\">");
		svg.Should().Contain("<g class=\"architecture-services\">");
		svg.Should().Contain("<g class=\"architecture-groups\">");
		svg.Should().Contain("id=\"mermaid-L_db_web_0\"");
		svg.Should().Contain("id=\"mermaid-service-db\" class=\"architecture-service\"");
		svg.Should().Contain("id=\"mermaid-node-j\"");
		svg.Should().Contain("id=\"mermaid-node-plain\"");
		svg.Should().Contain("id=\"mermaid-group-api\"");
		svg.Should().Contain("class=\"arrow\"");
		svg.Should().Contain("viewBox=\"0 0 80 80\"");
		svg.Should().Contain(">calls</tspan>");
		svg.Should().Contain("class=\"node-icon-text\"");
		svg.Should().Contain(">Hi there</tspan>");
		svg.Should().Contain("stroke-dasharray:8");
	}

	[VerifyTest]
	public void WritesTheAttributeOutput()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Everything, new RenderOptions { Output = SvgOutput.Attributes }));
		svg.Should().NotContain("<style");
		svg.Should().NotContain("<svg width", "a nested svg is a clipped g in the attribute output");
		svg.Should().Contain("clip-path=\"url(#mermaid-viewport-1)\"");
		svg.Should().Contain("stroke-dasharray=\"8,8\"");
		svg.Should().Contain(">Database</tspan>");
	}

	[VerifyTest]
	public void TheIconTextIsWhite()
	{
		var svg = Mermaid.Default.RenderSvg(Everything, new RenderOptions { Output = SvgOutput.Attributes });
		var start = svg.IndexOf("Hi there", StringComparison.Ordinal);
		var text = svg.LastIndexOf("<text", start, StringComparison.Ordinal);
		svg[text..start].Should().Contain("fill=\"#ffffff\"");
	}

	/// <summary>
	/// The crash fuzzer's source 56472 of seed 47719767205, issue 556. src_c is in both rows, so the alignments pull
	/// src_a onto db_one and src_c onto db_three while the edges push them apart, and fcose's groups drift apart for
	/// 2,500 iterations as they do in mermaid.js, whose canvas is 108,339 by 116,883 pixels.
	/// </summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void ContradictoryAlignmentsAreDrawnInsideTheDefaultDeadline()
	{
		const string source = """
			architecture-beta
			    group sources(cloud)[Sources]
			        service src_a(server)[Source A] in sources
			        service src_b(server)[Source B] in sources
			        service src_c(server)[Source C] in sources

			    group storage(database)[Storage]
			        service db_one(database)[DB One] in storage
			        service db_two(database)[DB Two] in storage
			        service db_three(database)[DB Three] in storage

			    group output(disk)[Output]
			        service brief(disk)[Brief] in output
			        service analyst(server)[Analyst] in output
			        service delivery(cloud)[Delivery] in output

			    src_a:B --> T:db_one
			    src_b:B --> T:db_two
			    db_two:B --> T:db_three
			    db_two:B --> T:brief
			    brief:R --> L:analyst
			    analyst:R --> L:delivery

			    align row src_a src_b src_c
			    align row db_one src_c db_three
			    align row brief analyst delivery

			    align column src_a db_one
			    align column src_b db_two brief
			    align column src_c db_three
			""";
		var stopwatch = System.Diagnostics.Stopwatch.StartNew();
		var svg = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default }).RenderSvg(source);
		stopwatch.Stop();

		(stopwatch.Elapsed < ResourceLimits.Default.RenderDeadline!.Value).Should().BeTrue($"{stopwatch.Elapsed}");
		svg.Should().Contain("id=\"mermaid-service-src_c\"");
		svg.Should().Contain("viewBox=\"-54129.625");
	}
}
