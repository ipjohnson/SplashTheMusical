using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of an ER diagram with no annotation. Every diagram is drawn in both outputs, and
/// <see cref="ErPicture.Problems"/>, <see cref="ErPicture.EndProblems"/> and <see cref="ErPicture.GroupProblems"/> find no
/// fault in either. The corpus runs in the conformance project.
/// </summary>
public class ErEnhancedTests
{
	private const string Shop = """
		erDiagram
		    CUSTOMER ||--o{ ORDER : places
		    ORDER ||--|{ LINE_ITEM : contains
		    PRODUCT |o..o{ LINE_ITEM : "is in"
		    CUSTOMER {
		        int id PK
		        string email UK
		        string name
		    }
		    ORDER {
		        int id PK
		        int customer_id FK "who pays"
		        date placed_on
		    }
		    LINE_ITEM {
		        int order_id PK, FK
		        int product_id PK, FK
		        int quantity
		    }
		""";

	private const string Staff = """
		erDiagram
		    EMPLOYEE |o--o{ EMPLOYEE : manages
		    EMPLOYEE {
		        int id PK
		        int manager_employee_id FK
		        string name
		    }
		    TEAM ||--o{ EMPLOYEE : has
		    PART }o--o{ PART : "fits into"
		    PART |o--o| PART : replaces
		    PART ||--o{ STOCK : ""
		""";

	private const string Groups = """
		erDiagram
		    subgraph sales [Sales]
		        CUSTOMER ||--o{ ORDER : places
		        ORDER {
		            int id PK
		            int customer_id FK
		            int depot_id FK
		        }
		    end
		    subgraph stock [Stock]
		        direction LR
		        DEPOT ||--o{ SHELF : has
		        SHELF {
		            int depot_id FK
		        }
		        subgraph cold [Cold rooms]
		            ROOM
		        end
		    end
		    DEPOT ||--o{ ORDER : ships
		    sales ||--|| LEDGER : feeds
		""";

	private static readonly Mermaid Host = Mermaid.Default;

	/// <summary>Draws the diagram in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	private static ErPicture Draw(string source, Mermaid? host = null)
	{
		host ??= Host;
		var picture = new ErPicture(host.RenderSvg(source));
		var attributes = new ErPicture(host.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));
		foreach (var drawn in new[] { picture, attributes })
		{
			var problems = drawn.Problems();
			problems.AddRange(drawn.EndProblems((ErDocument)host.Parse(source)));
			problems.AddRange(drawn.GroupProblems((ErDocument)host.Parse(source)));
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}

		attributes.Texts.Select(t => t.ToString()).Should().Equal(picture.Texts.Select(t => t.ToString()).ToList());
		return picture;
	}

	private static string Configured(string config, string source) => $"---\nconfig:\n  {config}\n---\n{source}";

	private static string Turned(string direction, string source) => source.Replace("erDiagram", "erDiagram\n    direction " + direction, StringComparison.Ordinal);

	[VerifyTest]
	[Row("")]
	[Row("---\nanimation: walk\n---\n")]
	public void TheDefaultIsTheEnhancedLayoutAndTheLookMermaidIsTheWayBack(string before)
	{
		var source = before + Shop;
		var mermaid = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" });
		mermaid.Should().Contain("row-rect-odd\"");
		mermaid.Should().NotContain("stm-er-");

		var plain = Mermaid.Default.RenderSvg(source);
		plain.Should().Contain("stm-er-card");
		plain.Should().NotContain("row-rect-odd\"");
		Mermaid.Default.RenderSvg($"{before}%% @look mermaid\n{Shop}").Should().Be(mermaid);
	}

	/// <summary>A label's pair of tildes is no generic type, as in mermaid.js, a tag that the source escapes is text, and a closing br tag is a break.</summary>
	[VerifyTest]
	[Row("1~2~ to ~3", "1~2~ to ~3")]
	[Row("&lt;br&gt; is &lt;a tag&gt;", "<br> is <a tag>")]
	[Row("one</br>two<br>three", "one|two|three")]
	[Row("a #<!---->35; b", "a #35; b")]
	public void ALabelShowsTheCharactersThatMermaidShows(string label, string lines)
	{
		var picture = Draw($"erDiagram\n  A ||--o{{ B : \"{label}\"\n");

		string.Join('|', picture.Texts.Single(t => t.Name == "stm-er-label").Lines).Should().Be(lines);
	}

	/// <summary>Only mermaid.js's layout draws the strokes of its handDrawn look, so a source that asks for it keeps them.</summary>
	[VerifyTest]
	public void TheHandDrawnLookOfTheConfigKeepsMermaidsLayout()
	{
		static string With(string look) => $"---\nconfig:\n  look: {look}\n---\n{Shop}";

		var sketched = Mermaid.Default.RenderSvg(With("handDrawn"));
		sketched.Should().Contain("rough-node");
		sketched.Should().NotContain("stm-er-");
		sketched.Should().Be(Mermaid.Default.RenderSvg(With("handDrawn"), new RenderOptions { Look = "mermaid" }));

		Mermaid.Default.RenderSvg(With("classic")).Should().Contain("stm-er-card");
	}

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void ARelationshipEndsAtTheRowOfItsForeignKey(string direction)
	{
		var picture = Draw(Turned(direction, Shop));
		var (customer, order, item) = (picture["CUSTOMER"], picture["ORDER"], picture["LINE_ITEM"]);
		picture.Lines[0].From.Should().Be("CUSTOMER");
		picture.Lines[0].To.Should().Be("ORDER");
		order.RowAt(picture.Lines[0].End).Should().Be(1);
		order.Rows[1]["stm-er-column"].Should().Be("customer_id");

		// The line leaves the customer's card and not one of its columns.
		customer.RowAt(picture.Lines[0].Start).Should().Be(-1);
		item.RowAt(picture.Lines[1].End).Should().Be(0);
		item.RowAt(picture.Lines[2].End).Should().Be(1);
		picture.Lines.Select(l => l.IsDashed).Should().Equal([false, false, true]);

		var (from, to) = (customer.Box, order.Box);
		(direction switch
		{
			"TB" => from.Bottom < to.Top,
			"BT" => from.Top > to.Bottom,
			"LR" => from.Right < to.Left,
			_ => from.Left > to.Right,
		}).Should().BeTrue();
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void WithoutAColumnThatShowsItARelationshipEndsAtTheTable(string direction)
	{
		var picture = Draw(Turned(direction, """
			erDiagram
			    ADDRESS ||--o{ ORDER : has
			    SHOP ||--o{ ORDER : takes
			    ORDER {
			        int id PK
			        int billing_address_id FK
			        int delivery_address_id FK
			        int shop_id
			    }
			"""));
		picture["ORDER"].RowAt(picture.Lines[0].End).Should().Be(-1);
		picture["ORDER"].RowAt(picture.Lines[1].End).Should().Be(-1);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void ARelationshipStaysAtTheTableWhenTheForeignKeyIsOfAnother(string direction)
	{
		var picture = Draw(Turned(direction, """
			erDiagram
			    TEAM ||--o{ PLAYER : has
			    USER ||--o{ POST : writes
			    ADMIN_USER ||--o{ POST : approves
			    TEAM {
			        int id PK
			        int captain_player_id FK
			    }
			    PLAYER {
			        int id PK
			        string name
			    }
			    POST {
			        int id PK
			        int approved_by_admin_user_id FK
			    }
			"""));
		picture["TEAM"].RowAt(picture.Lines[0].Start).Should().Be(-1);
		picture["PLAYER"].RowAt(picture.Lines[0].End).Should().Be(-1);
		picture["POST"].RowAt(picture.Lines[1].End).Should().Be(-1);
		picture["POST"].RowAt(picture.Lines[2].End).Should().Be(1);
	}

	[VerifyTest]
	public void EachKeyHasASignOfItsOwnShape()
	{
		var picture = Draw(Shop);
		picture["CUSTOMER"].Rows[0].Signs.Should().Equal(["stm-er-primary"]);
		picture["CUSTOMER"].Rows[1].Signs.Should().Equal(["stm-er-unique"]);
		picture["CUSTOMER"].Rows[2].Signs.Should().BeEmpty();
		picture["LINE_ITEM"].Rows[0].Signs.Should().Equal(["stm-er-primary", "stm-er-foreign"]);
		picture["LINE_ITEM"].Rows[0].Texts.Where(t => t.Name == "stm-er-key").Select(t => t.Lines[0]).Should().Equal(["PK", "FK"]);

		var shapes = picture.Root.Descendants()
			.Where(e => (string?)e.Attribute("class") is "stm-er-primary" or "stm-er-foreign" or "stm-er-unique")
			.GroupBy(e => (string)e.Attribute("class")!)
			.ToDictionary(g => g.Key, g => new string([.. ((string)g.First().Attribute("d")!).Where(char.IsLetter)]), StringComparer.Ordinal);
		shapes.Values.Distinct().Should().HaveCount(3);
	}

	[VerifyTest]
	public void TheLegendHasTheSignsOfThePictureAlone()
	{
		Draw(Shop).Words("stm-frame-legend").Should().Equal(["Primary key", "Foreign key", "Unique key", "Exactly one", "Zero or one", "One or more", "Zero or more", "Non-identifying"]);
		Draw("erDiagram\n A ||--|| B : is").Words("stm-frame-legend").Should().Equal(["Exactly one"]);
		Draw("erDiagram\n A").Words("stm-frame-legend").Should().BeEmpty();
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void EachCardinalityStandsAtItsEnd(string direction)
	{
		var picture = Draw(Turned(direction, """
			erDiagram
			    A ||--|| B : a
			    A |o--o| C : b
			    A }|--|{ D : c
			    A }o--o{ E : d
			    F u--o{ G : e
			"""));
		picture.Lines.Select(l => l.Signs.Count).Should().Equal([2, 2, 2, 2, 1]);
		foreach (var line in picture.Lines.Take(4))
		{
			Near(line.Signs[0], line.Start).Should().BeTrue();
			Near(line.Signs[1], line.End).Should().BeTrue();
		}

		static bool Near(SequencePicture.Box sign, (double X, double Y) end) =>
			Math.Max(Math.Max(sign.Left - end.X, end.X - sign.Right), Math.Max(sign.Top - end.Y, end.Y - sign.Bottom)) <= 6.1;
	}

	[VerifyTest]
	public void ATableWithoutColumnsIsItsName()
	{
		var picture = Draw("erDiagram\n CUSTOMER ||--o{ ORDER : places\n EMPTY {\n }");
		picture.Tables.Select(t => t.Rows.Count).Should().Equal([0, 0, 0]);
		picture.Words("stm-er-name").Should().Equal(["CUSTOMER", "ORDER", "EMPTY"]);
	}

	[VerifyTest]
	public void AnAliasStandsForTheName()
	{
		var picture = Draw("erDiagram\n p[\"A **person**\"] {\n string name\n }\n a[Account]\n p ||--o| a : has");
		picture.Words("stm-er-name").Should().Equal(["A person", "Account"]);
		picture.Lines[0].To.Should().Be("a");
	}

	[VerifyTest]
	public void ACommentStandsInTheRowAndWraps()
	{
		var picture = Draw("erDiagram\n NOTE {\n string text \"short\"\n string body \"a comment that is so long that it has to go on in a second line of the row, and then in a third\"\n int next\n }");
		var rows = picture["NOTE"].Rows;
		rows[0]["stm-er-comment"].Should().Be("short");
		(rows[1].Texts.Single(t => t.Name == "stm-er-comment").Lines.Count > 1).Should().BeTrue();
		rows[2]["stm-er-comment"].Should().BeNull();
		(rows[1].Box.Bottom - rows[1].Box.Top > rows[0].Box.Bottom - rows[0].Box.Top).Should().BeTrue();
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void LongNamesWrapOrBreakInsideTheirCard(string direction)
	{
		var endless = string.Concat(Enumerable.Repeat("NameWithoutSpaces", 9));
		var picture = Draw(Turned(direction, $$"""
			erDiagram
			    ARCHIVE["Everything the archive keeps about a visitor who came more than once, and about one who never did"]
			    {{endless}} {
			        List~Map_of_a_very_long_generic_name_of_a_type~ {{endless.ToLowerInvariant()}} PK "why"
			        int archive_id FK
			    }
			    ARCHIVE ||--o{ {{endless}} : "is described in more detail than anybody asked for by"
			"""));
		(picture["ARCHIVE"].Title!.Lines.Count > 1).Should().BeTrue();
		string.Concat(picture[endless].Title!.Lines).Should().Be(endless);
		picture[endless].Rows[0]["stm-er-type"].Should().Be("List<Map_of_a_very_long_generic_name_of_a_type>");
		picture[endless].RowAt(picture.Lines[0].End).Should().Be(1);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void ATableRefersToItselfInALoopBesideIt(string direction)
	{
		var picture = Draw(Turned(direction, Staff));
		var employee = picture["EMPLOYEE"];
		var loop = picture.Lines[0];
		employee.RowAt(loop.Start).Should().Be(-1);
		employee.RowAt(loop.End).Should().Be(1);
		foreach (var line in picture.Lines.Where(l => l.From == l.To))
		{
			line.Start.Should().NotBe(line.End);
			line.Crosses(picture[line.From].Box).Should().BeFalse();
		}

		picture.Words("stm-er-label").Should().Equal(["manages", "has", "fits into", "replaces"]);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void ATableOfFortyColumnsHasARowForEach(string direction)
	{
		var columns = new StringBuilder();
		for (var i = 0; i < 37; i++)
		{
			columns.AppendLine(CultureInfo.InvariantCulture, $"        varchar attribute_{i}");
		}

		var picture = Draw(Turned(direction, $$"""
			erDiagram
			    CUSTOMER ||--o{ CONTRACT : signs
			    REGION ||--o{ CONTRACT : covers
			    CONTRACT ||--o{ INVOICE : bills
			    CONTRACT {
			        bigint id PK
			        bigint customer_id FK
			{{columns}}        bigint region_id FK
			    }
			"""));
		var contract = picture["CONTRACT"];
		contract.Rows.Should().HaveCount(40);
		contract.RowAt(picture.Lines[0].End).Should().Be(1);
		contract.RowAt(picture.Lines[1].End).Should().Be(39);
		contract.RowAt(picture.Lines[2].Start).Should().Be(-1);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void SeveralLinesToOneColumnStandApart(string direction)
	{
		var picture = Draw(Turned(direction, """
			erDiagram
			    PRODUCT ||--o{ STOCK : sku
			    BUNDLE ||--o{ STOCK : sku
			    OFFER ||--o{ STOCK : sku
			    PRODUCT {
			        string sku PK
			    }
			    BUNDLE {
			        string sku PK
			    }
			    OFFER {
			        string sku PK
			    }
			    STOCK {
			        string sku FK
			        int count
			    }
			"""));
		picture.Lines.Select(l => picture["STOCK"].RowAt(l.End)).Should().Equal([0, 0, 0]);
		picture.Lines.Select(l => l.End).Distinct().Should().HaveCount(3);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void ATableWithManyRelationshipsKeepsTheirEndsApart(string direction)
	{
		var source = new StringBuilder("erDiagram\n");
		for (var i = 0; i < 16; i++)
		{
			source.AppendLine(CultureInfo.InvariantCulture, $"    HUB ||--o{{ SPOKE{i} : \"n{i}\"");
		}

		source.AppendLine("    HUB {\n        int id PK\n        string name\n    }");
		var picture = Draw(Turned(direction, source.ToString()));
		picture.Lines.Should().HaveCount(16);
	}

	[VerifyTest]
	public void AClassAndAStyleColourTheCard()
	{
		var picture = Draw("""
			erDiagram
			    A:::hot {
			        int id
			    }
			    B
			    C
			    classDef hot fill:#fde68a,stroke:#b45309,stroke-width:3px,stroke-dasharray:4
			    style B fill:#1e3a8a,color:#ffffff
			    style C fill:#1e3a8a,color:#1e3a8b
			    classDef default stroke:#007700
			""");
		var (a, b, c) = (picture["A"], picture["B"], picture["C"]);
		(a.Fill, a.Outline, a.OutlineWidth, a.OutlineDash).Should().Be(("#fde68a", "#b45309", "3", "4"));
		(b.Fill, b.Title!.Fill, b.Outline, b.OutlineWidth, b.OutlineDash).Should().Be(("#1e3a8a", "#ffffff", "#007700", "1", null));

		// A text colour that cannot be read on the fill is made one that can.
		SchemeColor.Contrast(SchemeColor.FromKhroma(c.Title!.Fill), SchemeColor.FromKhroma(c.Fill)).Should().BeGreaterThanOrEqualTo(4.5);
		c.OutlineWidth.Should().Be("1");
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void AGroupIsATitledAreaAroundItsTables(string direction)
	{
		var picture = Draw(Turned(direction, Groups));
		picture.Groups.Select(g => g.Id).Order(StringComparer.Ordinal).Should().Equal(["cold", "sales", "stock"]);
		var (sales, stock, cold) = (Group("sales"), Group("stock"), Group("cold"));
		sales.Holds(picture["ORDER"].Box).Should().BeTrue();
		sales.Holds(picture.Texts.Single(t => t.Lines[0] == "Sales")).Should().BeTrue();
		stock.Holds(cold).Should().BeTrue();
		cold.Holds(picture["ROOM"].Box).Should().BeTrue();
		sales.Meets(stock).Should().BeFalse();
		picture.Lines[3].From.Should().Be("sales");

		SequencePicture.Box Group(string id) => picture.Groups.Single(g => g.Id == id);
	}

	[VerifyTest]
	public void AGroupThatHoldsItselfIsRefusedAsInMermaid()
	{
		const string Cyclic = "erDiagram\n subgraph a\n  subgraph b\n   A\n  end\n end\n subgraph b\n  a\n end\n A ||--|| B : x";
		if (Record(() => Mermaid.Default.RenderSvg(Cyclic, new RenderOptions { Look = "mermaid" })) is not { } refused)
		{
			Host.RenderSvg(Cyclic).Should().Contain("stm-er-card");
			return;
		}

		Record(() => Host.RenderSvg(Cyclic)).Should().Be(refused);

		static string? Record(Action draw)
		{
			try
			{
				draw();
				return null;
			}
			catch (MermaidParseException e)
			{
				return e.GetType().Name;
			}
		}
	}

	[VerifyTest]
	public void TheLayoutTheDiagramNamesPlacesTheTables()
	{
		foreach (var source in new[] { Shop, Staff, Groups, Turned("LR", Shop), Turned("LR", Staff), Turned("RL", Groups) })
		{
			var problems = new ErPicture(Host.RenderSvg(Configured("layout: dagre", source))).EndProblems((ErDocument)Host.Parse(source));
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}

		var own = Host.RenderSvg(Shop);
		Host.RenderSvg(Configured("layout: dread", Shop)).Should().Be(own);
		Host.RenderSvg(Configured("layout: dagre", Shop)).Should().NotBe(own);
	}

	[VerifyTest]
	public void AHostsEnginePlacesTheTables()
	{
		var host = new Mermaid(layoutEngines: [new InARow()]);
		var source = Configured("layout: row", Shop);
		var picture = new ErPicture(host.RenderSvg(source));
		var problems = picture.EndProblems((ErDocument)host.Parse(source));
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		picture.Tables.Select(t => t.Box.Left).Should().Equal(picture.Tables.Select(t => t.Box.Left).Order().ToList());
	}

	/// <summary>An engine that sets the tables beside each other and runs each line from middle to middle.</summary>
	private sealed class InARow : SplashTheMusical.Diagrams.ILayoutEngine
	{
		public string Name => "row";

		public void Layout(SplashTheMusical.Diagrams.LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			var x = 0.0;
			foreach (var node in graph.Nodes)
			{
				(node.X, node.Y) = (x + (node.Width / 2), 0);
				x += node.Width + graph.NodeSpacing;
			}

			foreach (var edge in graph.Edges)
			{
				var (a, b) = (graph.Nodes[edge.Source], graph.Nodes[edge.Target]);
				edge.Points.Add(new(a.X, a.Y));
				edge.Points.Add(new(b.X, b.Y));
				foreach (var label in edge.Labels)
				{
					(label.X, label.Y) = ((a.X + b.X) / 2, 0);
				}
			}
		}
	}

	[VerifyTest]
	public void TheSpacingOfTheDiagramIsKept()
	{
		const string Three = "erDiagram\n A ||--o{ B : x\n A ||--o{ C : y";
		var (near, far) = (Draw(Three), Draw(Configured("er:\n    nodeSpacing: 200\n    rankSpacing: 300", Three)));
		Gap(near, "B", "C").Should().BeLessThan(100);
		Gap(far, "B", "C").Should().BeGreaterThanOrEqualTo(200);
		(far["B"].Box.Top - far["A"].Box.Bottom).Should().BeGreaterThanOrEqualTo(300);

		static double Gap(ErPicture picture, string left, string right) =>
			Math.Max(picture[right].Box.Left - picture[left].Box.Right, picture[left].Box.Left - picture[right].Box.Right);
	}

	[VerifyTest]
	public void EveryLookDrawsItWithItsTextsReadable()
	{
		foreach (var look in Mermaid.CoreLooks.Concat(ColorSchemeLook.BuiltIn).Where(l => l.Options.Enhances("er")))
		{
			var host = new Mermaid(new MermaidOptions { Look = look.Name }, looks: [look]);
			var picture = Draw(Shop, host);
			Draw(Groups, host);
			foreach (var table in picture.Tables)
			{
				SchemeColor.Contrast(SchemeColor.FromKhroma(table.Title!.Fill), SchemeColor.FromKhroma(table.Fill)).Should().BeGreaterThanOrEqualTo(4.5);
			}
		}
	}

	[VerifyTest]
	public void TheTitleStandsOverThePicture()
	{
		var picture = Draw("---\ntitle: Orders of a shop\n---\n" + Shop);
		var title = picture.Texts.Single(t => t.Name == "stm-frame-title");
		title.Lines.Should().Equal(["Orders of a shop"]);
		picture.Tables.All(t => t.Box.Top > title.Bottom).Should().BeTrue();
	}

	[VerifyTest]
	public void ADiagramWithNothingInItIsAnEmptyPicture()
	{
		var picture = Draw("erDiagram");
		picture.Texts.Should().BeEmpty();
		(picture.Width > 0 && picture.Height > 0).Should().BeTrue();
	}

	[VerifyTest]
	public void TheTablesOfASqlFileAreDrawnInItToo()
	{
		var host = new Mermaid(modules: SchemaModules.All);
		var picture = new ErPicture(host.RenderSvg("""
			sql
			CREATE TABLE customer (id int PRIMARY KEY);
			CREATE TABLE orders (id int PRIMARY KEY, buyer int REFERENCES customer (id));
			"""));
		picture.Tables.Should().HaveCount(2);
		var orders = picture["orders"];
		var line = picture.Lines.Single();
		orders.RowAt(line.From == "orders" ? line.Start : line.End).Should().Be(1);
	}

	[VerifyTest]
	public void AnAnimatedSourceStillDraws()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var rendered = Host.Render("---\nanimation: auto\n---\n" + Shop, new RenderOptions { Output = output });
			new ErPicture(rendered.Svg).Tables.Should().HaveCount(4);
		}
	}

	[VerifyTest]
	public void ACancelledRenderStops()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();
		Throws<OperationCanceledException>(() => Host.RenderSvg(Shop, null, source.Token));
	}
}
