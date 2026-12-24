namespace SplashTheMusical.Levels;

/// <summary>
/// What a render asks of a diagram drawn one level at a time: the trail of <see cref="RenderOptions.Focus"/>, the page of
/// <see cref="RenderOptions.LevelPage"/> and the filter of <see cref="RenderOptions.LevelFilter"/>.
/// </summary>
internal sealed record LevelChoice(string? Focus, int? Page, string? Filter)
{
	/// <summary>The choice of <paramref name="options"/>, or <c>null</c> when they make none.</summary>
	public static LevelChoice? Of(RenderOptions? options) =>
		options is null || (options.Focus is null && options.LevelPage is null && options.LevelFilter is null)
			? null
			: new LevelChoice(options.Focus, options.LevelPage, options.LevelFilter);
}
