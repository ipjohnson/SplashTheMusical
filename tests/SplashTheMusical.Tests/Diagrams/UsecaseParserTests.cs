using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="UsecaseParser"/> and <see cref="UsecaseModelBuilder"/>. The sources of the acceptance tests went through
/// the oracle's mermaid.js 12.3.0, which accepted and refused them as the tests say.
/// </summary>
public class UsecaseParserTests
{
	[VerifyTest]
	public void ReadsEveryStatement()
	{
		var document = Parse("""
			usecase-beta
			  direction TB
			  accTitle: Ordering
			  accDescr: How an order is placed
			  actor Customer("A customer")@{ type: hollow, business: true } <<Person>>:::ext
			  systemBoundary shop["Online shop"]@{ type: package }:::sys
			    Checkout("Place order") <<Core>>
			    Archive[Archive order]
			  end
			  json Data @ {"total": 29.95}:::data
			  note for Checkout "`Validates the **cart**`"
			  Customer starts@-- "places" ---> Checkout
			  Checkout ..> : include "Process payment"
			  classDef sys, data stroke:#333, font-family:a\,b
			  class Customer, shop ext
			  style Checkout fill:red
			  starts@{ animation: fast }
			""");

		(document.AccessibilityTitle, document.AccessibilityDescription).Should().Be(("Ordering", "How an order is placed"));
		((UsecaseDirectionStatement)document.Statements[0]).Direction.Should().Be(UsecaseDirection.TB);
		var customer = ((UsecaseActorStatement)document.Statements[1]).Actors.Single();
		(customer.Id, customer.Label, customer.Stereotype).Should().Be(("Customer", new UsecaseText("A customer"), "Person"));
		customer.Metadata!.Select(p => (p.Key, p.Value, p.Flag)).Should().Equal([("type", "hollow", null), ("business", null, true)]);
		customer.Classes.Should().Equal(["ext"]);
		var boundary = (UsecaseBoundaryStatement)document.Statements[2];
		(boundary.Boundary.Id, boundary.Boundary.Label, boundary.Boundary.Square).Should().Be(("shop", new UsecaseText("Online shop"), true));
		boundary.Children.Cast<UsecaseNodeStatement>().Select(c => (c.Node.Id, c.Node.Label!.Text, c.Node.Square))
			.Should().Equal([("Checkout", "Place order", false), ("Archive", "Archive order", true)]);
		var json = (UsecaseJsonStatement)document.Statements[3];
		(json.Id, json.Json).Should().Be(("Data", "{\"total\": 29.95}"));
		((UsecaseNoteStatement)document.Statements[4]).Text.Should().Be(new UsecaseText("Validates the **cart**", Markdown: true));
		var association = ((UsecaseNodeStatement)document.Statements[5]).Relation!;
		(association.Id, association.Type, association.Arrow, association.Label, association.Length, association.Target.Id)
			.Should().Be(("starts", UsecaseRelationshipType.Association, UsecaseArrowType.SolidArrow, new UsecaseText("places"), 2, "Checkout"));
		var include = ((UsecaseNodeStatement)document.Statements[6]).Relation!;
		(include.Type, include.Target.Id, include.Target.Label).Should().Be((UsecaseRelationshipType.Include, (string?)null, new UsecaseText("Process payment")));
		((UsecaseClassDefStatement)document.Statements[7]).Styles.Should().Equal(["stroke:#333", "font-family:a,b"]);
		((UsecaseClassStatement)document.Statements[8]).Targets.Should().Equal(["Customer", "shop"]);
		((UsecaseStyleStatement)document.Statements[9]).Styles.Should().Equal(["fill:red"]);
		((UsecaseMetadataStatement)document.Statements[10]).Id.Should().Be("starts");
	}

	[VerifyTest]
	public void ResolvesTheDbAsUsecaseModelBuilderDoes()
	{
		var db = UsecaseModelBuilder.Build(Parse("""
			usecase-beta
			  B --> A
			  actor A
			  systemBoundary "Order system"
			    C
			  end
			  C -- "x" --o "Order system 2"
			  A <-- l --- C
			  json J @ {"a": [1, 2.50], "b": {}, "a": {"z": 1e3}}
			"""))!;

		db.Direction.Should().Be("LR");
		db.Actors.Select(a => (a.Id, a.Type)).Should().Equal([("A", "normal")]);
		db.UseCases.Select(u => (u.Id, u.ParentId)).Should().Equal([("B", null), ("C", "Order_system"), ("Order_system_2", null)]);
		db.Boundaries.Single().Members.Should().Equal(["C"]);
		db.Relationships.Select(r => (r.Id, r.Arrow, r.Label?.Text, r.Minlen))
			.Should().Equal([("edge-0", UsecaseArrowType.SolidArrow, null, 1), ("edge-1", UsecaseArrowType.CircleArrow, "x", 1), ("edge-2", UsecaseArrowType.BackArrow, "l", 2)]);
		db.JsonNodes.Single().Rows.Should().Equal([new UsecaseJson.Row("a.z", "1000"), new UsecaseJson.Row("b", "{}")]);
	}

	[VerifyTest]
	public void JsonRowsFlattenArraysObjectsAndRepeatedKeys() =>
		UsecaseJson.Rows("""{"k": [], "s": [1, "x", true, null], "n": [[1], {"m": false}], "d": {"r": 1, "e": {}, "r": [2]}, "z": null}""")
			.Should().Equal([
				new UsecaseJson.Row("k", "[]"),
				new UsecaseJson.Row("s", "1"),
				new UsecaseJson.Row("", "x"),
				new UsecaseJson.Row("", "true"),
				new UsecaseJson.Row("", "null"),
				new UsecaseJson.Row("n[0]", "1"),
				new UsecaseJson.Row("n[1].m", "false"),
				new UsecaseJson.Row("d.r", "2"),
				new UsecaseJson.Row("d.e", "{}"),
				new UsecaseJson.Row("z", "null"),
			]);

	[VerifyTest]
	[Row("usecase-beta\nactor A\nA --> B\n", true)]
	[Row("usecase-beta\nactor A:::c1, B\n", true)]
	[Row("usecase-beta\nactor A:::c1, \"B\"\n", false)]
	[Row("usecase-beta\nactor A@{ type: hollow,\n}\n", true)]
	[Row("usecase-beta\nactor A@{ type: hollow,\n\n}\n", false)]
	[Row("usecase-beta\nactor A@{ type: hollow\n\n}\n", true)]
	[Row("usecase-beta\nactor A@{ type: hollow\n\n\n}\n", false)]
	[Row("usecase-beta\nA\nA@{ business: true } --> B\n", false)]
	[Row("usecase-beta\nactor my-actor\n", false)]
	[Row("usecase-beta\nA -- my-label --> B\n", true)]
	[Row("usecase-beta\nA <-- l -- B\n", true)]
	[Row("usecase-beta\nA <--- l -- C\n", false)]
	[Row("usecase-beta\nclassDef c fill:#f9f;stroke:#333;\n", false)]
	[Row("usecase-beta\nA[x] <<  hello world >>\n", true)]
	[Row("usecase-beta\nA(\"x\") ..> : extend B\n", true)]
	[Row("usecase-beta\nactor A, B --> C\n", false)]
	[Row("usecase-beta\nA[\"x\"] @{ business: true }\n", false)]
	[Row("usecase-beta\nA@{ business: true }\n", false)]
	[Row("usecase-beta\nPackage --> B\n", false)]
	[Row("usecase-beta\nA --> B:::c\n", false)]
	[Row("usecase-beta\nA --> B[x]:::c\n", true)]
	[Row("usecase-beta\njson J @ {}\nnote for J x\n", false)]
	[Row("usecase-beta\nsystemBoundary S\n  A --> B\nend\n", false)]
	[Row("usecase-beta\njson J @ {\"a\": 1,}\n", false)]
	[Row("usecase-beta\nA -- \"a\" b --> B\n", false)]
	[Row("usecase-beta\nA x-- B\n", true)]
	[Row("usecase-beta\nactor Include\n", false)]
	[Row("usecase-beta\nA e1@--> B\ne1@{ animate: true }\n", true)]
	[Row("usecase-beta\nA e1@--> B\nA e1@--> C\n", false)]
	[Row("usecase-beta\n\"a b\" --> C\na_b\n", true)]
	[Row("usecase-beta\n\"a b\"\na_b\n", false)]
	[Row("usecase-beta\nactor A\nA --|> B\n", false)]
	[Row("usecase-beta\nactor A\nB\nA ..>:include B\n", false)]
	[Row("usecase-beta\nsystemBoundary S@{ type: package }:::c\n  actor A, B\n  C[\"c\"] <<s>>\nend\n", true)]
	[Row("usecase-beta\nA\nA@{ business: true }\nS@{ type: rect }\n", false)]
	[Row("usecase-beta\nactor A@{ type: awesome, business: true }\n", false)]
	[Row("usecase-beta\nactor A@{ icon: \"fa:user\", type: hollow }\n", false)]
	[Row("usecase-beta\naccTitle: Hello #quot;x#quot;\naccDescr {\n  multi\n  line\n}\nA\n", true)]
	[Row("usecase-beta\n%%{init: {\"theme\": \"dark\"}}%%\nA --> B\n%%\n", true)]
	[Row("usecase-beta\nA(\"label with (paren\")\n", true)]
	public void AcceptsAndRefusesAsMermaidJsDoes(string source, bool accepted) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().Be(accepted);

	[VerifyTest]
	public void KeepsTheEntityCodesOfTheSource()
	{
		var document = Parse("usecase-beta\naccTitle: Hello #quot;x#quot;\nA(\"a #35; b\")\n");

		document.AccessibilityTitle.Should().Be("Hello #quot;x#quot;");
		((UsecaseNodeStatement)document.Statements[0]).Node.Label!.Text.Should().Be("a #35; b");
	}

	private static UsecaseDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		return (UsecaseDocument)document!;
	}
}
