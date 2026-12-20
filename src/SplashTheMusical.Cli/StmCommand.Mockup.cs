using System.Globalization;
using System.Text;
using System.Text.Json;
using SplashTheMusical.IconPacks;

namespace SplashTheMusical.Cli;

/// <summary><c>stm mockup</c>: the format of a mockup on one page, and the problems of a mockup file.</summary>
public static partial class StmCommand
{
	/// <summary>The code of a problem the core gives without one, such as one of the front matter.</summary>
	private const string NoCode = "Source";

	/// <summary>The code of a source past one of its <see cref="ResourceLimits"/>, as an animation's problem has it.</summary>
	private const string LimitExceeded = "LimitExceeded";

	private static int MockupCommand(MockupOptions options, Func<TextReader> stdin, TextWriter stdout, TextWriter stderr)
	{
		if (options.Mode == "--reference")
		{
			stdout.Write(Mockup.Reference);
			return 0;
		}

		var fromStdin = options.Input is null or "-";
		var source = fromStdin ? stdin().ReadToEnd() : File.ReadAllText(options.Input!, Utf8);
		var name = fromStdin ? "<stdin>" : options.Input!;
		var problems = CheckMockup(source, out var notMockup);
		if (notMockup is not null)
		{
			stderr.Write($"stm: {name} is {notMockup} and not a mockup. A mockup's first line after its front matter is 'mockup'.\n");
			return 1;
		}

		if (options.Json)
		{
			stdout.Write(MockupProblemsJson(problems) + "\n");
		}
		else
		{
			foreach (var problem in problems)
			{
				stdout.Write(MockupProblemLine(name, problem) + "\n");
			}
		}

		return problems.Any(p => p.Severity == DiagnosticSeverity.Error) ? 1 : 0;
	}

	/// <summary>
	/// The problems of the parse, and when it parses, the warnings and the problems of a render of every state, as
	/// <c>stm render</c> draws it. <paramref name="notMockup"/> is the type of a source that parses as another type.
	/// </summary>
	private static List<MermaidDiagnostic> CheckMockup(string source, out string? notMockup)
	{
		notMockup = null;
		var problems = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(modules: [Mockup.Module], icons: BundledIcons.Default);
		try
		{
			if (mermaid.TryParse(source, out var document, out var diagnostics))
			{
				problems.AddRange(diagnostics);
				if (document!.DiagramType != Mockup.Module.DiagramType)
				{
					notMockup = $"the diagram type '{document.DiagramType}'";
					return problems;
				}

				mermaid.Render(document, new RenderOptions { Diagnostics = problems });
			}
			else
			{
				problems.AddRange(LimitCoded(mermaid, source, diagnostics));
			}
		}
		catch (MermaidResourceLimitException e)
		{
			problems.Add(e.Diagnostics[0] with { Code = LimitExceeded });
		}
		catch (MermaidParseException e)
		{
			problems.AddRange(e.Diagnostics);
		}

		return problems;
	}

	/// <summary>
	/// The diagnostics of a parse that failed, with the one of a resource limit given the code <see cref="LimitExceeded"/>.
	/// <see cref="Mermaid.TryParse"/> keeps the limit's exception to itself, so the source is parsed again to find it.
	/// </summary>
	private static IEnumerable<MermaidDiagnostic> LimitCoded(Mermaid mermaid, string source, IReadOnlyList<MermaidDiagnostic> diagnostics)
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

		return diagnostics.Select(d => d == limit ? d with { Code = LimitExceeded } : d);
	}

	/// <summary>A problem as a compiler prints it, such as <c>plans.mockup:5:5: error UnknownTag: 'detials' is not a tag. ...</c>.</summary>
	private static string MockupProblemLine(string name, MermaidDiagnostic problem)
	{
		var place = problem.Line > 0 ? string.Create(CultureInfo.InvariantCulture, $"{name}:{problem.Line}:{problem.Column}") : name;
		return $"{place}: {SeverityName(problem.Severity)} {problem.Code ?? NoCode}: {problem.Message}";
	}

	/// <summary>The problems as a JSON array of objects with their code, severity, message, line and column.</summary>
	private static string MockupProblemsJson(List<MermaidDiagnostic> problems)
	{
		using var buffer = new MemoryStream();
		using (var json = new Utf8JsonWriter(buffer, JsonOptions))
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
				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		return Encoding.UTF8.GetString(buffer.ToArray());
	}

	private static string SeverityName(DiagnosticSeverity severity) => severity switch
	{
		DiagnosticSeverity.Error => "error",
		DiagnosticSeverity.Warning => "warning",
		_ => "info",
	};

	private sealed record MockupOptions(string Mode, string? Input, bool Json)
	{
		public static MockupOptions? Parse(IReadOnlyList<string> args, out string? error)
		{
			string? mode = null;
			string? input = null;
			var json = false;
			error = null;
			for (var i = 1; i < args.Count && error is null; i++)
			{
				var arg = args[i];
				switch (arg)
				{
					case "--reference" or "--check":
						error = mode is null ? null : "mockup takes one of --reference and --check";
						mode = arg;
						break;
					case "--json":
						error = json ? $"{arg} is given twice" : null;
						json = true;
						break;
					case ['-', _, ..]:
						error = $"mockup has no option {arg}";
						break;
					default:
						error = input is null ? null : "mockup takes one input";
						input = arg;
						break;
				}
			}

			error ??= mode is null ? "mockup needs --reference or --check"
				: mode == "--reference" && input is not null ? "mockup --reference takes no input"
				: json && mode != "--check" ? "--json applies only to mockup --check"
				: null;
			return error is null ? new MockupOptions(mode!, input, json) : null;
		}
	}
}
