using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// The architecture diagram of <c>packages/mermaid/src/diagrams/architecture</c>: the detector
/// <c>/^\s*architecture/</c> of <c>architectureDetector.ts</c>, the parser of <see cref="ArchitectureParser"/> and the
/// writer of <see cref="ArchitectureWriter"/>. The layout and the renderer draw nothing yet.
/// </summary>
public sealed class ArchitectureModule : DiagramModule<ArchitectureDocument, ArchitectureLayout>
{
	public override string DiagramType => "architecture";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("architecture", StringComparison.Ordinal);

	public override ArchitectureDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ArchitectureParser.Parse(source, context);
	}

	public override void Write(ArchitectureDocument document, StringBuilder output) => ArchitectureWriter.Write(document, output);

	public override ArchitectureLayout Layout(ArchitectureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		if (DuplicateElementId(document) is { } id)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, $"Can not create second element with ID `{id}`", 0, 0));
		}

		return new();
	}

	public override void Render(ArchitectureDocument document, ArchitectureLayout layout, SvgWriter svg, DiagramRenderContext context) { }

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

/// <summary>The layout of an architecture diagram. It has no parts yet.</summary>
public sealed class ArchitectureLayout() : DiagramLayout(0, 0);
