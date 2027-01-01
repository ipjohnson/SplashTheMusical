using System.Globalization;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The <c>@group</c> of an ER diagram in the enhanced layout: an area with its title that holds its own tables and no other,
/// with no line through a card or a title.
/// </summary>
public class ErEnhancedGroupTests
{
	private const string Shop = """
		%% @group People: CUSTOMER
		%% @group Sales: ORDER, ORDER_LINE, RETURN
		%% @group "Goods, and where they lie": PRODUCT, SHELF
		erDiagram
		    CUSTOMER ||--o{ ORDER : places
		    ORDER ||--|{ ORDER_LINE : holds
		    PRODUCT ||--o{ ORDER_LINE : "is sold in"
		    ORDER_LINE ||--o| RETURN : "may come back in"
		    SHELF ||--o{ PRODUCT : keeps
		    COUNTRY ||--o{ CUSTOMER : "is home to"
		    PRODUCT |o--o{ PRODUCT : replaces
		    CUSTOMER {
		        int id PK
		        int country_id FK
		    }
		    ORDER {
		        int id PK
		        int customer_id FK
		    }
		    ORDER_LINE {
		        int id PK
		        int order_id FK
		        int product_id FK
		    }
		    RETURN {
		        int order_line_id PK, FK
		    }
		    PRODUCT {
		        int id PK
		        int shelf_id FK
		    }
		    HOLIDAY
		""";

	private static readonly Mermaid Host = new(new MermaidOptions { Look = EnhancedErLook.Instance.Name }, looks: [EnhancedErLook.Instance]);

	/// <summary>Draws the diagram in both outputs with STM's own engine, and finds no fault in either.</summary>
	private static ErPicture Draw(string source)
	{
		ErPicture? picture = null;
		foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
		{
			picture = new ErPicture(Host.RenderSvg(source, new RenderOptions { Output = output }));
			var document = (ErDocument)Host.Parse(source);
			var problems = picture.Problems();
			problems.AddRange(picture.EndProblems(document));
			problems.AddRange(picture.GroupProblems(document));
			problems.AddRange(picture.TitleBoxes.Select(b => $"A line goes through {b}"));
			problems.Should().BeEmpty($"{source}\n{string.Join('\n', problems)}");
		}

		return picture!;
	}

	/// <summary>The tables in each area by its title, and under an empty title those in none.</summary>
	private static List<string> Members(ErPicture picture)
	{
		var titles = picture.Texts.Where(t => t.Name == "stm-er-group-title").ToList();
		var areas = picture.Groups.Select(g => (Title: string.Join(' ', titles.Single(t => g.Holds(t)).Lines), Area: g)).ToList();
		var members = areas.Select(a => $"{a.Title}: {Names(t => a.Area.Holds(t))}").Order(StringComparer.Ordinal).ToList();
		members.Insert(0, ": " + Names(t => !areas.Exists(a => a.Area.Meets(t))));
		return members;

		string Names(Func<SequencePicture.Box, bool> isIn) =>
			string.Join(' ', picture.Tables.Where(t => isIn(t.Box)).Select(t => t.Name).Order(StringComparer.Ordinal));
	}

	private static List<string> Warnings(string source)
	{
		Host.TryParse(source, out _, out var diagnostics).Should().BeTrue();
		return [.. diagnostics.Select(d => d.ToString())];
	}

	private static string Turned(string direction, string source) => source.Replace("erDiagram", "erDiagram\n    direction " + direction, StringComparison.Ordinal);

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void EachGroupIsAnAreaWithItsTitleAndItsOwnTables(string direction)
	{
		var picture = Draw(Turned(direction, Shop));

		Members(picture).Should().Equal(
			[": COUNTRY HOLIDAY",
			"Goods, and where they lie: PRODUCT SHELF",
			"People: CUSTOMER",
			"Sales: ORDER ORDER_LINE RETURN"]);

		// Within a group, between two and from a table in none, a line ends at the row of its foreign key.
		picture["ORDER"].RowAt(picture.Lines[0].End).Should().Be(1);
		picture["ORDER_LINE"].RowAt(picture.Lines[1].End).Should().Be(1);
		picture["ORDER_LINE"].RowAt(picture.Lines[2].End).Should().Be(2);
		picture["CUSTOMER"].RowAt(picture.Lines[5].End).Should().Be(1);
	}

	[VerifyTest]
	public void AGroupChangesNothingInMermaidsLayout()
	{
		var plain = string.Join('\n', Shop.Split('\n').Where(l => !l.Contains("@group", StringComparison.Ordinal)));
		var options = new RenderOptions { Look = "mermaid" };

		Mermaid.Default.RenderSvg(Shop, options).Should().Be(Mermaid.Default.RenderSvg(plain, options));
	}

	[VerifyTest]
	public void TwoLinesOfOneNameAreOneGroup()
	{
		const string Source = "%% @group G: A, A\n%% @group H: B\n%% @group G: C, A\nerDiagram\nA ||--o{ B : x\nB ||--o{ C : y\n";

		Warnings(Source).Should().BeEmpty();
		Members(Draw(Source)).Should().Equal([": ", "G: A C", "H: B"]);
	}

	[VerifyTest]
	public void ATableOfTwoGroupsStaysInTheFirst()
	{
		const string Source = "%% @group G: A, B\n%% @group H: B, C\n%% @group I: A\nerDiagram\nA ||--o{ B : x\nB ||--o{ C : y\n";

		Warnings(Source).Should().Equal(
			["2:11: warning: '@group' names the table 'B', which stays in the group 'G'.",
			"3:11: warning: '@group' names the table 'A', which stays in the group 'G'."]);
		Members(Draw(Source)).Should().Equal([": ", "G: A B", "H: C"]);
	}

	/// <summary>The comment stands above the subgraph or under it, and moves no table that the source draws in it.</summary>
	[VerifyTest]
	[Row("%% @group G: A, B\nerDiagram\nsubgraph S\nA\nend\nA ||--o{ B : x\n", "1:11")]
	[Row("erDiagram\nA ||--o{ B : x\nsubgraph S\nA\nend\n%% @group G: A, B\n", "6:11")]
	public void ATableInASubgraphStaysThere(string source, string place)
	{
		Warnings(source).Should().Equal([$"{place}: warning: '@group' names the table 'A', which stays in the subgraph 'S'."]);
		Members(Draw(source)).Should().Equal([": ", "G: B", "S: A"]);
	}

	[VerifyTest]
	public void AGroupWhoseTablesAllStayElsewhereHasNoArea()
	{
		const string Source = "%% @group G: A\nerDiagram\nsubgraph S\nsubgraph T\nA\nend\nend\n";

		Warnings(Source).Should().Equal(["1:11: warning: '@group' names the table 'A', which stays in the subgraph 'T'."]);
		Draw(Source).Groups.Select(g => g.Id).Order(StringComparer.Ordinal).Should().Equal(["S", "T"]);
	}

	/// <summary>A group with a name that the source does not have is refused whole, so it keeps no table from the next one.</summary>
	[VerifyTest]
	public void ARefusedGroupHoldsNoTable()
	{
		const string Source = "%% @group G: A, X\n%% @group H: A\nerDiagram\nA ||--o{ B : x\n";

		Warnings(Source).Should().Equal(["1:11: warning: '@group' names the table 'X', which the source does not have."]);
		Members(Draw(Source)).Should().Equal([": B", "H: A"]);
	}

	[VerifyTest]
	public void AGroupMayHaveTheNameOfATableOrASubgraph()
	{
		var picture = Draw("%% @group A: A\n%% @group S: B\n%% @group A-2: C\nerDiagram\nA ||--o{ B : x\nS ||--o{ C : y\nsubgraph S\nD\nend\n");

		picture.Groups.Should().HaveCount(4);
		picture.Groups.Select(g => g.Id).Distinct().Should().HaveCount(4);
		picture.Lines[1].From.Should().Be("S");
		picture.Groups.Single(g => g.Id == "S").Holds(picture["D"].Box).Should().BeTrue();
	}

	[VerifyTest]
	public void ATitleIsDrawnAsWrittenAndWraps()
	{
		var picture = Draw("%% @group **All** of a_b_c <i>~x~: A\n%% @group Everything that the shop still has to send to a customer before the end of the week: B\nerDiagram\nA ||--o{ B : x\n");

		var titles = picture.Texts.Where(t => t.Name == "stm-er-group-title").ToList();
		titles[0].Lines.Should().Equal(["**All** of a_b_c <i>~x~"]);
		titles[1].Lines.Count.Should().BeGreaterThan(1);
		string.Join(' ', titles[1].Lines).Should().Be("Everything that the shop still has to send to a customer before the end of the week");
	}

	/// <summary>A line comes down the middle of a group that is as wide as its title, so the group gets wider and the title stands beside the line.</summary>
	[VerifyTest]
	[Row("dread")]
	[Row("dagre")]
	public void AGroupOfOneTableIsWideEnoughForItsTitleBesideALine(string layout)
	{
		var source = $"---\nconfig:\n  layout: {layout}\n---\n%% @group Sales and returns: A\nerDiagram\ndirection BT\nA ||--o{{ B : x\nA {{\nint id PK\n}}\n";
		var picture = Draw(source);

		var area = picture.Groups.Single();
		(area.Right - area.Left).Should().BeGreaterThan(200);
	}

	/// <summary>An engine that keeps no room for a title leaves a line through it, so a box of the group's colour interrupts the line.</summary>
	[VerifyTest]
	public void ATitleWithoutAFreePlaceStandsOnABoxOfItsGroup()
	{
		var host = new Mermaid(new MermaidOptions { Look = EnhancedErLook.Instance.Name }, layoutEngines: [new InAColumn()], looks: [EnhancedErLook.Instance]);
		var picture = new ErPicture(host.RenderSvg("---\nconfig:\n  layout: column\n---\n%% @group Sales and returns: B\nerDiagram\nA ||--o{ B : \"\"\n"));

		picture.TitleBoxes.Should().HaveCount(1);
		picture.TitleBoxes[0].Holds(picture.Texts.Single(t => t.Name == "stm-er-group-title")).Should().BeTrue();
		picture.Problems().Should().BeEmpty();
	}

	/// <summary>An engine that sets the tables under each other, with each group as wide as its tables.</summary>
	private sealed class InAColumn : ILayoutEngine
	{
		public string Name => "column";

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			var y = 0.0;
			foreach (var node in graph.Nodes)
			{
				y += 100;
				(node.X, node.Y) = (0, y + (node.Height / 2));
				if (node.Group >= 0)
				{
					var group = graph.Groups[node.Group];
					(group.X, group.Y, group.Width, group.Height) = (0, node.Y - 15, node.Width, node.Height + 50);
				}

				y += node.Height;
			}

			foreach (var edge in graph.Edges)
			{
				edge.Points.Add(new(0, graph.Nodes[edge.Source].Y));
				edge.Points.Add(new(0, graph.Nodes[edge.Target].Y));
			}
		}
	}

	/// <summary>The relationship names the subgraph before the source opens it.</summary>
	[VerifyTest]
	[Row("dread")]
	[Row("dagre")]
	public void ALineEndsAtASubgraphUnderItsRelationship(string layout)
	{
		var picture = Draw($"---\nconfig:\n  layout: {layout}\n---\nerDiagram\nS ||--o{{ B : x\nsubgraph S\nA\nend\n");

		picture.Lines[0].From.Should().Be("S");
	}

	/// <summary>Other engines may leave a label over a line, but the areas and the ends hold with each.</summary>
	[VerifyTest]
	[Row("dread", 0)]
	[Row("dagre", 1000)]
	public void EachAreaHoldsItsOwnTablesInAnyDiagram(string layout, int first)
	{
		for (var seed = first; seed < first + 250; seed++)
		{
			var source = $"---\nconfig:\n  layout: {layout}\n---\n{Generated(new Random(seed))}";
			if (layout == "dread")
			{
				Draw(source);
				continue;
			}

			var document = (ErDocument)Host.Parse(source);
			var picture = new ErPicture(Host.RenderSvg(source));
			var problems = picture.EndProblems(document).Concat(picture.GroupProblems(document)).ToList();
			problems.Should().BeEmpty($"{seed}\n{source}\n{string.Join('\n', problems)}");
		}
	}

	/// <summary>Up to ten tables in up to five groups or in none, with relationships of which most have a foreign key.</summary>
	private static string Generated(Random random)
	{
		string[] names = ["People", "Sales and returns", "G", "Everything the shop keeps about a customer who came back", "Stock"];
		string[] directions = ["TB", "LR", "BT", "RL"];
		var tables = Enumerable.Range(0, random.Next(1, 11)).Select(i => $"T{i}").ToList();
		var groups = random.Next(1, names.Length + 1);
		var groupOf = tables.ConvertAll(_ => random.Next(-1, groups));
		var source = new StringBuilder();
		for (var i = 0; i < groups; i++)
		{
			if (groupOf.Contains(i))
			{
				source.AppendLine(CultureInfo.InvariantCulture, $"%% @group {names[i]}: {string.Join(", ", tables.Where((_, t) => groupOf[t] == i))}");
			}
		}

		source.AppendLine(CultureInfo.InvariantCulture, $"erDiagram\ndirection {directions[random.Next(4)]}");
		var keys = tables.ConvertAll(_ => new SortedSet<int>());
		for (var i = random.Next(0, (tables.Count * 3 / 2) + 1); i > 0; i--)
		{
			var (from, to) = (random.Next(tables.Count), random.Next(tables.Count));
			source.AppendLine(CultureInfo.InvariantCulture, $"T{from} ||--o{{ T{to} : \"{(random.Next(3) == 0 ? "" : $"has {i}")}\"");
			if (random.Next(3) > 0)
			{
				keys[to].Add(from);
			}
		}

		for (var i = 0; i < tables.Count; i++)
		{
			source.AppendLine(CultureInfo.InvariantCulture, $"T{i} {{\nint id PK\n{string.Concat(keys[i].Select(k => $"int T{k}_id FK\n"))}}}");
		}

		return source.ToString();
	}

	/// <summary>The checks of the other tests find an area that is moved or too narrow.</summary>
	[VerifyTest]
	[Row("x", 60, "is not in its")]
	[Row("width", -60, "is not in its")]
	[Row("width", 2000, "is over")]
	public void ThePictureReportsAnAreaThatIsMoved(string name, double by, string problem)
	{
		var document = XDocument.Parse(Host.RenderSvg(Shop));
		foreach (var area in document.Descendants().Where(e => (string?)e.Attribute("class") == "stm-er-area"))
		{
			area.SetAttributeValue(name, ((double)area.Attribute(name)! + by).ToString(CultureInfo.InvariantCulture));
		}

		var picture = new ErPicture(document.ToString(SaveOptions.DisableFormatting));
		string.Join('\n', picture.GroupProblems((ErDocument)Host.Parse(Shop))).Should().Contain(problem);
	}
}
