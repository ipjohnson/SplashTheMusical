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

	/// <summary>The type whose keyword line <paramref name="text"/> starts with, or <c>null</c>.</summary>
	public static string? Of(ReadOnlySpan<char> text) => KeywordLine.Starts(text, Avro) ? Avro : null;

	/// <summary>The problem of a source of <paramref name="type"/> in a host without its module, or <c>null</c> for a type that no host adds from <see cref="SchemaModules"/>.</summary>
	public static string? Missing(string type) => type switch
	{
		Avro => Problem(type, "Avro", "avro"),
		_ => null,
	};

	private static string Problem(string type, string name, string camel) =>
		$"The module of the {type} diagram is missing. Add SchemaModules.{name}, in JavaScript and Dart SchemaModules.{camel}, to the modules of the Mermaid.";
}
