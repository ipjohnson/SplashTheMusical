namespace SplashTheMusical.Rendering;

/// <summary>
/// The shared rules of <see cref="MermaidStylesheet"/> before and after a type's own, which depend on the theme
/// variables alone: their text and their compiled selectors, each made on first use. <c>ConfigSite</c> keeps one per
/// instance of the theme variables, which every diagram type of one theme shares.
/// </summary>
internal sealed class ThemeStyles(MermaidValue? themeVariables)
{
	private ScopedMarkup? _before;
	private ScopedMarkup? _after;
	private AttributeStyles.CompiledRules? _beforeRules;
	private AttributeStyles.CompiledRules? _afterRules;

	public ScopedMarkup Before => Once(ref _before, themeVariables, static variables => SvgWriter.ScopeStyle(MermaidStylesheet.Before(variables)));

	public ScopedMarkup After => Once(ref _after, themeVariables, static variables => SvgWriter.ScopeStyle(MermaidStylesheet.After(variables)));

	public AttributeStyles.CompiledRules BeforeRules =>
		Once(ref _beforeRules, themeVariables, static variables => AttributeStyles.CompiledRules.Compile(MermaidStylesheet.Before(variables)));

	public AttributeStyles.CompiledRules AfterRules =>
		Once(ref _afterRules, themeVariables, static variables => AttributeStyles.CompiledRules.Compile(MermaidStylesheet.After(variables), AttributeStyles.AfterOrder));

	private static T Once<T>(ref T? field, MermaidValue? variables, Func<MermaidValue?, T> make)
		where T : class
	{
		if (Volatile.Read(ref field) is { } made)
		{
			return made;
		}

		Interlocked.CompareExchange(ref field, make(variables), null);
		return field;
	}
}
