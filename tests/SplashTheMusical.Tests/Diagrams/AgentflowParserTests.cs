using AwesomeAssertions;
using SplashTheMusical.Diagrams.Agentflow;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>agentflow.jison</c> and <c>agentflowDb.ts</c> at mermaid 12.3.0.</summary>
public class AgentflowParserTests
{
	[Test]
	[Arguments("agentflow-beta\n  a --> b\n")]
	[Arguments("agentflow-beta LR\n  a -.- b\n")]
	[Arguments("agentflow-beta TB %% comment\n  a --x b\n")]
	[Arguments("%% before\nagentflow-beta\n  a -- label --> b\n")]
	[Arguments("agentflow-beta\n  a[\"A\"]@{ shape: task }   \n  b\n")]
	[Arguments("agentflow-beta\n  a[\"A\"]\n  a@{\n    shape: \"tool\",\n    owner: \"ops\",\n  }\n")]
	[Arguments("agentflow-beta\n  flow f[\"F\"]\n    a\n  end\n")]
	[Arguments("agentflow-beta\n  global\n    a\n  end\n")]
	[Arguments("agentflow-beta\n  connector db[\"Store\"]\n  a --> db\n")]
	[Arguments("agentflow-beta\n  a[\"A %% not a comment\"] %% a comment\n")]
	[Arguments("agentflow-beta\n  a[A %% a comment\n  ]\n")]
	[Arguments("agentflow-beta\n  a e1@--> b\n  e1@{ instruction: \"x\" }\n")]
	[Arguments("agentflow-beta\n  a((A)) --> b(-B-)\n")]
	public void AcceptsWhatMermaidJsAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	[Arguments("agentflow-beta\n  a -->|x|  b\n")]
	[Arguments("agentflow-beta\n  a ==> b\n")]
	[Arguments("agentflow-beta\n  a --o b\n")]
	[Arguments("agentflow-beta\n  a -.-> b\n")]
	[Arguments("agentflow-beta\n  a@{ shape: rounded } ;\n")]
	[Arguments("agentflow-beta\n  a[\"A\"]\n  a@{\n    shape: tool,\n  }\n")]
	[Arguments("agentflow-beta\n  a@{ shape: Rounded }\n")]
	[Arguments("agentflow-beta\n  a@{ shape: 123 }\n")]
	[Arguments("agentflow-beta\n  a@{ shape: notashape }\n")]
	[Arguments("agentflow-beta\n  a@{ x: *, y: 1 }\n")]
	[Arguments("agentflow-beta\n  flow f\n    a\n")]
	[Arguments("agentflow-beta\n  class  a b\n")]
	[Arguments("agentflow-beta\n  input --> call\n")]
	[Arguments("agentflow-beta\n  subgraph s\n  end\n")]
	public void RefusesWhatMermaidJsRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[Test]
	public void RefusesAnEdgeToAnIdWithoutANodeWhenItDraws()
	{
		Mermaid.Default.TryParse("agentflow-beta\n  connectors[\"group\"]\n  connectors --> b\n", out var document, out _).Should().BeTrue();

		var render = () => Mermaid.Default.RenderSvg(document!);

		render.Should().Throw<MermaidParseException>().WithMessage("*Referenced shape does not exist: connectors*");
	}

	[Test]
	public void ReadsTheModelOfTheDb()
	{
		var document = Parse(
			"agentflow-beta LR\n  connector db[\"Store\"]\n  flow f[\"Review\"]\n    a[\"Gather\"]@{ shape: input } --> b{Clean?}\n    direction TD\n  end\n  b --x|no| a\n  a -..- db\n  linkStyle 0 stroke:red\n");

		document.Direction.Should().Be("LR");
		document.Nodes.Select(n => (n.Id, n.Label, n.LabelType, n.Shape, n.IsConnector)).Should().Equal(
			("db", "Store", AgentflowLabelType.Text, null, true),
			("a", "Gather", AgentflowLabelType.String, "lean-right", false),
			("b", "Clean?", AgentflowLabelType.Text, "diamond", false));
		document.Nodes[1].Metadata!["shape"]!.String.Should().Be("input");
		document.Flows.Should().ContainSingle();
		document.Flows[0].Nodes.Should().Equal("b", "a");
		document.Flows[0].Direction.Should().Be("TD");
		document.Edges.Select(e => (e.Id, e.Kind, e.Length, e.Label)).Should().Equal(
			("L_a_b_0", AgentflowEdgeKind.Sequence, 1, ""),
			("L_b_a_0", AgentflowEdgeKind.Failure, 1, "no"),
			("L_a_db_0", AgentflowEdgeKind.Reference, 2, ""));
		document.Edges[0].Styles.Should().Equal("stroke:red", "fill:none");
	}

	[Test]
	public void TakesTheIdsOfAGlobalBlockOutOfEveryFlow()
	{
		var document = Parse("agentflow-beta\n  flow f\n    a --> b\n  end\n  global\n    b\n  end\n");

		document.Flows[0].Nodes.Should().Equal("a");
		document.GlobalNodes.Should().Equal("b");
	}

	[Test]
	public void NamesAFlowWithoutAnIdAfterItsCount()
	{
		var document = Parse("agentflow-beta\n  flow\n    a\n  end\n");

		document.Flows[0].Id.Should().Be("subGraph0");
		document.Flows[0].LabelType.Should().Be(AgentflowLabelType.Markdown);
	}

	[Test]
	public void ReadsAMultiLineBlockAgainWithoutItsTrailingCommas()
	{
		var document = Parse("agentflow-beta\n  a@{\n    shape: \"decision\",\n    owner: \"x, y\",\n  }\n");

		document.Nodes[0].Shape.Should().Be("diamond");
		document.Nodes[0].Metadata!["owner"]!.String.Should().Be("x, y");
	}

	[Test]
	public void GivesAConnectorTheNodeOfItsIdsPlace()
	{
		var document = Parse("agentflow-beta\n  a[\"A\"]\n  b\n  connector a\n");

		document.Nodes.Select(n => (n.Id, n.Label, n.IsConnector)).Should().Equal(("a", "a", true), ("b", "b", false));
	}

	private static AgentflowDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue($"{string.Join('\n', diagnostics.Select(d => d.Message))}");
		return (AgentflowDocument)document!;
	}
}
