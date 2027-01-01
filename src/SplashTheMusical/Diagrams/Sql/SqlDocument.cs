using SplashTheMusical.Diagrams.Er;

namespace SplashTheMusical.Diagrams.Sql;

/// <summary>A SQL file after the keyword line <c>sql</c>, whose tables are drawn as an ER diagram. The type is STM's own.</summary>
internal sealed class SqlDocument : MermaidDocument
{
	public const string Type = AddedTypes.Sql;

	public override string DiagramType => Type;

	/// <summary>The file's text, after the keyword line. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	/// <summary>The tables in the order of the file, with what its later statements add to them.</summary>
	internal required IReadOnlyList<SqlTable> Tables { get; init; }

	/// <summary>The <see cref="Tables"/> as the ER diagram that <see cref="SqlModule"/> draws.</summary>
	internal required ErDocument Entities { get; init; }
}
