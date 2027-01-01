using System.Xml.Linq;
using SplashTheMusical.Tests.Protobuf;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on a <c>.proto</c> file as it is, and on a source with the keyword line.</summary>
public class StmRenderProtobufTests
{
	[VerifyTest]
	[Row("orders.proto")]
	[Row("ORDERS.PROTO")]
	public void AFileDrawsItsServicesAndMessages(string file)
	{
		var svg = Render([file], file, ProtobufCorpus.File("orders.proto"));

		Texts(svg, "stm-level-title").Should().Equal(["shop.orders.v1"]);
		Texts(svg, "stm-level-name").Take(3).Should().Equal(["OrderService", "Order", "Line"]);
	}

	[VerifyTest]
	public void AServiceShowsEachRpcWithItsRequestAndResponseAndMarksAStream()
	{
		var svg = Render(["orders.proto", "--focus", "OrderService"], "orders.proto", ProtobufCorpus.File("orders.proto"));

		var rows = svg.Descendants().Where(e => HasClass(e, "stm-level-row")).ToList();
		rows.Select(r => string.Join('|', r.Descendants().Where(e => e.Name.LocalName == "text").Select(e => e.Value))).Should().Equal([
			"Place|PlaceRequest · Places an order.|Order|›",
			"Watch|WatchRequest · Sends each change|stream|Order|›",
			"Upload|stream|Line|Summary|›",
			"Chat|stream|Note|stream|Note|›"]);
	}

	[VerifyTest]
	[Row("OrderService > Watch > response")]
	[Row("OrderService > Watch > Order")]
	[Row("Order")]
	public void FocusOpensAMessage(string focus)
	{
		var svg = Render(["orders.proto", "--focus", focus], "orders.proto", ProtobufCorpus.File("orders.proto"));

		Texts(svg, "stm-level-title").Should().Equal(["Order"]);
		Texts(svg, "stm-level-number").Should().Equal(["1", "2", "3", "4", "16", "5", "6"]);
	}

	[VerifyTest]
	public void AFileWithTheKeywordLineIsReadAsItIs() =>
		Texts(Render(["day.proto"], "day.proto", "protobuf\nmessage Day {}"), "stm-level-name").Should().Equal(["Day"]);

	[VerifyTest]
	public void FormatWritesTheFileBackAndAProblemHasTheFilesLine()
	{
		var host = new MemoryHost
		{
			Files =
			{
				["orders.proto"] = ProtobufCorpus.File("orders.proto"),
				["broken.proto"] = "message Order {\n  string id;\n}\n",
			},
		};

		Commands.StmCommand.Run(["format", "orders.proto"], host).Should().Be(0);
		host.Stdout.ToString().Should().Be(ProtobufCorpus.File("orders.proto"));
		Commands.StmCommand.Run(["parse", "broken.proto"], host).Should().Be(1);
		host.Stdout.ToString().Should().Contain("2:12: error: ");
	}

	[VerifyTest]
	public void AnimateReadsTheTypeAndMockupSaysWhatTheFileIs()
	{
		var host = new MemoryHost { Files = { ["walk.mmd"] = ProtobufCorpus.Source("drill.txt") } };

		Commands.StmCommand.Run(["animate", "--check", "walk.mmd"], host).Should().Be(0);
		Commands.StmCommand.Run(["mockup", "--check", "walk.mmd"], host).Should().Be(1);

		host.Stderr.ToString().Should().Contain("walk.mmd is the diagram type 'protobuf' and not a mockup.");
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
		[.. svg.Descendants().Where(e => HasClass(e, className)).Select(e => e.Value)];

	private static bool HasClass(XElement element, string className) => ((string?)element.Attribute("class") ?? "").Split(' ').Contains(className);
}
