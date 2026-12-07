using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The git graph of <c>packages/mermaid/src/diagrams/git</c>: the detector <c>/^\s*gitGraph/</c> of
/// <c>gitGraphDetector.ts</c>, the parser of <see cref="GitParser"/> and the writer of <see cref="GitWriter"/>, the
/// layout of <see cref="GitLayoutStep"/> and the renderer of <see cref="GitRenderer"/>, which port
/// <c>gitGraphRenderer.ts</c>, and the styles of <see cref="GitStyles"/>.
/// </summary>
public sealed class GitModule : DiagramModule<GitDocument, GitLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => GitStyles.Rules(config);

	public override string DiagramType => "gitGraph";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gitGraph", StringComparison.Ordinal);

	public override GitDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GitParser.Parse(source, context);
	}

	public override void Write(GitDocument document, StringBuilder output) => GitWriter.Write(document, output);

	public override GitLayout Layout(GitDocument document, DiagramRenderContext context) => GitLayoutStep.Run(document, context);

	public override void Render(GitDocument document, GitLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		GitRenderer.Render(layout, svg, context.SvgId);
	}
}
