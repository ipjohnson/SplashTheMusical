using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The class layout and renderer: the graphs <see cref="ClassLayoutStep"/> hands the dagre port, the sizes of the
/// <c>classBox</c> shape, the boxes of the drawing and its SVG.
/// </summary>
public class ClassRenderTests
{
	private static readonly System.Xml.Linq.XNamespace SvgNamespace = "http://www.w3.org/2000/svg";

	private const string Orders = """
		classDiagram
		  class Customer {
		    +String name
		    +String email
		  }
		  class Order {
		    +String id
		    +Date placedAt
		    +total() Money
		  }
		  class LineItem {
		    +int quantity
		  }
		  class Payment {
		    <<interface>>
		    +authorise() bool
		  }
		  Customer "1" --> "*" Order : places
		  Order "1" *-- "*" LineItem : contains
		  Order --> Payment : settled by
		""";

	private const string Namespaced = """
		classDiagram
		  namespace Shop {
		    class Cart
		    class Item
		  }
		  Cart --> Item
		  User --> Cart
		""";

	[VerifyTest]
	public void TheClassBoxIsAsLargeAsMermaidJsMakesIt()
	{
		// The node sizes of corpus/class/docs-classDiagram-002.dagre.txt: the name, an annotation, attributes and methods.
		var nodes = Layout(Orders).DagreInputs.Should().ContainSingle().Which.Nodes.ToDictionary(node => node.Id);

		foreach (var (id, width, height) in new[] { ("Customer", 140.3515625, 135.0), ("Order", 140.71875, 156.0), ("LineItem", 128.6796875, 114.0), ("Payment", 171.875, 141.0) })
		{
			nodes[id].Width.Should().BeApproximately(width, 0.01, id);
			nodes[id].Height.Should().BeApproximately(height, 0.01, id);
		}
	}

	[VerifyTest]
	public void ANamespaceIsACompoundNodeThatHoldsItsClasses()
	{
		// The relation from User crosses Shop's border, so dagre lays out the whole diagram in one graph.
		var graph = Layout(Namespaced).DagreInputs.Should().ContainSingle().Which;
		var parents = graph.Nodes.ToDictionary(node => node.Id, node => node.Parent);

		parents["Cart"].Should().Be("Shop");
		parents["Item"].Should().Be("Shop");
		parents["Shop"].Should().BeNull();
		parents["User"].Should().BeNull();
		graph.Edges.Select(edge => (edge.V, edge.W)).Should().Contain(("Cart", "Item")).And.Contain(("User", "Cart"));
	}

	[VerifyTest]
	public void ANamespaceWithNoCrossingRelationIsLaidOutOnItsOwnFirst()
	{
		var inputs = Layout("classDiagram\n  namespace Shop {\n    class Cart\n  }\n").DagreInputs;

		inputs.Should().HaveCount(2);
		inputs[0].Nodes.Select(node => (node.Id, node.Parent)).Should().Equal([("Cart", "Shop"), ("Shop", null)]);
		inputs[1].Nodes.Should().ContainSingle().Which.Id.Should().Be("Shop");
	}

	[VerifyTest]
	public void TheNamespaceFrameHoldsItsClassesAndTheOthersAreOutside()
	{
		var boxes = Layout(Namespaced).Boxes().ToDictionary(box => box.Kind + " " + box.Name);
		var group = boxes["group Shop"];

		foreach (var name in new[] { "node Cart", "node Item" })
		{
			var node = boxes[name];
			node.X.Should().BeGreaterThanOrEqualTo(group.X);
			node.Y.Should().BeGreaterThanOrEqualTo(group.Y);
			(node.X + node.Width).Should().BeLessThanOrEqualTo(group.X + group.Width);
			(node.Y + node.Height).Should().BeLessThanOrEqualTo(group.Y + group.Height);
		}

		var user = boxes["node User"];
		(user.Y + user.Height <= group.Y || user.Y >= group.Y + group.Height).Should().BeTrue();
	}

	// The members of corpus/class/fuzz-*.mmd for #349 and the text mermaid.js draws for each.
	[VerifyTest]
	[Row("class Ledger{<<interface}", "Ledger", "&lt;", "&lt;")]
	[Row("class Animal{<<abstract}", "Animal", "&lt;", "&lt;")]
	[Row("class Shape{<<abstract>>()}", "Shape", "&lt;&gt;()", "&lt;&gt;()")]
	[Row("class Shape{<<interface}", "Shape", "&lt;", "&lt;")]
	[Row("class Shape{<<interface>>()}", "Shape", "&lt;&gt;()", "&lt;&gt;()")]
	[Row("class IGate{<<interface}", "IGate", "&lt;", "&lt;")]
	[Row("class C1[\"label\"]{<<interface}", "C1", "&lt;", "&lt;")]
	[Row("Class1:test()<<interface", "Class1", "test() : &lt;", "test() : &lt;")]
	[Row("Car:<<List)", "Car", "&lt;", "&lt;")]
	public void AMemberWithTagLikeTextShowsTheTextMermaidJsSanitizesItTo(string statement, string className, string text, string drawn)
	{
		var source = "classDiagram\n" + statement + "\n";
		var node = ClassData.From((ClassDocument)Mermaid.Default.Parse(source)).Classes[className];

		node.Attributes.Concat(node.Methods).Should().ContainSingle().Which.Text.Should().Be(text);
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source)).Should().Contain($">{drawn}</tspan>");
	}

	[VerifyTest]
	public void AnAnnotationMemberIsSanitized()
	{
		var node = ClassData.From((ClassDocument)Mermaid.Default.Parse("classDiagram\nclass Shape{<<<<interface>>}\n")).Classes["Shape"];

		node.Annotations.Should().Equal(["&lt;"]);
	}

	// corpus/class/fuzz-21afb6d6987d8a0b.mmd for #353: markdownToHTML leaves \n in a note as text.
	[VerifyTest]
	[Row("note\"\\nDo\"%%", "\\nDo")]
	[Row("note \"I love this diagram!\\nDo you love it?\"", "I love this diagram!\\nDo you love it?")]
	public void ABackslashNInANoteIsText(string statement, string drawn)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("classDiagram\n" + statement + "\n"));

		svg.Should().Contain($">{drawn}</tspan>");
	}

	[VerifyTest]
	public void ANoteIsSanitizedBeforeItIsDrawn()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("classDiagram\nnote \"x <abstract>y</abstract> <g>z</g>\"\n"));

		svg.Should().Contain(">x y</tspan>");
	}

	[VerifyTest]
	public void AGenericTypeInAngleBracketsWarnsAtItsMemberAndFormattingDoesNot()
	{
		const string Source = "classDiagram\n%% the game\nclass Game {\n  -static List<GameObject> Enemies\n  +<b>Score</b> int\n}\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source, new RenderOptions { Diagnostics = diagnostics }));

		diagnostics.Should().Equal(
			[new MermaidDiagnostic(DiagnosticSeverity.Warning, "<GameObject> is removed as HTML from a member of class Game; write List~GameObject~ to show a generic type.", 4, 3)]);
		svg.Should().Be(Mermaid.Default.RenderSvg(Source));
		svg.Should().NotContain("GameObject");
	}

	[VerifyTest]
	[Row("Game : FinishDate optional<date>", "<date> is removed as HTML from a member of class Game; write optional~date~ to show a generic type.", 2, 8)]
	[Row("class Graph {\n- vector<vector<bool>> adjMatrix\n}", "<vector<bool> is removed as HTML from a member of class Graph; write vector~vector~bool~~ to show a generic type.", 3, 1)]
	[Row("class Shape {\n  +draw() <abstract>\n}", "<abstract> is removed as HTML from a member of class Shape.", 3, 3)]
	[Row("class Ledger {\n  +#quot;total#quot; Map<String, List<int>> sums\n}", "<String, List<int> is removed as HTML from a member of class Ledger; write Map~String, List~int~~ to show a generic type.", 3, 3)]
	public void ARemovedTagWarnsWithItsTextAndTheMembersPosition(string statements, string message, int line, int column)
	{
		var diagnostics = new List<MermaidDiagnostic>();

		_ = Mermaid.Default.RenderSvg("classDiagram\n" + statements + "\n", new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Warning, message, line, column)]);
	}

	[VerifyTest]
	[Row("class Text {\n  +<b>bold</b> name\n}")]
	[Row("class Text {\n  +<i>italic</i> name\n}")]
	[Row("class Text {\n  +first<br>second\n}")]
	[Row("Text : +<b>bold</b><br><i>italic</i>")]
	public void HtmlFormattingInAMemberDoesNotWarn(string statements)
	{
		var diagnostics = new List<MermaidDiagnostic>();

		_ = Mermaid.Default.RenderSvg("classDiagram\n" + statements + "\n", new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	public void AClassStrictStylingCopiesKeepsItsMemberPositions()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		_ = Mermaid.Default.RenderSvg(
			"classDiagram\nclass Game:::hot {\n  -List<Enemy> enemies\n}\n",
			new RenderOptions { StrictStyling = new StrictStyling(), Diagnostics = diagnostics });

		var warning = diagnostics.Where(d => d.Message.Contains("removed as HTML", StringComparison.Ordinal)).Should().ContainSingle().Which;
		(warning.Line, warning.Column).Should().Be((3, 3));
		diagnostics.Select(d => d.Message).Should().Contain("Strict styling dropped class hot on Game.");
	}

	[VerifyTest]
	public void AMemberOfADocumentBuiltInCodeWarnsWithoutAPosition()
	{
		var document = new ClassDocument { Statements = [new ClassDefinition("Game") { Members = ["-List<Enemy> enemies"] }] };
		var diagnostics = new List<MermaidDiagnostic>();

		_ = Mermaid.Default.RenderSvg(document, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().Equal(
			[new MermaidDiagnostic(DiagnosticSeverity.Warning, "<Enemy> is removed as HTML from a member of class Game; write List~Enemy~ to show a generic type.", 0, 0)]);
	}

	[VerifyTest]
	public void ANoteIsANodeWithADottedEdgeToItsClass()
	{
		var layout = Layout("classDiagram\n  class Duck\n  note for Duck \"can fly\"\n");
		var graph = layout.DagreInputs.Should().ContainSingle().Which;

		graph.Nodes.Select(node => node.Id).Should().Equal(["Duck", "note0"]);
		graph.Edges.Should().ContainSingle().Which.Name.Should().Be("edgeNote0");
	}

	[VerifyTest]
	public void AnSvgLabelClassBoxStartsItsMembersAtTheCentre()
	{
		// corpus/class/e2e-class-diagram-nightly-check-dagre-dagre-11-1-...-without-htmllabels.dagre.txt: addText's text
		// starts at x 0, so the box is half the name's width and the widest member's wide, with the padding.
		var node = Single(Layout("""
			---
			config:
			  htmlLabels: false
			---
			classDiagram
			  class Class10~T~ {
			  int[] id
			  test(int[] ids) bool
			  testArray() bool[]
			  }
			""").DagreInputs).Nodes[0];

		Math.Abs(node.Width - 177.3125).Should().BeLessThan(0.01);
		node.Height.Should().Be(139);
	}

	[VerifyTest]
	public void ANoteDoesNotWrapAndItsEdgeKeepsDagresLabelPosition()
	{
		// corpus/class/e2e-class-diagram-nightly-check-dagre-dagre-18b-should-render-a-simple-class-diagram-with-notes:
		// the note's white-space: nowrap keeps its second line whole, past the wrapping width of 120, and the note's
		// edge has no labelpos, so dagre's r widens it by the label offset.
		var graph = Single(Layout("classDiagram\n  class Class10\n  note for Class10 \"Cool class\n  I said it's very cool class!\"\n").DagreInputs);
		var note = graph.Nodes.First(node => node.Id == "note0");
		var edge = Single(graph.Edges);

		Math.Abs(note.Width - 165.625).Should().BeLessThan(0.01);
		note.Height.Should().Be(54);
		edge.LabelPos.Should().Be("r");
	}

	[VerifyTest]
	public void TheSvgDrawsTheClassBoxesAndRelationsAndPassesTheSanitizer()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			---
			title: Shop
			---
			classDiagram
			  namespace Sales {
			    class Order {
			      <<entity>>
			      +String id
			      +total()* Money
			    }
			  }
			  class Customer
			  Customer "1" o-- "*" Order : places
			  Order ..|> Payable
			  Order --() Printable
			  note for Customer "a note"
			"""));

		svg.Should().Contain("aria-roledescription=\"classDiagram\"");
		svg.Should().Contain("class=\"basic label-container outer-path\"");
		svg.Should().Contain("class=\"divider");
		svg.Should().Contain("id=\"mermaid-classId-Order-0\"");
		svg.Should().Contain("marker-start=\"url(#mermaid_classDiagram-aggregationStart");
		svg.Should().Contain("marker-end=\"url(#mermaid_classDiagram-extensionEnd");
		svg.Should().Contain("marker-end=\"url(#mermaid_classDiagram-lollipopEnd");
		svg.Should().Contain("edge-pattern-dashed", "a realization is a dashed relation");
		svg.Should().Contain("edge-pattern-dotted", "a note's edge is dotted");
		svg.Should().Contain("class=\"classDiagramTitleText\"");
		foreach (var text in new[] { "«entity»", "Order", "+String id", "+total() : Money", "Customer", "places", "a note", "Shop", "Sales" })
		{
			svg.Should().Contain(">" + text + "<");
		}
	}

	// mermaid.js draws the frame and the dividers through roughjs, as paths the neo look's rules stroke 2px wide, in the
	// theme's gradient where it has one.
	[VerifyTest]
	[Row("neo", true)]
	[Row("redux", false)]
	public void TheFrameAndDividersAreRoughjsPaths(string theme, bool gradient)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($$"""
			---
			config:
			  look: neo
			  theme: {{theme}}
			---
			classDiagram
			  class Duck {
			    +int age
			    +swim()
			  }
			"""));

		svg.Should().Contain("<g class=\"basic label-container outer-path\"><path d=\"M");
		svg.Should().Contain(gradient ? "<g class=\"divider\"><path d=\"M" : "<g class=\"divider neo-line\"><path d=\"M");
		svg.Contains("<linearGradient id=\"mermaid-gradient\"", StringComparison.Ordinal).Should().Be(gradient);
		svg.Should().NotContain("<line ");
	}

	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void AStaticMemberIsUnderlined(bool html)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($$"""
			---
			config:
			  htmlLabels: {{(html ? "true" : "false")}}
			---
			classDiagram
			  class Worker {
			    +Create()$
			    +int count
			  }
			"""));

		svg.Should().Contain("text-decoration=\"underline\"");
		svg.Split("text-decoration=\"underline\"").Length.Should().Be(2, "only the static member is underlined");
	}

	[VerifyTest]
	public void ANamespaceAndAClassOfOneIdAreTwoNodesOfTheElkEngine()
	{
		var document = (ClassDocument)Mermaid.Default.Parse("classDiagram\nnamespace A{class A}");
		ElkNode? input = null;
		var layout = ClassLayoutStep.Run(document, ElkContext(document), graph =>
		{
			input = FlowchartElk.EngineGraph(graph);
			return GraphDrawing.Engine(ElkContext(document))(graph);
		});

		NotNull(input);
		var space = NotNull(input.Children).Single();
		space.Id.Should().Be("A");
		NotNull(space.Children).Single().Id.Should().Be("A#2");
		var boxes = layout.Boxes().Select(box => box.Kind + " " + box.Name).ToHashSet();
		VerifyEquivalent(boxes, new HashSet<string> { "node A", "group A" });
	}

	[VerifyTest]
	public void AClassInTheNamespaceOfItsOwnIdIsWhereMermaidJsDrawsIt()
	{
		// ELK's result for corpus/class/fuzz-6f220ee96d5de966. ELK returns the nodes mermaid.js gave it, so the
		// namespace's pass moves the class's own result before the class's pass reads it, and mermaid.js draws the class
		// at (108, 158).
		var document = (ClassDocument)Mermaid.Default.Parse("classDiagram\nnamespace A{class A}");
		var layout = ClassLayoutStep.Run(document, ElkContext(document), graph => new ElkResult(
			new Dictionary<string, ElkResultBox>
			{
				["root"] = new(0, 0, 108, 158),
				["A"] = new(12, 12, 84, 134),
				["A#2"] = new(12, 12, 60, 110),
			},
			new Dictionary<string, ElkResultRoute>()));

		var node = layout.Root.Nodes.Single(node => node.Id == "A");
		node.X.Should().Be(108);
		node.Y.Should().Be(158);
	}

	[VerifyTest]
	public void AnEdgeOfAClassInTheNamespaceOfItsOwnIdIsAParseError()
	{
		// mermaid.js's findCommonAncestor climbs from the class to the namespace, which is the class, without end.
		var document = (ClassDocument)Mermaid.Default.Parse("classDiagram\nnamespace A{class A}\nA --> B\n");

		Throws<MermaidParseException>(() => new ClassModule().Layout(document, ElkContext(document))).Message
			.Should().Contain("Setting A as parent of A would create a cycle");
	}

	// textHelper writes the annotation, the name, the attributes and the methods each in its group, with a g.label per
	// text, which extract.mjs and a host's picking read.
	[VerifyTest]
	[Row(null, true, false)]
	[Row("classic", true, false)]
	[Row("handDrawn", true, false)]
	[Row("classic", false, false)]
	[Row(null, true, true)]
	[Row("classic", true, true)]
	public void AClassDrawsItsTextsInTheGroupsOfTextHelper(string? look, bool html, bool attributes)
	{
		var source = WithConfig(look, html, """
			classDiagram
			  class Duck {
			    <<interface>>
			    +int age
			    +String name
			    +swim()
			    +quack() bool
			  }
			""");
		var stm = attributes ? new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes }) : Mermaid.Default;
		var node = ClassNode(SvgDocuments.Checked(stm.RenderSvg(source)), "Duck");

		var groups = node.Elements(SvgNamespace + "g").Where(g => Class(g).EndsWith("-group text", StringComparison.Ordinal)).ToList();
		groups.Select(Class).ToList().Should().Equal(["annotation-group text", "label-group text", "members-group text", "methods-group text"]);
		groups.Select(g => string.Join(" | ", LabelTexts(g))).ToList().Should().Equal(["«interface»", "Duck", "+int age | +String name", "+swim() | +quack() : bool"]);
	}

	[VerifyTest]
	public void AClassWithoutMembersWritesItsEmptyGroups()
	{
		var node = ClassNode(SvgDocuments.Checked(Mermaid.Default.RenderSvg("classDiagram\n  class Duck\n")), "Duck");

		var groups = node.Elements(SvgNamespace + "g").Where(g => Class(g).EndsWith("-group text", StringComparison.Ordinal)).ToList();
		groups.Select(Class).ToList().Should().Equal(["annotation-group text", "label-group text", "members-group text", "methods-group text"]);
		groups.Select(g => g.Elements().Count()).ToList().Should().Equal([0, 1, 0, 0]);
	}

	// The group's translate and the label's add up to the translate each text had before the groups, in
	// corpus/class/docs-classDiagram-027.
	[VerifyTest]
	public void EachTextOfAClassIsWhereItWasBeforeItsGroup()
	{
		var node = ClassNode(SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			classDiagram
			class Shape{
			    <<interface>>
			    noOfVertices
			    draw()
			}
			""")), "Shape");

		var drawn = node.Elements(SvgNamespace + "g").Where(g => Class(g).EndsWith("-group text", StringComparison.Ordinal))
			.SelectMany(g => g.Elements(SvgNamespace + "g").Select(l => (Translate(g).X + Translate(l).X, Translate(g).Y + Translate(l).Y)))
			.ToList();
		(double X, double Y)[] before = [(-34.640625, -64.5), (-21.0078125, -43.5), (-57.3984375, 1.5), (-57.3984375, 46.5)];
		drawn.Should().HaveCount(before.Length);
		for (var i = 0; i < before.Length; i++)
		{
			drawn[i].Item1.Should().BeApproximately(before[i].X, 1e-9);
			drawn[i].Item2.Should().BeApproximately(before[i].Y, 1e-9);
		}
	}

	// A class's style fills and strokes its frame, and its color fills its texts, which are in groups and not in a
	// g.label of the node's own.
	[VerifyTest]
	public void AStyledClassPaintsItsFrameAndItsTexts()
	{
		const string source = "classDiagram\n  class Duck {\n    <<interface>>\n    +int age\n    +swim()\n  }\n  style Duck fill:#ffccee,stroke:#334455,color:#aa0000\n";
		var svg = SvgDocuments.Checked(new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes }).RenderSvg(source));
		var node = ClassNode(svg, "Duck");

		var texts = node.Descendants(SvgNamespace + "text").ToList();
		texts.Should().HaveCount(4);
		texts.Select(t => (string?)t.Attribute("fill")).Distinct().ToList().Should().Equal(["#aa0000"]);
		var frame = node.Elements().First(e => Class(e).Contains("outer-path", StringComparison.Ordinal));
		frame.DescendantsAndSelf().Select(e => (string?)e.Attribute("fill")).Should().Contain("#ffccee");
		frame.DescendantsAndSelf().Select(e => (string?)e.Attribute("stroke")).Should().Contain("#334455");
	}

	private static string WithConfig(string? look, bool html, string diagram) =>
		$"---\nconfig:\n  htmlLabels: {(html ? "true" : "false")}\n{(look is null ? "" : $"  look: {look}\n")}---\n{diagram}";

	private static System.Xml.Linq.XElement ClassNode(string svg, string id) =>
		System.Xml.Linq.XDocument.Parse(svg).Descendants(SvgNamespace + "g").Single(g => (string?)g.Attribute("data-id") == id);

	private static string Class(System.Xml.Linq.XElement element) => (string?)element.Attribute("class") ?? "";

	private static string[] LabelTexts(System.Xml.Linq.XElement group) =>
		[.. group.Elements(SvgNamespace + "g").Where(g => Class(g) == "label").Select(g => string.Concat(g.Descendants(SvgNamespace + "tspan").Select(t => t.Value)))];

	private static (double X, double Y) Translate(System.Xml.Linq.XElement element)
	{
		var transform = (string?)element.Attribute("transform") ?? "translate(0, 0)";
		var parts = transform["translate(".Length..^1].Split(',');
		return (double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture));
	}

	private static DiagramRenderContext ElkContext(ClassDocument document) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, NoIcons.Instance, new LayoutEngines([], new ColumnElkEngine()), ResourceLimits.Unlimited);

	private static ClassLayout Layout(string source)
	{
		var document = (ClassDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(DagreSite.Config, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited) { RecordDagreInputs = true };
		return new ClassModule().Layout(document, context);
	}
}
