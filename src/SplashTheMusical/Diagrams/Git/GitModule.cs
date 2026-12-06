using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The git graph of <c>packages/mermaid/src/diagrams/git</c>: the detector <c>/^\s*gitGraph/</c> of
/// <c>gitGraphDetector.ts</c>, the parser of <see cref="GitParser"/> and the writer of <see cref="GitWriter"/>. The
/// layout and the renderer draw nothing yet.
/// </summary>
public sealed class GitModule : DiagramModule<GitDocument, GitLayout>
{
	public override string DiagramType => "gitGraph";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gitGraph", StringComparison.Ordinal);

	public override GitDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GitParser.Parse(source, context);
	}

	public override void Write(GitDocument document, StringBuilder output) => GitWriter.Write(document, output);

	public override GitLayout Layout(GitDocument document, DiagramRenderContext context) => new();

	public override void Render(GitDocument document, GitLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a git graph. It has no parts yet.</summary>
public sealed class GitLayout() : DiagramLayout(0, 0);
