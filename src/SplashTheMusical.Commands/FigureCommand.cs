using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Commands;

/// <summary><c>stm figure</c>: the figure language on one page, the problems of a figure file, and the figure a flowchart converts to.</summary>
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
			if (arg is "--reference" or "--check" or "--from-flowchart")
			{
				error = mode is null ? null : "figure takes one of --reference, --check and --from-flowchart";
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

		error ??= mode is null ? "figure needs --reference, --check or --from-flowchart"
			: mode == "--reference" && input is not null ? "figure --reference takes no input"
			: mode != "--check" && json ? "--json applies only to figure --check"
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

		var fromStdin = input is null or "-";
		var source = fromStdin ? host.ReadStdin() : host.ReadText(input!);
		var name = fromStdin ? "<stdin>" : input!;
		return mode == "--check" ? Check(source, name, json, host) : Convert(source, name, host);
	}

	/// <summary>Prints the problems of the parse and, when it gave a figure without an error, the warnings of its render.</summary>
	private static int Check(string source, string name, bool json, IStmHost host)
	{
		var problems = new List<MermaidDiagnostic>();
		if (Parse(source, host, problems) is not { } document)
		{
			for (var i = 0; i < problems.Count; i++)
			{
				problems[i] = KeywordNamed(problems[i]);
			}
		}
		else if (document.DiagramType != FigureDocument.Type)
		{
			host.WriteStderr($"stm: {name} is the diagram type '{document.DiagramType}' and not a figure. A figure's first line after its front matter is 'figure' and its title.\n");
			return 1;
		}
		else if (document is FigureDocument figure && figure.PartsNotDrawn() is { Count: > 0 } parts)
		{
			foreach (var part in parts)
			{
				problems.Add(new MermaidDiagnostic(
					DiagnosticSeverity.Warning,
					$"STM reads and writes '{part.Word}' and does not draw it yet, so it refuses to draw this figure. Leave it out where the picture is needed now.",
					part.Line,
					part.Column)
				{ Code = FigureProblems.NotBuilt, Length = part.Word.Length });
			}
		}
		else if (!HasError(problems))
		{
			Draw(document, host, problems);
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

		return HasError(problems) ? 1 : 0;
	}

	/// <summary>Adds the warnings of a render of <paramref name="document"/>, as <c>stm render</c> draws it, to <paramref name="problems"/>.</summary>
	private static void Draw(MermaidDocument document, IStmHost host, List<MermaidDiagnostic> problems)
	{
		var mermaid = new Mermaid(modules: SchemaModules.All, icons: host.Icons);
		var options = new RenderOptions { Diagnostics = problems };
		try
		{
			_ = mermaid.Render(document, options);
		}
		catch (MermaidResourceLimitException e)
		{
			problems.Add(e.Diagnostics[0] with { Code = CheckOutput.LimitExceeded });
		}
	}

	/// <summary>
	/// Writes the figure the flowchart <paramref name="source"/> converts to on stdout, and two lists on stderr: what of
	/// the flowchart is not kept, under <paramref name="name"/>, and the problems <c>--check</c> gives the figure, under
	/// <c>&lt;stdout></c> with their place in it.
	/// </summary>
	/// <returns>0, or 1 when the source is no flowchart, holds no node or converts to a figure with an error.</returns>
	private static int Convert(string source, string name, IStmHost host)
	{
		var problems = new List<MermaidDiagnostic>();
		var document = Parse(source, host, problems);
		if (document is not null and not FlowchartDocument)
		{
			host.WriteStderr($"stm: {name} is the diagram type '{document.DiagramType}' and not a flowchart. A flowchart's first line after its front matter is 'flowchart' and a direction.\n");
			return 1;
		}

		var figure = document is FlowchartDocument flowchart ? FigureFromFlowchart.Convert(flowchart, problems) : null;
		WriteProblems(name, problems, host);
		if (figure is null)
		{
			return 1;
		}

		var text = new Mermaid().Write(figure);
		host.WriteStdout(text);
		var left = new List<MermaidDiagnostic>();
		_ = Parse(text, host, left);
		WriteProblems("<stdout>", left, host);
		return HasError(left) ? 1 : 0;
	}

	/// <summary>The document of <paramref name="source"/>, or <c>null</c> when it does not parse. Each problem is added to <paramref name="problems"/>.</summary>
	private static MermaidDocument? Parse(string source, IStmHost host, List<MermaidDiagnostic> problems)
	{
		var mermaid = new Mermaid(modules: SchemaModules.All, icons: host.Icons);
		if (!mermaid.TryParse(source, out var document, out var diagnostics))
		{
			CheckOutput.LimitCoded(mermaid, source, diagnostics, problems);
			return null;
		}

		problems.AddRange(diagnostics);
		return document;
	}

	private static void WriteProblems(string name, List<MermaidDiagnostic> problems, IStmHost host)
	{
		foreach (var problem in problems)
		{
			host.WriteStderr(CheckOutput.ProblemLine(name, problem) + "\n");
		}
	}

	private static bool HasError(List<MermaidDiagnostic> problems) =>
		problems.Exists(static problem => problem.Severity == DiagnosticSeverity.Error);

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
