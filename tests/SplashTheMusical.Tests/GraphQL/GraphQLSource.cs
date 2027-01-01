using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.GraphQL;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.GraphQL;

/// <summary>Reads GraphQL schemas with <see cref="GraphQLReader"/>, and writes what it keeps as lines a test compares.</summary>
internal static class GraphQLSource
{
	private static readonly ResourceLimits NoDeadline = ResourceLimits.Default with { RenderDeadline = null };

	/// <summary>The document of <paramref name="source"/>, which has its keyword line, and its errors. <see cref="GraphQLLevelsTests"/> holds the warnings.</summary>
	public static (GraphQLDocument? Document, List<string> Problems) Read(string source, ResourceLimits? limits = null, CancellationToken token = default)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var document = GraphQLReader.Read(source, new DiagramParseContext(GraphQLDocument.Type, 0, limits ?? NoDeadline, diagnostics, token));
		return (document, [.. diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.ToString())]);
	}

	/// <summary>The definitions of <paramref name="schema"/>, which starts on line 2 and has no error.</summary>
	public static IReadOnlyList<GraphQLDefinition> Definitions(string schema)
	{
		var (document, problems) = Read("graphql\n" + schema);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		NotNull(document).Text.Should().Be(schema);
		return document!.Definitions;
	}

	public static List<string> Problems(string schema)
	{
		var (document, problems) = Read("graphql\n" + schema);
		document.Should().BeNull();
		return problems;
	}

	/// <summary>A line for each definition, field, argument and enum value, with its place first.</summary>
	public static List<string> Describe(IEnumerable<GraphQLDefinition> definitions)
	{
		var lines = new List<string>();
		foreach (var definition in definitions)
		{
			var line = new StringBuilder($"{At(definition.Place)} {(definition.IsExtension ? "extend " : "")}{definition.Kind} {definition.Name}".TrimEnd());
			Append(line, " implements ", definition.Interfaces.Select(i => $"{i.Name} {At(i.Place)}"));
			Append(line, " = ", definition.Members.Select(m => $"{m.Name} {At(m.Place)}"));
			Append(line, definition.IsRepeatable ? " repeatable on " : " on ", definition.Locations);
			lines.Add(line + End(definition.Directives, definition.Description));
			AddFields(lines, "  ", definition.Arguments);
			AddFields(lines, "  ", definition.Fields);
			lines.AddRange(definition.Values.Select(v => $"  {At(v.Place)} {v.Name}{End(v.Directives, v.Description)}"));
		}

		return lines;
	}

	private static void AddFields(List<string> lines, string indent, IReadOnlyList<GraphQLField> fields)
	{
		foreach (var field in fields)
		{
			var value = field.Default is null ? "" : $" = {field.Default.Text}";
			lines.Add($"{indent}{At(field.Place)} {field.Name}: {field.Type.Text} ({field.Type.Name} {At(field.Type.Place)}){value}{End(field.Directives, field.Description)}");
			AddFields(lines, indent + "  ", field.Arguments);
		}
	}

	private static void Append(StringBuilder line, string before, IEnumerable<string> parts)
	{
		if (parts.Any())
		{
			line.Append(before).AppendJoin(", ", parts);
		}
	}

	private static string End(IReadOnlyList<GraphQLDirective> directives, string? description)
	{
		var end = new StringBuilder();
		foreach (var directive in directives)
		{
			end.Append($" @{directive.Name}");
			if (directive.Arguments.Count > 0)
			{
				end.Append($"({string.Join(", ", directive.Arguments.Select(a => $"{a.Name}: {a.Value.Text}"))})");
			}
		}

		return end + (description is null ? "" : $" # {description.Replace("\n", "|", StringComparison.Ordinal)}");
	}

	private static string At(YamlSpan place) => $"{place.Line}:{place.Column}+{place.Length}";
}
