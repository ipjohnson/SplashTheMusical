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

	/// <summary>The limits of the render, whose <see cref="ResourceLimits.MaxElements"/> each state's elements are held to.</summary>
	public ResourceLimits Limits { get; init; } = ResourceLimits.Default;

	/// <summary>Takes a warning that comes with the picture.</summary>
	public Action<MermaidDiagnostic> Report { get; init; } = static _ => { };

	/// <summary>The custom properties the look gives the canvas over the preset's, or <c>null</c> to keep the preset's.</summary>
	public IReadOnlyDictionary<string, string>? LookVariables { get; init; }

	/// <summary>Sketches the outlines of the <c>handDrawn</c> look, or <c>null</c> in any other look.</summary>
	public IMockupSketch? Sketch { get; init; }
}

/// <summary>
/// The strokes of the <c>handDrawn</c> look: the path data of a rough outline or line, which the renderer paints as it
/// paints a border. <see cref="MockupModule"/> gives one that draws with STM's port of roughjs.
/// </summary>
internal interface IMockupSketch
{
	/// <summary>The <c>d</c> of each path of a rough stroke along <paramref name="outline"/>.</summary>
	IReadOnlyList<string> Outline(MockupOutline outline);

	/// <summary>The <c>d</c> of each path of a rough stroke from one point to the other.</summary>
	IReadOnlyList<string> Line(double x1, double y1, double x2, double y2);
}
