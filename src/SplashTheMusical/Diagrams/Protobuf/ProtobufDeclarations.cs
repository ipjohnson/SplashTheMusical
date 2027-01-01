namespace SplashTheMusical.Diagrams.Protobuf;

/// <summary>
/// A declaration of a <c>.proto</c> file as <see cref="ProtobufReader"/> read it, at the line and column of its first
/// word in the source.
/// </summary>
internal class ProtobufDeclaration(string name, int line, int column)
{
	public string Name { get; } = name;

	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>
	/// The text of the comment right above the declaration, and then of the one after it on its line, without the
	/// comments' marks, or <c>null</c>. A blank line between two paragraphs stays.
	/// </summary>
	public string? Description { get; set; }
}

/// <summary>A name of a type where the file uses it, such as <c>.shop.Order</c> or <c>int32</c>.</summary>
internal sealed class ProtobufType(string name, int line, int column)
{
	/// <summary>The name as the file writes it, with its first dot when it has one.</summary>
	public string Name { get; } = name;

	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>Whether the type is one of the language's own, such as <c>string</c>, and not a message or an enum.</summary>
	public bool IsScalar => IsScalarName(Name);

	public static bool IsScalarName(ReadOnlySpan<char> name) => name switch
	{
		"double" or "float" or "bool" or "string" or "bytes" => true,
		"int32" or "int64" or "uint32" or "uint64" or "sint32" or "sint64" => true,
		"fixed32" or "fixed64" or "sfixed32" or "sfixed64" => true,
		_ => false,
	};
}

/// <summary>An option, which the reader gives no meaning.</summary>
/// <param name="name">The name as the file writes it, such as <c>deprecated</c> or <c>(shop.audit).level</c>.</param>
/// <param name="value">
/// The value as the file writes it, a string with its quotes, on one line: each run of space and comments between two
/// parts of it is one space.
/// </param>
internal sealed class ProtobufOption(string name, string value, int line, int column) : ProtobufDeclaration(name, line, column)
{
	public string Value { get; } = value;
}

/// <summary>What holds messages, enums and <c>extend</c> blocks: the file, and each message.</summary>
internal abstract class ProtobufScope(string name, int line, int column) : ProtobufDeclaration(name, line, column)
{
	/// <summary>The messages declared here, with the one that each proto2 group declares.</summary>
	public List<ProtobufMessage> Messages { get; } = [];

	public List<ProtobufEnum> Enums { get; } = [];

	public List<ProtobufExtend> Extends { get; } = [];

	public List<ProtobufOption> Options { get; } = [];
}

/// <summary>The language a file is written in.</summary>
internal enum ProtobufSyntax
{
	Proto2,
	Proto3,
	Edition,
}

/// <summary>What a whole file declares. Its name is empty.</summary>
internal sealed class ProtobufFile(int line, int column) : ProtobufScope("", line, column)
{
	/// <summary>The language. A file without a <see cref="SyntaxLine"/> is proto2.</summary>
	public ProtobufSyntax Syntax { get; set; }

	/// <summary>The <c>syntax</c> or <c>edition</c> line, whose name is its text, such as <c>proto3</c> or <c>2023</c>.</summary>
	public ProtobufDeclaration? SyntaxLine { get; set; }

	public ProtobufDeclaration? Package { get; set; }

	public List<ProtobufImport> Imports { get; } = [];

	public List<ProtobufService> Services { get; } = [];
}

/// <summary>An import, whose name is the path of the file.</summary>
internal sealed class ProtobufImport(string name, int line, int column) : ProtobufDeclaration(name, line, column)
{
	/// <summary><c>public</c>, <c>weak</c> or <c>option</c>, or <c>null</c>.</summary>
	public string? Modifier { get; set; }
}

internal sealed class ProtobufMessage(string name, int line, int column) : ProtobufScope(name, line, column)
{
	/// <summary><c>export</c> or <c>local</c>, which edition 2024 adds, or <c>null</c>.</summary>
	public string? Visibility { get; set; }

	/// <summary>The fields in the order of the file, with those of each <c>oneof</c>.</summary>
	public List<ProtobufField> Fields { get; } = [];

	public List<ProtobufOneof> Oneofs { get; } = [];

	public List<ProtobufRanges> Reserved { get; } = [];

	/// <summary>The <c>extensions</c> lines: the numbers that other files may declare fields for.</summary>
	public List<ProtobufRanges> Extensions { get; } = [];
}

internal enum ProtobufLabel
{
	None,
	Optional,
	Required,
	Repeated,
}

internal sealed class ProtobufField(string name, ProtobufType type, int line, int column) : ProtobufDeclaration(name, line, column)
{
	/// <summary>The type, or the type of a map's values.</summary>
	public ProtobufType Type { get; } = type;

	/// <summary>The type of a map's keys, or <c>null</c> for a field that is no map.</summary>
	public ProtobufType? MapKey { get; set; }

	public ProtobufLabel Label { get; set; }

	public int Number { get; set; }

	public List<ProtobufOption> Options { get; } = [];

	/// <summary>The <c>oneof</c> the field is in, or <c>null</c>.</summary>
	public ProtobufOneof? Oneof { get; set; }

	/// <summary>
	/// The message a proto2 group declares, which the scope around the group holds too, or <c>null</c>. The field's name
	/// is the group's in lower case, as protobuf names it.
	/// </summary>
	public ProtobufMessage? Group { get; set; }
}

internal sealed class ProtobufOneof(string name, int line, int column) : ProtobufDeclaration(name, line, column)
{
	public List<ProtobufOption> Options { get; } = [];
}

/// <summary>A <c>reserved</c> or an <c>extensions</c> line, whose name is that word.</summary>
internal sealed class ProtobufRanges(string name, int line, int column) : ProtobufDeclaration(name, line, column)
{
	public List<ProtobufRange> Ranges { get; } = [];

	/// <summary>The names a <c>reserved</c> line reserves.</summary>
	public List<string> Names { get; } = [];

	/// <summary>The options of an <c>extensions</c> line.</summary>
	public List<ProtobufOption> Options { get; } = [];
}

/// <summary>The numbers from <paramref name="first"/> to <paramref name="last"/>, both included.</summary>
/// <param name="last">The last number, or <c>null</c> for <c>max</c>.</param>
internal sealed class ProtobufRange(int first, int? last)
{
	public int First { get; } = first;

	public int? Last { get; } = last;
}

/// <summary>An <c>extend</c> block, whose name is the message it adds fields to, as the file writes it.</summary>
internal sealed class ProtobufExtend(ProtobufType type, int line, int column) : ProtobufDeclaration(type.Name, line, column)
{
	public ProtobufType Type { get; } = type;

	public List<ProtobufField> Fields { get; } = [];
}

internal sealed class ProtobufEnum(string name, int line, int column) : ProtobufDeclaration(name, line, column)
{
	/// <summary><c>export</c> or <c>local</c>, which edition 2024 adds, or <c>null</c>.</summary>
	public string? Visibility { get; set; }

	public List<ProtobufEnumValue> Values { get; } = [];

	public List<ProtobufRanges> Reserved { get; } = [];

	public List<ProtobufOption> Options { get; } = [];
}

internal sealed class ProtobufEnumValue(string name, int number, int line, int column) : ProtobufDeclaration(name, line, column)
{
	public int Number { get; } = number;

	public List<ProtobufOption> Options { get; } = [];
}

internal sealed class ProtobufService(string name, int line, int column) : ProtobufDeclaration(name, line, column)
{
	public List<ProtobufRpc> Rpcs { get; } = [];

	public List<ProtobufOption> Options { get; } = [];
}

internal sealed class ProtobufRpc(string name, ProtobufType request, ProtobufType response, int line, int column) : ProtobufDeclaration(name, line, column)
{
	public ProtobufType Request { get; } = request;

	public ProtobufType Response { get; } = response;

	/// <summary>Whether the client sends a stream of requests.</summary>
	public bool StreamsRequest { get; set; }

	/// <summary>Whether the server answers with a stream of responses.</summary>
	public bool StreamsResponse { get; set; }

	public List<ProtobufOption> Options { get; } = [];
}
