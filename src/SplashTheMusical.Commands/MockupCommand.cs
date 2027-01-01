using System.Buffers;
using System.Text;
using System.Text.Json;

// Mockup is experimental, and swim compiles the unit without the project's NoWarn.
#pragma warning disable STM0001

namespace SplashTheMusical.Commands;

/// <summary>
/// <c>stm mockup</c>: the format of a mockup on one page, the problems of a mockup file, the components of a
/// registry's libraries, and the mockup an HTML prototype or a schema converts to.
/// </summary>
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

		if (options.Mode == "--components")
		{
			if (options.Files.Build(host, null) is not { } registry)
			{
				return 1;
			}

			host.WriteStdout(options.Json ? ComponentsJson(registry.Components) + "\n" : ComponentsText(registry.Components));
			return 0;
		}

		var fromStdin = options.Input is null or "-";
		var source = fromStdin ? host.ReadStdin() : host.ReadText(options.Input!);
		var name = fromStdin ? "<stdin>" : options.Input!;
		if (options.Mode is "--from-html" or "--from-schema")
		{
			return Convert(options, source, name, host);
		}

		var problems = new List<MermaidDiagnostic>();
		var built = options.Files.Build(host, problems);
		var notMockup = new string?[1];
		if (built is not null)
		{
			Check(source, host, built, problems, notMockup);
		}

		if (notMockup[0] is { } type)
		{
			host.WriteStderr($"stm: {name} is {type} and not a mockup. A mockup's first line after its front matter is 'mockup'.\n");
			return 1;
		}

		if (options.Json)
		{
			host.WriteStdout(ProblemsJson(problems, options.Files) + "\n");
		}
		else
		{
			foreach (var problem in problems)
			{
				host.WriteStdout(ProblemLine(problem.File is { } file ? options.Files.PathOf(file) : name, problem) + "\n");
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
	/// Writes the mockup the HTML prototype or the schema <paramref name="source"/> converts to on stdout, and each problem
	/// on stderr with its place in the source, such as a tag it drops.
	/// </summary>
	/// <returns>0, or 1 when the source converts to no mockup or the mockup has an error.</returns>
	private static int Convert(MockupOptions options, string source, string name, IStmHost host)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		string? mockup;
		try
		{
			mockup = options.Mode == "--from-html"
				? Mockup.FromHtml(source, diagnostics, options.Width)
				: Mockup.FromSchema(source, diagnostics, options.Width, options.Focus);
		}
		catch (MermaidResourceLimitException e)
		{
			diagnostics.Add(e.Diagnostics[0] with { Code = LimitExceeded });
			mockup = null;
		}

		var failed = mockup is null;
		foreach (var diagnostic in diagnostics)
		{
			host.WriteStderr(ProblemLine(name, diagnostic) + "\n");
			failed |= diagnostic.Severity == DiagnosticSeverity.Error;
		}

		if (mockup is not null)
		{
			host.WriteStdout(mockup);
		}

		return failed ? 1 : 0;
	}

	/// <summary>
	/// Adds the problems of the parse to <paramref name="problems"/>, and when it parses, the warnings and the problems
	/// of a render of every state, as <c>stm render</c> draws it. <paramref name="notMockup"/>'s one element is the type
	/// of a source that parses as another type.
	/// </summary>
	private static void Check(string source, IStmHost host, MockupRegistry registry, List<MermaidDiagnostic> problems, string?[] notMockup)
	{
		var mermaid = new Mermaid(modules: [Mockup.ModuleWith(registry), .. SchemaModules.All], icons: host.Icons);
		try
		{
			if (mermaid.TryParse(source, out var document, out var diagnostics))
			{
				problems.AddRange(diagnostics);
				if (document!.DiagramType != Mockup.Module.DiagramType)
				{
					notMockup[0] = $"the diagram type '{document.DiagramType}'";
					return;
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

	/// <summary>
	/// The problems as a JSON array of objects with their code, severity, message, line and column, and the path of the
	/// file of a problem in a preset or a library.
	/// </summary>
	private static string ProblemsJson(List<MermaidDiagnostic> problems, MockupFileOptions files)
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
					json.WriteString("file", files.PathOf(file));
				}

				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	/// <summary>
	/// Each component with its library, then a line for each prop with its default or <c>required</c>, for each named
	/// slot, and <c>takes children</c> when it has the default slot, with an empty line between components.
	/// </summary>
	private static string ComponentsText(IReadOnlyList<MockupComponentInfo> components)
	{
		var text = new StringBuilder();
		foreach (var component in components)
		{
			if (text.Length > 0)
			{
				text.Append('\n');
			}

			text.Append(component.Name).Append(", library ").Append(component.Library).Append('\n');
			foreach (var prop in component.Props)
			{
				text.Append("  prop ").Append(prop.Name);
				if (prop.Default is { } value)
				{
					text.Append(" = \"").Append(value).Append("\"\n");
				}
				else
				{
					text.Append(", required\n");
				}
			}

			foreach (var slot in component.Slots)
			{
				if (slot.Length > 0)
				{
					text.Append("  slot ").Append(slot).Append('\n');
				}
			}

			if (TakesChildren(component))
			{
				text.Append("  takes children\n");
			}
		}

		return text.ToString();
	}

	/// <summary>
	/// The components as a JSON array of objects with their name, library, props with their default, <c>null</c> for
	/// one a use must give, the names of their named slots, and whether a use's children are drawn.
	/// </summary>
	private static string ComponentsJson(IReadOnlyList<MockupComponentInfo> components)
	{
		var buffer = new ArrayBufferWriter<byte>(4096);
		using (var json = new Utf8JsonWriter(buffer, AnimateCommand.JsonOptions))
		{
			json.WriteStartArray();
			foreach (var component in components)
			{
				json.WriteStartObject();
				json.WriteString("name", component.Name);
				json.WriteString("library", component.Library);
				json.WriteStartArray("props");
				foreach (var prop in component.Props)
				{
					json.WriteStartObject();
					json.WriteString("name", prop.Name);
					if (prop.Default is { } value)
					{
						json.WriteString("default", value);
					}
					else
					{
						json.WriteNull("default");
					}

					json.WriteEndObject();
				}

				json.WriteEndArray();
				json.WriteStartArray("slots");
				foreach (var slot in component.Slots)
				{
					if (slot.Length > 0)
					{
						json.WriteStringValue(slot);
					}
				}

				json.WriteEndArray();
				json.WriteBoolean("children", TakesChildren(component));
				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	/// <summary>Whether the component has the default slot, which a use's children are drawn in.</summary>
	private static bool TakesChildren(MockupComponentInfo component)
	{
		foreach (var slot in component.Slots)
		{
			if (slot.Length == 0)
			{
				return true;
			}
		}

		return false;
	}

	private static string SeverityName(DiagnosticSeverity severity) => severity switch
	{
		DiagnosticSeverity.Error => "error",
		DiagnosticSeverity.Warning => "warning",
		_ => "info",
	};

	/// <summary>
	/// The options of mockup: one of <c>--reference</c>, <c>--check</c>, <c>--components</c>, <c>--from-html</c> and
	/// <c>--from-schema</c>, an input, <c>--json</c>, the files of the registry, the canvas's width of the two conversions,
	/// and the focus of <c>--from-schema</c>.
	/// </summary>
	private sealed class MockupOptions
	{
		public string Mode { get; private set; } = "";

		public string? Input { get; private set; }

		public bool Json { get; private set; }

		/// <summary>The canvas's width <c>--width</c> gives, or 800 for <c>--from-html</c> and 480 for <c>--from-schema</c>.</summary>
		public double Width { get; private set; }

		/// <summary>The body or the schema <c>--from-schema</c> converts, or <c>null</c> for the root.</summary>
		public string? Focus { get; private set; }

		public MockupFileOptions Files { get; } = new();

		/// <summary>The options of <paramref name="args"/>, or null with the usage error in <paramref name="error"/>'s one element.</summary>
		public static MockupOptions? Parse(IReadOnlyList<string> args, string?[] error)
		{
			var options = new MockupOptions();
			string? mode = null;
			string? problem = null;
			string? width = null;
			var fileError = new string?[1];
			for (var i = 1; i < args.Count && problem is null; i++)
			{
				var arg = args[i];
				var taken = options.Files.Take(args, i, fileError);
				if (taken > 0)
				{
					problem = fileError[0];
					i += taken - 1;
				}
				else if (arg is "--reference" or "--check" or "--components" or "--from-html" or "--from-schema")
				{
					problem = mode is null ? null : "mockup takes one of --reference, --check, --components, --from-html and --from-schema";
					mode = arg;
				}
				else if (arg == "--width")
				{
					problem = width is not null ? $"{arg} is given twice" : i + 1 >= args.Count ? $"{arg} needs a value" : null;
					width = i + 1 < args.Count ? args[++i] : "";
				}
				else if (arg == "--focus")
				{
					problem = options.Focus is not null ? $"{arg} is given twice" : i + 1 >= args.Count ? $"{arg} needs a value" : null;
					options.Focus = i + 1 < args.Count ? args[++i] : "";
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

			var converts = mode is "--from-html" or "--from-schema";
			problem ??= mode is null ? "mockup needs --reference, --check, --components, --from-html or --from-schema"
				: mode != "--check" && !converts && options.Input is not null ? $"mockup {mode} takes no input"
				: options.Json && (converts || mode == "--reference") ? "--json applies only to mockup --check and --components"
				: (converts || mode == "--reference") && options.Files.First is { } first ? $"{first} does not apply to mockup {mode}"
				: width is not null && !converts ? "--width applies only to mockup --from-html and --from-schema"
				: options.Focus is not null && mode != "--from-schema" ? "--focus applies only to render and mockup --from-schema"
				: width is not null && !TryWidth(width, out _) ? $"--width needs a number of pixels above 0 and at most 100000, not '{width}'"
				: null;
			error[0] = problem;
			if (problem is not null)
			{
				return null;
			}

			options.Mode = mode!;
			options.Width = mode == "--from-schema" ? 480 : 800;
			if (width is not null && TryWidth(width, out var given))
			{
				options.Width = given;
			}

			return options;
		}

		private static bool TryWidth(string text, out double pixels) =>
			double.TryParse(text, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out pixels)
			&& pixels > 0
			&& pixels <= 100_000;
	}
}
