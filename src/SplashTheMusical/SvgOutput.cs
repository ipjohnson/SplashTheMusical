namespace SplashTheMusical;

/// <summary>How <see cref="Mermaid"/> writes a diagram's styles into its SVG.</summary>
public sealed record SvgOutput
{
	private SvgOutput(bool presentationAttributes) => PresentationAttributes = presentationAttributes;

	/// <summary>mermaid.js's output: the scoped stylesheet in a <c>style</c> element, markers and filters. The default.</summary>
	public static SvgOutput Stylesheet { get; } = new(false);

	/// <summary>
	/// No <c>style</c> element. Each element carries as presentation attributes the styles the stylesheet would give it,
	/// for viewers without CSS, such as flutter_svg. It has no shadows and no animation.
	/// </summary>
	public static SvgOutput Attributes { get; } = new(true);

	internal bool PresentationAttributes { get; }

	public override string ToString() => PresentationAttributes ? nameof(Attributes) : nameof(Stylesheet);
}
