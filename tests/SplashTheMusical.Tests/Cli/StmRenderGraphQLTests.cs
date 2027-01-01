using System.Xml.Linq;
using SplashTheMusical.Tests.GraphQL;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on a <c>.graphql</c> file as it is, and on a source with the keyword line.</summary>
public class StmRenderGraphQLTests
{
	[VerifyTest]
	[Row("shop.graphql")]
	[Row("shop.graphqls")]
	[Row("SHOP.GQL")]
	public void AFileOfEachEndingDrawsItsOperations(string file)
	{
		var svg = Render([file], file, GraphQLCorpus.File("shop.graphql"));

		Texts(svg, "stm-level-name").Take(3).Should().Equal(["Query", "Mutation", "Subscription"]);
	}

	[VerifyTest]
	public void FocusOnAFieldShowsItsArgumentsAndARowThatOpensItsType()
	{
		var svg = Render(["shop.graphql", "--focus", "Query > order"], "shop.graphql", GraphQLCorpus.File("shop.graphql"));

		Texts(svg, "stm-level-crumb").Should().Equal(["Schema", "Query", "order"]);
		Texts(svg, "stm-level-name").Should().Equal(["id", "returns"]);
		Texts(svg, "stm-level-type").Should().Equal(["ID!", "Order"]);
		Texts(svg, "stm-level-opens").Should().HaveCount(1);
	}

	[VerifyTest]
	public void AFileWithTheKeywordLineIsReadAsItIs() =>
		Texts(Render(["day.graphql"], "day.graphql", "graphql\nscalar Day"), "stm-level-name").Should().Equal(["Day"]);

	[VerifyTest]
	public void FormatWritesTheFileBackAndAProblemHasTheFilesLine()
	{
		var host = new MemoryHost
		{
			Files =
			{
				["shop.graphql"] = GraphQLCorpus.File("shop.graphql"),
				["broken.graphql"] = "type Query {\n  order Order\n}\n",
				["split.graphql"] = "type Query {\n  order: Order\n}\n",
			},
		};

		Commands.StmCommand.Run(["format", "shop.graphql"], host).Should().Be(0);
		host.Stdout.ToString().Should().Be(GraphQLCorpus.File("shop.graphql"));
		Commands.StmCommand.Run(["parse", "broken.graphql"], host).Should().Be(1);
		host.Stdout.ToString().Should().Contain("2:9: error: ");
		Commands.StmCommand.Run(["parse", "split.graphql"], host).Should().Be(0);
		host.Stdout.ToString().Should().Contain("2:10: warning: The type 'Order' is not defined in this source");
	}

	[VerifyTest]
	public void AnimateReadsTheTypeAndMockupSaysWhatTheFileIs()
	{
		var host = new MemoryHost { Files = { ["walk.mmd"] = GraphQLCorpus.Source("drill.txt") } };

		Commands.StmCommand.Run(["animate", "--check", "walk.mmd"], host).Should().Be(0);
		Commands.StmCommand.Run(["mockup", "--check", "walk.mmd"], host).Should().Be(1);

		host.Stderr.ToString().Should().Contain("walk.mmd is the diagram type 'graphql' and not a mockup.");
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
