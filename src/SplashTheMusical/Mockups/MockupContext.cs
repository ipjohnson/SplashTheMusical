using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// What <see cref="MockupParser"/> gets besides the source. <see cref="MockupModule"/> makes it from the core's
/// <see cref="Diagrams.DiagramParseContext"/>, which the type's swim unit leaves out.
/// </summary>
internal sealed class MockupParseContext(int bodyStart, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics)
{
	/// <summary>The offset of the keyword <c>mockup</c> in the source.</summary>
	public int BodyStart { get; } = bodyStart;

	public ResourceLimits Limits { get; } = limits;

	public Checkpoint Checkpoint { get; } = checkpoint;

	/// <summary>Every diagnostic of the parse, also those found before the mockup's body.</summary>
	public List<MermaidDiagnostic> Diagnostics { get; } = diagnostics;

	public void Add(MermaidDiagnostic diagnostic) => Diagnostics.Add(diagnostic);
}

/// <summary>
/// What <see cref="MockupLayoutStep"/> and <see cref="MockupRenderer"/> get besides the document. <see cref="MockupModule"/>
/// makes it from the core's <see cref="Diagrams.DiagramRenderContext"/>, which the type's swim unit leaves out.
/// </summary>
internal sealed class MockupRenderContext(Checkpoint checkpoint, ITextMeasurer textMeasurer, string svgId, string? state, MermaidValue? themeVariables)
{
	public Checkpoint Checkpoint { get; } = checkpoint;

	public ITextMeasurer TextMeasurer { get; } = textMeasurer;

	/// <summary>The <c>id</c> of the root <c>svg</c> element, which the ids of the clip paths start with.</summary>
	public string SvgId { get; } = svgId;

	/// <summary>The state the render names, or <c>null</c> to draw every state.</summary>
	public string? State { get; } = state;

	/// <summary>The theme variables of the resolved config, which say whether the look is dark.</summary>
	public MermaidValue? ThemeVariables { get; } = themeVariables;

	/// <summary>The host's icons, which an <c>icon</c> names.</summary>
	public IIconProvider Icons { get; init; } = NoIcons.Instance;

	/// <summary>Takes a warning that comes with the picture.</summary>
	public Action<MermaidDiagnostic> Report { get; init; } = static _ => { };
}
