using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>
/// The root of the attribute output has the <c>width</c> and <c>height</c> of its <c>viewBox</c>, in a plain render, the
/// base, each layer and the bundle form, while the stylesheet output keeps mermaid.js's size (#882).
/// </summary>
public class AttributeRootSizeTests
{
	// The source of #882, whose neo sequence diagram mermaid.js gives a viewBox 30 higher than its height.
	private const string Issue882 = """
		---
		animation:
		  steps:
		    - play: msg:1
		---
		sequenceDiagram
		  participant Chat
		  participant serve
		  participant Job as dotnet build
		  Chat->>serve: start_job
		  serve->>Job: start process
		  serve-->>Chat: job id
		  Chat->>Chat: other work
		  Job-->>serve: exit 0
		  serve-->>Chat: message: job ended
		""";

	private static readonly MermaidValue Neo = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["look"] = MermaidValue.FromString("neo") });

	private static readonly RenderOptions NeoAttributes = new() { Output = SvgOutput.Attributes, SiteConfig = Neo };

	[VerifyTest]
	public void TheStylesheetOutputKeepsMermaidJsRootSize()
	{
		var root = Root(Mermaid.Default.RenderSvg(Issue882, new RenderOptions { Look = "mermaid", SiteConfig = Neo }));

		var (_, _, width, height) = ViewBox(root);
		Number(root, "width").Should().Be(width);
		Number(root, "height").Should().Be(height - 30);
	}

	[VerifyTest]
	public void TheIssuesSequenceHasTheViewBoxSizeInEveryDocumentOfTheAttributeOutput()
	{
		var rendered = Mermaid.Default.Render(Issue882, NeoAttributes);
		var animated = NotNull(rendered.Animation);

		HasTheViewBoxSize(rendered.Svg, "the plain render");
		HasTheViewBoxSize(animated.Base, "base.svg");
		animated.Layers.Count.Should().BeGreaterThan(0);
		foreach (var layer in animated.Layers)
		{
			HasTheViewBoxSize(layer.Svg, layer.FileName);
		}

		using var bundle = JsonDocument.Parse(animated.WriteBundle());
		var texts = new List<string>();
		SvgTexts(bundle.RootElement, texts);
		texts.Should().HaveCount(animated.Layers.Count + 1);
		foreach (var text in texts)
		{
			HasTheViewBoxSize(text, "the bundle's svgText");
		}
	}

	[VerifyTest]
	[Row("sequenceDiagram\n  title Talk\n  A->>B: hi\n")]
	[Row("---\ntitle: Pets\n---\npie\n  \"Dogs\" : 3\n  \"Cats\" : 2\n")]
	[Row("flowchart LR\n  A[Start] --> B{Ready?}\n  B -->|yes| C([Done])\n")]
	public void OtherDiagramsHaveTheViewBoxSizeInTheAttributeOutput(string source)
	{
		HasTheViewBoxSize(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }), source);
	}

	[VerifyTest]
	public void TheCompactOutputRoundsTheRootSizeAsItRoundsTheViewBox()
	{
		var compact = new Mermaid(new MermaidOptions { Look = CompactLook.LookName, Output = SvgOutput.Attributes }, looks: [CompactLook.Instance]);

		var root = Root(compact.RenderSvg("flowchart LR\n  A[Start] --> B{Ready?}\n  B -->|yes| C([Done])\n"));

		var box = root.Attribute("viewBox")!.Value.Split(' ');
		box[2].Should().Contain(".");
		root.Attribute("width")!.Value.Should().Be(box[2]);
		root.Attribute("height")!.Value.Should().Be(box[3]);
	}

	[VerifyTest]
	public void TheWriterGivesTheRootTheSizeOfItsViewBoxInPlace()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "d");
			writer.WriteAttribute("width", "100");
			writer.WriteAttribute("height", "40");
			writer.WriteAttribute("viewBox", "-5 -10 120.5 70");
			writer.StartElement("svg");
			writer.WriteAttribute("width", "8");
			writer.WriteAttribute("height", "8");
			writer.WriteAttribute("viewBox", "0 0 16 16");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().StartWith("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"d\" width=\"120.5\" height=\"70\" viewBox=\"-5 -10 120.5 70\">");
		svg.Should().Contain("scale(0.5, 0.5)");
	}

	[VerifyTest]
	public void TheWriterAddsTheMissingHeightBeforeTheViewBox()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("width", "100");
			writer.WriteAttribute("viewBox", "0,0,300,200");
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"300\" height=\"200\" viewBox=\"0,0,300,200\"/>");
	}

	[VerifyTest]
	[Row("0 0 300")]
	[Row("0 0 -300 200")]
	public void TheWriterKeepsTheRootSizeOfAViewBoxItCannotUse(string viewBox)
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("width", "100");
			writer.WriteAttribute("height", "40");
			writer.WriteAttribute("viewBox", viewBox);
			writer.EndElement();
		});

		svg.Should().Contain("width=\"100\" height=\"40\"");
	}

	private static void HasTheViewBoxSize(string svg, string what)
	{
		var root = Root(svg);
		var (_, _, width, height) = ViewBox(root);
		Number(root, "width").Should().Be(width, what);
		Number(root, "height").Should().Be(height, what);
	}

	private static XElement Root(string svg) => XElement.Parse(svg);

	private static (double X, double Y, double Width, double Height) ViewBox(XElement root)
	{
		var parts = NotNull(root.Attribute("viewBox")).Value.Split(' ');
		parts.Should().HaveCount(4);
		return (Parse(parts[0]), Parse(parts[1]), Parse(parts[2]), Parse(parts[3]));
	}

	private static double Number(XElement root, string name) => Parse(NotNull(root.Attribute(name)).Value);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	private static void SvgTexts(JsonElement element, List<string> texts)
	{
		if (element.ValueKind == JsonValueKind.Object)
		{
			foreach (var property in element.EnumerateObject())
			{
				if (property.Name == "svgText")
				{
					texts.Add(NotNull(property.Value.GetString()));
				}
				else
				{
					SvgTexts(property.Value, texts);
				}
			}
		}
		else if (element.ValueKind == JsonValueKind.Array)
		{
			foreach (var item in element.EnumerateArray())
			{
				SvgTexts(item, texts);
			}
		}
	}
}
