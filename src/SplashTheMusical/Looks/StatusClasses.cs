namespace SplashTheMusical.Looks;

/// <summary>
/// The classes <c>idle</c>, <c>active</c>, <c>done</c> and <c>blocked</c>, which AgentDriver marks nodes with, in the
/// colours of a <see cref="SchemePalette"/>. Each is a tint of its colour on the background with an outline in the
/// colour, and label text readable on the tint. <c>idle</c> is muted with a dashed outline, <c>active</c> the accent
/// with a wider outline, <c>done</c> green and <c>blocked</c> red. <c>idle</c>'s muted colour is faded halfway to the
/// background, so it stays apart from an accent of a similar hue, as Nord's are.
/// </summary>
internal static class StatusClasses
{
	public static IReadOnlyList<LookClass> For(SchemePalette palette) =>
	[
		Class("idle", SchemeColor.Mix(palette.Muted, palette.Background, 0.55), palette, "stroke-dasharray:5 4"),
		Class("active", palette.Accent, palette, "stroke-width:2px"),
		Class("done", palette.Done, palette, null),
		Class("blocked", palette.Blocked, palette, null),
	];

	private static LookClass Class(string name, SchemeColor color, SchemePalette palette, string? outline)
	{
		var fill = SchemeColor.Mix(color, palette.Background, 0.2);
		var text = "color:" + SchemeColor.Readable(palette.Text, [fill]).Hex;
		List<string> styles = ["fill:" + fill.Hex, "stroke:" + color.Hex];
		if (outline is not null)
		{
			styles.Add(outline);
		}

		styles.Add(text);
		return new LookClass(name, styles) { TextStyles = [text] };
	}
}
