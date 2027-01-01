namespace SplashTheMusical.Rendering;

/// <summary>
/// What stands around a diagram's picture, which <see cref="FrameLayout"/> places and draws. Each part is optional, and a
/// blank text counts as none. A text is plain, and a <c>br</c> tag in it starts a line.
/// </summary>
internal sealed class DiagramFrame
{
	public string? Title { get; init; }

	public string? Subtitle { get; init; }

	/// <summary>An entry for each sign the picture uses.</summary>
	public IReadOnlyList<LegendEntry> Legend { get; init; } = [];

	/// <summary>
	/// The texts of the numbered marks. The first is mark 1. A module draws each number in its picture with
	/// <see cref="NumberedMark"/>.
	/// </summary>
	public IReadOnlyList<FrameNote> Marks { get; init; } = [];

	/// <summary>The notes of the whole picture.</summary>
	public IReadOnlyList<FrameNote> Notes { get; init; } = [];

	/// <summary>What the picture was made from, on the line that starts with <c>Source</c>.</summary>
	public IReadOnlyList<string> Sources { get; init; } = [];

	/// <summary>What the picture does not show, on the line that starts with <c>Left out</c>.</summary>
	public IReadOnlyList<string> LeftOut { get; init; } = [];
}

/// <summary>A note or the text of a numbered mark.</summary>
internal sealed class FrameNote(string text, string? heading = null)
{
	public string Text { get; } = text;

	public string? Heading { get; } = heading;
}

/// <summary>A part of the picture that is free for the notes, from the picture's own top left.</summary>
internal readonly struct FrameRoom(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}
