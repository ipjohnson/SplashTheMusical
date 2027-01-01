namespace SplashTheMusical;

/// <summary>
/// The host's styling policy for the diagrams it draws. With it set, a render draws without the styling the diagram's
/// author wrote: <c>classDef</c>, <c>style</c>, <c>linkStyle</c>, a class of <c>:::</c>, <c>class</c> or
/// <c>cssClass</c> outside <see cref="AllowedClasses"/>, a quadrant point's own styles, C4's
/// <c>UpdateElementStyle</c> and <c>UpdateRelStyle</c>, and the config keys <c>theme</c>, <c>themeVariables</c>,
/// <c>themeCSS</c>, <c>look</c> and <c>fontFamily</c> of the front matter and the directives, at every depth, and the
/// annotation <c>%% @look</c>. The site config, the host's look and the theme still apply.
/// </summary>
/// <remarks>
/// It is about uniform output, not safety: the output is sanitized either way. The config keys are dropped as
/// <see cref="MermaidOptions.LockedKeys"/> would drop them if it listed them, and each one is reported or refused.
/// </remarks>
public sealed record StrictStyling
{
	/// <summary>What a render does with the styling it drops. Default: <see cref="StrictStylingMode.Strip"/>.</summary>
	public StrictStylingMode Mode { get; init; } = StrictStylingMode.Strip;

	/// <summary>
	/// The class names a diagram may still give its elements, such as the classes of the look it is drawn in. A
	/// <c>classDef</c> of an allowed name is still dropped, so the class takes the look's styles. Default: none.
	/// </summary>
	public IReadOnlyCollection<string> AllowedClasses { get; init; } = [];
}

/// <summary>What a render with <see cref="StrictStyling"/> does with the styling the author wrote.</summary>
public enum StrictStylingMode
{
	/// <summary>
	/// Draws the diagram without it, and adds a <see cref="DiagnosticSeverity.Warning"/> for each item it drops to
	/// <see cref="RenderOptions.Diagnostics"/>.
	/// </summary>
	Strip,

	/// <summary>Throws a <see cref="MermaidParseException"/> that names the first item.</summary>
	Refuse,
}
