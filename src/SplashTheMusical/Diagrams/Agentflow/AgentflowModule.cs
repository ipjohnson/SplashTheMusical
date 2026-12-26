using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// The agentflow diagram of <c>packages/mermaid/src/diagrams/agentflow</c>: the detector
/// <c>/^\s*agentflow-beta\b/</c> of <c>afDetector.ts</c>, the parser of <see cref="AgentflowParser"/> and the writer
/// of <see cref="AgentflowWriter"/>. <see cref="AgentflowLayoutStep"/> lays it out with the engine
/// <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="FlowchartRenderer"/> draws it.
/// </summary>
public sealed class AgentflowModule : DiagramModule<AgentflowDocument, AgentflowLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static AgentflowModule Instance { get; } = new();

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => AgentflowStrict.Strip((AgentflowDocument)document, styler);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => AgentflowAnimation.Scope((AgentflowDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	/// <remarks>A node has the theme's <c>mainBkg</c> and <c>nodeBorder</c>, a flow its cluster colours, and an edge its path.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		FlowchartRenderer.TargetOf(((AgentflowLayout)layout).Root, ((AgentflowLayout)layout).Style, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		FlowchartRenderer.PlaceOf(((AgentflowLayout)layout).Root, element, 0, 0);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => AgentflowStyles.Rules(config);

	public override string DiagramType => "agentflow";

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("agentflow-beta", StringComparison.Ordinal)
		&& (text.Length == "agentflow-beta".Length || !FlowchartText.IsWordChar(text["agentflow-beta".Length]));

	protected override AgentflowDocument? AsDocument(MermaidDocument document) => document as AgentflowDocument;

	protected override AgentflowLayout? AsLayout(DiagramLayout layout) => layout as AgentflowLayout;

	public override AgentflowDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return AgentflowParser.Parse(source, context);
	}

	public override void Write(AgentflowDocument document, StringBuilder output) => AgentflowWriter.Write(document, output);

	/// <summary>
	/// <c>renderer.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the <c>layout</c>
	/// config. mermaid.js hands ELK an edge whose end names no node or flow, such as <c>connectors</c> or an edge's id,
	/// and ELK refuses it, so such a diagram draws nothing.
	/// </summary>
	/// <exception cref="MermaidParseException">An edge ends on an id that names no node or flow, or the layout refuses the graph.</exception>
	public override AgentflowLayout Layout(AgentflowDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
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

		return AgentflowLayoutStep.Run(document, context);
	}

	public override void Render(AgentflowDocument document, AgentflowLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		FlowchartRenderer.Render(layout.Root, layout.Title, EdgeLabelBackground.InLook(layout.Style, context, layout.Root), svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
	}
}
