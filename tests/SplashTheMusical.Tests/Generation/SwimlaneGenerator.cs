using CsCheck;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random swimlane diagrams: the flowcharts of <see cref="FlowchartGenerator"/> under <c>swimlane-beta</c>, because
/// mermaid.js parses a swimlane with the flowchart's parser and db. They have no self loops: mermaid.js 12.3.0's
/// swimlane layout throws "Cannot read properties of undefined (reading 'filter')" on an edge from a node to itself.
/// </summary>
public static class SwimlaneGenerator
{
	public static Gen<FlowchartDocument> Document { get; } = FlowchartGenerator.WithKeywords([FlowchartDocument.SwimlaneKeyword], selfLoops: false);
}
