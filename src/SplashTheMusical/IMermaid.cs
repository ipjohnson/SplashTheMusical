namespace SplashTheMusical;

/// <summary>Parses, writes and draws Mermaid diagrams.</summary>
/// <remarks>An implementation is stateless and thread safe.</remarks>
public interface IMermaid : IMermaidParser, IMermaidRenderer, IMermaidWriter
{
	/// <summary>Parses <paramref name="source"/> and returns its SVG.</summary>
	/// <exception cref="MermaidParseException">The source does not parse.</exception>
	/// <exception cref="MermaidResourceLimitException">The source or the SVG exceeds one of the <see cref="ResourceLimits"/>.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> is cancelled.</exception>
	string RenderSvg(ReadOnlySpan<char> source, RenderOptions? options = null, CancellationToken cancellationToken = default);

	/// <summary>
	/// Parses <paramref name="source"/> and returns its SVG and, when it animates, its animation for a player without
	/// CSS, as <see cref="IMermaidRenderer.Render(MermaidDocument, RenderOptions?, CancellationToken)"/> does.
	/// </summary>
	/// <remarks>The parse and the render share one <see cref="ResourceLimits.RenderDeadline"/>.</remarks>
	/// <inheritdoc cref="RenderSvg(ReadOnlySpan{char}, RenderOptions?, CancellationToken)"/>
	RenderedSvg Render(ReadOnlySpan<char> source, RenderOptions? options = null, CancellationToken cancellationToken = default);
}
