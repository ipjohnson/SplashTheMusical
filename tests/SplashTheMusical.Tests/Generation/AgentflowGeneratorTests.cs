using CsCheck;
using SplashTheMusical.Diagrams.Agentflow;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="AgentflowGenerator"/> reaches every edge operator, bracket shape, shape alias and kind of statement.</summary>
public class AgentflowGeneratorTests
{
	[VerifyTest]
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

		seen.ToList().Should().Contain("connector").And.Contain("metadata").And.Contain("global").And.Contain("flow").And.Contain("anonymous flow").And.Contain("nested flow").And.Contain("edge id").And.Contain("edge auto id").And.Contain("edge Sequence").And.Contain("edge Failure").And.Contain("edge Reference").And.Contain("node label Text").And.Contain("node label String").And.Contain("node label Markdown").And.Contain("shape square").And.Contain("shape round").And.Contain("shape circle").And.Contain("shape doublecircle").And.Contain("shape ellipse").And.Contain("shape stadium").And.Contain("shape subroutine").And.Contain("shape cylinder").And.Contain("shape diamond").And.Contain("shape hexagon").And.Contain("shape odd").And.Contain("shape trapezoid").And.Contain("shape inv_trapezoid").And.Contain("shape lean_right").And.Contain("shape lean_left").And.Contain("shape roundedRect").And.Contain("shape lean-right").And.Contain("shape lin-doc").And.Contain("shape rect").And.Contain("shape none");
	}
}
