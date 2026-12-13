namespace SplashTheMusical.Conformance;

public class ElkSurveyTests
{
	private static readonly string[] Graph =
	[
		"layout\t1",
		"node\troot",
		"option\tnode\troot\t\telk.algorithm\telk.layered",
		"option\tnode\troot\t\telk.direction\tDOWN",
		"node\tg\troot",
		"option\tnode\tg\t\telk.algorithm\telk.box",
		"node\ta\tg\t10\t10",
		"node\tb\tg\t10\t10",
		"port\tbp\tb\t2\t2",
		"node\tc\troot\t10\t10",
		"node\td\troot\t10\t10",
		"node\te\troot\t10\t10",
		"label\tnode\tc\t0\tC\t5\t5",
		"edge\te1\troot\ta\tbp",
		"edge\te2\troot\tb\tc",
		"label\tedge\te2\t0\tlabel\t5\t5",
		"option\tedge-label\te2\t0\tedgeLabels.placement\tCENTER",
		"edge\te3\troot\tc\ta",
		"edge\te4\troot\tc\ta",
		"edge\te5\troot\td\td",
		"edge\te6\tg\ta\tb",
		"result",
		"place\troot\t\t0\t0\t0\t0",
	];

	[VerifyTest]
	[AllowNoChecks]
	public void WritesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(ElkSurvey.WriteVariable) is not { Length: > 0 })
		{
			return;
		}

		Directory.CreateDirectory(Path.GetDirectoryName(ElkSurvey.FilePath)!);
		File.WriteAllText(ElkSurvey.FilePath, ElkSurvey.Render(ElkSurvey.Read(CorpusCheck.CorpusRoot), CorpusCheck.PinnedMermaid()));
		Console.WriteLine($"wrote {ElkSurvey.FilePath}");
	}

	[VerifyTest]
	public void ShapeCountsEachFeatureOfAGraph()
	{
		var shape = ElkSurvey.Shape(ElkRecords.Parse(Graph, "inline"));

		shape.Nodes.Should().Be(6);
		shape.Edges.Should().Be(6);
		shape.Containers.Should().Be(1);
		shape.Depth.Should().Be(2);
		shape.Ports.Should().Be(1);
		shape.NodeLabels.Should().Be(1);
		shape.LabelledEdges.Should().Be(1);
		shape.SelfLoops.Should().Be(1);
		shape.ParallelEdges.Should().Be(2);
		shape.ReverseEdgePairs.Should().Be(0);
		shape.HasCycle.Should().BeTrue();
		shape.Components.Should().Be(3);
		shape.CrossHierarchyEdges.Should().Be(3);
		shape.ContainerEdges.Should().Be(0);
		shape.NestedEdges.Should().Be(1);
		shape.Hyperedges.Should().Be(0);
	}

	[VerifyTest]
	public void AnAcyclicGraphHasNoCycle()
	{
		var shape = ElkSurvey.Shape(ElkRecords.Parse(
			["layout\t1", "node\troot", "node\ta\troot", "node\tb\troot", "edge\te1\troot\ta\tb", "node\tc\troot", "edge\te2\troot\tb\tc", "edge\te3\troot\ta\tc", "result"],
			"inline"));

		shape.HasCycle.Should().BeFalse();
		shape.Components.Should().Be(1);
	}

	[VerifyTest]
	public void RenderCountsCasesPerAlgorithmOptionAndType()
	{
		var records = ElkRecords.Parse(Graph, "inline");
		var lines = ElkSurvey.Render(
			[new ElkSurveyCase("flowchart/a", "flowchart", records), new ElkSurveyCase("flowchart/b", "flowchart", records), new ElkSurveyCase("state/c", "state", records)],
			"12.3.0").Split('\n');

		lines.Should().Contain("| `elk.layered` | 3 | 0 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| `elk.box` | 0 | 3 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| root | `elk.direction` | `DOWN` | 3 | 3 | 2 | 1 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| Self loops | 3 | 100.0% | 3 edges | 2 | 1 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| Disconnected components | 3 | 100.0% |  | 2 | 1 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| 1 | `flowchart/a` | 6 | 6 | 1 | 2 | 3 | 1 |", $"{string.Join('\n', lines)}");
	}
}
