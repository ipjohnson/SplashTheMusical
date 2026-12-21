using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// The architecture diagram of <c>packages/mermaid/src/diagrams/architecture</c>: the detector
/// <c>/^\s*architecture/</c> of <c>architectureDetector.ts</c>, the parser of <see cref="ArchitectureParser"/> and the
/// writer of <see cref="ArchitectureWriter"/>, the layout of <see cref="ArchitectureLayoutStep"/> with the port of
/// cytoscape-fcose, and the renderer of <see cref="ArchitectureRenderer"/>. It animates as a flowchart does, on the
/// elements <see cref="ArchitectureAnimation"/> names.
/// </summary>
public sealed class ArchitectureModule : DiagramModule<ArchitectureDocument, ArchitectureLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static ArchitectureModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => ArchitectureAnimation.Scope((ArchitectureDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		ArchitectureAnimation.Target((ArchitectureLayout)layout, context.Config, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => ArchitectureAnimation.Place((ArchitectureLayout)layout, element);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => ArchitectureStyles.Rules(config);

	public override string DiagramType => "architecture";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("architecture", StringComparison.Ordinal);

	protected override ArchitectureDocument? AsDocument(MermaidDocument document) => document as ArchitectureDocument;

	protected override ArchitectureLayout? AsLayout(DiagramLayout layout) => layout as ArchitectureLayout;

	public override ArchitectureDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ArchitectureParser.Parse(source, context);
	}

	public override void Write(ArchitectureDocument document, StringBuilder output) => ArchitectureWriter.Write(document, output);

	public override ArchitectureLayout Layout(ArchitectureDocument document, DiagramRenderContext context) => ArchitectureLayoutStep.Run(document, context);

	public override void Render(ArchitectureDocument document, ArchitectureLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		ArchitectureRenderer.Render(layout, svg, context);
	}

	/// <summary>
	/// The first id cytoscape refuses as <c>architectureRenderer.ts</c> adds the groups, services, junctions and edges, or
	/// <c>null</c>. An edge's id is <c>lhsId-rhsId</c>, so two edges between the same ends in the same order, or an edge
	/// whose id is a node's, stop the render.
	/// </summary>
	internal static string? DuplicateElementId(ArchitectureDocument document)
	{
		if (document.Edges.Count == 0)
		{
			return null;
		}

		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in document.Groups)
		{
			ids.Add(group.Id);
		}

		foreach (var service in document.Services)
		{
			ids.Add(service.Id);
		}

		foreach (var junction in document.Junctions)
		{
			ids.Add(junction.Id);
		}

		foreach (var edge in document.Edges)
		{
			var id = edge.LhsId + "-" + edge.RhsId;
			if (!ids.Add(id))
			{
				return id;
			}
		}

		return null;
	}
}
