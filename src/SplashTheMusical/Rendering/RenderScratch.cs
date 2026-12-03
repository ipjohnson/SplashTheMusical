using System.Text;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Rendering;

/// <summary>
/// What one parse or render reuses from the calls before it: the output buffer of the overloads that return a string,
/// <see cref="SvgWriter"/>'s stacks, the builder that edge paths are written in, and the dagre port's buffers. A call
/// rents one from its <see cref="MermaidBufferPool"/> and returns it when it ends.
/// </summary>
/// <remarks>
/// One instance serves one call on one thread. What a call keeps, such as the SVG string or a
/// <see cref="Diagrams.DiagramLayout"/>, is a copy of exact size, so nothing a host holds points into a scratch.
/// </remarks>
internal sealed class RenderScratch
{
	/// <summary>About the bytes of one of <see cref="DagreScratch.Size"/>'s slots: a handle's arrays and its four sets.</summary>
	internal const int DagreSlotBytes = 64;

	private const int StackLength = 16;

	/// <summary>The output of the overloads that return a string.</summary>
	public PooledBufferWriter Output { get; } = new();

	/// <summary>The dagre port's graphs and arrays, which every dagre layout of the call shares.</summary>
	public DagreScratch Dagre { get; } = new();

	/// <summary><see cref="SvgWriter"/>'s element stack, which a writer takes and gives back grown.</summary>
	public SvgName[] SvgElements { get; set; } = new SvgName[StackLength];

	/// <summary><see cref="SvgWriter"/>'s attribute names of the open start tag.</summary>
	public SvgName[] SvgAttributes { get; set; } = new SvgName[StackLength];

	/// <summary>The characters of the attribute value <see cref="SvgWriter"/> formats from an interpolated string.</summary>
	public char[] SvgValue { get; set; } = [];

	/// <summary>The builder an edge's path is written in before it becomes the path's string. A caller clears it after use.</summary>
	public StringBuilder Path { get; private set; } = new();

	/// <summary>
	/// The state of <see cref="SvgOutput.Attributes"/>: its elements, the characters of their values, their computed
	/// styles and its caches, made by the first render in that output.
	/// </summary>
	public SvgWriter.AttributeOutput? Attributes { get; set; }

	/// <summary>The state of <see cref="Looks.LookOptions.CompactOutput"/>, made by the first render with it on.</summary>
	public CompactOutput? Compact { get; set; }

	/// <summary>About how many bytes the scratch keeps between calls, which <see cref="MermaidBufferPool"/> limits.</summary>
	public long RetainedBytes =>
		Output.Capacity
		+ ((long)(SvgElements.Length + SvgAttributes.Length) * IntPtr.Size)
		+ ((long)(Path.Capacity + SvgValue.Length) * sizeof(char))
		+ (Dagre.Size * DagreSlotBytes)
		+ (Attributes?.RetainedBytes ?? 0)
		+ (Compact?.RetainedBytes ?? 0);

	/// <summary>Lets go of what the call wrote and of every reference into its diagram, and keeps the buffers.</summary>
	public void Release()
	{
		Output.Reset();
		Dagre.Release();
		Array.Clear(SvgElements);
		Array.Clear(SvgAttributes);
		Path.Clear();
		Attributes?.Release();
		Compact?.Release();
	}

	/// <summary>Goes back to buffers as small as a new scratch's.</summary>
	public void Trim()
	{
		Output.Trim();
		Dagre.Clear();
		SvgElements = new SvgName[StackLength];
		SvgAttributes = new SvgName[StackLength];
		SvgValue = [];
		Path = new StringBuilder();
		Attributes = null;
		Compact = null;
	}
}
