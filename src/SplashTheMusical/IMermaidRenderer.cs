using System.Buffers;

namespace SplashTheMusical;

/// <summary>Draws a document as SVG.</summary>
/// <remarks>An implementation is stateless and thread safe.</remarks>
public interface IMermaidRenderer
{
	/// <summary>The SVG of <paramref name="document"/>.</summary>
	/// <exception cref="NotSupportedException">
	/// No diagram module draws the document's <see cref="MermaidDocument.DiagramType"/>, or its module parses and writes
	/// the type and does not draw it yet.
	/// </exception>
	/// <exception cref="MermaidResourceLimitException">The SVG exceeds <see cref="ResourceLimits.MaxOutputLength"/>.</exception>
	/// <exception cref="MermaidParseException">A theme variable is a colour mermaid.js cannot read, so it draws nothing.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> is cancelled.</exception>
	string RenderSvg(MermaidDocument document, RenderOptions? options = null, CancellationToken cancellationToken = default);

	/// <summary>
	/// The SVG of <paramref name="document"/>, the string <see cref="RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	/// gives, and, when the document animates, its <see cref="AnimatedSvg"/>: the base, the layers and the manifest
	/// in the attribute output, for a player without CSS. A host calls it for every diagram and reads
	/// <see cref="RenderedSvg.IsAnimated"/>. A diagram that does not animate allocates what
	/// <see cref="RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/> does.
	/// </summary>
	/// <remarks>
	/// A document animates when it has an animation block, <see cref="AnimationOptions.Enabled"/> is on, and its
	/// animation lasts some time. The animation is cut from the still attribute output without
	/// <see cref="Looks.LookOptions.CompactOutput"/>. When the options name that output and the animation has no state
	/// or message actions, the SVG is that still and one render gives both. Otherwise the animation takes a second render, which
	/// reports nothing to <see cref="RenderOptions.Diagnostics"/>. The SVG, and the base, the layers and the manifest
	/// together, are each held to <see cref="ResourceLimits.MaxOutputLength"/>, and both renders to one
	/// <see cref="ResourceLimits.RenderDeadline"/>.
	/// </remarks>
	/// <inheritdoc cref="RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	RenderedSvg Render(MermaidDocument document, RenderOptions? options = null, CancellationToken cancellationToken = default);

	/// <summary>Writes the SVG of <paramref name="document"/> to <paramref name="utf8Destination"/> as UTF-8.</summary>
	/// <inheritdoc cref="RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	void RenderSvg(
		MermaidDocument document,
		IBufferWriter<byte> utf8Destination,
		RenderOptions? options = null,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// The styles a render of <paramref name="document"/> with <paramref name="options"/> uses, from the style cache or
	/// resolved and added to it. A host passes them to later renders in <see cref="RenderOptions.Styles"/>.
	/// </summary>
	/// <exception cref="NotSupportedException">No diagram module draws the document's <see cref="MermaidDocument.DiagramType"/>.</exception>
	/// <exception cref="MermaidParseException">A theme variable is a colour mermaid.js cannot read, so it draws nothing.</exception>
	MermaidStyles ResolveStyles(MermaidDocument document, RenderOptions? options = null);

	/// <summary>The styles of a diagram of <paramref name="diagramType"/> that sets no config of its own.</summary>
	/// <param name="diagramType">The id of mermaid.js's detector, such as <c>flowchart-v2</c> or <c>pie</c>, which <see cref="MermaidDocument.DiagramType"/> gives.</param>
	/// <param name="options">The options of the renders, of which <see cref="RenderOptions.SiteConfig"/> is read.</param>
	/// <exception cref="NotSupportedException">No diagram module draws <paramref name="diagramType"/>.</exception>
	/// <exception cref="MermaidParseException">A theme variable is a colour mermaid.js cannot read, so it draws nothing.</exception>
	MermaidStyles ResolveStyles(string diagramType, RenderOptions? options = null);
}
