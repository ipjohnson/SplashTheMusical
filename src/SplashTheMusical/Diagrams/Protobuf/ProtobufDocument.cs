namespace SplashTheMusical.Diagrams.Protobuf;

/// <summary>A <c>.proto</c> file after the keyword line <c>protobuf</c>, drawn one level at a time. The type is STM's own.</summary>
internal sealed class ProtobufDocument : LevelDocument
{
	public const string Type = AddedTypes.Protobuf;

	public override string DiagramType => Type;

	/// <summary>The file's text, after the keyword line. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	internal required ProtobufFile File { get; init; }
}
