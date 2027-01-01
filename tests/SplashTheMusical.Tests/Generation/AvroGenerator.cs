using System.Text.Json;
using CsCheck;
using SplashTheMusical.Diagrams.Avro;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random Avro schemas, read by the parser as a host's text would be: a root of each kind, records in records, enums,
/// fixed types, arrays, maps, unions, logical types, defaults, and uses of a type defined before and of the record around
/// a field. Some documents get a front matter title.
/// </summary>
internal static class AvroGenerator
{
	private static readonly string[] Primitives = ["null", "boolean", "int", "long", "float", "double", "bytes", "string"];

	/// <summary>A schema's text from the number its types' names end in, which makes each name the document's only one.</summary>
	private delegate string Write(Counter names);

	private sealed class Counter
	{
		public int Next { get; set; }

		public List<string> Defined { get; } = [];
	}

	private static readonly Gen<Write> Leaf =
		from primitive in Gen.OneOf(Primitives)
		from which in Gen.Int[0, 6]
		from doc in GenText.Line
		from count in Gen.Int[0, 12]
		select (Write)(names => which switch
		{
			0 => $"{{\"type\": \"long\", \"logicalType\": {Quote(doc)}}}",
			1 => $"{{\"type\": \"bytes\", \"logicalType\": \"decimal\", \"precision\": {count}, \"scale\": 2}}",
			2 => $"{{\"type\": \"enum\", \"name\": \"{Define(names, "E")}\", \"doc\": {Quote(doc)}, \"symbols\": [{string.Join(", ", Enumerable.Range(0, count).Select(i => $"\"S{i}\""))}], \"default\": \"S0\"}}",
			3 => $"{{\"type\": \"fixed\", \"name\": \"{Define(names, "F")}\", \"size\": {count}}}",
			4 when names.Defined.Count > 0 => Quote(names.Defined[count % names.Defined.Count]),
			_ => Quote(primitive),
		});

	private static readonly Gen<Write> Union =
		from members in Gen.OneOf(Primitives).HashSet[0, 4]
		select (Write)(_ => $"[{string.Join(", ", members.Order(StringComparer.Ordinal).Select(Quote))}]");

	private static readonly Gen<Write> Schema = Nest(Nest(Nest(Leaf)));

	public static Gen<AvroDocument> Document { get; } =
		from schema in Schema
		from title in GenText.Line.OrNull()
		from end in Gen.OneOf("", "\n", "\n\n")
		select Parse("avro\n" + schema(new Counter()) + end, title);

	private static AvroDocument Parse(string text, string? title)
	{
		var document = (AvroDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}

	private static Gen<Write> Nest(Gen<Write> inner) =>
		Gen.Frequency(
			(2, inner),
			(3, Record(inner)),
			(1, inner.Select(items => (Write)(names => $"{{\"type\": \"array\",\n \"items\": {items(names)}}}"))),
			(1, inner.Select(values => (Write)(names => $"{{\"type\": \"map\", \"values\": {values(names)}}}"))),
			(1, Union));

	private static Gen<Write> Record(Gen<Write> inner) =>
		from fields in inner.Array[0, 3]
		from doc in GenText.Line
		from space in Gen.OneOf("", "shop", "shop.orders")
		from value in Gen.OneOf("null", "1", "-2.5", "\"text\"", "[1,\n   2]", "{}", "true")
		from order in Gen.OneOf("ascending", "descending", "ignore", "upward")
		select (Write)(names =>
		{
			var name = $"{(space.Length == 0 ? "" : space + ".")}R{names.Next++}";
			if (space.Length > 0)
			{
				names.Defined.Add(name);
			}

			var texts = fields.Select((f, i) => $"{{\"name\": \"f{i}\", \"type\": {f(names)}, \"doc\": {Quote(doc)}, \"default\": {value}, \"order\": \"{order}\", \"aliases\": [\"a{i}\"]}}");
			return $"{{\"type\": \"record\", \"name\": \"{name}\", \"fields\": [{string.Join(",\n", texts)}]}}";
		});

	// Only a name with a dot means the same in every namespace, so only those are used again.
	private static string Define(Counter names, string prefix)
	{
		var name = $"shared.{prefix}{names.Next++}";
		names.Defined.Add(name);
		return name;
	}

	private static string Quote(string text) => JsonSerializer.Serialize(text);
}
