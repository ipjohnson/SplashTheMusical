using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The use case layout and renderer: the sizes of the actor, ellipse, business, JSON table, note and rect shapes as
/// mermaid.js gives them to ELK, the boundary frames, the boxes of the drawing and its SVG in both outputs.
/// </summary>
public class UsecaseRenderTests
{
	// corpus/usecase/docs-usecase-001.mmd.
	private const string Ordering = """
		usecase-beta
		direction LR
		actor Customer("Customer")
		systemBoundary "Order system"
		  Checkout("Place order")
		end
		Customer --> Checkout
		""";

	// corpus/usecase/docs-usecase-023.mmd, without its accessibility lines.
	private const string Shapes = """
		usecase-beta
		direction LR
		actor Customer("Customer")
		actor Staff("Order staff")@{ type: hollow, business: true } <<Employee>>
		systemBoundary ordering["Ordering System"]@{ type: package }:::system
		  Browse("Browse products")
		  Checkout("Checkout") <<Core>>:::critical
		  Payment("Process payment")
		  Review[Review order]
		end
		json OrderData@{
		  "status": "pending",
		  "items": [{ "name": "Book", "quantity": 1 }],
		  "total": 29.95
		}:::data
		note for Checkout "`Validates the **cart** before payment`"
		Customer starts@-- "places order" ---> Checkout
		Customer --> Browse
		Checkout pays@..> : include Payment
		Staff --> Review
		Review --> OrderData
		classDef system stroke:#c8a02a,stroke-width:2px
		classDef critical stroke:#c33,stroke-width:3px
		classDef data stroke:#3572a5
		starts@{ animation: fast }
		style pays stroke:#6b46c1,stroke-width:2px
		""";

	[VerifyTest]
	public void TheDrawingHasTheBoxesMermaidJsDraws()
	{
		// corpus/usecase/docs-usecase-001.boxes.txt.
		var layout = Layout(Ordering);
		var boxes = FlowchartLayout.BoxesOf(layout.Root).ToDictionary(box => box.Kind + " " + box.Name);
		void Near(string name, double x, double y, double width, double height)
		{
			boxes.TryGetValue(name, out var box).Should().BeTrue($"no box {name} in {string.Join(", ", boxes.Keys)}");
			Math.Abs(box.X - x).Should().BeLessThanOrEqualTo(0.01, $"{name} at {box.X}, {box.Y}");
			Math.Abs(box.Y - y).Should().BeLessThanOrEqualTo(0.01, $"{name} at {box.X}, {box.Y}");
			Math.Abs(box.Width - width).Should().BeLessThanOrEqualTo(0.01, $"{name} is {box.Width} by {box.Height}");
			Math.Abs(box.Height - height).Should().BeLessThanOrEqualTo(0.01, $"{name} is {box.Width} by {box.Height}");
		}

		Near("node Customer", 12, 28.5, 80.688, 121);
		Near("node Checkout", 166.688, 60, 160, 58);
		Near("edge Customer --> Checkout", 92.688, 89, 70, 0);
		var viewBox = layout.ViewBox!.Value;
		Math.Abs(viewBox.X + 8).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Width - 378.688).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Height - 177.5).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void TheShapesHaveTheSizesMermaidJsGivesElk()
	{
		// corpus/usecase/docs-usecase-023.elk.txt.
		var graph = UsecaseLayoutStep.ElkInput(Document(Shapes), Context(Document(Shapes)));
		void Size(string id, double width, double height)
		{
			var node = graph.Nodes[id];
			Math.Abs(node.Width!.Value - width).Should().BeLessThanOrEqualTo(0.01, $"{id} is {node.Width} by {node.Height}");
			Math.Abs(node.Height!.Value - height).Should().BeLessThanOrEqualTo(0.01, $"{id} is {node.Width} by {node.Height}");
		}

		Size("Customer", 80.6875, 121);
		Size("Staff", 97.828125, 144);
		Size("note-0", 140, 62);
		Size("OrderData", 185.765625, 147);
		Size("Browse", 160, 58);
		Size("Checkout", 160, 76);
		Size("Review", 152, 42);
		graph.Nodes["Checkout"].LayoutOptions!["elk.portAlignment.default"].Should().Be("CENTER");
		(graph.Nodes["Review"].LayoutOptions is null || !graph.Nodes["Review"].LayoutOptions!.ContainsKey("elk.portAlignment.default")).Should().BeTrue();
		var include = graph.Edges.Single(edge => edge.Id == "pays").Labels[0];
		include.Text.Should().Be("«include»");
		Math.Abs(include.Width - 46.8125).Should().BeLessThanOrEqualTo(0.01);
		include.Height.Should().Be(15);
	}

	[VerifyTest]
	public void AnActorIsItsGlyphOverItsStereotypeAndLabel()
	{
		var staff = Node(Layout(Shapes), "Staff");
		var geometry = staff.Geometry!;
		var glyph = geometry.Elements.Single(element => element.Kind == ShapeElementKind.Group);
		glyph.Class.Should().Be("usecase-actor-glyph usecase-actor-hollow");
		NotNull(glyph.Children).Should().HaveCount(3);
		glyph.Children.Last().Class.Should().Be("usecase-business-marker usecase-actor-business-marker");
		var texts = staff.Labels!.Select(label => string.Concat(label.Box.Lines.SelectMany(line => line).Select(run => run.Text))).ToList();
		SequenceAssert.Equal(texts, "«Employee»", "Order staff");
		staff.Labels!.All(label => label.Box.FontSize == 14).Should().BeTrue();
	}

	[VerifyTest]
	public void APackageBoundaryHoldsItsTitleInATab()
	{
		var boundary = Layout(Shapes).Root.Clusters.Single(cluster => cluster.Id == "ordering");
		boundary.Shape.Should().Be("usecaseSystemBoundary");
		(boundary.BoundaryTab is { } tab && boundary.BoundaryBody is { } body).Should().BeTrue("the boundary has a tab and a body");
		var (tabRect, bodyRect) = (boundary.BoundaryTab!.Value, boundary.BoundaryBody!.Value);
		Math.Abs(tabRect.Height - (boundary.Label.Height + 10)).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(bodyRect.Y - (tabRect.Y + tabRect.Height)).Should().BeLessThanOrEqualTo(0.01);
		bodyRect.Width.Should().Be(boundary.Width);
		boundary.Classes.Should().StartWith("cluster usecase-system-boundary usecase-system-boundary-package ");
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void TheSvgHasTheUsecaseMarkersShapesAndRules(bool attributes)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Shapes, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet }));
		var parts = new List<string>
		{
			"aria-roledescription=\"usecase\"",
			"class=\"usecase-actor-glyph usecase-actor-shape usecase-actor-normal\"",
			"class=\"boundary-tab system-boundary-package-tab label-container\"",
			"class=\"cluster-label system-boundary-title\"",
			"class=\"label-container usecase-json-border\"",
			"relationship-include",
		};
		if (!attributes)
		{
			parts.AddRange(["id=\"mermaid_usecase-pointEnd-margin\"", ".usecase-element ellipse", ".relationship-include"]);
		}

		foreach (var part in parts)
		{
			svg.Should().Contain(part, $"the SVG has no {part}");
		}

		foreach (var text in new[] { "Customer", "«Employee»", "«Core»", "Checkout", "Ordering System", "places order", "«include»", "items[0].quantity", "29.95" })
		{
			svg.Should().Contain(">" + text + "<", $"the SVG has no text {text}");
		}
	}

	// insertLookDefs writes the gradient for every layout, and the neo look's rules stroke the shapes with it.
	[VerifyTest]
	public void TheNeoThemeWritesTheGradientTheShapesAreStrokedWith()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  look: neo\n  theme: neo\n---\nusecase-beta\nactor Customer\nBrowse(\"Browse catalogue\")\nCustomer --> Browse\n"));

		svg.Should().Contain("<linearGradient id=\"mermaid-gradient\"");
		svg.Should().Contain("stroke:url(#mermaid-gradient)");
	}

	[VerifyTest]
	public void AnEmptyDiagramDrawsNothing()
	{
		var layout = Layout("usecase-beta\n");
		layout.Root.Nodes.Should().BeEmpty();
		layout.Root.Clusters.Should().BeEmpty();
		_ = SvgDocuments.Checked(Mermaid.Default.RenderSvg("usecase-beta\n"));
	}

	[VerifyTest]
	[Row("")]
	[Row("@{ type: package }")]
	public void ABoundaryWithoutMembersUnderDagreIsAParseError(string type)
	{
		// mermaid.js 12.3.0's dagre renderer draws the boundary as a node and refuses its shape, as in
		// corpus/usecase/fuzz-empty-boundary-dagre. Crash fuzz source 8778 of seed 47903784727.
		var source = $"---\nconfig:\n  layout: dagre\n---\nusecase-beta\nactor Customer\nsystemBoundary Storefront\n  Browse(\"Browse catalogue\")\nend\nsystemBoundary Fulfilment{type}\nend\nCustomer --> Browse\n";

		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(source)).Message.Should().Contain("No such shape: usecaseSystemBoundary. Please check your syntax.");
	}

	[VerifyTest]
	public void ABoundaryWithoutMembersUnderElkIsAFrame()
	{
		// corpus/usecase/fuzz-empty-boundary-elk.
		const string source = "usecase-beta\nactor Customer\nsystemBoundary Storefront\n  Browse(\"Browse catalogue\")\nend\nsystemBoundary Fulfilment\nend\nCustomer --> Browse\n";
		var layout = Layout(source);
		layout.Root.Clusters.Select(cluster => cluster.Id).ToList().Should().Contain("Fulfilment");
		_ = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
	}

	private static UsecaseDocument Document(string source) => (UsecaseDocument)Mermaid.Default.Parse(source);

	private static DiagramRenderContext Context(UsecaseDocument document) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);

	private static UsecaseLayout Layout(string source)
	{
		var document = Document(source);
		return new UsecaseModule().Layout(document, Context(document));
	}

	private static FlowchartNodeDrawing Node(UsecaseLayout layout, string id) => layout.Root.Nodes.Single(node => node.Id == id);
}
