using System.Diagnostics.CodeAnalysis;

namespace SplashTheMusical;

/// <summary>
/// What <see cref="IMermaidRenderer.Render(MermaidDocument, RenderOptions?, CancellationToken)"/> gives: the SVG and,
/// when the diagram animates, its animation for a player without CSS. A struct, so a diagram that does not animate
/// allocates only its SVG.
/// </summary>
public readonly struct RenderedSvg
{
	private readonly IReadOnlyList<string>? _states;

	internal RenderedSvg(string svg, AnimatedSvg? animation, IReadOnlyList<string>? states = null)
	{
		Svg = svg;
		Animation = animation;
		_states = states;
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

	/// <summary>
	/// The names of a mockup's <c>states</c> in their order, from which a host builds its tabs and renders each state
	/// with <see cref="RenderOptions.State"/>. Empty for a mockup without states and for every other diagram type.
	/// </summary>
	[Experimental("STM0001")]
	public IReadOnlyList<string> States => _states ?? [];

	/// <summary>Whether the diagram animates, so <see cref="Animation"/> is set.</summary>
	[MemberNotNullWhen(true, nameof(Animation))]
	public bool IsAnimated => Animation is not null;
}
