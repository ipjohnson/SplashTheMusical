namespace SplashTheMusical.Diagrams.Avro;

/// <summary>An Avro schema in JSON after the keyword line <c>avro</c>, drawn one level at a time. The type is STM's own.</summary>
internal sealed class AvroDocument : LevelDocument
{
	public const string Type = AddedTypes.Avro;

	public override string DiagramType => Type;

	/// <summary>The schema's text, after the keyword line. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	internal required AvroSchema Schema { get; init; }

	/// <summary>The records, enums and fixed types the schema defines, in the order of their definitions.</summary>
	internal required IReadOnlyList<AvroSchema> Types { get; init; }
}
