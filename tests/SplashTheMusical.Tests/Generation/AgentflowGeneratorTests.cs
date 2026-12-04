using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Agentflow;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="AgentflowGenerator"/> reaches every edge operator, bracket shape, shape alias and kind of statement.</summary>
public class AgentflowGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		AgentflowGenerator.Document.Sample(
			document =>
			{
				lock (seen)
				{
					foreach (var node in document.Nodes)
					{
						_ = seen.Add(node.IsConnector ? "connector" : "shape " + (node.Shape ?? "none"));
						_ = seen.Add("node label " + node.LabelType);
						if (node.Metadata is not null)
						{
							_ = seen.Add("metadata");
						}
					}

					foreach (var edge in document.Edges)
					{
						_ = seen.Add("edge " + edge.Kind);
						_ = seen.Add(edge.IsUserDefinedId ? "edge id" : "edge auto id");
					}

					foreach (var flow in document.Flows)
					{
						_ = seen.Add(flow.Id.StartsWith("subGraph", StringComparison.Ordinal) ? "anonymous flow" : "flow");
						if (flow.Nodes.Any(member => document.Flows.Any(f => f.Id == member)))
						{
							_ = seen.Add("nested flow");
						}
					}

					if (document.GlobalNodes.Count > 0)
					{
						_ = seen.Add("global");
					}
				}
			},
			iter: 3_000);

		seen.Should().Contain(
		[
			"connector", "metadata", "global", "flow", "anonymous flow", "nested flow", "edge id", "edge auto id",
			"edge Sequence", "edge Failure", "edge Reference", "node label Text", "node label String", "node label Markdown",
			"shape square", "shape round", "shape circle", "shape doublecircle", "shape ellipse", "shape stadium", "shape subroutine",
			"shape cylinder", "shape diamond", "shape hexagon", "shape odd", "shape trapezoid", "shape inv_trapezoid",
			"shape lean_right", "shape lean_left", "shape roundedRect", "shape lean-right", "shape lin-doc", "shape rect", "shape none",
		]);
	}
}
