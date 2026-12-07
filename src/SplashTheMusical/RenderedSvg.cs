using System.Diagnostics.CodeAnalysis;

namespace SplashTheMusical;

/// <summary>
/// What <see cref="IMermaidRenderer.Render(MermaidDocument, RenderOptions?, CancellationToken)"/> gives: the SVG and,
/// when the diagram animates, its animation for a player without CSS. A struct, so a diagram that does not animate
/// allocates only its SVG.
/// </summary>
public readonly struct RenderedSvg
{
	internal RenderedSvg(string svg, AnimatedSvg? animation)
	{
		Svg = svg;
		Animation = animation;
	}

	/// <summary>
	/// The SVG in the output the options name, as <see cref="IMermaidRenderer.RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	/// writes it. The stylesheet output of an animated flowchart or sequence diagram plays its animation with CSS.
	/// </summary>
	public string Svg { get; }

	/// <summary>
	/// The base, the layers and the manifest of the diagram's animation, or <c>null</c> when it does not animate: it has
	/// no animation block and no edge animations of mermaid.js's own syntax, <see cref="AnimationOptions.Enabled"/> is
	/// off, or its animation was dropped or lasts no time.
	/// </summary>
	public AnimatedSvg? Animation { get; }

	/// <summary>Whether the diagram animates, so <see cref="Animation"/> is set.</summary>
	[MemberNotNullWhen(true, nameof(Animation))]
	public bool IsAnimated => Animation is not null;
}
