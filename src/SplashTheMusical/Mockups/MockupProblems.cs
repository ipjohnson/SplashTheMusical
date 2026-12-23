namespace SplashTheMusical.Mockups;

/// <summary>The codes of a mockup's problems, and the lists their messages name.</summary>
internal static class MockupProblems
{
	public const string Yaml = "Yaml";
	public const string Html = "Html";
	public const string UnknownKey = "UnknownKey";
	public const string UnknownTag = "UnknownTag";
	public const string UnknownAttribute = "UnknownAttribute";
	public const string UnknownSelector = "UnknownSelector";
	public const string UnknownProperty = "UnknownProperty";
	public const string UnknownPreset = "UnknownPreset";
	public const string UnknownState = "UnknownState";
	public const string UnknownIcon = "UnknownIcon";
	public const string UnknownSet = "UnknownSet";
	public const string UnknownField = "UnknownField";
	public const string UnknownComponent = "UnknownComponent";
	public const string UnknownLibrary = "UnknownLibrary";
	public const string Shadowed = "Shadowed";
	public const string UnknownProp = "UnknownProp";
	public const string UnknownSlot = "UnknownSlot";
	public const string MissingProp = "MissingProp";
	public const string InvalidValue = "InvalidValue";
	public const string InvalidElement = "InvalidElement";
	public const string DuplicateId = "DuplicateId";
	public const string NotBuilt = "NotBuilt";
	public const string Approximated = "Approximated";
	public const string TextCut = "TextCut";
	public const string OffCanvas = "OffCanvas";
	public const string UnmatchedRule = "UnmatchedRule";
	public const string LowContrast = "LowContrast";
	public const string HiddenTarget = "HiddenTarget";

	/// <param name="file">The library or preset the problem is in, or <c>null</c> for the source.</param>
	public static MermaidDiagnostic Error(string code, string message, int line, int column, int length = 0, string? file = null) =>
		new(DiagnosticSeverity.Error, message, line, column) { Code = code, Length = length, File = file };

	/// <inheritdoc cref="Error"/>
	public static MermaidDiagnostic Warning(string code, string message, int line, int column, int length = 0, string? file = null) =>
		new(DiagnosticSeverity.Warning, message, line, column) { Code = code, Length = length, File = file };

	/// <summary><paramref name="diagnostic"/> in the library or preset <paramref name="file"/>.</summary>
	public static MermaidDiagnostic InFile(MermaidDiagnostic diagnostic, string? file) =>
		new(diagnostic.Severity, diagnostic.Message, diagnostic.Line, diagnostic.Column) { Code = diagnostic.Code, Length = diagnostic.Length, File = file };

	/// <summary><c>a, b and c</c>, or with <paramref name="conjunction"/> <c>or</c>, <c>a, b or c</c>.</summary>
	public static string List(ReadOnlySpan<string> names, string conjunction = "and")
	{
		var builder = new System.Text.StringBuilder();
		for (var i = 0; i < names.Length; i++)
		{
			builder.Append(i == 0 ? "" : i == names.Length - 1 ? $" {conjunction} " : ", ").Append(names[i]);
		}

		return builder.ToString();
	}
}
