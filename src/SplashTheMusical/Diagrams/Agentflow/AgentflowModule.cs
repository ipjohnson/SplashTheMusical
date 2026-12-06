using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// The agentflow diagram of <c>packages/mermaid/src/diagrams/agentflow</c>: the detector
/// <c>/^\s*agentflow-beta\b/</c> of <c>afDetector.ts</c>, the parser of <see cref="AgentflowParser"/> and the writer
/// of <see cref="AgentflowWriter"/>. It does not draw yet, so its layout and its renderer throw
/// <see cref="NotSupportedException"/>.
/// </summary>
public sealed class AgentflowModule : DiagramModule<AgentflowDocument, AgentflowLayout>
{
	public override string DiagramType => "agentflow";

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("agentflow-beta", StringComparison.Ordinal)
		&& (text.Length == "agentflow-beta".Length || !FlowchartText.IsWordChar(text["agentflow-beta".Length]));

	public override AgentflowDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return AgentflowParser.Parse(source, context);
	}

	public override void Write(AgentflowDocument document, StringBuilder output) => AgentflowWriter.Write(document, output);

	/// <summary>
	/// The layout. mermaid.js hands ELK an edge whose end names no node or flow, such as <c>connectors</c> or an edge's
	/// id, and ELK refuses it, so such a diagram draws nothing.
	/// </summary>
	/// <exception cref="MermaidParseException">An edge ends on an id that names no node or flow.</exception>
	public override AgentflowLayout Layout(AgentflowDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in document.Nodes)
		{
			_ = ids.Add(node.Id);
		}

		foreach (var flow in document.Flows)
		{
			_ = ids.Add(flow.Id);
		}

		foreach (var edge in document.Edges)
		{
			var missing = !ids.Contains(edge.Start) ? edge.Start : !ids.Contains(edge.End) ? edge.End : null;
			if (missing is not null)
			{
				throw new MermaidParseException(new MermaidDiagnostic(
					DiagnosticSeverity.Error,
					$"org.eclipse.elk.graph.json.JsonImportException: Referenced shape does not exist: {missing}",
					0,
					0));
			}
		}

		throw new DiagramNotDrawnException(DiagramType);
	}

	public override void Render(AgentflowDocument document, AgentflowLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
}

/// <summary>The layout of an agentflow diagram. It has no parts yet.</summary>
public sealed class AgentflowLayout() : DiagramLayout(0, 0);
