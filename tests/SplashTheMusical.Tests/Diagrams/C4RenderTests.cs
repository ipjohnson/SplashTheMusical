using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.C4;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The C4 layout and renderer: the places <see cref="C4LayoutStep"/> gives shapes and boundaries, the shape each element
/// kind draws, the relations' lines, labels and markers, the style statements, and the SVG.
/// </summary>
public class C4RenderTests
{
	/// <summary>
	/// How far a place may be from the oracle's box. Chromium draws the oracle's SVG scaled to the page and rounds a text's
	/// box there, so a section of a label is up to 0.2 taller than STM's, and a boundary adds those of what it holds.
	/// </summary>
	private const double Tolerance = 1;

	[VerifyTest]
	public void ShapesFillRowsUpToTheScreenWidth()
	{
		// corpus/c4/e2e-c4-visual-check-update-layout-config-4-shapes-per-row: four in a row would pass the 800 of the screen.
		var layout = Layout("""
			C4Context
			title UpdateLayoutConfig ($c4ShapeInRow=4)
			System(a, "A")
			System(b, "B")
			System(c, "C")
			System(d, "D")
			UpdateLayoutConfig($c4ShapeInRow="4", $c4BoundaryInRow="1")
			""");
		Near(Shape(layout, "a"), 150, 166, 216, 71.179);
		Near(Shape(layout, "b"), 466, 166, 216, 71.179);
		Near(Shape(layout, "c"), 150, 337.179, 216, 71.179);
		Near(Shape(layout, "d"), 466, 337.179, 216, 71.179);
		NearViewBox(layout, 0, -70, 832, 578.358);
	}

	[VerifyTest]
	public void UpdateLayoutConfigLimitsTheShapesInARow()
	{
		var layout = Layout("""
			C4Context
			System(a, "A")
			System(b, "B")
			UpdateLayoutConfig($c4ShapeInRow="1")
			""");
		Shape(layout, "a").X.Should().Be(Shape(layout, "b").X);
		Shape(layout, "b").Y.Should().BeGreaterThan(Shape(layout, "a").Y);
	}

	[VerifyTest]
	public void NestedBoundariesHoldWhatTheyContain()
	{
		// corpus/c4/e2e-c4-nightly-check-boundaries-nested-boundaries.
		var layout = Layout("""
			C4Context
			title Nested boundaries
			Enterprise_Boundary(e, "Enterprise") {
			  System_Boundary(s, "System") {
			    System(sys, "System", "deeply nested")
			  }
			}
			""");
		Near(Shape(layout, "sys"), 250, 278, 216, 86.561);
		Near(Boundary(layout, "s"), 200, 178, 316, 236.561);
		Near(Boundary(layout, "e"), 150, 122, 416, 342.561);
		NearViewBox(layout, 0, -70, 716, 634.561);

		// The inner boundary is drawn before the outer one, after the shapes it holds.
		var order = layout.Drawings.Select(d => d is C4ShapeDrawing shape ? shape.Alias : ((C4BoundaryDrawing)d).Alias).ToList();
		SequenceAssert.Equal(order, "sys", "s", "e");

		var labels = Boundary(layout, "e").Texts.Select(t => t.Text).ToList();
		SequenceAssert.Equal(labels, "Enterprise", "[ENTERPRISE]");
		Boundary(layout, "e").Dashed.Should().BeTrue();
		Boundary(layout, "e").Texts[0].Font.Weight.Should().Be(700);
		Boundary(layout, "e").Texts[0].Font.Size.Should().Be(16);
	}

	[VerifyTest]
	public void DeploymentNodesAreSolidFramesInRows()
	{
		// corpus/c4/e2e-c4-nightly-check-diagram-types-deployment-diagram.
		var layout = Layout("""
			C4Deployment
			title Deployment diagram
			Deployment_Node(dc, "Data Center", "us-east-1") {
			  Deployment_Node(srv, "App Server", "Ubuntu 22.04") {
			    Container(api, "API", "Java, Spring")
			  }
			  Deployment_Node(dbn, "DB Server", "Ubuntu 22.04") {
			    ContainerDb(db, "Database", "PostgreSQL")
			  }
			}
			Rel(api, db, "reads/writes", "JDBC")
			""");
		Near(Boundary(layout, "dc"), 150, 122, 782, 354.686);
		Near(Boundary(layout, "srv"), 200, 178, 316, 221.179);
		Near(Boundary(layout, "dbn"), 566, 178, 316, 248.686);
		Near(Shape(layout, "api"), 250, 278, 216, 71.179);
		Near(Shape(layout, "db"), 616, 278, 216, 98.686);
		Boundary(layout, "dc").Dashed.Should().BeFalse();
		NearViewBox(layout, 0, -70, 1082, 646.686);
	}

	[VerifyTest]
	public void EachElementKindDrawsItsShape()
	{
		var layout = Layout("""
			C4Container
			Person(p, "P")
			Person_Ext(pe, "PE")
			SystemDb(sdb, "Db")
			ContainerQueue_Ext(cq, "Queue", "AMQP")
			Component(c, "C")
			Container(t, "Tagged", $tags="Component")
			System(s, "Shaped", $shape="database")
			""");
		ShapeElementKind Kind(string alias) => Shape(layout, alias).Geometry.Elements[0].Kind;

		// The person is a group of the body and the head.
		Kind("p").Should().Be(ShapeElementKind.Group);
		Shape(layout, "p").Geometry.Elements[0].Children!.Any(e => e.Kind == ShapeElementKind.Circle).Should().BeTrue();
		Shape(layout, "pe").Classes.Should().Be("node c4-shape c4-external_person c4-external");
		Kind("sdb").Should().Be(ShapeElementKind.Path);
		Shape(layout, "sdb").Geometry.Intersect.GetType().Name.Should().Contain("Cylinder");
		Kind("cq").Should().Be(ShapeElementKind.Path);
		Shape(layout, "cq").Geometry.Intersect.GetType().Name.Should().Contain("Tilted");

		// The rounded rect takes the inline corner radius of 12, and a tag or $shape keyword picks another shape.
		Kind("c").Should().Be(ShapeElementKind.Rect);
		Shape(layout, "c").Geometry.Elements[0].Rx.Should().Be(12);
		Kind("t").Should().Be(ShapeElementKind.Polygon);
		Kind("s").Should().Be(ShapeElementKind.Path);

		// The stereotype names the kind and the technology, smaller than the bold name.
		var sections = Shape(layout, "cq").Sections;
		SequenceAssert.Equal(sections.Select(s => s.Class), "c4-name", "c4-type");
		Text(sections[1]).Should().Be("[Container: AMQP]");
		sections[0].Font.Weight.Should().Be(700);
		sections[0].Font.Size.Should().Be(14);
		sections[1].Font.Size.Should().Be(10.5);
		Text(Shape(layout, "sdb").Sections[1]).Should().Be("[Software System]");
		Text(Shape(layout, "p").Sections[1]).Should().Be("[Person]");
	}

	[VerifyTest]
	public void ANameWrapsAsNormalTextAndIsMeasuredBold()
	{
		// corpus/c4/e2e-c4-nightly-check-elements-system-variants: the queue's name fits 166 as normal text, not bold.
		var layout = Layout("""
			C4Context
			SystemQueue_Ext(sqe, "SystemQueue_Ext", "An external message queue")
			""");
		var shape = Shape(layout, "sqe");
		shape.Sections[0].Box.Lines.Should().HaveCount(1);
		Math.Abs(shape.Width - 239.365).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Width} by {shape.Height}");
		Math.Abs(shape.Height - 56.561).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Width} by {shape.Height}");
	}

	[VerifyTest]
	public void ANamedArgumentInTheLabelsPlaceDrawsNoName()
	{
		// corpus/c4/parser-c4person-004: the label is { sprite: "users" }, an object.
		var layout = Layout("C4Context\nPerson(customerA, $sprite=\"users\")\n");
		var shape = Shape(layout, "customerA");
		SequenceAssert.Equal(shape.Sections.Select(Text), "[Person]");
		Math.Abs(shape.Height - 138.125).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Height}");
	}

	[VerifyTest]
	public void RelationsJoinTheOutlinesAndCarryTheirLabels()
	{
		var layout = Layout("""
			C4Container
			Container(a, "A", "Tech")
			Container(b, "B", "Tech")
			Container(c, "C", "Tech")
			Rel_Back(a, b, "reads from", "JDBC")
			BiRel(b, c, "syncs")
			Rel(a, c, "calls")
			UpdateRelStyle(b, c, $textColor="red", $lineColor="blue", $offsetX="5", $offsetY="-10")
			""");
		var back = layout.Rels[0];
		var both = layout.Rels[1];
		var plain = layout.Rels[2];

		// a and b are side by side: the first relation is a line between their facing sides.
		back.IsLine.Should().BeTrue();
		both.IsLine.Should().BeFalse();
		plain.IsLine.Should().BeFalse();
		Math.Abs(back.Start.X - 366).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(back.End.X - 466).Should().BeLessThanOrEqualTo(0.01);
		back.ArrowStart.Should().BeTrue();
		back.ArrowEnd.Should().BeFalse();
		both.ArrowStart.Should().BeTrue();
		both.ArrowEnd.Should().BeTrue();
		plain.ArrowStart.Should().BeFalse();
		plain.ArrowEnd.Should().BeTrue();

		// The label is half its width right of the middle of the line, and the technology is italic below it.
		SequenceAssert.Equal(back.Texts.Select(t => t.Text), "reads from", "[JDBC]");
		var labelWidth = MermaidText.CalculateTextWidth("reads from", back.Texts[0].Font);
		Math.Abs(back.Texts[0].X - (416 + (labelWidth / 2))).Should().BeLessThanOrEqualTo(0.01, $"{back.Texts[0].X}");
		back.Texts[1].Italic.Should().BeTrue();
		back.Texts[1].Y.Should().Be(back.Texts[0].Y + 17);

		// UpdateRelStyle colours the line and the label and moves the label.
		both.Stroke.Should().Be("blue");
		both.Texts[0].Fill.Should().Be("red");
		Math.Abs(both.Texts[0].Y - (((both.Start.Y + both.End.Y) / 2) - 10)).Should().BeLessThanOrEqualTo(0.01);
		back.Stroke.Should().Be("#444444");
		back.Texts[0].Fill.Should().Be("#444444");
		both.PathData.StartsWith('M').Should().BeTrue();
		both.PathData.Should().Contain(" Q");
		both.PathData.EndsWith(' ').Should().BeTrue();
	}

	[VerifyTest]
	public void DynamicDiagramsNumberTheirRelations()
	{
		var layout = Layout("""
			C4Dynamic
			Container(a, "A")
			Container(b, "B")
			Rel(a, b, "first")
			Rel(b, a, "second")
			""");
		SequenceAssert.Equal(layout.Rels.Select(r => r.Texts[0].Text), "1: first", "2: second");
	}

	[VerifyTest]
	public void UpdateElementStylePaintsTheElement()
	{
		var layout = Layout("""
			C4Context
			Person(a, "A")
			System(b, "B")
			UpdateElementStyle(a, $fontColor="red", $bgColor="grey", $borderColor="red")
			""");
		var a = Shape(layout, "a");
		a.Fill.Should().Be("grey");
		a.Stroke.Should().Be("red");
		a.FontColor.Should().Be("red");
		var b = Shape(layout, "b");
		b.Fill.Should().Be("#1168BD");
		b.Stroke.Should().Be("#3C7FC0");
		b.FontColor.Should().Be("#FFFFFF");
		layout.ElementRules.Should().HaveCount(2);
	}

	[VerifyTest]
	public void ARelationToAnUnknownOrUndrawnEndIsRefused()
	{
		var unknown = Throws<MermaidParseException>(() => Layout("C4Context\nPerson(a, \"A\")\nRel(a, b, \"x\")\n"));
		unknown.Diagnostics[0].Message.Should().Be("C4 rel \"a\" -> \"b\" references an unknown shape or boundary");

		// The global boundary is never drawn, so it has no outline to meet.
		var global = Throws<MermaidParseException>(() => Layout("C4Context\nPerson(a, \"A\")\nRel(a, global, \"x\")\n"));
		global.Diagnostics[0].Message.Should().StartWith("C4 element \"global\" has no intersect function");
	}

	[VerifyTest]
	public void ABoundaryInsideItselfIsRefused()
	{
		// A boundary with the alias "" holds the boundaries of the root, so the global boundary holds itself.
		var root = Throws<MermaidParseException>(() => Layout("C4Context\nBoundary(\"\", \"A\") {\nSystem(s, \"S\")\n}\n"));
		root.Diagnostics[0].Message.Should().Be("C4 boundary \"global\" is inside itself");

		var nested = Throws<MermaidParseException>(() => Layout("C4Context\nBoundary(a, \"A\") {\nBoundary(\"\", \"B\") {\nSystem(s, \"S\")\n}\n}\n"));
		nested.Diagnostics[0].Message.Should().Be("C4 boundary \"global\" is inside itself");

		// A boundary that reuses an alias is the earlier one, now inside itself, and the root no longer reaches it.
		var merged = Layout("C4Context\nBoundary(a, \"A\") {\nBoundary(a, \"B\") {\nSystem(s, \"S\")\n}\n}\n");
		merged.Drawings.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheSvgHasMermaidJsIdsMarkersAndTexts()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			C4Context
			title Context
			Enterprise_Boundary(b0, "Bank") {
			  Person(customer, "Customer", "A customer", $sprite="person")
			  System(sys, "Banking", "Holds accounts", $link="https://example.com")
			}
			Rel(customer, sys, "Uses", "HTTPS")
			BiRel(sys, customer, "Notifies")
			"""));
		svg.Should().Contain("id=\"mermaid-customer\"");
		svg.Should().Contain("class=\"node c4-shape c4-person stm-style-0\"");
		svg.Should().Contain("id=\"mermaid-arrowhead\"");
		svg.Should().Contain("id=\"mermaid-arrowend\"");
		svg.Should().Contain("id=\"mermaid-crosshead\"");
		svg.Should().Contain("id=\"mermaid-filled-head\"");
		svg.Should().Contain("marker-end=\"url(#mermaid-arrowhead)\"");
		svg.Should().Contain("stroke-dasharray=\"7.0,7.0\"");
		svg.Should().Contain(">[ENTERPRISE]</tspan>");
		svg.Should().Contain(">[HTTPS]</tspan>");
		svg.Should().Contain("class=\"text-inner-tspan\">Customer</tspan>");
		svg.Should().Contain(">Context</text>");
		svg.Should().Contain(".stm-style-0{color:rgb(255, 255, 255);}", $"{svg}");
		svg.Should().Contain(".c4-shape.c4-person .label{font-family:\"Open Sans\",sans-serif;font-size:14px;font-weight:normal;}");

		// A sprite or a link draws nothing, and nothing is fetched.
		svg.Should().NotContain("<image");
		svg.Should().NotContain("example.com");
		svg.Should().Contain("<line ");
		svg.Should().Contain(" Q");
	}

	private static string Text(C4LabelSection section) => string.Concat(section.Box.Lines.SelectMany(l => l).Select(r => r.Text));

	private static C4ShapeDrawing Shape(C4Layout layout, string alias) => layout.Drawings.OfType<C4ShapeDrawing>().Single(s => s.Alias == alias);

	private static C4BoundaryDrawing Boundary(C4Layout layout, string alias) => layout.Drawings.OfType<C4BoundaryDrawing>().Single(b => b.Alias == alias);

	/// <summary>The oracle's element box is the shape's group, which its outline fills.</summary>
	private static void Near(C4ShapeDrawing shape, double x, double y, double width, double height)
	{
		var bounds = shape.Geometry.Bounds;
		var (left, top) = (shape.CenterX + bounds.MinX, shape.CenterY + bounds.MinY);
		Math.Abs(left - x).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Alias} at {left}, {top}");
		Math.Abs(top - y).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Alias} at {left}, {top}");
		Math.Abs(bounds.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Alias} is {bounds.Width} by {bounds.Height}");
		Math.Abs(bounds.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"{shape.Alias} is {bounds.Width} by {bounds.Height}");
	}

	private static void Near(C4BoundaryDrawing boundary, double x, double y, double width, double height)
	{
		Math.Abs(boundary.X - x).Should().BeLessThanOrEqualTo(Tolerance, $"{boundary.Alias} at {boundary.X}, {boundary.Y}");
		Math.Abs(boundary.Y - y).Should().BeLessThanOrEqualTo(Tolerance, $"{boundary.Alias} at {boundary.X}, {boundary.Y}");
		Math.Abs(boundary.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"{boundary.Alias} is {boundary.Width} by {boundary.Height}");
		Math.Abs(boundary.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"{boundary.Alias} is {boundary.Width} by {boundary.Height}");
	}

	private static void NearViewBox(C4Layout layout, double x, double y, double width, double height)
	{
		var viewBox = layout.ViewBox!.Value;
		viewBox.X.Should().Be(x, $"viewBox at {viewBox.X}, {viewBox.Y}");
		viewBox.Y.Should().Be(y, $"viewBox at {viewBox.X}, {viewBox.Y}");
		Math.Abs(viewBox.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"viewBox is {viewBox.Width} by {viewBox.Height}");
		Math.Abs(viewBox.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"viewBox is {viewBox.Width} by {viewBox.Height}");
	}

	private static C4Layout Layout(string source)
	{
		var document = (C4Document)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new C4Module().Layout(document, context);
	}
}
