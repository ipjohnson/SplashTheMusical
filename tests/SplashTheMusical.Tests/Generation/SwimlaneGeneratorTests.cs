using CsCheck;
using SplashTheMusical.Diagrams.Flowchart;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Generation;

public class SwimlaneGeneratorTests
{
	[Test]
	public void TheDocumentsAreSwimlanesWithEdgesAndLanesAndNoSelfLoops()
	{
		var documents = new List<FlowchartDocument>();
		SwimlaneGenerator.Document.Sample(d => { lock (documents) { documents.Add(d); } }, iter: 2_000);

		documents.All(d => d.DiagramType == "swimlane" && d.Keyword == "swimlane-beta").Should().BeTrue();
		documents.Any(d => d.Edges.Exists(e => e.Start == e.End)).Should().BeFalse();
		documents.Count(d => d.Edges.Count > 0).Should().BeGreaterThan(1_000);
		documents.Count(d => d.Subgraphs.Count > 0).Should().BeGreaterThan(1_000);
	}
}
