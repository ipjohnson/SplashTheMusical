using System.Xml.Linq;
using SplashTheMusical.Tests.Avro;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on an <c>.avsc</c> file as it is, and on a source with the keyword line.</summary>
public class StmRenderAvroTests
{
	[VerifyTest]
	public void AnAvscFileDrawsItsRootsFields()
	{
		var svg = Render(["order.avsc"], "order.avsc", AvroCorpus.File("order.avsc"));

		Texts(svg, "stm-level-title").Should().Equal(["shop.orders.Order"]);
		Texts(svg, "stm-level-name").Should().Contain("customer");
	}

	[VerifyTest]
	[Row("customer")]
	[Row("shop.people.Customer")]
	public void FocusOpensTheRecordOfAField(string focus)
	{
		var svg = Render(["ORDER.AVSC", "--focus", focus], "ORDER.AVSC", AvroCorpus.File("order.avsc"));

		Texts(svg, "stm-level-crumb").Should().Equal(["Order", "Customer"]);
	}

	[VerifyTest]
	public void AFileWithTheKeywordLineIsReadAsItIs() =>
		Texts(Render(["part.avsc"], "part.avsc", "avro\n{\"type\": \"fixed\", \"name\": \"Part\", \"size\": 2}"), "stm-level-title").Should().Equal(["Part"]);

	[VerifyTest]
	public void FormatWritesTheFileBackAndAProblemHasTheFilesLine()
	{
		var host = new MemoryHost { Files = { ["order.avsc"] = AvroCorpus.File("order.avsc"), ["broken.avsc"] = "{\n  \"type\": \"Order\"\n}\n" } };

		Commands.StmCommand.Run(["format", "order.avsc"], host).Should().Be(0);
		host.Stdout.ToString().Should().Be(AvroCorpus.File("order.avsc"));
		Commands.StmCommand.Run(["parse", "broken.avsc"], host).Should().Be(1);
		host.Stdout.ToString().Should().Contain("2:11: error: The type 'Order' is not defined before this use.");
	}

	[VerifyTest]
	public void AnimateReadsTheTypeAndMockupSaysWhatTheFileIs()
	{
		var host = new MemoryHost { Files = { ["walk.mmd"] = AvroCorpus.Source("drill.txt") } };

		Commands.StmCommand.Run(["animate", "--check", "walk.mmd"], host).Should().Be(0);
		Commands.StmCommand.Run(["mockup", "--check", "walk.mmd"], host).Should().Be(1);

		host.Stderr.ToString().Should().Contain("walk.mmd is the diagram type 'avro' and not a mockup.");
	}

	private static XDocument Render(string[] args, string file, string text)
	{
		var host = new MemoryHost { Files = { [file] = text } };

		var code = Commands.StmCommand.Run(["render", .. args], host);

		host.Stderr.ToString().Should().BeEmpty();
		code.Should().Be(0);
		return XDocument.Parse(host.Stdout.ToString());
	}

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}
