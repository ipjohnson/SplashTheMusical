using AwesomeAssertions;
using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary><see cref="UsecaseWriter"/>'s canonical form, and <see cref="UsecaseBuilder"/>.</summary>
public class UsecaseWriterTests
{
	[Test]
	public void WritesOneCanonicalForm()
	{
		const string Source = """
			usecase-beta
			  accTitle: Ordering
			  direction TD
			  actor Customer("A customer")@{ "type": hollow, business: true } <<Person>>:::ext
			  systemBoundary shop["Online shop"]@{type:package}
			    Checkout('say "hi"')
			    actor Clerk, Bot
			  end
			  json Data@{"total": 29.95}
			  note for Checkout "`Validates the **cart**`"
			  Customer starts@-- places ---> Checkout
			  Checkout ..> : INCLUDE "Process payment"
			  Checkout o-- x -- Archive[`x]
			  Bot <--- Clerk
			  classDef sys, data stroke:#333, font-family:a\,b
			  class Customer, shop ext
			  style Checkout fill:red
			  "Process payment"@{ business: false }
			""";

		Write(Parse(Source)).Should().Be("""
			usecase-beta
			accTitle: Ordering
			direction TD
			actor Customer("A customer")@{ type: hollow, business: true } <<Person >>:::ext
			systemBoundary shop["Online shop"]@{ type: package }
			  Checkout('say "hi"')
			  actor Clerk, Bot
			end
			json Data @ {"total": 29.95}
			note for Checkout "`Validates the **cart**`"
			Customer starts@ -- "places" ---> Checkout
			Checkout ..>:include "Process payment"
			Checkout o-- "x" -- Archive['`x']
			Bot <--- Clerk
			classDef sys, data stroke:#333, font-family:a\,b
			class Customer, shop ext
			style Checkout fill:red
			"Process payment"@{ business: false }

			""".ReplaceLineEndings("\n"));
	}

	[Test]
	public void QuotesAMetadataWordTheLexerDoesNotReadAsAnIdentifier()
	{
		var document = Parse("usecase-beta\nactor A\nA@{ icon: \"true\" }\nB@{ business: true }\nB\nactor C@{ \"icon\": 'fa:x', type: normal }\n");

		Write(document).Should().Be("usecase-beta\nactor A\nA@{ icon: \"true\" }\nB@{ business: true }\nB\nactor C@{ icon: \"fa:x\", type: normal }\n");
	}

	[Test]
	public void BuildsTheCommonCase()
	{
		var document = new UsecaseBuilder(UsecaseDirection.LR)
			.Actor("Customer")
			.Boundary("Shop", "Online shop", b => b.UseCase("Checkout", "Place order").UseCase("Pay", "Pay", rectangle: true))
			.Association("Customer", "Checkout", "buys")
			.Build();

		Write(document).Should().Be("""
			usecase-beta
			direction LR
			actor Customer
			systemBoundary Shop("Online shop")
			  Checkout("Place order")
			  Pay["Pay"]
			end
			Customer -- "buys" --> Checkout

			""".ReplaceLineEndings("\n"));
		Mermaid.Default.TryParse(Write(document), out _, out _).Should().BeTrue();
	}

	private static string Write(UsecaseDocument document) => Mermaid.Default.Write(document);

	private static UsecaseDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		return (UsecaseDocument)document!;
	}
}
