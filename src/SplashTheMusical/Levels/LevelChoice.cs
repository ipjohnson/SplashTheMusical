namespace SplashTheMusical.Levels;

/// <summary>
/// What a render asks of a diagram drawn one level at a time: the trail of <see cref="RenderOptions.Focus"/>, the page of
/// <see cref="RenderOptions.LevelPage"/>, the filter of <see cref="RenderOptions.LevelFilter"/> and the open rows of
/// <see cref="RenderOptions.OpenRows"/>.
/// </summary>
internal sealed class LevelChoice(string? focus, int? page, string? filter, IReadOnlyList<string>? openRows = null)
{
	public string? Focus { get; } = focus;

	public int? Page { get; } = page;

	public string? Filter { get; } = filter;

	public IReadOnlyList<string>? OpenRows { get; } = openRows;

	/// <summary>The choice of <paramref name="options"/>, or <c>null</c> when they make none.</summary>
	public static LevelChoice? Of(RenderOptions? options) =>
		options is null || (options.Focus is null && options.LevelPage is null && options.LevelFilter is null && options.OpenRows is null)
			? null
			: new LevelChoice(options.Focus, options.LevelPage, options.LevelFilter, options.OpenRows);
}
