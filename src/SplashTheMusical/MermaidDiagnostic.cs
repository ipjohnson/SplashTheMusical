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

	public override string ToString()
	{
		var severity = Severity.ToString().ToLowerInvariant();
		var kind = Code is null ? severity : $"{severity} {Code}";
		return Line > 0 ? $"{Line}:{Column}: {kind}: {Message}" : $"{kind}: {Message}";
	}
}
