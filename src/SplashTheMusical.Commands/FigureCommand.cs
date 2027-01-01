using SplashTheMusical.Diagrams.Figure;

namespace SplashTheMusical.Commands;

/// <summary><c>stm figure</c>: the figure language on one page, and the problems of a figure file.</summary>
internal static class FigureCommand
{
	/// <returns>0 on success, 1 when the file is refused or has an error, and 2 on a usage error.</returns>
	public static int Run(IReadOnlyList<string> args, IStmHost host)
	{
		string? mode = null;
		string? input = null;
		string? error = null;
		var json = false;
		for (var i = 1; i < args.Count && error is null; i++)
		{
			var arg = args[i];
			if (arg is "--reference" or "--check")
			{
				error = mode is null ? null : "figure takes one of --reference and --check";
				mode = arg;
			}
			else if (arg == "--json")
			{
				error = json ? $"{arg} is given twice" : null;
				json = true;
			}
			else if (arg.Length > 1 && arg[0] == '-')
			{
				error = $"figure has no option {arg}";
			}
			else
			{
				error = input is null ? null : "figure takes one input";
				input = arg;
			}
		}

		error ??= mode is null ? "figure needs --reference or --check"
			: mode == "--reference" && input is not null ? "figure --reference takes no input"
			: mode == "--reference" && json ? "--json applies only to figure --check"
			: null;
		if (error is not null)
		{
			return StmCommand.UsageError(host, error);
		}

		if (mode == "--reference")
		{
			host.WriteStdout(FigureReference.Text);
			return 0;
		}

		return Check(input, json, host);
	}

	/// <summary>Prints the problems of the parse. No figure is drawn yet, so a render has none to add.</summary>
	private static int Check(string? input, bool json, IStmHost host)
	{
		var fromStdin = input is null or "-";
		var source = fromStdin ? host.ReadStdin() : host.ReadText(input!);
		var name = fromStdin ? "<stdin>" : input!;
		var problems = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(modules: SchemaModules.All, icons: host.Icons);
		if (!mermaid.TryParse(source, out var document, out var diagnostics))
		{
			CheckOutput.LimitCoded(mermaid, source, diagnostics, problems);
			for (var i = 0; i < problems.Count; i++)
			{
				problems[i] = KeywordNamed(problems[i]);
			}
		}
		else if (document!.DiagramType != FigureDocument.Type)
		{
			host.WriteStderr($"stm: {name} is the diagram type '{document.DiagramType}' and not a figure. A figure's first line after its front matter is 'figure' and its title.\n");
			return 1;
		}
		else
		{
			problems.AddRange(diagnostics);
		}

		if (json)
		{
			host.WriteStdout(CheckOutput.ProblemsJson(problems, null) + "\n");
		}
		else
		{
			foreach (var problem in problems)
			{
				host.WriteStdout(CheckOutput.ProblemLine(name, problem) + "\n");
			}
		}

		return problems.Exists(static problem => problem.Severity == DiagnosticSeverity.Error) ? 1 : 0;
	}

	/// <summary>The problem of a source with no keyword says to write one, and every other problem stays as it is.</summary>
	private static MermaidDiagnostic KeywordNamed(MermaidDiagnostic problem) =>
		problem.Message.StartsWith(Mermaid.NoTypeDetected, StringComparison.Ordinal)
			? problem with
			{
				Code = FigureProblems.NoKeyword,
				Message = "The source does not start with the keyword 'figure'. Write 'figure <title>' as its first line, in lower case and with no fence around the source.",
			}
			: problem;
}
