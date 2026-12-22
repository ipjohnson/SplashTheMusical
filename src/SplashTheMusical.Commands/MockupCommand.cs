using System.Buffers;
using System.Text;
using System.Text.Json;

// Mockup is experimental, and swim compiles the unit without the project's NoWarn.
#pragma warning disable STM0001

namespace SplashTheMusical.Commands;

/// <summary><c>stm mockup</c>: the format of a mockup on one page, and the problems of a mockup file.</summary>
internal static class MockupCommand
{
	/// <summary>The code of a problem the core gives without one, such as one of the front matter.</summary>
	private const string NoCode = "Source";

	/// <summary>The code of a source past one of its <see cref="ResourceLimits"/>, as an animation's problem has it.</summary>
	private const string LimitExceeded = "LimitExceeded";

	/// <returns>0 on success, 1 when the file is refused or has an error, and 2 on a usage error.</returns>
	public static int Run(IReadOnlyList<string> args, IStmHost host)
	{
		var error = new string?[1];
		if (MockupOptions.Parse(args, error) is not { } options)
		{
			return StmCommand.UsageError(host, error[0]);
		}

		if (options.Mode == "--reference")
		{
			host.WriteStdout(Mockup.Reference);
			return 0;
		}

		var fromStdin = options.Input is null or "-";
		var source = fromStdin ? host.ReadStdin() : host.ReadText(options.Input!);
		var name = fromStdin ? "<stdin>" : options.Input!;
		var notMockup = new string?[1];
		var problems = Check(source, host, notMockup);
		if (notMockup[0] is { } type)
		{
			host.WriteStderr($"stm: {name} is {type} and not a mockup. A mockup's first line after its front matter is 'mockup'.\n");
			return 1;
		}

		if (options.Json)
		{
			host.WriteStdout(ProblemsJson(problems) + "\n");
		}
		else
		{
			foreach (var problem in problems)
			{
				host.WriteStdout(ProblemLine(name, problem) + "\n");
			}
		}

		foreach (var problem in problems)
		{
			if (problem.Severity == DiagnosticSeverity.Error)
			{
				return 1;
			}
		}

		return 0;
	}

	/// <summary>
	/// The problems of the parse, and when it parses, the warnings and the problems of a render of every state, as
	/// <c>stm render</c> draws it. <paramref name="notMockup"/>'s one element is the type of a source that parses as
	/// another type.
	/// </summary>
	private static List<MermaidDiagnostic> Check(string source, IStmHost host, string?[] notMockup)
	{
		var problems = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(modules: [Mockup.Module], icons: host.Icons);
		try
		{
			if (mermaid.TryParse(source, out var document, out var diagnostics))
			{
				problems.AddRange(diagnostics);
				if (document!.DiagramType != Mockup.Module.DiagramType)
				{
					notMockup[0] = $"the diagram type '{document.DiagramType}'";
					return problems;
				}

				mermaid.Render(document, new RenderOptions { Diagnostics = problems });
			}
			else
			{
				LimitCoded(mermaid, source, diagnostics, problems);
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
	/// Adds the diagnostics of a parse that failed to <paramref name="problems"/>, with the one of a resource limit given
	/// the code <see cref="LimitExceeded"/>. <see cref="Mermaid.TryParse"/> keeps the limit's exception to itself, so the
	/// source is parsed again to find it.
	/// </summary>
	private static void LimitCoded(Mermaid mermaid, string source, IReadOnlyList<MermaidDiagnostic> diagnostics, List<MermaidDiagnostic> problems)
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
	private static string ProblemLine(string name, MermaidDiagnostic problem)
	{
		var place = problem.Line > 0 ? $"{name}:{problem.Line}:{problem.Column}" : name;
		return $"{place}: {SeverityName(problem.Severity)} {problem.Code ?? NoCode}: {problem.Message}";
	}

	/// <summary>The problems as a JSON array of objects with their code, severity, message, line and column.</summary>
	private static string ProblemsJson(List<MermaidDiagnostic> problems)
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

	/// <summary>The options of mockup: one of <c>--reference</c> and <c>--check</c>, an input, and <c>--json</c>.</summary>
	private sealed class MockupOptions
	{
		public string Mode { get; private set; } = "";

		public string? Input { get; private set; }

		public bool Json { get; private set; }

		/// <summary>The options of <paramref name="args"/>, or null with the usage error in <paramref name="error"/>'s one element.</summary>
		public static MockupOptions? Parse(IReadOnlyList<string> args, string?[] error)
		{
			var options = new MockupOptions();
			string? mode = null;
			string? problem = null;
			for (var i = 1; i < args.Count && problem is null; i++)
			{
				var arg = args[i];
				if (arg is "--reference" or "--check")
				{
					problem = mode is null ? null : "mockup takes one of --reference and --check";
					mode = arg;
				}
				else if (arg == "--json")
				{
					problem = options.Json ? $"{arg} is given twice" : null;
					options.Json = true;
				}
				else if (arg.Length > 1 && arg[0] == '-')
				{
					problem = $"mockup has no option {arg}";
				}
				else
				{
					problem = options.Input is null ? null : "mockup takes one input";
					options.Input = arg;
				}
			}

			problem ??= mode is null ? "mockup needs --reference or --check"
				: mode == "--reference" && options.Input is not null ? "mockup --reference takes no input"
				: options.Json && mode != "--check" ? "--json applies only to mockup --check"
				: null;
			error[0] = problem;
			if (problem is not null)
			{
				return null;
			}

			options.Mode = mode!;
			return options;
		}
	}
}
