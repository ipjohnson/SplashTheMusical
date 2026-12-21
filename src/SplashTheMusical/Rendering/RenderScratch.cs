using System.Text;
using InauguralSwim;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Rendering;

/// <summary>
/// What one parse or render reuses from the calls before it: the output buffer of a render,
/// <see cref="SvgWriter"/>'s stacks, the builder that edge paths are written in, and the dagre port's buffers. A call
/// rents one from its <see cref="MermaidBufferPool"/> and returns it when it ends.
/// </summary>
/// <remarks>
/// One instance serves one call on one thread. What a call keeps, such as the SVG string or a
/// <see cref="Diagrams.DiagramLayout"/>, is a copy of exact size, so nothing a host holds points into a scratch.
/// </remarks>
internal sealed class RenderScratch : SvgScratch
{
	/// <summary>About the bytes of one of <see cref="DagreScratch.Size"/>'s slots: a handle's arrays and its four sets.</summary>
	internal const int DagreSlotBytes = 64;

	/// <summary>The output of a render, which a render to an <c>IBufferWriter</c> gives its <see cref="Sink"/> as it fills.</summary>
	public PooledBufferWriter Output { get; } = new();

	/// <summary>What takes <see cref="Output"/>'s bytes for a render to an <c>IBufferWriter</c>, made by the first one.</summary>
	public BufferSink? Sink { get; set; }

	/// <summary>The dagre port's graphs and arrays, which every dagre layout of the call shares.</summary>
	public DagreScratch Dagre { get; } = new();

	/// <summary>The builder an edge's path is written in before it becomes the path's string. A caller clears it after use.</summary>
	public StringBuilder Path { get; private set; } = new();

	/// <summary>About how many bytes the scratch keeps between calls, which <see cref="MermaidBufferPool"/> limits.</summary>
	public long RetainedBytes =>
		Output.Capacity
		+ BuilderBytes(Path)
		+ (Dagre.Size * DagreSlotBytes)
		+ SvgRetainedBytes;

	// No target's builder tells the room it has allocated, so the targets count none.
	[Bind("ts", "0n")]
	[Bind("dart", "0")]
	[Bind("java", "0")]
	private static long BuilderBytes(StringBuilder builder) => (long)builder.Capacity * sizeof(char);

	/// <summary>Lets go of what the call wrote and of every reference into its diagram, and keeps the buffers.</summary>
	public void Release()
	{
		Output.Reset();
		Output.Sink = null;
		Dagre.Release();
		Path.Clear();
		ReleaseSvg();
	}

	/// <summary>Goes back to buffers as small as a new scratch's.</summary>
	public void Trim()
	{
		Output.Trim();
		Dagre.Clear();
		Path = new StringBuilder();
		TrimSvg();
	}
}
