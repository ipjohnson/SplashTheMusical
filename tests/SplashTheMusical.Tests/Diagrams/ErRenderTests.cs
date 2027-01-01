using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The ER layout and renderer: the graphs <see cref="ErLayoutStep"/> hands the dagre port, the sizes and rows of the
/// <c>erBox</c> shape, the boxes of the drawing and its SVG with the crow's foot markers.
/// </summary>
public class ErRenderTests
{
	// corpus/er/docs-entityRelationshipDiagram-012.mmd: keys, comments and an entity without attributes.
	private const string Drivers = """
		erDiagram
		    CAR ||--o{ NAMED-DRIVER : allows
		    CAR {
		        string registrationNumber PK
		        string make
		        string model
		        string[] parts
		    }
		    PERSON ||--o{ NAMED-DRIVER : is
		    PERSON {
		        string driversLicense PK "The license #"
		        string(99) firstName "Only 99 characters are allowed"
		        string lastName
		        string phone UK
		        int age
		    }
		    NAMED-DRIVER {
		        string carRegistrationNumber PK, FK
		        string driverLicence PK, FK
		    }
		    MANUFACTURER only one to zero or more CAR : makes
		""";

	[VerifyTest]
	public void TheEntityBoxIsAsLargeAsMermaidJsMakesIt()
	{
		// The node sizes of corpus/er/e2e-er-diagram-visual-check-entities-with-keys-and-comments-without-htmllabels-default.dagre.txt.
		var inputs = Layout("""
			---
			config:
			  htmlLabels: false
			---
			erDiagram
			  AUTHOR_WITH_LONG_ENTITY_NAME {
			    string name PK "comment"
			  }
			  AUTHOR_WITH_LONG_ENTITY_NAME }|..|{ BOOK : writes
			  BOOK {
			      string description
			      float price "price comment"
			      string title PK "title comment"
			      string author FK
			    }
			""").DagreInputs;
		inputs.Should().HaveCount(1);
		var nodes = inputs[0].Nodes.ToDictionary(node => node.Id);
		var book = nodes["entity-BOOK-1"];
		var author = nodes["entity-AUTHOR_WITH_LONG_ENTITY_NAME-0"];

		Math.Abs(book.Width - 312.453125).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(book.Height - 173.75).Should().BeLessThanOrEqualTo(0.01);

		// The underscores between letters are text, so they count in the name's width.
		Math.Abs(author.Width - 305.9375).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(author.Height - 69.5).Should().BeLessThanOrEqualTo(0.01);

		SequenceAssert.Equal(inputs[0].Edges.Select(edge => (edge.V, edge.W)), ("entity-AUTHOR_WITH_LONG_ENTITY_NAME-0", "entity-BOOK-1"));
	}

	[VerifyTest]
	public void AnUnsetHtmlLabelsScalesThePaddingOfHtmlLabels()
	{
		// corpus/er/docs-entityRelationshipDiagram-003: the root htmlLabels is unset, so erBox multiplies er.diagramPadding
		// and er.entityPadding by 1.25 while its labels are still HTML, as the case's .dagre.txt records.
		var inputs = Layout("""
			erDiagram
			  CUSTOMER {
			    string name
			    string email
			  }
			""").DagreInputs;
		var customer = inputs[0].Nodes.Single();

		Math.Abs(customer.Width - 129.859375).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(customer.Height - 119.25).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void AnEntityWithoutAttributesTakesTheMinimumWidthByTheConfigFont()
	{
		// The node sizes of corpus/er/docs-entityRelationshipDiagram-001.dagre.txt and docs-entityRelationshipDiagram-007.dagre.txt.
		// calculateTextWidth measures PERSON at the root fontSize of 16, which reaches er.minEntityWidth, so the box fits
		// the 14px label. DELIVERY-ADDRESS wraps at flowchart.wrappingWidth, 120.
		var inputs = Layout("""
			erDiagram
			  ORDER ||--o{ PERSON : has
			  ORDER ||--o{ DELIVERY-ADDRESS : uses
			""").DagreInputs;
		var nodes = inputs[0].Nodes.ToDictionary(node => node.Id);

		Math.Abs(nodes["entity-ORDER-0"].Width - 100).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(nodes["entity-PERSON-1"].Width - 99.125).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(nodes["entity-DELIVERY-ADDRESS-2"].Width - 160).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(nodes["entity-DELIVERY-ADDRESS-2"].Height - 102).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void EdgeLabelsAreMeasuredAtTheStylesheetsFontSize()
	{
		// corpus/er/docs-entityRelationshipDiagram-004: the default theme's font is 16px, and .edgeLabel .label sets 14px.
		var inputs = Layout("""
			---
			config:
			  theme: default
			  look: classic
			  layout: dagre
			---
			erDiagram
			  CUSTOMER ||--o{ ORDER : places
			""").DagreInputs;
		var edge = inputs[0].Edges.Single();

		Math.Abs(edge.Width - 40.46875).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(edge.Height - 21).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void EachRelationshipIsAnEdgeBetweenTheEntities()
	{
		SequenceAssert.Equal(
			Layout(Drivers).DagreInputs.Single().Edges.Select(edge => (edge.V, edge.W)),
			("entity-CAR-0", "entity-NAMED-DRIVER-1"),
			("entity-PERSON-2", "entity-NAMED-DRIVER-1"),
			("entity-MANUFACTURER-3", "entity-CAR-0"));
	}

	[VerifyTest]
	public void AnEntityWithoutAttributesIsAtLeastMinEntityWidthWide()
	{
		var nodes = Layout("erDiagram\n  A\n").DagreInputs.Single().Nodes;

		nodes.Should().HaveCount(1);
		nodes[0].Width.Should().Be(100);
		nodes[0].Height.Should().Be(81);
	}

	[VerifyTest]
	public void EachAttributeIsARowAndTheRowsAlternate()
	{
		var car = Node(Layout(Drivers), "entity-CAR-0");
		var elements = car.Geometry!.Elements;

		elements[0].Class.Should().Be("outer-path");
		SequenceAssert.Equal(
			elements.Where(element => element.Class?.StartsWith("row-rect", StringComparison.Ordinal) == true).Select(element => element.Class),
			"row-rect-odd",
			"row-rect-even",
			"row-rect-odd",
			"row-rect-even");

		// The name, then a type, a name, keys and a comment for each attribute.
		car.Labels!.Should().HaveCount(1 + (4 * 4));
	}

	[VerifyTest]
	public void TheKeysAndCommentColumnsAreDividedOnlyWhenAnAttributeHasThem()
	{
		var layout = Layout(Drivers);

		// Each box has the name's line twice and the type's column. CAR adds keys, PERSON keys and comments.
		Dividers(Node(layout, "entity-CAR-0")).Should().Be(4);
		Dividers(Node(layout, "entity-PERSON-2")).Should().Be(5);
		Dividers(Node(Layout("erDiagram\n  A {\n    int id\n  }\n"), "entity-A-0")).Should().Be(3);
	}

	[VerifyTest]
	public void ASelfRelationshipIsLaidOutAsALoopAndDrawnAsOnePath()
	{
		var layout = Layout("erDiagram\n  NODE ||--o{ NODE : parent\n");
		var graph = layout.DagreInputs.Single();

		// The entity and the two points of its loop, joined by three edges that the renderer merges.
		graph.Nodes.Should().HaveCount(3);
		graph.Edges.Should().HaveCount(3);
		layout.Root.Edges.Should().HaveCount(1);
	}

	[VerifyTest]
	public void TheEntitiesAndRelationshipsHaveBoxes()
	{
		var boxes = FlowchartLayout.BoxesOf(Layout(Drivers).Root).Select(box => box.Kind + " " + box.Name).ToList();

		foreach (var name in new[] { "node entity-CAR-0", "node entity-PERSON-2", "node entity-NAMED-DRIVER-1", "node entity-MANUFACTURER-3" })
		{
			boxes.Should().Contain(name, $"{name} has no box in {string.Join(", ", boxes)}");
		}

		boxes.Count(box => box.StartsWith("edge ", StringComparison.Ordinal)).Should().Be(3);
	}

	[VerifyTest]
	public void TheSvgDrawsTheRowsAndTheCrowsFootMarkersAndPassesTheSanitizer()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			---
			title: Fleet
			---
			erDiagram
			  direction LR
			  CAR ||--o{ DRIVER : allows
			  CAR {
			    string reg PK "plate"
			    string make
			  }
			  DRIVER }|..|{ CAR : rents
			  CAR |o--|| CAR : tows
			""", new RenderOptions { Look = "mermaid" }));

		foreach (var part in new[]
		{
			"aria-roledescription=\"er\"",
			"class=\"outer-path\"",
			"class=\"row-rect-odd\"",
			"class=\"row-rect-even\"",
			"class=\"divider\"",
			// DRIVER has no attributes.
			"class=\"basic label-container\"",
			"marker-start=\"url(#mermaid_er-onlyOneStart)\" marker-end=\"url(#mermaid_er-zeroOrMoreEnd)\"",
			"marker-start=\"url(#mermaid_er-oneOrMoreStart)\" marker-end=\"url(#mermaid_er-oneOrMoreEnd)\"",
			"marker-start=\"url(#mermaid_er-zeroOrOneStart)\" marker-end=\"url(#mermaid_er-onlyOneEnd)\"",
			// A non-identifying relationship is dashed.
			"edge-pattern-dashed relationshipLine",
			"edge-pattern-solid relationshipLine",
			"class=\"erDiagramTitleText\"",
		})
		{
			svg.Should().Contain(part, $"the SVG has no {part}");
		}

		foreach (var text in new[] { "CAR", "DRIVER", "string", "reg", "PK", "plate", "make", "allows", "rents", "tows", "Fleet" })
		{
			svg.Should().Contain(">" + text + "<", $"the SVG has no text {text}");
		}
	}

	// mermaid.js 12.3.0 refuses each of these with "svg element not in render tree" and draws the others.
	[VerifyTest]
	[Row("\" \"", true)]
	[Row("\"\t\"", true)]
	[Row("\"a<br>  \"", true)]
	[Row("\" <BR /> x\"", true)]
	[Row("a[\" \"]", true)]
	[Row("\" \"{\n  string a\n}", true)]
	[Row("a{\n  string b \" \"\n}", true)]
	[Row("a{\n  string b \"x<br>  \"\n}", true)]
	[Row("\"a<br>\"", false)]
	[Row("\"&#32;\"", false)]
	[Row("\" \"", false)]
	[Row("a{\n  string b \"\"\n}", false)]
	public void AnEntityTextWithALineOfOnlySpacesIsRefused(string entity, bool refused)
	{
		var source = "erDiagram\n" + entity + "\n";
		if (refused)
		{
			var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" }));
			thrown.Message.Should().Contain("svg element not in render tree");
		}
		else
		{
			SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" }));
		}
	}

	// addText reads a type's ~ pairs as < and >, and sets the text of the label to what its Markdown shows.
	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void AGenericAttributeTypeIsDrawnWithAngleBracketsAsPlainText(bool html)
	{
		var book = Node(Layout($$"""
			---
			config:
			  htmlLabels: {{(html ? "true" : "false")}}
			---
			erDiagram
			  BOOK {
			    type~T~ kind
			    *List~int~* items
			  }
			"""), "entity-BOOK-0");

		// The name, then a type, a name, keys and a comment for each attribute.
		var labels = book.Labels!;
		VerifyEquivalent(labels[1].Box.Lines.SelectMany(line => line).ToList(), new List<LabelRun> { new("type<T>", false, false) });
		VerifyEquivalent(labels[5].Box.Lines.SelectMany(line => line).ToList(), new List<LabelRun> { new("List<int>", false, false) });
		labels[1].Box.AlignStart.Should().BeTrue();
	}

	[VerifyTest]
	public void AStyledEntityNameIsDrawnInItsFontSizeAndAnSvgLabelKeepsItsOwnWeight()
	{
		const string Source = """
			erDiagram
			  c[CUSTOMER]
			  classDef bold font-size:24px, font-weight: bold
			  class c bold
			""";
		var html = Node(Layout(Source), "entity-c-0").Labels!.Single().Box;
		html.FontSize.Should().Be(24);

		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  htmlLabels: false\n---\n" + Source, new RenderOptions { Look = "mermaid" }));
		svg.Should().Contain("font-weight=\"normal\" font-style=\"normal\">CUSTOME<");
	}

	// The div of an HTML label has .labelBkg's background, tertiaryColor faded to half outside the colour themes. Its span
	// holds a block p, so the span's .edgeLabel background paints nothing.
	[VerifyTest]
	[Row("redux", "rgba(255, 255, 255, 0.5)")]
	[Row("redux-color", "#FFFFFF")]
	public void AnHtmlEdgeLabelHasTheLabelBkgBackground(string theme, string paint)
	{
		var layout = Layout($"---\nconfig:\n  theme: {theme}\n---\nerDiagram\n  A ||--o{{ B : has\n");
		layout.Style.EdgeLabelBackground!.Paint.Should().Be(paint);
	}

	// mermaid.js draws the box, its rows and its dividers through roughjs, as paths the neo look's rules stroke with the
	// theme's gradient.
	[VerifyTest]
	public void TheBoxRowsAndDividersAreRoughjsPathsStrokedWithTheGradient()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			---
			config:
			  look: neo
			  theme: neo
			---
			erDiagram
			  CAR {
			    string reg PK
			  }
			""", new RenderOptions { Look = "mermaid" }));

		svg.Should().Contain("<linearGradient id=\"mermaid-gradient\"");
		svg.Should().Contain("<g class=\"outer-path\"><path d=\"M");
		svg.Should().Contain("<g class=\"row-rect-odd\"><path d=\"M");
		svg.Should().Contain("<g class=\"divider\"><path d=\"M");
		svg.Should().NotContain("<line ");
	}

	[VerifyTest]
	public void AClassDefWritesNoStylesheetRuleOfItsOwn()
	{
		var svg = Mermaid.Default.RenderSvg("""
			---
			config:
			  htmlLabels: false
			---
			erDiagram
			  CAR {
			    string reg PK
			  }
			  classDef blue stroke:lightblue
			  class CAR blue
			""", new RenderOptions { Look = "mermaid" });

		svg.Should().NotContain(".blue path");
		svg.Should().Contain("stroke:lightblue");
	}

	private static FlowchartNodeDrawing Node(ErLayout layout, string id) => layout.Root.Nodes.Single(node => node.Id == id);

	private static int Dividers(FlowchartNodeDrawing node) => node.Geometry!.Elements.Count(element => element.Kind == ShapeElementKind.Polygon && element.Class == "divider");

	private static ErLayout Layout(string source)
	{
		var document = (ErDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(DagreSite.Config, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited) { RecordDagreInputs = true };
		return new ErModule().Layout(document, context);
	}
}
