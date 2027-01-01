using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// The annotations of an ER diagram, which <c>docs/enhanced-diagrams.md</c> gives: the words it takes, the values they
/// hold, and the check of them once the whole source is read, because a <c>@group</c> may name a table below it.
/// </summary>
internal static class ErAnnotations
{
	public const int Table = AnnotationWords.FirstStatement;
	public const int Column = AnnotationWords.FirstStatement + 1;
	public const int Relationship = AnnotationWords.FirstStatement + 2;
	public const int Subgraph = AnnotationWords.FirstStatement + 3;

	/// <summary>A <c>direction</c> in a subgraph. One outside is a <see cref="AnnotationWords.Setting"/>.</summary>
	public const int Direction = AnnotationWords.FirstStatement + 4;

	/// <summary><c>classDef</c>, <c>class</c> or <c>style</c>.</summary>
	public const int Styling = AnnotationWords.FirstStatement + 5;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"An ER diagram",
		["a table", "a column", "a relationship", "a subgraph", "a direction", "a class or a style"],
		[
			new AnnotationWord("about", AnnotationValue.Some, "a text", 1 << Table),
			new AnnotationWord("rows", AnnotationValue.Some, "a number such as 8.4M", 1 << Table),
			new AnnotationWord("mark", AnnotationValue.Some, "a name or several with commas", (1 << AnnotationWords.Diagram) | (1 << Table) | (1 << Column), repeats: true),
			new AnnotationWord("values", AnnotationValue.Some, "values with commas", 1 << Column),
			new AnnotationWord("group", AnnotationValue.Some, "a name, a colon and the names of its tables", 1 << AnnotationWords.Diagram, repeats: true),
		]);

	/// <summary>Adds a warning for each value that is not one its word takes, and for each <c>@group</c> with a table the source does not have.</summary>
	public static void Check(ErDocument document, DiagramParseContext context)
	{
		HashSet<string>? tables = null;
		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			var annotation = document.DiagramAnnotations[i];
			if (annotation.Ignored || annotation.Value is not { } value)
			{
				continue;
			}

			if (annotation.Word == "mark" && Mark(value) is null)
			{
				AnnotationReader.RefuseValue(context, annotation, $"'@mark' above the keyword line takes a name, a colon and a text, and '{value}' is none.");
			}
			else if (annotation.Word == "group")
			{
				if (Group(value) is not { } group)
				{
					AnnotationReader.RefuseValue(context, Words, annotation);
					continue;
				}

				tables ??= TablesOf(document);
				foreach (var name in group.Tables)
				{
					if (!tables.Contains(name))
					{
						AnnotationReader.RefuseValue(context, annotation, $"'@group' names the table '{name}', which the source does not have.");
						break;
					}
				}
			}
		}

		Check(document.Statements, context);
	}

	private static void Check(List<ErStatement> statements, DiagramParseContext context)
	{
		foreach (var statement in statements)
		{
			Check(statement.Annotations, context);
			if (statement is ErEntity { Attributes: { } attributes })
			{
				foreach (var attribute in attributes)
				{
					Check(attribute.Annotations, context);
				}
			}
			else if (statement is ErSubgraph subgraph)
			{
				Check(subgraph.Statements, context);
			}
		}
	}

	private static void Check(IReadOnlyList<MermaidAnnotation> annotations, DiagramParseContext context)
	{
		for (var i = 0; i < annotations.Count; i++)
		{
			var annotation = annotations[i];
			if (annotation is { Ignored: false, Value: { } value } && annotation.Word switch
			{
				"rows" => !IsNumber(value),
				"mark" => Names(value) is null,
				"values" => List(value) is null,
				_ => false,
			})
			{
				AnnotationReader.RefuseValue(context, Words, annotation);
			}
		}
	}

	/// <summary>The name and the tables of a <c>@group</c>, or <c>null</c> when <paramref name="value"/> is none.</summary>
	public static (string Name, List<string> Tables)? Group(string value) =>
		Named(value, out var rest) is { } name && Names(rest) is { } tables ? (name, tables) : null;

	/// <summary>The name and the text of a <c>@mark</c> above the keyword line, or <c>null</c> when <paramref name="value"/> is none.</summary>
	public static (string Name, string Text)? Mark(string value) =>
		Named(value, out var rest) is { } name && rest.Length > 0 ? (name, rest.ToString()) : null;

	/// <summary>The names of a <c>@mark</c> above a table or a column, or <c>null</c> when <paramref name="value"/> is none.</summary>
	public static List<string>? Names(ReadOnlySpan<char> value) => FigureSyntax.ColonIn(value, quotes: true) < 0 ? List(value) : null;

	/// <summary>
	/// The items between the commas of <paramref name="value"/>, without the double quotes of one that holds a comma, or
	/// <c>null</c> when an item is empty or its quotes do not close.
	/// </summary>
	public static List<string>? List(ReadOnlySpan<char> value)
	{
		var items = new List<string>();
		while (true)
		{
			var comma = FigureSyntax.IndexOutsideQuotes(value, 0, ",");
			var item = (comma < 0 ? value : value[..comma]).Trim();
			if (item.Length > 0 && item[0] == '"')
			{
				item = item[1..];
				if (item.IndexOf('"') != item.Length - 1)
				{
					return null;
				}

				item = item[..^1].Trim();
			}

			if (item.Length == 0)
			{
				return null;
			}

			items.Add(item.ToString());
			if (comma < 0)
			{
				return items;
			}

			value = value[(comma + 1)..];
		}
	}

	/// <summary>Whether <paramref name="value"/> is a number as people write one: <c>420</c>, <c>8.4M</c>, <c>1,200,000</c> or <c>12 k</c>.</summary>
	public static bool IsNumber(ReadOnlySpan<char> value)
	{
		var at = 0;
		while (at < value.Length && (char.IsAsciiDigit(value[at])
			|| (value[at] is '.' or ',' or ' ' && at > 0 && char.IsAsciiDigit(value[at - 1]) && at + 1 < value.Length && char.IsAsciiDigit(value[at + 1]))))
		{
			at++;
		}

		return at > 0 && value[at..].TrimStart(' ') is "" or "k" or "K" or "M" or "B" or "T";
	}

	/// <summary>The one name before the colon of <paramref name="value"/>, and the text after it, or <c>null</c> without one.</summary>
	private static string? Named(ReadOnlySpan<char> value, out ReadOnlySpan<char> rest)
	{
		rest = default;
		var colon = FigureSyntax.ColonIn(value, quotes: true);
		if (colon < 0 || List(value[..colon]) is not { Count: 1 } names)
		{
			return null;
		}

		rest = value[(colon + 1)..].Trim();
		return names[0];
	}

	/// <summary>The tables that the statements give or that a relationship names. An end that names a subgraph is none.</summary>
	private static HashSet<string> TablesOf(ErDocument document)
	{
		var tables = new HashSet<string>(StringComparer.Ordinal);
		var subgraphs = new HashSet<string>(StringComparer.Ordinal);
		Collect(document.Statements, tables, subgraphs);
		foreach (var id in subgraphs)
		{
			_ = tables.Remove(id);
		}

		return tables;
	}

	private static void Collect(List<ErStatement> statements, HashSet<string> tables, HashSet<string> subgraphs)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case ErEntity entity:
					_ = tables.Add(entity.Name);
					break;
				case ErRelationship relationship:
					_ = tables.Add(relationship.EntityA);
					_ = tables.Add(relationship.EntityB);
					break;
				case ErSubgraph subgraph:
					_ = subgraphs.Add(subgraph.Id.Trim());
					Collect(subgraph.Statements, tables, subgraphs);
					break;
			}
		}
	}
}
