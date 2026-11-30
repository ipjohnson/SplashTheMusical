namespace SplashTheMusical.Rendering;

/// <summary>
/// Escaped UTF-8 that <see cref="SvgWriter"/> wrote from typed input, with the SVG's id left out at <see cref="Holes"/>,
/// so one instance serves a render under any id: the text of a <c>style</c> element, which
/// <see cref="SvgWriter.ScopeStyle"/> writes, or elements <see cref="SvgWriter.RecordFragment"/> recorded.
/// </summary>
internal sealed class ScopedMarkup
{
	internal ScopedMarkup(byte[] text, int[] holes)
	{
		Text = text;
		Holes = holes;
	}

	public byte[] Text { get; }

	/// <summary>The offsets in <see cref="Text"/> where the SVG's id goes, in order.</summary>
	public int[] Holes { get; }
}
