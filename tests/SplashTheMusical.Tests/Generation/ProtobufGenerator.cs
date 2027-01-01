using CsCheck;
using SplashTheMusical.Diagrams.Protobuf;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random <c>.proto</c> files, read by the parser as a host's text would be: services, messages in messages, enums, groups
/// and <c>extend</c> blocks, whose types are names from a small list, so they name themselves, each other, a declaration
/// further out or none. A name has the number of its declaration, because a scope declares a name once. Some documents get
/// a front matter title.
/// </summary>
internal static class ProtobufGenerator
{
	private static readonly Gen<string> Type = Gen.OneOf(
		"string", "int32", "bytes", "A0", "A1", "A0.A0", "A1.A2", ".A0", ".shop.v1.A0", "v1.A1", "shop.v1.A0.A1", "E3", "google.protobuf.Any");

	private static readonly Gen<string> Comment =
		from text in GenText.Line
		from form in Gen.Int[0, 3]
		select form switch
		{
			0 => $"// {text}\n",
			// Taking "*/" out would leave one in "**//".
			1 => $"/* {text.Replace("*/", "* /", StringComparison.Ordinal)}\n * more\n */\n",
			_ => "",
		};

	private static readonly Gen<string> Options = Gen.OneOf("", " [deprecated = true]", " [default = -1, (a.b).c = { d: \"e\" }]", " [json_name = 'a' \"b\"]");

	// {0} is the number of the field among those of its scope.
	private static readonly Gen<string> Field =
		from comment in Comment
		from label in Gen.OneOf("", "optional ", "required ", "repeated ")
		from type in Type
		from options in Options
		from form in Gen.Int[0, 6]
		select form switch
		{
			0 => $"{comment}map<string, {type}> f# = #;",
			1 => $"{comment}{label}group G# = # {{ {type} f1 = 1; }}",
			2 => $"{comment}oneof o# {{ {type} f# = #; }}",
			_ => $"{comment}{label}{type} f# = #{options};",
		};

	private static readonly Gen<string> Enum =
		from comment in Comment
		from numbers in Gen.Int.Array[1, 4]
		from options in Options
		select $"{comment}enum E# {{ {string.Concat(numbers.Select((n, i) => $"V#_{i} = {n}{options}; "))}reserved -5 to -2, 9 to max; }}";

	private static readonly Gen<string> Service =
		from comment in Comment
		from types in Type.Where(t => !ProtobufType.IsScalarName(t)).Array[2, 6]
		from stream in Gen.OneOf("", "stream ")
		select $"{comment}service S# {{ {string.Concat(types.Skip(1).Select((t, i) => $"rpc R{i}({stream}{types[0]}) returns ({t}); "))}}}";

	private static readonly Gen<string> Extend =
		from type in Type.Where(t => !ProtobufType.IsScalarName(t))
		from field in Type
		select $"extend {type} {{ optional {field} x# = 1#; }}";

	private static readonly Gen<string> Message = Messages(2);

	public static Gen<ProtobufDocument> Document { get; } =
		from syntax in Gen.OneOf("", "syntax = \"proto3\";\n", "syntax = 'proto2';\n", "edition = \"2024\";\n")
		from package in Gen.OneOf("", "package shop.v1;\n", "package A0;\n")
		from declarations in Gen.OneOf(Message, Message, Enum, Service, Extend, Gen.Const("import public \"a.proto\";"), Gen.Const("option a = 1;")).Array[0, 6]
		from title in GenText.Line.OrNull()
		from end in Gen.OneOf("", "\n", "\r\n\n")
		select Parse($"protobuf\n{syntax}{package}{Numbered(declarations)}{end}", title);

	private static Gen<string> Messages(int depth) =>
		from comment in Comment
		from parts in (depth == 0 ? Gen.OneOf(Field, Enum) : Gen.OneOf(Field, Field, Field, Enum, Extend, Messages(depth - 1))).Array[0, 5]
		from reserved in Gen.OneOf("", " reserved 20, 30 to max;")
		select $"{comment}message A# {{\n{Numbered(parts)}{reserved} }}";

	/// <summary>The parts of one scope, each <c>#</c> of a part as the part's number. What a part holds has its own already.</summary>
	private static string Numbered(string[] parts) =>
		string.Join("\n", parts.Select((p, i) => p.Replace("#", (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)));

	private static ProtobufDocument Parse(string text, string? title)
	{
		var document = (ProtobufDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}
}
