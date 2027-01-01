using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The names of the types of <see cref="SchemaModules"/>, which the detector knows by their keyword line in every host, so
/// a host without a type's module gets a problem that names it.
/// </summary>
/// <remarks>It names no module and no reader, because a bundler would keep what it names in every page.</remarks>
internal static class AddedTypes
{
	public const string Avro = "avro";

	public const string GraphQL = "graphql";

	public const string Protobuf = "protobuf";

	public const string Sql = "sql";

	public const string Xsd = "xsd";

	public const string Wsdl = "wsdl";

	/// <summary>The type whose keyword line <paramref name="text"/> starts with, or <c>null</c>.</summary>
	public static string? Of(ReadOnlySpan<char> text) =>
		KeywordLine.Starts(text, Avro) ? Avro
		: KeywordLine.Starts(text, GraphQL) ? GraphQL
		: KeywordLine.Starts(text, Protobuf) ? Protobuf
		: KeywordLine.Starts(text, Sql) ? Sql
		: KeywordLine.Starts(text, Xsd) ? Xsd
		: KeywordLine.Starts(text, Wsdl) ? Wsdl
		: null;

	/// <summary>The problem of a source of <paramref name="type"/> in a host without its module, or <c>null</c> for a type that no host adds from <see cref="SchemaModules"/>.</summary>
	public static string? Missing(string type) => type switch
	{
		Avro => Problem(type, "Avro", "avro"),
		GraphQL => Problem(type, "GraphQL", "graphQL"),
		Protobuf => Problem(type, "Protobuf", "protobuf"),
		Sql => Problem(type, "Sql", "sql"),
		Xsd => Problem(type, "Xsd", "xsd"),
		Wsdl => Problem(type, "Wsdl", "wsdl"),
		_ => null,
	};

	// The npm package exports each module from a subpath and not the class, as tools/packages/ts/schema-modules.ts says.
	private static string Problem(string type, string name, string camel) =>
		$"The module of the {type} diagram is missing. Add it to the modules of the Mermaid: SchemaModules.{name} in .NET, SchemaModules.{camel} in Dart, or the export {camel} of splash-the-musical/schema-modules in JavaScript.";
}
