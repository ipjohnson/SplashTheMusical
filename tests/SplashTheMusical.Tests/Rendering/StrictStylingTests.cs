using AwesomeAssertions;
using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Tests.Rendering;

public class StrictStylingTests
{
	private const string StyledFlowchart = """
		---
		config:
		  theme: forest
		  themeVariables:
		    primaryColor: "#ff0000"
		  themeCSS: ".node rect { fill: red; }"
		  look: handDrawn
		  fontFamily: Courier
		---
		flowchart TD
		  A[Start]:::hot --> B[Done]
		  B --> C
		  classDef hot fill:#f00,stroke:#900
		  style B fill:#0f0
		  linkStyle 0 stroke:#00f,stroke-width:4px
		  class C cold
		""";

	private const string PlainFlowchart = """
		flowchart TD
		  A[Start] --> B[Done]
		  B --> C
		""";

	private static readonly StrictStyling Strip = new();

	private static readonly StrictStyling Refuse = new() { Mode = StrictStylingMode.Refuse };

	private static readonly SvgOutput[] Outputs = [SvgOutput.Stylesheet, SvgOutput.Attributes];

	[Test]
	public void StripDrawsTheFlowchartAsWithoutItsStylingAndReportsEachItem()
	{
		foreach (var output in Outputs)
		{
			var diagnostics = new List<MermaidDiagnostic>();
			var strict = new Mermaid().RenderSvg(StyledFlowchart, new RenderOptions { StrictStyling = Strip, Output = output, Diagnostics = diagnostics });
			var plain = new Mermaid().RenderSvg(PlainFlowchart, new RenderOptions { Output = output });

			Verify(() => strict == plain, $"{output}");
			diagnostics.Should().AllSatisfy(d => d.Severity.Should().Be(DiagnosticSeverity.Warning));
			diagnostics.Select(d => d.Message).Should().Equal(
				"Strict styling dropped config key theme.",
				"Strict styling dropped config key themeVariables.",
				"Strict styling dropped config key themeCSS.",
				"Strict styling dropped config key look.",
				"Strict styling dropped config key fontFamily.",
				"Strict styling dropped classDef hot.",
				"Strict styling dropped class hot on A.",
				"Strict styling dropped style on B.",
				"Strict styling dropped class cold on C.",
				"Strict styling dropped linkStyle 0.");
		}
	}

	[Test]
	public void StripDropsTheStylingOfDirectivesAndNestedConfigKeys()
	{
		const string Source = "%%{init: {\"theme\": \"dark\", \"flowchart\": {\"fontFamily\": \"Courier\"}, \"themeVariables\": {\"lineColor\": \"#f00\"}}}%%\n"
			+ "flowchart TD\n  A --> B\n  linkStyle default stroke:#f00\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var strict = Mermaid.Default.RenderSvg(Source, new RenderOptions { StrictStyling = Strip, Diagnostics = diagnostics });

		Verify(() => strict == Mermaid.Default.RenderSvg("flowchart TD\n  A --> B\n"));
		diagnostics.Select(d => d.Message).Should().Equal(
			"Strict styling dropped config key theme.",
			"Strict styling dropped config key flowchart.fontFamily.",
			"Strict styling dropped config key themeVariables.",
			"Strict styling dropped linkStyle default.");
	}

	[Test]
	public void RefuseNamesTheFirstItem()
	{
		foreach (var output in Outputs)
		{
			var options = new RenderOptions { StrictStyling = Refuse, Output = output };

			var frontMatter = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(StyledFlowchart, options));
			var body = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(StyledFlowchart.AsSpan(StyledFlowchart.IndexOf("flowchart", StringComparison.Ordinal)), options));

			frontMatter.Diagnostics.Should().ContainSingle().Which.Should().Be(new MermaidDiagnostic(DiagnosticSeverity.Error, "Strict styling refuses config key theme.", 0, 0));
			body.Diagnostics.Should().ContainSingle().Which.Message.Should().Be("Strict styling refuses classDef hot.");
			Verify(() => Mermaid.Default.RenderSvg(PlainFlowchart, options) == Mermaid.Default.RenderSvg(PlainFlowchart, options with { StrictStyling = null }));
		}
	}

	[Test]
	public void AnAllowedClassTakesTheLooksColours()
	{
		const string Allowed = "flowchart TD\n  A:::done --> B\n";
		var mermaid = new Mermaid(new MermaidOptions { Look = TestLook.LookName }, looks: [TestLook.Instance]);
		var strip = new RenderOptions { StrictStyling = Strip with { AllowedClasses = ["done"] } };
		var refuse = new RenderOptions { StrictStyling = Refuse with { AllowedClasses = ["done"] } };
		var expected = mermaid.RenderSvg(Allowed);

		var svg = SvgDocuments.Checked(mermaid.RenderSvg("flowchart TD\n  A:::done --> B:::hot\n  classDef done fill:#f00\n", strip));

		svg.Should().Contain("#mermaid .done&gt;*{fill:" + TestLook.DoneFillRgb + "!important;");
		svg.Should().Contain("class=\"node default done\"");
		svg.Should().NotContain("rgb(255, 0, 0)");
		Verify(() => svg == expected);
		Verify(() => mermaid.RenderSvg(Allowed, refuse) == expected);
		Throws<MermaidParseException>(() => mermaid.RenderSvg(Allowed + "  class B hot\n", refuse))
			.Diagnostics.Should().ContainSingle().Which.Message.Should().Be("Strict styling refuses class hot on B.");
	}

	[Test]
	public void TheAllowedClassesKeepTheirPlaceInTheAttributeOutput()
	{
		const string Source = "flowchart TD\n  A:::done --> B\n";
		var mermaid = new Mermaid(new MermaidOptions { Look = TestLook.LookName }, looks: [TestLook.Instance]);
		var options = new RenderOptions { Output = SvgOutput.Attributes };

		var strict = mermaid.RenderSvg(Source + "  classDef done fill:#f00\n", options with { StrictStyling = new StrictStyling { AllowedClasses = ["done"] } });

		Verify(() => strict == mermaid.RenderSvg(Source, options));
		strict.Should().Contain("fill=\"" + TestLook.DoneFill + "\"");
	}

	[Test]
	public void AStrictAndANormalRenderOfOneDocumentKeepTheirOwnStyles()
	{
		var document = Mermaid.Default.Parse(StyledFlowchart);
		var strictOptions = new RenderOptions { StrictStyling = Strip };
		var plain = Mermaid.Default.RenderSvg(PlainFlowchart);
		var normal = new Mermaid().RenderSvg(document);
		Verify(() => normal != plain);

		foreach (var strictFirst in new[] { true, false })
		{
			foreach (var output in Outputs)
			{
				var mermaid = new Mermaid();
				var strict = strictOptions with { Output = output };
				var unstrict = new RenderOptions { Output = output };
				var first = strictFirst ? mermaid.RenderSvg(document, strict) : mermaid.RenderSvg(document, unstrict);
				var second = strictFirst ? mermaid.RenderSvg(document, unstrict) : mermaid.RenderSvg(document, strict);
				var (strictSvg, normalSvg) = strictFirst ? (first, second) : (second, first);

				Verify(() => strictSvg == new Mermaid().RenderSvg(PlainFlowchart, unstrict), $"{output} {strictFirst}");
				Verify(() => normalSvg == new Mermaid().RenderSvg(document, unstrict), $"{output} {strictFirst}");
				Verify(() => mermaid.RenderSvg(document, strict) == strictSvg, $"{output} {strictFirst}");
				Verify(() => mermaid.RenderSvg(document, unstrict) == normalSvg, $"{output} {strictFirst}");
			}
		}
	}

	[Test]
	public void ResolvedStylesOfAStrictRenderAreTheOnesItUses()
	{
		var document = Mermaid.Default.Parse(StyledFlowchart);
		var strict = new RenderOptions { StrictStyling = Strip };

		var styles = Mermaid.Default.ResolveStyles(document, strict);
		var normalStyles = Mermaid.Default.ResolveStyles(document);

		Verify(() => styles.Key.Equals(Mermaid.Default.ResolveStyles(Mermaid.Default.Parse(PlainFlowchart)).Key));
		Verify(() => !styles.Key.Equals(normalStyles.Key));
		Verify(() => Mermaid.Default.RenderSvg(document, strict with { Styles = styles }) == Mermaid.Default.RenderSvg(PlainFlowchart));
		Verify(() => Mermaid.Default.RenderSvg(document, strict with { Styles = normalStyles }) == Mermaid.Default.RenderSvg(PlainFlowchart));
	}

	[Test]
	public void TheInstancesPolicyAppliesToEveryRender()
	{
		var mermaid = new Mermaid(new MermaidOptions { StrictStyling = Refuse });

		Throws<MermaidParseException>(() => mermaid.RenderSvg(StyledFlowchart));
		var diagnostics = new List<MermaidDiagnostic>();
		Verify(() => mermaid.RenderSvg(StyledFlowchart, new RenderOptions { StrictStyling = Strip, Diagnostics = diagnostics }) == Mermaid.Default.RenderSvg(PlainFlowchart));
		Verify(() => diagnostics.Count == 10);
	}

	[Test]
	public void StripLeavesTheDocumentAsItWas()
	{
		var document = Mermaid.Default.Parse(StyledFlowchart);
		var text = Mermaid.Default.Write(document);

		_ = Mermaid.Default.RenderSvg(document, new RenderOptions { StrictStyling = Strip });

		Verify(() => Mermaid.Default.Write(document) == text);
		Verify(() => Mermaid.Default.RenderSvg(document) == Mermaid.Default.RenderSvg(StyledFlowchart));
	}

	[Test]
	public void AClickKeepsItsClass()
	{
		const string Source = "flowchart TD\n  A --> B\n  click A \"https://example.com\"\n";

		Verify(() => Mermaid.Default.RenderSvg(Source, new RenderOptions { StrictStyling = Refuse }) == Mermaid.Default.RenderSvg(Source));
	}

	[Test]
	// The interpolate cases are laid out by the dagre port, because mermaid.js's ELK glue draws every edge rounded.
	[Arguments(
		"---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A --> B\n  B --> C\n  linkStyle 0 interpolate linear\n",
		"---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A --> B\n  B --> C\n",
		"linkStyle 0")]
	[Arguments(
		"---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A --> B\n  linkStyle default interpolate linear\n  B --> C\n",
		"---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A --> B\n  B --> C\n",
		"linkStyle default")]
	[Arguments(
		"---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A e1@--> B\n  B --> C\n  e1@{ curve: stepAfter }\n  linkStyle 0,1 interpolate basis\n",
		"---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A e1@--> B\n  B --> C\n  e1@{ curve: stepAfter }\n",
		"linkStyle 0|linkStyle 1")]
	[Arguments(
		"stateDiagram-v2\n  [*] --> Still:::hot\n  Still --> Moving\n  classDef hot fill:#f00\n  class Moving cold\n  style Still fill:#0f0\n",
		"stateDiagram-v2\n  [*] --> Still\n  Still --> Moving\n",
		"class hot on Still|classDef hot|class cold on Moving|style on Still")]
	[Arguments(
		"stateDiagram-v2\n  classDef hot fill:#f00\n  state Outer {\n    A:::hot --> B\n  }\n",
		"stateDiagram-v2\n  state Outer {\n    A --> B\n  }\n",
		"classDef hot|class hot on A")]
	[Arguments(
		"classDiagram\n  class Animal:::hot\n  class Duck\n  Animal <|-- Duck\n  classDef hot fill:#f00\n  style Duck fill:#0f0\n  cssClass \"Duck\" cold\n",
		"classDiagram\n  class Animal\n  class Duck\n  Animal <|-- Duck\n",
		"class hot on Animal|classDef hot|style on Duck|class cold on Duck")]
	[Arguments(
		"erDiagram\n  CUSTOMER:::hot ||--o{ ORDER : places\n  classDef hot fill:#f00\n  style ORDER fill:#0f0\n  class CUSTOMER cold\n",
		"erDiagram\n  CUSTOMER ||--o{ ORDER : places\n",
		"class hot on CUSTOMER|classDef hot|style on ORDER|class cold on CUSTOMER")]
	[Arguments(
		"requirementDiagram\n  requirement test_req:::hot {\n    id: 1\n    text: the test text.\n    risk: high\n    verifymethod: test\n  }\n  element test_entity {\n    type: simulation\n  }\n  test_entity - satisfies -> test_req\n  classDef hot fill:#f00\n  style test_entity fill:#0f0\n  class test_entity cold\n",
		"requirementDiagram\n  requirement test_req {\n    id: 1\n    text: the test text.\n    risk: high\n    verifymethod: test\n  }\n  element test_entity {\n    type: simulation\n  }\n  test_entity - satisfies -> test_req\n",
		"class hot on test_req|classDef hot|style on test_entity|class cold on test_entity")]
	[Arguments(
		"block-beta\n  columns 2\n  a b\n  block:c\n    d\n  end\n  classDef hot fill:#f00\n  class a hot\n  style b fill:#0f0\n",
		"block-beta\n  columns 2\n  a b\n  block:c\n    d\n  end\n",
		"classDef hot|class hot on a|style on b")]
	[Arguments(
		"quadrantChart\n  title Reach\n  Campaign A:::hot: [0.3, 0.6] radius: 12\n  Campaign B: [0.45, 0.23] color: #ff3300\n  classDef hot color: #109060\n",
		"quadrantChart\n  title Reach\n  Campaign A: [0.3, 0.6]\n  Campaign B: [0.45, 0.23]\n",
		"style on Campaign A|class hot on Campaign A|style on Campaign B|classDef hot")]
	[Arguments(
		"C4Context\n  Person(a, \"Customer\")\n  Enterprise_Boundary(e, \"Bank\") {\n    System(b, \"Bank\")\n    UpdateElementStyle(b, $bgColor=\"red\")\n  }\n  Rel(a, b, \"Uses\")\n  UpdateRelStyle(a, b, $lineColor=\"blue\")\n",
		"C4Context\n  Person(a, \"Customer\")\n  Enterprise_Boundary(e, \"Bank\") {\n    System(b, \"Bank\")\n  }\n  Rel(a, b, \"Uses\")\n",
		"UpdateElementStyle on b|UpdateRelStyle on a,b")]
	public void StripDrawsEachTypeAsWithoutItsStyling(string styled, string plain, string items)
	{
		foreach (var output in Outputs)
		{
			var diagnostics = new List<MermaidDiagnostic>();
			var strict = new Mermaid().RenderSvg(styled, new RenderOptions { StrictStyling = Strip, Output = output, Diagnostics = diagnostics });
			var expected = new Mermaid().RenderSvg(plain, new RenderOptions { Output = output });

			Verify(() => strict == expected, $"{output}");
			Verify(() => output == SvgOutput.Attributes || new Mermaid().RenderSvg(styled) != expected);
			diagnostics.Select(d => d.Message).Should().Equal(items.Split('|').Select(i => $"Strict styling dropped {i}."));
			var refused = Throws<MermaidParseException>(() => new Mermaid().RenderSvg(styled, new RenderOptions { StrictStyling = Refuse, Output = output }));
			refused.Diagnostics.Should().ContainSingle().Which.Message.Should().Be($"Strict styling refuses {items.Split('|')[0]}.");
		}
	}
}
