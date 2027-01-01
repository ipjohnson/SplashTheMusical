using System.Buffers;
using System.Text;
using System.Text.Json;

namespace SplashTheMusical.Commands;

/// <summary>The problems of a file as <c>stm mockup --check</c> and <c>stm figure --check</c> print them.</summary>
internal static class CheckOutput
{
	/// <summary>The code of a problem the core gives without one, such as one of the front matter.</summary>
	private const string NoCode = "Source";

	/// <summary>The code of a source past one of its <see cref="ResourceLimits"/>, as an animation's problem has it.</summary>
	public const string LimitExceeded = "LimitExceeded";

	/// <summary>
	/// Adds the diagnostics of a parse that failed to <paramref name="problems"/>, with the one of a resource limit given
	/// the code <see cref="LimitExceeded"/>. <see cref="Mermaid.TryParse"/> keeps the limit's exception to itself, so the
	/// source is parsed again to find it.
	/// </summary>
	public static void LimitCoded(Mermaid mermaid, string source, IReadOnlyList<MermaidDiagnostic> diagnostics, List<MermaidDiagnostic> problems)
	{
		MermaidDiagnostic? limit = null;
		try
		{
			mermaid.Parse(source);
		}
		catch (MermaidResourceLimitException e)
		{
			limit = e.Diagnostics[0];
		}
		catch (MermaidParseException)
		{
		}

		foreach (var diagnostic in diagnostics)
		{
			problems.Add(diagnostic == limit ? diagnostic with { Code = LimitExceeded } : diagnostic);
		}
	}

	/// <summary>A problem as a compiler prints it, such as <c>plans.mockup:5:5: error UnknownTag: 'detials' is not a tag. ...</c>.</summary>
	public static string ProblemLine(string name, MermaidDiagnostic problem)
	{
		var place = problem.Line > 0 ? $"{name}:{problem.Line}:{problem.Column}" : name;
		return $"{place}: {SeverityName(problem.Severity)} {problem.Code ?? NoCode}: {problem.Message}";
	}

	/// <summary>
	/// The problems as a JSON array of objects with their code, severity, message, line and column, and the path of the
	/// file of a problem in a preset or a library.
	/// </summary>
	public static string ProblemsJson(List<MermaidDiagnostic> problems, MockupFileOptions? files)
	{
		var buffer = new ArrayBufferWriter<byte>(4096);
		using (var json = new Utf8JsonWriter(buffer, AnimateCommand.JsonOptions))
		{
			json.WriteStartArray();
			foreach (var problem in problems)
			{
				json.WriteStartObject();
				json.WriteString("code", problem.Code ?? NoCode);
				json.WriteString("severity", SeverityName(problem.Severity));
				json.WriteString("message", problem.Message);
				json.WriteNumber("line", problem.Line);
				json.WriteNumber("column", problem.Column);
				if (problem.File is { } file)
				{
					json.WriteString("file", files is null ? file : files.PathOf(file));
				}

				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	private static string SeverityName(DiagnosticSeverity severity) => severity switch
	{
		DiagnosticSeverity.Error => "error",
		DiagnosticSeverity.Warning => "warning",
		_ => "info",
	};
}
