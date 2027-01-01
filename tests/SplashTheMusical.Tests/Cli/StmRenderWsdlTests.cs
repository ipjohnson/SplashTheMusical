using System.Xml.Linq;
using SplashTheMusical.Tests.Wsdl;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on a <c>.wsdl</c> file as it is, and on a source with the keyword line.</summary>
public class StmRenderWsdlTests
{
	[VerifyTest]
	[Row("orders.wsdl")]
	[Row("ORDERS.WSDL")]
	public void AFileDrawsItsServices(string file)
	{
		var svg = Render([file], file, WsdlCorpus.File("orders.wsdl"));

		Texts(svg, "stm-level-title").Should().Equal(["Orders"]);
		Texts(svg, "stm-level-name").Should().Equal(["OrderService", "XML Schema"]);
	}

	[VerifyTest]
	public void AServiceOpensToAnOperationItsMessageAndTheFieldsOfItsElement()
	{
		List<string> Names(string focus) => Texts(Render(["orders.wsdl", "--focus", focus], "orders.wsdl", WsdlCorpus.File("orders.wsdl")), "stm-level-name");

		Names("OrderService").Should().Equal(["OrdersPort", "OrdersPort12", "OrdersGetPort"]);
		Names("OrderService > OrdersPort").Should().Equal(["address", "binding", "PlaceOrder", "CancelOrder"]);
		Names("OrderService > OrdersPort > PlaceOrder").Should().Equal(["input", "output", "fault SoldOut", "soapAction"]);
		Names("OrderService > OrdersPort > PlaceOrder > input").Should().Equal(["body"]);
		Names("OrderService > OrdersPort > PlaceOrder > input > body").Should().Equal(["@currency", "customer", "line"]);
	}

	[VerifyTest]
	public void AFileWithTheKeywordLineIsReadAsItIs() =>
		Texts(Render(["day.wsdl"], "day.wsdl", "wsdl\n<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\"><portType name=\"Day\"/></definitions>"), "stm-level-name").Should().Equal(["Day"]);

	[VerifyTest]
	public void FormatWritesTheFileBackAndAProblemHasTheFilesLine()
	{
		var host = new MemoryHost
		{
			Files =
			{
				["orders.wsdl"] = WsdlCorpus.File("orders.wsdl"),
				["broken.wsdl"] = "<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\">\n  <message/>\n</definitions>\n",
				["new.wsdl"] = "<description xmlns=\"http://www.w3.org/ns/wsdl\"/>\n",
			},
		};

		Commands.StmCommand.Run(["format", "orders.wsdl"], host).Should().Be(0);
		host.Stdout.ToString().Should().Be(WsdlCorpus.File("orders.wsdl"));
		Commands.StmCommand.Run(["parse", "broken.wsdl"], host).Should().Be(1);
		host.Stdout.ToString().Should().Contain("2:3: error: ");
		Commands.StmCommand.Run(["parse", "new.wsdl"], host).Should().Be(1);
		host.Stdout.ToString().Should().Contain("1:1: error: This is a WSDL 2.0 document, and STM reads WSDL 1.1");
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
