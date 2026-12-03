using CsCheck;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Generation;

public class SwimlaneGeneratorTests
{
	[Test]
	public void TheDocumentsAreSwimlanesWithEdgesAndLanesAndNoSelfLoops()
	{
		var documents = new List<FlowchartDocument>();
		SwimlaneGenerator.Document.Sample(d => { lock (documents) { documents.Add(d); } }, iter: 2_000);

		Verify(documents.All(d => d.DiagramType == "swimlane" && d.Keyword == "swimlane-beta"));
		Verify(!documents.Any(d => d.Edges.Exists(e => e.Start == e.End)));
		Verify(() => documents.Count(d => d.Edges.Count > 0) > 1_000);
		Verify(() => documents.Count(d => d.Subgraphs.Count > 0) > 1_000);
	}
}
