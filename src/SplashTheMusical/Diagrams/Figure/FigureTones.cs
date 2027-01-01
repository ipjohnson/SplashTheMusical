using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>The tone that a figure gives a block by its role and an edge by its kind.</summary>
internal static class FigureTones
{
	/// <summary>The size of the sign before the text of an edge.</summary>
	public const double SignSize = 11;

	/// <summary>The room that the sign takes with the gap after it.</summary>
	public const double SignRoom = SignSize + 4;

	/// <summary>The role a block has its tone from: its own, or else <c>end</c> or <c>wait</c>, or <c>null</c> for a plain block.</summary>
	public static string? RoleOf(FigureBlock block) => block.Role ?? (block.End ? FigureSyntax.End : block.Wait ? FigureSyntax.Wait : null);

	public static DiagramTone OfRole(FigureDocument document, string? role) => Of(role, document.Roles, FigureSyntax.KnownRoleTable);

	public static DiagramTone OfKind(FigureDocument document, string? kind) => Of(kind, document.Kinds, FigureSyntax.KnownKindTable);

	/// <summary>The sign before the first line of a text that starts at <paramref name="x"/>, after <see cref="SignRoom"/>.</summary>
	public static FigureBox SignBefore(FigureLines text, double x, double y) =>
		new(x - SignRoom, y + ((text.LineHeight - SignSize) / 2), SignSize, SignSize);

	private static DiagramTone Of(string? name, List<FigureDefinition> definitions, (string Word, DiagramTone Tone, string Says)[] known)
	{
		if (name is null)
		{
			return DiagramTone.Plain;
		}

		foreach (var definition in definitions)
		{
			if (definition.Name == name && definition.Tone is { } tone)
			{
				return tone;
			}
		}

		foreach (var (word, tone, _) in known)
		{
			if (word == name)
			{
				return tone;
			}
		}

		return DiagramTone.Plain;
	}
}
