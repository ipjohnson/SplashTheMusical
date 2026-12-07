using System.Text;
using AwesomeAssertions;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class AgentflowWriterTests
{
	[Test]
	public void WritesTheBuildersDiagram()
	{
		var document = new AgentflowBuilder()
			.Direction("LR")
			.Connector("db", "Store")
			.Node("a", "Gather", "input")
			.Node("b", "Clean?", "decision")
			.Flow("f", "Review", "a", "b")
			.Edge("a", "b")
			.Edge("b", "a", AgentflowEdgeKind.Failure, "no")
			.Edge("a", "db", AgentflowEdgeKind.Reference)
			.Build();

		Written(document).Split('\n').Should().Equal(
			"agentflow-beta LR",
			"  connector db[\"Store\"]",
			"  a[\"Gather\"]@{ \"shape\": \"input\" }",
			"  b[\"Clean?\"]@{ \"shape\": \"decision\" }",
			"  flow f[\"Review\"]",
			"    a",
			"    b",
			"  end",
			"  a --> b",
			"  b --x|\"no\"| a",
			"  a -.- db",
			"");
		RoundTripPropertyTests.AssertRoundTrips(document);
	}

	[Test]
	[Arguments("agentflow-beta\n  a[\"A\"]@{ shape: task }\n")]
	[Arguments("agentflow-beta\n  a@{ shape: tool }\n  a[\"A\"]\n")]
	[Arguments("agentflow-beta\n  a@{ shape: tool, label: \"L\" }\n")]
	[Arguments("agentflow-beta\n  flow outer[\"O\"]\n    flow inner\n      a\n    end\n    b\n  end\n")]
	[Arguments("agentflow-beta\n  flow\n    a\n  end\n  flow\n  end\n")]
	[Arguments("agentflow-beta\n  a e1@--> b\n  e1@{ curve: basis }\n  linkStyle 0 interpolate linear\n")]
	[Arguments("agentflow-beta\n  a --> b\n  click a href \"https://example.com\" \"tip\" _blank\n  class b hot\n  style a fill:#fff\n")]
	public void WritesTextThatReadsBackAsTheSameDiagram(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out _).Should().BeTrue();

		RoundTripPropertyTests.AssertRoundTrips(document!);
	}

	private static string Written(AgentflowDocument document)
	{
		var output = new StringBuilder();
		AgentflowWriter.Write(document, output);
		return output.ToString();
	}
}
