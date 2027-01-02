namespace SplashTheMusical.Native;

/// <summary>What <c>stm_render</c> returns. <c>bindings/c/stm.h</c> gives the same numbers.</summary>
internal enum RenderStatus
{
	Drawn = 0,

	/// <summary>The source is not a diagram STM draws, or it is past a limit.</summary>
	DiagramError = 1,

	/// <summary>An option or the encoding of the source is wrong.</summary>
	ArgumentError = 2,

	/// <summary>A fault of STM.</summary>
	InternalError = 3,
}

/// <summary>The result of one render, as UTF-8.</summary>
internal sealed class RenderOutcome(RenderStatus status, ReadOnlyMemory<byte> svg, ReadOnlyMemory<byte> report)
{
	public RenderStatus Status { get; } = status;

	/// <summary>The SVG, which is empty unless <see cref="Status"/> is <see cref="RenderStatus.Drawn"/>.</summary>
	public ReadOnlyMemory<byte> Svg { get; } = svg;

	/// <summary>A JSON object with the <c>diagnostics</c> and, when nothing was drawn, the <c>message</c>.</summary>
	public ReadOnlyMemory<byte> Report { get; } = report;
}
