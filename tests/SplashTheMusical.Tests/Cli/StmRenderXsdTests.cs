using System.Xml.Linq;
using SplashTheMusical.Tests.Xsd;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on an <c>.xsd</c> file as it is, and on a source with the keyword line.</summary>
public class StmRenderXsdTests
{
	[VerifyTest]
	[Row("order.xsd")]
	[Row("ORDER.XSD")]
	public void AFileDrawsItsElementsAndTypes(string file)
	{
		var svg = Render([file], file, XsdCorpus.File("orders.xsd"));

		Texts(svg, "stm-level-title").Should().Equal(["XML Schema"]);
		Texts(svg, "stm-level-name").Take(4).Should().Equal(["order", "payment", "card", "Order"]);
	}

	[VerifyTest]
	[Row("order")]
	[Row("Order")]
	public void AnElementShowsItsChildrenWithHowOftenEachOccurs(string focus)
	{
		var svg = Render(["order.xsd", "--focus", focus, "--config", "all.json"], "order.xsd", XsdCorpus.File("orders.xsd"));

		Lines(svg).Should().Equal([
			"@id|*|xs:ID",
			"@state|open|sent|= open|xs:token|›",
			"attributeGroup shop:Audit|@by, @at|›",
			"any attribute|##other · skip",
			"1|customer|shop:Party|›",
			"0..1|note|xs:string|null",
			"1..*|line|shop:Line|›",
			"0..3|choice|one of these each time",
			"1|shop:payment|substitutes: card|abstract|shop:Payment",
			"1|voucher|xs:string|›",
			"1|group shop:Dates|placed, sent|›",
			"0..*|any element|##other · lax"]);
	}

	[VerifyTest]
	public void AnExtendedTypeShowsTheFieldsOfItsBaseUnderItsNameAndThenItsOwn()
	{
		var svg = Render(["order.xsd", "--focus", "GiftLine"], "order.xsd", XsdCorpus.File("orders.xsd"));

		Lines(svg).Should().Equal([
			"extends shop:Line|›",
			"@no|*|xs:positiveInteger",
			"1|sku|shop:Sku|›",
			"1|price|shop:Money|›",
			"@wrapped|always true|xs:boolean",
			"1|greeting|= Enjoy|xs:string"]);
		svg.Descendants().Count(e => HasClass(e, "stm-level-nesting")).Should().Be(3);
	}

	[VerifyTest]
	public void AFileWithTheKeywordLineIsReadAsItIs() =>
		Texts(Render(["day.xsd"], "day.xsd", "xsd\n<schema xmlns=\"http://www.w3.org/2001/XMLSchema\"><element name=\"day\"/></schema>"), "stm-level-name").Should().Equal(["day"]);

	[VerifyTest]
	public void FormatWritesTheFileBackAndAProblemHasTheFilesLine()
	{
		var host = new MemoryHost
		{
			Files =
			{
				["order.xsd"] = XsdCorpus.File("orders.xsd"),
				["broken.xsd"] = "<schema xmlns=\"http://www.w3.org/2001/XMLSchema\">\n  <element/>\n</schema>\n",
			},
		};

		Commands.StmCommand.Run(["format", "order.xsd"], host).Should().Be(0);
		host.Stdout.ToString().Should().Be(XsdCorpus.File("orders.xsd"));
		Commands.StmCommand.Run(["parse", "broken.xsd"], host).Should().Be(1);
		host.Stdout.ToString().Should().Contain("2:3: error: ");
	}

	[VerifyTest]
	public void AnimateReadsTheTypeAndMockupSaysWhatTheFileIs()
	{
		var host = new MemoryHost { Files = { ["walk.mmd"] = XsdCorpus.Source("drill.txt") } };

		Commands.StmCommand.Run(["animate", "--check", "walk.mmd"], host).Should().Be(0);
		Commands.StmCommand.Run(["mockup", "--check", "walk.mmd"], host).Should().Be(1);

		host.Stderr.ToString().Should().Contain("walk.mmd is the diagram type 'xsd' and not a mockup.");
	}

	/// <summary>The texts of each row, in the order they are drawn.</summary>
	private static List<string> Lines(XDocument svg) =>
		[.. svg.Descendants().Where(e => HasClass(e, "stm-level-row")).Select(r => string.Join('|', r.Descendants().Where(e => e.Name.LocalName == "text").Select(e => e.Value)))];

	private static XDocument Render(string[] args, string file, string text)
	{
		var host = new MemoryHost { Files = { [file] = text, ["all.json"] = "{\"xsd\": {\"rows\": 12}}" } };

		var code = Commands.StmCommand.Run(["render", .. args], host);

		host.Stderr.ToString().Should().BeEmpty();
		code.Should().Be(0);
		return XDocument.Parse(host.Stdout.ToString());
	}

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => HasClass(e, className)).Select(e => e.Value)];

	private static bool HasClass(XElement element, string className) => ((string?)element.Attribute("class") ?? "").Split(' ').Contains(className);
}
