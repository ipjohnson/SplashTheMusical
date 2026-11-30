namespace SplashTheMusical;

/// <summary>How <see cref="Mermaid"/> writes a diagram's styles into its SVG.</summary>
public sealed record SvgOutput
{
	private const int MaxFontFamilyLength = 128;

	private SvgOutput(bool presentationAttributes) => PresentationAttributes = presentationAttributes;

	/// <summary>mermaid.js's output: the scoped stylesheet in a <c>style</c> element, markers and filters. The default.</summary>
	public static SvgOutput Stylesheet { get; } = new(false);

	/// <summary>
	/// No <c>style</c> element. Each element carries as presentation attributes the styles the stylesheet would give it,
	/// for viewers without CSS, such as flutter_svg. It has no shadows and no animation. Text sits on its alphabetic
	/// baseline at the <c>y</c> where the stylesheet output draws it, and every <c>text</c> names <see cref="FontFamily"/>.
	/// </summary>
	public static SvgOutput Attributes { get; } = new(true);

	/// <summary>
	/// The one family every <c>text</c> of <see cref="Attributes"/> names, whatever list the theme or the renderer
	/// gives, because Flutter takes one family name. The default is Liberation Sans, the font STM measures with. A host
	/// that draws in another font names it here and measures with it through an <c>ITextMeasurer</c>, such as a
	/// <c>FontFileTextMeasurer</c>. The stylesheet output does not read it.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The value is empty, longer than 128 characters, or holds a character other than a letter, a digit, a space,
	/// <c>-</c>, <c>_</c> or <c>.</c>, such as the comma of a CSS list.
	/// </exception>
	public string FontFamily
	{
		get;
		init
		{
			ArgumentNullException.ThrowIfNull(value);
			if (!IsFamilyName(value))
			{
				throw new ArgumentException($"'{value}' is not one font family name.", nameof(value));
			}

			field = value;
		}
	} = "Liberation Sans";

	internal bool PresentationAttributes { get; }

	public override string ToString() => PresentationAttributes ? nameof(Attributes) : nameof(Stylesheet);

	private static bool IsFamilyName(string value)
	{
		if (value.Length is 0 or > MaxFontFamilyLength || value.Trim().Length != value.Length)
		{
			return false;
		}

		foreach (var c in value)
		{
			if (!char.IsLetterOrDigit(c) && c is not (' ' or '-' or '_' or '.'))
			{
				return false;
			}
		}

		return true;
	}
}
