using CsCheck;
using SplashTheMusical.Diagrams.GraphQL;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random GraphQL schemas, read by the parser as a host's text would be: definitions and extensions of every kind, with
/// names from a small list, so types name themselves and each other, are defined twice, are extended as another kind or
/// are not defined. Some documents get a front matter title.
/// </summary>
internal static class GraphQLGenerator
{
	private static readonly Gen<string> Name = Gen.OneOf("Query", "Mutation", "Order", "Customer", "Node", "Size", "type", "returns", "on");

	private static readonly Gen<string> TypeName = Gen.OneOf(Name, Gen.OneOf("Int", "ID", "String", "__Type", "Elsewhere"));

	private static readonly Gen<string> Type =
		from name in TypeName
		from form in Gen.OneOf("{0}", "{0}!", "[{0}]", "[{0}!]!", "[ [{0}] ! ]")
		select string.Format(System.Globalization.CultureInfo.InvariantCulture, form, name);

	private static readonly Gen<string> Value = Gen.OneOf("1", "-2.5e3", "null", "true", "OPEN", "\"a \\\" b\"", "[1, 2]", "{a: {b: []}}", "\"\"\"\n  two\n    lines\n\"\"\"");

	private static readonly Gen<string> Directives = Gen.OneOf(
		Gen.Const(""),
		Gen.Const(" @deprecated"),
		Gen.Const(" @deprecated(reason: \"Use\\nid\")"),
		from name in Name from value in Value select $" @{name}(a: {value}, b: {value})");

	private static readonly Gen<string> Description =
		from text in GenText.Line
		from form in Gen.Int[0, 3]
		select form switch
		{
			0 => $"\"{text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"\n",
			1 => $"\"\"\"\n{text.Replace("\"", "'", StringComparison.Ordinal)}\n\"\"\"\n",
			2 => $"# {text}\n",
			_ => "",
		};

	private static readonly Gen<string> Input =
		from description in Description
		from name in Name
		from type in Type
		from value in Gen.OneOf(Gen.Const(""), Value.Select(v => " = " + v))
		from directives in Directives
		select $"{description}{name}: {type}{value}{directives}";

	private static readonly Gen<string> Field =
		from description in Description
		from name in Name
		from arguments in Input.Array[0, 3]
		from type in Type
		from directives in Directives
		select $"{description}{name}{(arguments.Length == 0 ? "" : $"({string.Join(", ", arguments)})")}: {type}{directives}";

	private static readonly Gen<string> Definition = Gen.OneOf(
		Head("schema", Gen.Const("")).Select(h => h + " { query: Query subscription: Order }"),
		Head("extend schema", Gen.Const("")).Select(h => h + " { mutation: Mutation }"),
		Head("scalar", Name),
		Head("extend scalar", Name).Select(h => h + " @a"),
		Fields("type", Field),
		Fields("extend type", Field),
		Fields("interface", Field),
		Fields("input", Input),
		Fields("extend input", Input),
		from head in Head("union", Name) from members in TypeName.Array[1, 4] select $"{head} = {string.Join(" | ", members)}",
		from head in Head("enum", Name) from values in Name.Array[1, 4] from directives in Directives select $"{head} {{ {string.Join(directives + " ", values)} }}",
		from name in Name from arguments in Input.Array[1, 3] from repeats in Gen.OneOf("", " repeatable") select $"directive @{name}({string.Join(" ", arguments)}){repeats} on | OBJECT | ENUM");

	public static Gen<GraphQLDocument> Document { get; } =
		from definitions in Definition.Array[1, 8]
		from title in GenText.Line.OrNull()
		from end in Gen.OneOf("", "\n", "\r\n\n")
		select Parse("graphql\n" + string.Join("\n", definitions) + end, title);

	private static Gen<string> Head(string keyword, Gen<string> name) =>
		from description in keyword.StartsWith("extend", StringComparison.Ordinal) ? Gen.Const("") : Description
		from named in name
		from directives in Directives
		select $"{description}{keyword} {named}{directives}";

	private static Gen<string> Fields(string keyword, Gen<string> field) =>
		from head in Head(keyword, keyword is "input" or "extend input" ? Name : Gen.OneOf(Name, from name in Name from other in TypeName select $"{name} implements {other}"))
		from fields in field.Array[1, 4]
		select $"{head} {{ {string.Join("\n", fields)} }}";

	private static GraphQLDocument Parse(string text, string? title)
	{
		var document = (GraphQLDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}
}
