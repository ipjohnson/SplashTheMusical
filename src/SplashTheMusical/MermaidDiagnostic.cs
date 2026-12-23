namespace SplashTheMusical;

public enum DiagnosticSeverity
{
	Error,
	Warning,
	Info,
}

/// <summary>A problem found in Mermaid source. <see cref="Line"/> and <see cref="Column"/> are 1-based, and 0 when unknown.</summary>
public readonly record struct MermaidDiagnostic(DiagnosticSeverity Severity, string Message, int Line, int Column)
{
	/// <summary>The problem's code, such as <c>STM-A001</c> for an <see cref="Animations.AnimationProblem"/>, or <c>null</c>.</summary>
	public string? Code { get; init; }

	/// <summary>
	/// The length of the source the problem is about, such as a refused token, from <see cref="Line"/> and
	/// <see cref="Column"/> on, in UTF-16 code units. It is 0 when unknown, and an editor then marks the point alone.
	/// </summary>
	public int Length { get; init; }

	/// <summary>
	/// The name of the file the problem is in, other than the source: a preset or a library of a mockup's registry, by
	/// the name the host gave it. It is <c>null</c> for a problem in the source.
	/// </summary>
	public string? File { get; init; }

	public override string ToString()
	{
		var severity = Severity.ToString().ToLowerInvariant();
		var kind = Code is null ? severity : $"{severity} {Code}";
		var file = File is null ? "" : File + ":";
		return Line > 0 ? $"{file}{Line}:{Column}: {kind}: {Message}" : File is null ? $"{kind}: {Message}" : $"{file} {kind}: {Message}";
	}
}
