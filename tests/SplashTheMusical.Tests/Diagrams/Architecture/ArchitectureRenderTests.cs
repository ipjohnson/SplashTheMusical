using AwesomeAssertions;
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

	[Test]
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

	[Test]
	public void WritesTheAttributeOutput()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Everything, new RenderOptions { Output = SvgOutput.Attributes }));
		svg.Should().NotContain("<style");
		svg.Should().NotContain("<svg width", "a nested svg is a clipped g in the attribute output");
		svg.Should().Contain("clip-path=\"url(#mermaid-viewport-1)\"");
		svg.Should().Contain("stroke-dasharray=\"8,8\"");
		svg.Should().Contain(">Database</tspan>");
	}

	[Test]
	public void TheIconTextIsWhite()
	{
		var svg = Mermaid.Default.RenderSvg(Everything, new RenderOptions { Output = SvgOutput.Attributes });
		var start = svg.IndexOf("Hi there", StringComparison.Ordinal);
		var text = svg.LastIndexOf("<text", start, StringComparison.Ordinal);
		svg[text..start].Should().Contain("fill=\"#ffffff\"");
	}
}
