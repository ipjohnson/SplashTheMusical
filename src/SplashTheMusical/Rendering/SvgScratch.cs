namespace SplashTheMusical.Rendering;

/// <summary>
/// What <see cref="SvgWriter"/> reuses from the renders before it: its stacks, the characters of a formatted value and
/// the state of the attribute and compact outputs. <see cref="RenderScratch"/> holds it with the rest of a call's buffers.
/// </summary>
internal class SvgScratch
{
	private const int StackLength = 16;

	/// <summary><see cref="SvgWriter"/>'s element stack, which a writer takes and gives back grown.</summary>
	public SvgName[] SvgElements { get; set; } = new SvgName[StackLength];

	/// <summary><see cref="SvgWriter"/>'s attribute names of the open start tag.</summary>
	public SvgName[] SvgAttributes { get; set; } = new SvgName[StackLength];

	/// <summary>The characters of the attribute value <see cref="SvgWriter"/> formats from an interpolated string.</summary>
	public char[] SvgValue { get; set; } = [];

	/// <summary>
	/// The state of <see cref="SvgOutput.Attributes"/>: its elements, the characters of their values, their computed
	/// styles and its caches, made by the first render in that output.
	/// </summary>
	public SvgWriter.AttributeOutput? Attributes { get; set; }

	/// <summary>The state of <see cref="Looks.LookOptions.CompactOutput"/>, made by the first render with it on.</summary>
	public CompactOutput? Compact { get; set; }

	/// <summary>About how many bytes the writer's part keeps between calls.</summary>
	protected long SvgRetainedBytes =>
		((long)(SvgElements.Length + SvgAttributes.Length) * IntPtr.Size)
		+ ((long)SvgValue.Length * sizeof(char))
		+ (Attributes?.RetainedBytes ?? 0)
		+ (Compact?.RetainedBytes ?? 0);

	/// <summary>Lets go of every reference into the call's diagram, and keeps the buffers.</summary>
	protected void ReleaseSvg()
	{
		Array.Clear(SvgElements);
		Array.Clear(SvgAttributes);
		Attributes?.Release();
		Compact?.Release();
	}

	/// <summary>Goes back to buffers as small as a new scratch's.</summary>
	protected void TrimSvg()
	{
		SvgElements = new SvgName[StackLength];
		SvgAttributes = new SvgName[StackLength];
		SvgValue = [];
		Attributes = null;
		Compact = null;
	}
}
